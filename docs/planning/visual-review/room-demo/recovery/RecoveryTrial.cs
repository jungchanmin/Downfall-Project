using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;

using System.Text.Json;
using System.Threading;
using Downfall.Check;
using Downfall.Survival;

internal static class RecoveryTrial
{
    const string EventId = "test-can-before-meals";
    record State(string Id, int Roll, bool? Success, int Sanity, int Mental, bool Closed);

    sealed class ReservedDice(int roll) : IDiceProvider
    {
        public int Calls;
        public int RollD12() => ++Calls == 1 ? roll : throw new Exception("Second roll");
        public int RollD100() => throw new Exception("Unexpected override");
    }

    static void Check(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
    }

    static void StopAt(string stage, string requested)
    {
        if (stage != requested) return;
        Console.WriteLine("READY " + stage);
        Console.Out.Flush();
        Thread.Sleep(15000);
        throw new TimeoutException(stage);
    }

    static void Commit(string path, State state, string stop = "")
    {
        byte[] body = JsonSerializer.SerializeToUtf8Bytes(state);
        using (var file = new FileStream(path + ".new", FileMode.Create, FileAccess.Write, FileShare.None))
        {
            file.Write(SHA256.HashData(body));
            file.Write(body);
            file.Flush(true);
        }
        StopAt("beforeReplace", stop);
        File.Move(path + ".new", path, true);
    }

    static State Read(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        if (bytes.Length <= 32 || !SHA256.HashData(bytes.AsSpan(32)).AsSpan().SequenceEqual(bytes.AsSpan(0,32)))
            throw new InvalidDataException("Damaged trial record");
        var state = JsonSerializer.Deserialize<State>(bytes.AsSpan(32));
        if (state == null || state.Id != EventId || state.Roll < 1 || state.Roll > 12)
            throw new InvalidDataException("Invalid trial input");
        return state;
    }

    static State Run(string path, int initialRoll, string stop)
    {
        // Only an explicitly new trial may reserve a roll. Recovery never generates one.
        if (initialRoll != 0)
        {
            Check(!File.Exists(path), "Refusing to replace a trial");
            Commit(path, new State(EventId, initialRoll, null, CanInPocketPrototype.TestSanity,
                CanInPocketPrototype.TestMental, false));
        }
        var saved = Read(path);
        if (saved.Closed) return saved;
        StopAt("beforeCheck", stop);
        var can = new CanInPocketPrototype();
        var dice = new ReservedDice(saved.Roll);
        Check(can.Resolve(dice), "Resolve");
        StopAt("afterCheck", stop);
        Check(dice.Calls == 1 && can.Result.Roll == saved.Roll && !can.Resolve(dice), "Reroll");
        var resolved = new State(EventId, saved.Roll, can.Result.Success, can.Sanity, can.Mental, false);
        if (saved.Success.HasValue) Check(saved == resolved, "Replay mismatch");
        else Commit(path, resolved, stop);
        StopAt("afterReplace", stop);
        var history = new EventOutcomeHistoryPrototype();
        Check(history.TryRecord(EventId, can.Result.Success) && !history.TryRecord(EventId, !can.Result.Success),
            "History duplication");
        var closed = resolved with { Closed = true };
        Commit(path, closed);
        StopAt("afterClose", stop);
        return closed;
    }

    static string Child(string path, int roll, string stop)
    {
        var start = new ProcessStartInfo(Environment.ProcessPath) {
            UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true
        };
        start.ArgumentList.Add(path);
        start.ArgumentList.Add(roll.ToString());
        start.ArgumentList.Add(stop);
        using var child = Process.Start(start);
        var line = child.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(12)).GetAwaiter().GetResult();
        if (stop != "normal")
        {
            Check(line == "READY " + stop, "Unexpected stop " + line);
            child.Kill();
            Check(child.WaitForExit(5000) && child.ExitCode != 0, "Interruption failed");
        }
        else Check(child.WaitForExit(5000) && child.ExitCode == 0 && line != null, "Trial failure");
        return line;
    }

    static void Main(string[] args)
    {
        if (args.Length == 3)
        {
            Console.WriteLine(JsonSerializer.Serialize(Run(args[0], int.Parse(args[1]), args[2])));
            return;
        }
        var root = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, Guid.NewGuid().ToString()));
        foreach (int roll in new[] { 5, 6 })
        {
            string baseline = Child(Path.Combine(root.FullName, $"baseline-{roll}"), roll, "normal");
            var expected = JsonSerializer.Deserialize<State>(baseline);
            Check(expected.Roll == roll && expected.Success == (roll == 6) && expected.Sanity == 4 && expected.Mental == (roll == 6 ? 3 : 4) && expected.Closed, "Control");
            foreach (string stop in new[] { "beforeCheck", "afterCheck", "beforeReplace", "afterReplace", "afterClose" })
            {
                string path = Path.Combine(root.FullName, $"{stop}-{roll}");
                Child(path, roll, stop);
                var interrupted = Read(path);
                Check(interrupted.Roll == roll && interrupted.Success.HasValue == (stop == "afterReplace" || stop == "afterClose") &&
                    interrupted.Closed == (stop == "afterClose"), "Unexpected commit boundary");
                Check(Child(path, 0, "normal") == baseline && Child(path, 0, "normal") == baseline,
                    "Different outcome after restart");
                Console.WriteLine($"PASS {stop} {baseline}");
            }
        }
        string damaged = Path.Combine(root.FullName, "damaged");
        try { Run(damaged, 0, "normal"); throw new Exception("Accepted missing record"); }
        catch (FileNotFoundException) { Check(!File.Exists(damaged), "Regenerated"); }
        Console.WriteLine("PASS missing record refused");
        File.WriteAllText(damaged, "partial");
        try { Run(damaged, 0, "normal"); throw new Exception("Accepted corruption"); }
        catch (InvalidDataException) { Check(File.ReadAllText(damaged) == "partial", "Overwritten"); }
        Commit(damaged, new State(EventId, 5, null, 5, 5, false));
        var bytes = File.ReadAllBytes(damaged);
        bytes[0] ^= 1;
        File.WriteAllBytes(damaged, bytes);
        try { Run(damaged, 0, "normal"); throw new Exception("Accepted invalid checksum"); }
        catch (InvalidDataException) { Check(File.ReadAllBytes(damaged).AsSpan().SequenceEqual(bytes), "Overwritten"); }
        Console.WriteLine("PASS truncated and checksum-invalid records refused");
    }
}
