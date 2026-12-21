using System;
using System.Collections.Generic;
using System.IO;
using Downfall.Survival;
using UnityEngine;

[Serializable]
public sealed class DialogueBook
{
    [Serializable]
    public sealed class Choice
    {
        public string prompt, reply, stage;
    }

    [Serializable]
    public sealed class Line
    {
        public string id, owner, cue, context, body;
        public Choice[] options;
    }

    public Line[] lines;
    Dictionary<SurvivorId, List<Line>> index;

    public static DialogueBook Load(string json, IReadOnlyList<DayOneSurvival.Survivor> roster)
    {
        var book = JsonUtility.FromJson<DialogueBook>(json);
        if (book?.lines == null) throw new InvalidDataException("Missing dialogue");
        book.index = new Dictionary<SurvivorId, List<Line>>();
        var ids = new HashSet<string>();
        foreach (var person in roster) book.index.Add(person.Id, new List<Line>());
        foreach (var line in book.lines)
        {
            if (line == null || string.IsNullOrWhiteSpace(line.owner) ||
                !book.index.TryGetValue(new SurvivorId(line.owner), out var list) ||
                string.IsNullOrWhiteSpace(line.id) || !ids.Add(line.id) ||
                !line.id.StartsWith("PROPOSED_DLG_" + line.owner.Split('_')[1] + "_", StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(line.cue) || list.Exists(l => l.cue == line.cue) ||
                string.IsNullOrWhiteSpace(line.body) || string.IsNullOrWhiteSpace(line.context) ||
                line.options == null || (line.options.Length != 0 && line.options.Length != 2))
                throw new InvalidDataException("Invalid dialogue or speaker: " + line?.id);
            foreach (var option in line.options)
                if (option == null || string.IsNullOrWhiteSpace(option.prompt) || string.IsNullOrWhiteSpace(option.reply))
                    throw new InvalidDataException("Incomplete response: " + line.id);
            list.Add(line);
        }
        foreach (var pair in book.index)
            if (pair.Value.Count == 0) throw new InvalidDataException("No lines for " + pair.Key);
        return book;
    }

    public IReadOnlyList<Line> For(SurvivorId id) => index[id];
    public Line Find(SurvivorId id, string cue) => index[id].Find(l => l.cue == cue);
}
