using Insta.Ui.Dals;
using Insta.Ui.Shared.Dals;
using Insta.Ui.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace Insta.Ui.Components.Pages;

public partial class Photos : ComponentBase
{
    [Inject] public IPhotoDal Dal { get; set; } = null!;
    [Inject] public NavigationManager NavigationManager { get; set; } = null!;
    private List<Photo> _photos = [];

    protected override async Task OnInitializedAsync()
    {
        _photos = (await Dal.GetPhotosAsync()).ToList();
    }
    
    private async Task DeletePhotoAsync(Guid id)
    {
        _photos.RemoveAll(p => p.Id == id);
        await Dal.DeletePhotoAsync(id);
    }

    private void EditPhoto(Guid id)
    {
        NavigationManager.NavigateTo("/PhotoForm/" + id);
    }
}