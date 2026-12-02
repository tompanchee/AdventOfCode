using System.Text;
using Common.Solver;
using Common;
using Serilog;

namespace Y26_Day02;

[Day(2026, 2, "New Solver")]
public class Solver(string input, ILogger logger) : SolverBase(input, logger)
{
    private const string Sequence = "roygbv";

    public override Task Solve1()
    {
        logger.Information("Solving part 1...");
        int count = CalculateDistance(input);

        logger.Information("Robot moves {count} steps", count);

        return Task.CompletedTask;
    }

    public override Task Solve2()
    {
        logger.Information("Solving part 2...");

        var pos = 0;
        var current = Sequence[pos];
        var reorganized = new StringBuilder();

        for (var i = 0; i < Sequence.Length; i++)
        {
            var tokenCount = input.Count(c => c == current);
            reorganized.Append(new string(current, tokenCount));
            pos = pos > 0 ? pos - 1 : Sequence.Length - 1;
            current = Sequence[pos];
        }

        logger.Information("Robot moves {count} steps", CalculateDistance(reorganized.ToString()));

        return Task.CompletedTask;
    }

    private int CalculateDistance(string program)
    {
        var pos = 0;
        var count = 0;

        foreach (char c in program)
        {
            var next = Sequence.IndexOf(c);
            if (next == -1) continue;

            if (next > pos) count += (next - pos);
            else count += (Sequence.Length + (next - pos));

            pos = next;
        }

        return count;
    }
}