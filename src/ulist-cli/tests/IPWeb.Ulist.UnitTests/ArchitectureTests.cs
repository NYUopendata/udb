using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Seed;
using IPWeb.Ulist.Cli;
namespace IPWeb.Ulist.UnitTests;

public sealed class ArchitectureTests
{
    [Fact]
    public void ProductAssemblies_DoNotReferenceLegacyOrAccountingCli()
    {
        var forbidden = new[] { "ImportExcel", "IPWeb.AccountingImport", "IPWeb.Ulist.LegacyOracle", "System.Windows.Forms" };
        foreach (var assembly in new[] { typeof(PostalCode).Assembly, typeof(CliHost).Assembly })
            Assert.All(assembly.GetReferencedAssemblies(), reference =>
                Assert.DoesNotContain(forbidden, name => reference.Name!.StartsWith(name, StringComparison.Ordinal)));
    }

    [Fact]
    public void Domain_HasNoDatabaseOrExcelDriver()
    {
        Assert.All(typeof(PostalCode).Assembly.GetReferencedAssemblies(), reference =>
            Assert.DoesNotContain(reference.Name, new[] { "Microsoft.Data.SqlClient", "System.Data.SqlClient", "NPOI", "ClosedXML", "GemBox.Document" }));
    }

    [Fact]
    public void AllConcretePrimitives_AreSealedReferenceTypesWithoutSetters()
    {
        var types = typeof(PostalCode).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(ValueObject)) && !t.IsAbstract).ToArray();
        Assert.NotEmpty(types);
        Assert.All(types, type =>
        {
            Assert.True(type.IsClass && type.IsSealed, type.FullName);
            Assert.All(type.GetProperties(), p => Assert.Null(p.SetMethod));
        });
    }
}
