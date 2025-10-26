namespace ApiModels;

public class Errors
{
    public static Error DocumentNotFound => new(){ ErrorCode = "DocumentNotFound", ErrorMessage = "Document not found" };
}

public class Error
{
    public required string ErrorCode { get; set; }
    public required string ErrorMessage { get; set; }
}