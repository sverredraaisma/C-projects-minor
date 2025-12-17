using Nijntje.Events;

namespace Nijntje.Config;

public interface INijntjeRouter
{
    IEnumerable<string> Topics { get; }
    void Route(EventMessage eventMessage);
}