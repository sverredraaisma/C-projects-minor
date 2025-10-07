using CAS.Frontend.Agents;
using CAS.Frontend.Agents.Commands;
using CAS.Frontend.Exceptions;
using CAS.Frontend.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CAS.Frontend.Components.Pages;

public partial class ImportCursussen(ICursusAgent cursusAgent) : ComponentBase
{
    [SupplyParameterFromForm]
    private ImportCursussenForm? FormInput { get; set; }
    
    private string? ResultMessage { get; set; }
    private bool ResultSuccess { get; set; }
    
    protected override void OnInitialized()
    {
        FormInput ??= new ImportCursussenForm
        {
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            EndDate = DateOnly.FromDateTime(DateTime.Today.AddYears(1))
        };
    }

    private async Task Submit()
    {
        if (FormInput!.StartDate > FormInput!.EndDate)
        {
            ResultMessage = "Startdatum kan niet na einddatum liggen";
            ResultSuccess = false;
            StateHasChanged();
            return;
        }
        
        try
        {
            var command = new ImportCursussenCommand(FormInput!.File!, FormInput!.StartDate, FormInput!.EndDate);
            var result = await cursusAgent.ImportCursussen(command);

            FormInput = new ImportCursussenForm
            {
                EndDate = FormInput.EndDate,
                StartDate = FormInput.StartDate,
            };
            ResultSuccess = true;
            ResultMessage =
                $"Er zijn {result.CursussenAdded} cursus(sen) en {result.CursusInstantiesAdded} cursusinstantie(s) toegevoegd en er zijn {result.Duplicates} duplicaat(en) gedetecteerd.";
            StateHasChanged();
        }
        catch (ImportFailedException e)
        {
            var error = e.Error;
            ResultMessage = error.ErrorMessage;
            ResultSuccess = false;
            StateHasChanged();
        }
    }

    public void LoadFile(InputFileChangeEventArgs e)
    {
        FormInput!.File = e.File;
    }
}