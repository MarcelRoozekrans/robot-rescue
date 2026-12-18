using System.Text;

namespace RobotRescue.TestMcp;

internal static class TextBuilder
{
    /// <summary>Ends the line with a line feed on every platform, so the text is the same everywhere.</summary>
    public static StringBuilder AppendLn(this StringBuilder text, string line) => text.Append(line).Append('\n');
}
