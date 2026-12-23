namespace pract10.Patterns;

public class UpperCaseTransform : ITextTransform
{
    public string Name => "Перевод в верхний регистр";

    public string Apply(string text)
    {
        return text.ToUpper();
    }
}
