namespace RobotRescue.Core.Tests.Levels;

/// <summary>
/// Reads the puzzle grids from the text block of a spec. A label line such as <c>1A:      1B:</c> starts a
/// band of grids side by side; each grid's rows sit under its label, two spaces in.
/// </summary>
internal static class SpecGrids
{
    public static IReadOnlyDictionary<string, string[]> Read(string specPath)
    {
        var lines = File.ReadAllLines(specPath);
        var start = Array.IndexOf(lines, "```text") + 1;
        var grids = new Dictionary<string, List<string>>();
        var columns = new List<(int Column, string Key)>();

        for (var i = start; lines[i] != "```"; i++)
        {
            var line = lines[i];
            if (line.Contains(':'))
            {
                columns = [.. System.Text.RegularExpressions.Regex.Matches(line, @"(\w+):").Select(m => (m.Index, m.Groups[1].Value))];
                foreach (var (_, key) in columns)
                {
                    grids[key] = [];
                }
                continue;
            }

            foreach (System.Text.RegularExpressions.Match token in System.Text.RegularExpressions.Regex.Matches(line, @"\S+"))
            {
                var key = columns.Last(c => c.Column <= token.Index).Key;
                grids[key].Add(token.Value);
            }
        }

        return grids.ToDictionary(g => g.Key, g => g.Value.ToArray());
    }
}
