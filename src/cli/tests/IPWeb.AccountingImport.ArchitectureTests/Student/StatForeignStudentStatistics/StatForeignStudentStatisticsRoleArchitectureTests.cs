using System.Data;
using System.Globalization;
using System.Reflection;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StatForeignStudentStatisticsRoleArchitectureTests
{
    [Fact]
    public void Business_parser_and_source_header_utility_do_not_expose_public_detours()
    {
        var assembly=typeof(StatForeignStudentStatisticsImporter).Assembly;
        Assert.Null(assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatForeignStudentStatisticsValueParser"));
        Assert.False(assembly.GetType("IPWeb.AccountingImport.Cli.Student.StatForeignStudentStatisticsHeaderMapBuilder")!.IsVisible);
    }
}
