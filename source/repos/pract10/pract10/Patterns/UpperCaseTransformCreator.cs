namespace pract10.Patterns;

public class UpperCaseTransformCreator : TextTransformCreator
{
    public override ITextTransform CreateTransform()
    {
        return new UpperCaseTransform();
    }
}
