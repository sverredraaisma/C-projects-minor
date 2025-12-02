using Insta.Ui.Dals;
using Insta.Ui.Models;
using Microsoft.AspNetCore.Components;

namespace Insta.Ui.Components.Pages;

public partial class Photos(IPhotoDal photoDal) : ComponentBase
{
    private List<Photo> _photos = photoDal.Photos;
}