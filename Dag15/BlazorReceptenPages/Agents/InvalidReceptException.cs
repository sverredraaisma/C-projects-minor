namespace BlazorReceptenPages.Agents;

public class InvalidReceptException(Error error) : Exception
{
    public Error Error { get; } = error;
}