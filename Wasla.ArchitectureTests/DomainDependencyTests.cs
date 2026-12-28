using System.Reflection;
using Xunit;

namespace Wasla.ArchitectureTests;

public class DomainDependencyTests
{
    [Fact]
    public void Domain_must_not_reference_any_other_project()
    {
        var domain = Assembly.Load("Wasla.Domain");

        var bad = domain.GetReferencedAssemblies()
            .Select(a => a.Name ?? "")
            .Where(n => n.StartsWith("Wasla.") ||
                        n.StartsWith("Microsoft.EntityFrameworkCore") ||
                        n.StartsWith("Microsoft.AspNetCore"))
            .ToList();

        Assert.True(bad.Count == 0,
            "Domain must not reference: " + string.Join(", ", bad));
    }
}