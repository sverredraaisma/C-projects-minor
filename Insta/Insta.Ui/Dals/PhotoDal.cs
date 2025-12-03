using Insta.Ui.Shared.Dals;
using Insta.Ui.Shared.Models;

namespace Insta.Ui.Dals;

public class PhotoDal : IPhotoDal
{
    private List<Photo> Photos { get; } = [];
    public Task<IEnumerable<Photo>> GetPhotosAsync()
    {
        return Task.FromResult(Photos.AsEnumerable());
    }

    public Task<Photo?> GetPhotoAsync(Guid id)
    {
        return Task.FromResult(Photos.FirstOrDefault(p => p.Id == id));
    }

    public Task SavePhotoAsync(Photo photo)
    {
        var existingPhoto = Photos.FirstOrDefault(p => p.Id == photo.Id);
        if (existingPhoto != null) Photos.Remove(existingPhoto);
        Photos.Add(photo);
        return Task.CompletedTask;
    }

    public Task DeletePhotoAsync(Guid id)
    {
        var existingPhoto = Photos.FirstOrDefault(p => p.Id == id);
        if (existingPhoto != null) Photos.Remove(existingPhoto);
        return Task.CompletedTask;
    }
}