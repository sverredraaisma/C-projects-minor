using System.Reflection;
using Core.Attributes;
using Microsoft.Extensions.DependencyModel;

namespace Core.Services;

internal class TypeFinder : ITypeFinder
{
    public IEnumerable<Type> FindAllTypes()
    {
        return GetRefencingAssemblies()
            .SelectMany(a => a.GetTypes());
    }
    
    private IEnumerable<Assembly> GetRefencingAssemblies()
    {
        var thisAssemblyName = GetType().Assembly.FullName!;

        var result = from library in DependencyContext.Default!.RuntimeLibraries
            where library.Dependencies.Any(d => thisAssemblyName.StartsWith(d.Name))
            select Assembly.Load(new AssemblyName(library.Name));
        
        return result;
    }
}