using System.Globalization;
using System.Text;

namespace RobotRescue.AiRun;

internal static class ReportWriter
{
    public static string Render(RunReport report)
    {
        var text = new StringBuilder();
        var usd = (decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

        text.Append("# Home Rock AI test run\n\n");
        text.Append($"Started {report.StartedAt.UtcDateTime:yyyy-MM-dd HH:mm} UTC. ");
        text.Append($"{Models.Haiku.Label} ({Models.Haiku.Id}) plays every puzzle; a puzzle it does not solve is replayed once by {Models.Sonnet.Label} ({Models.Sonnet.Id}). ");
        text.Append($"The run counted about ${usd(report.Cost)} against a cap of ${report.CostCap.ToString("0.00", CultureInfo.InvariantCulture)}. That is the tool's own count from the token numbers of the API, not a bill.\n\n");

        if (report.StoppedEarly is not null)
        {
            text.Append($"**The run did not finish.** {report.StoppedEarly}\n\n");
        }
        if (report.NotPlayed.Count > 0)
        {
            text.Append($"Not played: puzzle {string.Join(", ", report.NotPlayed)}. They are not listed as problems.\n\n");
        }

        text.Append("## Problems\n\n");
        var problems = report.Puzzles.Where(p => p.IsProblem).ToList();
        if (problems.Count == 0)
        {
            text.Append($"None among the puzzles played: every one was solved with fewer than {PuzzleOutcome.HintsThatMakeAProblem} hints.\n\n");
        }
        else
        {
            foreach (var puzzle in problems)
            {
                text.Append($"- Puzzle {puzzle.Number}, {puzzle.Name}: {string.Join(" and ", puzzle.Problems)}.\n");
            }
            text.Append('\n');
        }
        text.Append($"A puzzle is a problem when it stayed unsolved, or when the hints over all its attempts add up to {PuzzleOutcome.HintsThatMakeAProblem} or more.\n\n");

        text.Append("## Results\n\n");
        text.Append("| Puzzle | Name | Model | Solved | Moves | Hints | Ended |\n");
        text.Append("|--------|------|-------|--------|-------|-------|-------|\n");
        foreach (var puzzle in report.Puzzles)
        {
            foreach (var attempt in puzzle.Attempts)
            {
                text.Append($"| {puzzle.Number} | {puzzle.Name} | {attempt.Model.Label} | {(attempt.Solved ? "yes" : "no")} | {attempt.Moves} | {attempt.Hints} | {attempt.EndReason} |\n");
            }
        }
        text.Append("\nMoves counts every move call the test interface accepted, including a move into a wall. A move it answered with an error is not counted.\n\n");

        var unsolved = report.Puzzles.SelectMany(p => p.Attempts.Where(a => !a.Solved).Select(a => (Puzzle: p, Attempt: a))).ToList();
        if (unsolved.Count > 0)
        {
            text.Append("## Last grid of each attempt that did not solve its puzzle\n\n");
            foreach (var (puzzle, attempt) in unsolved)
            {
                text.Append($"### Puzzle {puzzle.Number}, {puzzle.Name}, {attempt.Model.Label}\n\n");
                text.Append($"Ended: {attempt.EndReason}.\n\n```text\n{attempt.LastGrid}\n```\n\n");
            }
        }

        text.Append("## Station at the end\n\n```text\n");
        text.Append(report.Station.TrimEnd());
        text.Append("\n```\n");
        return text.ToString();
    }
}
