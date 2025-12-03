using Insta.Ui.Shared.Models;

namespace Insta.Ui.Shared.Dals;

public interface IPhotoDal
{
    public Task<IEnumerable<Photo>> GetPhotosAsync();
    public Task<Photo?> GetPhotoAsync(Guid id);
    public Task SavePhotoAsync(Photo photo);
    public Task DeletePhotoAsync(Guid id);
}