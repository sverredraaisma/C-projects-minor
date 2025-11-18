namespace Nijntje.Core.Services;

internal interface ITypeFinder
{
    IEnumerable<Type> FindAllTypes();
}