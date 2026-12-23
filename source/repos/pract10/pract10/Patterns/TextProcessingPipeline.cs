namespace pract10.Patterns;

public class TextProcessingPipeline
{
    private readonly List<ITextTransform> _operations;

    public TextProcessingPipeline(IEnumerable<ITextTransform> operations)
    {
        _operations = operations.ToList();
    }

    public string Process(string text)
    {
        string result = text;

        foreach (ITextTransform operation in _operations)
        {
            result = operation.Apply(result);
        }

        return result;
    }
}
