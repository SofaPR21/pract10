namespace pract10.Patterns;

/// <summary>
/// Общий интерфейс преобразования текста (продукт).
/// </summary>
public interface ITextTransform
{
    string Name { get; }

    string Apply(string text);
}
