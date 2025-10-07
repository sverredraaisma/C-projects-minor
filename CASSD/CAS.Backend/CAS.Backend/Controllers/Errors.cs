using CAS.Backend.Exceptions;

namespace CAS.Backend.Controllers;

public class Errors
{
    public static Error ImportFailed(ImportFailedException e) => new() {ErrorCode = "ImportFailed", ErrorMessage = e.Message};
}

public class Error
{
    public required string ErrorCode { get; set; }
    public required string ErrorMessage { get; set; }
}