using Moq;
using RabbitMQ.Client;

namespace Nijntje.Test.Helpers;

[TypeMatcher]
public class BasicPropertyTypeMatcher : IReadOnlyBasicProperties, IAmqpHeader, ITypeMatcher
{
    bool ITypeMatcher.Matches(Type typeArgument)
    {
        bool b1 = typeArgument.IsAssignableTo(typeof(IReadOnlyBasicProperties));
        bool b2 = typeArgument.IsAssignableTo(typeof(IAmqpHeader));
        return b1 && b2;
    }

    #region dummy members for IReadOnlyBasicProperties and IAmqpHeader

    public string? AppId => throw new NotImplementedException();

    public string? ClusterId => throw new NotImplementedException();

    public string? ContentEncoding => throw new NotImplementedException();

    public string? ContentType => throw new NotImplementedException();

    public string? CorrelationId => throw new NotImplementedException();

    public DeliveryModes DeliveryMode => throw new NotImplementedException();

    public string? Expiration => throw new NotImplementedException();

    public IDictionary<string, object?>? Headers => throw new NotImplementedException();

    public string? MessageId => throw new NotImplementedException();

    public bool Persistent => throw new NotImplementedException();

    public byte Priority => throw new NotImplementedException();

    public string? ReplyTo => throw new NotImplementedException();

    public PublicationAddress? ReplyToAddress => throw new NotImplementedException();

    public AmqpTimestamp Timestamp => throw new NotImplementedException();

    public string? Type => throw new NotImplementedException();

    public string? UserId => throw new NotImplementedException();

    public ushort ProtocolClassId => throw new NotImplementedException();

    public int GetRequiredBufferSize()
    {
        throw new NotImplementedException();
    }

    public bool IsAppIdPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsClusterIdPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsContentEncodingPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsContentTypePresent()
    {
        throw new NotImplementedException();
    }

    public bool IsCorrelationIdPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsDeliveryModePresent()
    {
        throw new NotImplementedException();
    }

    public bool IsExpirationPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsHeadersPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsMessageIdPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsPriorityPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsReplyToPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsTimestampPresent()
    {
        throw new NotImplementedException();
    }

    public bool IsTypePresent()
    {
        throw new NotImplementedException();
    }

    public bool IsUserIdPresent()
    {
        throw new NotImplementedException();
    }

    public int WriteTo(Span<byte> span)
    {
        throw new NotImplementedException();
    }
    #endregion
}

