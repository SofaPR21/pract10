namespace pract10.Patterns;

/// <summary>
/// Перевод текста в нижний регистр.
/// </summary>
public class LowerCaseTransform : ITextTransform
{
    public string Name => "Перевод в нижний регистр";

    public string Apply(string text)
    {
        return text.ToLower();
    }
}
