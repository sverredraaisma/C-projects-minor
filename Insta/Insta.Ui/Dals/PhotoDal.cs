using Insta.Ui.Models;

namespace Insta.Ui.Dals;

public class PhotoDal : IPhotoDal
{
    public List<Photo> Photos { get; set; } = [];
}