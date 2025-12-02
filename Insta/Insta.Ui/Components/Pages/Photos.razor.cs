using Insta.Ui.Dals;
using Insta.Ui.Models;
using Microsoft.AspNetCore.Components;

namespace Insta.Ui.Components.Pages;

public partial class Photos : ComponentBase
{
    [Inject] public IPhotoDal Dal { get; set; } = null!;
    private List<Photo> _photos = [];

    protected override async Task OnInitializedAsync()
    {
        _photos = (await Dal.GetPhotosAsync()).ToList();
    }
}