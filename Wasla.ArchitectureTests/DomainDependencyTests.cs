using System.Reflection;
using Wasla.Domain;
using Xunit;

namespace Wasla.ArchitectureTests;

public class DomainDependencyTests
{
    [Fact]
    public void Domain_must_not_reference_anything_but_the_base_library()
    {
        var bad = typeof(DomainAssemblyMarker).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .Where(n => !n.StartsWith("System", StringComparison.Ordinal))
            .Where(n => n is not ("mscorlib" or "netstandard"
                                  or "Microsoft.CSharp" or "Wasla.Domain"))
            .ToList();

        Assert.Empty(bad);
    }
}
