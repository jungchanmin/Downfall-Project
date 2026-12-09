using NUnit.Framework;
using UnityEngine;

public sealed class CanInPocketNarrationTests
{
    [TestCase("Intro")]
    [TestCase("Success")]
    [TestCase("Failure")]
    public void TestNarrationIsAvailable(string branch)
    {
        var text = Resources.Load<TextAsset>("CanInPocketTest/" + branch);
        Assert.That(text, Is.Not.Null);
        Assert.That(text.text, Is.Not.Empty);
    }
}
