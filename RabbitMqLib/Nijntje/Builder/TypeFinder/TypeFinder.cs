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
        string thisAssemblyName = GetType().Assembly.FullName;

        var result = from library in DependencyContext.Default.RuntimeLibraries
            where library.Dependencies.Any(d => d.Name.StartsWith(thisAssemblyName!))
            select Assembly.Load(new AssemblyName(library.Name));
        return result;
    }
}