using System.IO;
using Downfall.Survival;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using C = Downfall.Survival.HideoutCommand;

public sealed class DialogueTests
{
    static string Json => AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Hideout/Dialogue.json").text;

    [TestCase("figure")]
    [TestCase("portrait")]
    public void RejectsWhiteSilhouetteTexture(string slot)
    {
        using var s = new HideoutSession();
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Hideout/Hideout.prefab");
        var instance = Object.Instantiate(prefab);
        var alpha = new Texture2D(4, 4, TextureFormat.Alpha8, false);
        try
        {
            var view = instance.GetComponent<HideoutView>();
            view.ValidateCast(s);
            using var data = new SerializedObject(view);
            data.FindProperty("cast").GetArrayElementAtIndex(0)
                .FindPropertyRelative(slot).objectReferenceValue = alpha;
            data.ApplyModifiedPropertiesWithoutUndo();
            var error = Assert.Throws<InvalidDataException>(() => view.ValidateCast(s));
            StringAssert.Contains("alpha-only", error.Message);
        }
        finally
        {
            Object.DestroyImmediate(instance);
            Object.DestroyImmediate(alpha);
        }
    }

    [Test]
    public void ModalOwnsAllInputUntilClosed()
    {
        using var s = new HideoutSession();
        Assert.IsFalse(s.Try(C.Speak,0,s.Roster[1].Id));
        Assert.IsTrue(s.Try(C.ReadReport,0));
        Assert.IsFalse(s.Try(C.Speak,1,new SurvivorId("missing")));
        Assert.IsTrue(s.Try(C.OpenMap,1));
        Assert.IsFalse(s.Try(C.Speak,2,s.Roster[0].Id));
        Assert.IsTrue(s.Try(C.Kitchen,2));
        foreach (var person in s.Roster)
        {
            int revision = s.Revision;
            Assert.IsTrue(s.Try(C.Speak,revision,person.Id));
            Assert.AreSame(person,s.Speaker);
            foreach (C command in System.Enum.GetValues(typeof(C)))
                if (command != C.LeaveConversation)
                    Assert.IsFalse(s.Try(command,s.Revision,s.Roster[1].Id),command.ToString());
            Assert.IsTrue(s.Try(C.LeaveConversation,s.Revision));
            Assert.IsNull(s.Speaker);
            Assert.IsFalse(s.Try(C.Speak,revision,person.Id));
            Assert.IsTrue(s.InKitchen);
            Assert.AreEqual(5,s.Food);
            Assert.AreEqual(0,person.Hunger);
        }
    }

    [Test]
    public void ApprovedRowsStayWithTheirOwners()
    {
        using var s = new HideoutSession();
        var book = DialogueBook.Load(Json,s.Roster);
        Assert.AreEqual(31,book.lines.Length);
        int choices = 0;
        foreach (var person in s.Roster)
        {
            bool rachel = person.Id.Value == "SURV_RACHEL_LOPEZ";
            Assert.AreEqual(rachel ? 11 : 10,book.For(person.Id).Count);
            foreach (var cue in new[]{"Greeting","Living","Kitchen"})
                Assert.AreEqual(rachel,book.Find(person.Id,cue) == null);
            foreach (var line in book.For(person.Id))
            {
                Assert.AreSame(line,book.Find(person.Id,line.cue));
                choices += line.options.Length;
            }
        }
        Assert.AreEqual(36,choices);
    }

    [TestCase("SURV_GAVIN_JACKSON","SURV_RACHEL_LOPEZ")]
    [TestCase("GAVIN_DAILY_002","GAVIN_DAILY_001")]
    [TestCase("Greeting","Living")]
    public void InvalidBindingIsRejected(string before,string after)
    {
        using var s = new HideoutSession();
        Assert.Throws<InvalidDataException>(() => DialogueBook.Load(Json.Replace(before,after),s.Roster));
    }
}
