using Insta.Ui.Dals;
using Insta.Ui.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Insta.Ui.Components.Pages;

public partial class PhotoForm(IPhotoDal dal) : ComponentBase
{
    private Photo _newPhoto = new();
    private Byte[]? _selectedPhotoData;
    
    private void ValidSubmit()
    {
        dal.Photos.Add(_newPhoto);
        _newPhoto = new Photo();
    }

    private async Task HandleUploadAsync(InputFileChangeEventArgs e)
    {
        await using var stream = e.File.OpenReadStream(int.MaxValue);
        await using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        _newPhoto.PhotoData = ms.ToArray();
        _selectedPhotoData = _newPhoto.PhotoData;
    }
}