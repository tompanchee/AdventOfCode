using Common.Solver;
using Common;
using Serilog;

namespace Y26_Day01;

[Day(2026, 1, "New Solver")]
public class Solver : SolverBase
{
    private Dictionary<int, int> ids = new();

    public Solver(string input, ILogger logger) : base(input, logger)
    {
        foreach (var line in inputLines.Where(l => !string.IsNullOrWhiteSpace(l)))
        {
            var id = int.Parse(line);
            ids.TryAdd(id, 0);
            ids[id]++;
        }
    }

    public override Task Solve1()
    {
        logger.Information("Solving part 1...");
        List<(int count, int id)> inv = [];
        foreach (var (key, count) in ids)
        {
            inv.Add((count, key));
        }

        var ordered = inv.OrderByDescending(i => i.count);
        var top3 = ordered.Take(3).ToArray();

        logger.Information("Product of top 3: {product}", top3[0].id * top3[1].id * top3[2].id);

        return Task.CompletedTask;
    }

    public override Task Solve2()
    {
        logger.Information("Solving part 2...");
        
        List<(int count, int id)> inv = [];
        foreach (var (key, count) in ids)
        {
            inv.Add((count, key));
        }

        var ordered = inv.OrderBy(i => i.count);
        var top3 = ordered.Take(3).ToArray();

        logger.Information("Product of last 3: {product}", top3[0].id * top3[1].id * top3[2].id);
        return Task.CompletedTask;
    }
}