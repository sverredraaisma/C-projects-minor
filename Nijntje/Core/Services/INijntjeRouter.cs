using Core.Models;

namespace Core.Services;

internal interface INijntjeRouter
{
    IEnumerable<string> Topics { get; }
    void Route(EventMessage eventMessage);
}