namespace Insta.Ui.Shared.Models;

public class Photo
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public byte[] PhotoData { get; set; } = [];
}