using Insta.Ui.Dals;
using Insta.Ui.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Insta.Ui.Components.Pages;

public partial class PhotoForm : ComponentBase
{
    [Inject] public IPhotoDal Dal { get; set; } = null!;
    private Photo _newPhoto = new();
    private Byte[]? _selectedPhotoData;
    
    [Parameter]
    public Guid? PhotoToEditId { get; set; }
    
    protected override async Task OnParametersSetAsync()
    {
        if (PhotoToEditId is null) return;
        var editPhoto = await Dal.GetPhotoAsync(PhotoToEditId.Value);
        if (editPhoto == null)
        {
            PhotoToEditId = null;
            return;
        }
        
        _newPhoto = editPhoto;
        _selectedPhotoData = editPhoto.PhotoData;
        StateHasChanged();
    }
    
    private async Task ValidSubmitAsync()
    {
        await Dal.SavePhotoAsync(_newPhoto);
        _newPhoto = new Photo
        {
            Id = Guid.NewGuid()
        };
        PhotoToEditId = null;
        _selectedPhotoData = null;
        StateHasChanged();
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