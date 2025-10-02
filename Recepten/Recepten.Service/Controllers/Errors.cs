namespace Recepten.Service.Controllers;

public class Errors
{
    public static Error ReceptNotFound => new Error { 
        ErrorCode = "RB1001", 
        Message = "Recept not found" };
    
    public static Error AnanasOnItaliaanseKeuken => new Error { 
        ErrorCode = "RB1002", 
        Message = "Ananas is not allowed when keuken is Italiaans" };
}

public class Error
{
    public string ErrorCode { get; set; } = null!;
    public string Message { get; set; } = null!;
}