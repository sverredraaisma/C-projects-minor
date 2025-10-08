using CAS.Frontend.Agents;

namespace CAS.Frontend.Exceptions;

public class ImportFailedException(Error error) : Exception(error.ErrorMessage)
{
    public Error Error { get; } = error;
}