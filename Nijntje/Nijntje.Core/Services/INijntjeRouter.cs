using Nijntje.Core.Models;

namespace Nijntje.Core.Services;

internal interface INijntjeRouter
{
    IEnumerable<string> Topics { get; }
    void Route(EventMessage eventMessage);
}