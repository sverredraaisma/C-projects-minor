namespace Nijntje.Core.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class Handler(string topic) : Attribute
{
    public string Topic { get; } = topic;
}