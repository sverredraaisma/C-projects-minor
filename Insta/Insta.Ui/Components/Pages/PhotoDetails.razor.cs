using Insta.Ui.Shared.Dals;
using Insta.Ui.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace Insta.Ui.Components.Pages;

public partial class PhotoDetails : ComponentBase
{
    [Inject] public IPhotoDal PhotoDal { get; set; } = null!;
    [Parameter] public Guid? PhotoId { get; set; }
    private Photo? _photo;

    protected override async Task OnParametersSetAsync()
    {
        if (PhotoId is null) return;
        _photo = await PhotoDal.GetPhotoAsync(PhotoId.Value);
    }
}