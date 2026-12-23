namespace pract10.Patterns;

public class TextProcessingPipelineBuilder
{
    private readonly List<ITextTransform> _operations = new();

    public void AddOperation(ITextTransform operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        _operations.Add(operation);
    }

    public void Clear()
    {
        _operations.Clear();
    }

    public TextProcessingPipeline Build()
    {
        return new TextProcessingPipeline(_operations);
    }
}
