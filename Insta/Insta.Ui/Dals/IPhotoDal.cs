using Insta.Ui.Models;

namespace Insta.Ui.Dals;

public interface IPhotoDal
{
    public List<Photo> Photos { get; set; }
}