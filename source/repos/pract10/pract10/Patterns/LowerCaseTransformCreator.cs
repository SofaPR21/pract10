namespace pract10.Patterns;

/// <summary>
/// Конкретный создатель преобразования в нижний регистр.
/// </summary>
public class LowerCaseTransformCreator : TextTransformCreator
{
    public override ITextTransform CreateTransform()
    {
        return new LowerCaseTransform();
    }
}
