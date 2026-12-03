using Common.Solver;
using Common;
using Common.Utils.Grid2D;
using Serilog;

namespace Y26_Day03;

[Day(2026, 3, "New Solver")]
public class Solver : SolverBase
{
    readonly SparseGrid forest;

    public Solver(string input, ILogger logger) : base(input, logger)
    {
        forest = new SparseGrid([.. inputLines.Where(l => !string.IsNullOrWhiteSpace(l))], '.');
    }

    public override Task Solve1()
    {
        logger.Information("Solving part 1...");

        var count = 0;

        foreach ((Point corner1, _) in forest)
        {
            foreach ((Point corner2, _) in forest.Where((p, _) => p.point.Y == corner1.Y && p.point.X > corner1.X))
            {
                var len = corner2.X - corner1.X;
                if (!forest.IsEmpty(corner1 with { Y = corner1.Y + len }) &&
                    !forest.IsEmpty(corner2 with { Y = corner2.Y + len })) count++;
            }
        }

        logger.Information("Squares found {count}", count);

        return Task.CompletedTask;
    }

    public override Task Solve2()
    {
        logger.Information("Solving part 2...");

        var count = 0;

        foreach ((Point corner1, _) in forest)
        {
            foreach ((Point corner2, _) in forest.Where((p, _) => p.point.Y >= corner1.Y && p.point.X > corner1.X))
            {
                var dx = corner2.X - corner1.X;
                var dy = corner2.Y - corner1.Y;
                if (!forest.IsEmpty(new Point(corner1.X - dy, corner1.Y + dx)) &&
                    !forest.IsEmpty(new Point(corner2.X - dy, corner2.Y + dx))) count++;
            }
        }

        logger.Information("Squares found {count}", count);

        return Task.CompletedTask;
    }
}