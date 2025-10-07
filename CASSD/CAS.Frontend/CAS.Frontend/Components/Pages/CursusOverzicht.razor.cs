using CAS.Frontend.Agents;
using CAS.Frontend.Models;
using Microsoft.AspNetCore.Components;

namespace CAS.Frontend.Components.Pages;

public partial class CursusOverzicht(ICursusAgent cursusAgent) : ComponentBase
{
    private IEnumerable<CursusInstantie> _cursusInstanties = cursusAgent.GetCursusInstanties();
}