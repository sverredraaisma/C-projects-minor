using System.Reflection;
using Microsoft.Extensions.DependencyModel;
namespace Nijntje.Builder;

public class TypeFinder: ITypeFinder
{
    public IEnumerable<Type> FindAllTypes()
    {
        return GetRefencingAssemblies()
            .SelectMany(assembly => assembly.GetTypes());
    }
    
    private IEnumerable<Assembly> GetRefencingAssemblies()
    {
        var result = from library in DependencyContext.Default.RuntimeLibraries
            where library.Dependencies.Any(d => d.Name.StartsWith("Nijntje"))
            select Assembly.Load(new AssemblyName(library.Name));
        return result;
    }
}