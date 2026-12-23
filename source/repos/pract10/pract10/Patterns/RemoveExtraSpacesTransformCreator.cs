namespace pract10.Patterns;

public class RemoveExtraSpacesTransformCreator : TextTransformCreator
{
    public override ITextTransform CreateTransform()
    {
        return new RemoveExtraSpacesTransform();
    }
}
