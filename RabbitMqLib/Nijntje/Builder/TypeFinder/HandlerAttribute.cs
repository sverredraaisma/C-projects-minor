namespace Nijntje.Builder;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class HandlerAttribute : Attribute
{
    public string Topic { get; }
    
    public HandlerAttribute(string topic)
    {
        Topic = topic;
    }
}
