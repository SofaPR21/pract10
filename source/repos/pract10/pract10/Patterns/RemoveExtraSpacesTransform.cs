using System.Text.RegularExpressions;

namespace pract10.Patterns;

public class RemoveExtraSpacesTransform : ITextTransform
{
    public string Name => "Удаление лишних пробелов";

    public string Apply(string text)
    {
        string[] lines = text
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n');

        for (int i = 0; i < lines.Length; i++)
        {
            lines[i] = Regex.Replace(lines[i], @"[ \t]+", " ").Trim();
        }

        return string.Join(Environment.NewLine, lines);
    }
}
