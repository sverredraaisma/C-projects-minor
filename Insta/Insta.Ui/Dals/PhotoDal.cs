using Insta.Ui.Models;

namespace Insta.Ui.Dals;

public class PhotoDal : IPhotoDal
{
    private List<Photo> Photos { get; set; } = [];
    public Task<IEnumerable<Photo>> GetPhotosAsync()
    {
        return Task.FromResult(Photos.AsEnumerable());
    }

    public Task SavePhotoAsync(Photo photo)
    {
        Photos.Add(photo);
        return Task.CompletedTask;
    }
}