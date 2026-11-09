using System.Data;
using System.Globalization;
using System.Reflection;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.ArchitectureTests;

public sealed class StatForeignStudentStatisticsRoleArchitectureTests
{
    [Fact]
    public void Business_parser_and_source_header_utility_do_not_expose_public_detours()
    {
        var assembly=typeof(StatForeignStudentStatisticsImporter).Assembly;
        Assert.Null(assembly.GetType("IPWeb.ReportImport.Cli.Student.StatForeignStudentStatisticsValueParser"));
        Assert.False(assembly.GetType("IPWeb.ReportImport.Cli.Student.StatForeignStudentStatisticsHeaderMapBuilder")!.IsVisible);
    }
}
