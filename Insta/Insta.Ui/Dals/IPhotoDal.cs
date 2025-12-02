using Insta.Ui.Shared.Models;

namespace Insta.Ui.Dals;

public interface IPhotoDal
{
    public Task<IEnumerable<Photo>> GetPhotosAsync();
    public Task<Photo?> GetPhotoAsync(Guid id);
    public Task SavePhotoAsync(Photo photo);
    public Task DeletePhotoAsync(Guid id);
}