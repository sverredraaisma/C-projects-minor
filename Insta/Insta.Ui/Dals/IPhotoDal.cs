using Insta.Ui.Models;

namespace Insta.Ui.Dals;

public interface IPhotoDal
{
    public Task<IEnumerable<Photo>> GetPhotosAsync();
    public Task SavePhotoAsync(Photo photo);
}