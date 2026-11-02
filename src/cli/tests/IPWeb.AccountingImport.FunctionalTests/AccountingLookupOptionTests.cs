using System.Text.Json;
using System.Diagnostics;
using IPWeb.AccountingImport.Cli.CommandLine;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class AccountingLookupOptionTests
{
    public static IEnumerable<object[]> Commands() => new[]
    {
        "cash-flows", "tuitions-fees-income", "balance-sheet", "web-address", "related-ratio",
        "financial-situation", "private-all-incomes", "private-current-expenditure",
        "private-capital-expenditure", "balance-of-payments"
    }.Select(name => new object[] { name });

    public static IEnumerable<object[]> RemovedOptions()
    {
        string[][] variants =
        [
            ["--university-lookup", "legacy"], ["--university-lookup", "dapper"],
            ["--university-lookup", "invalid"], ["--university-lookup"],
            ["--UNIVERSITY-LOOKUP", "legacy"], ["--university-lookup="],
            ["--university-lookup=legacy"], ["--university-lookup=dapper"],
            ["--university-lookup=invalid"]
        ];
        foreach (var command in Commands())
            foreach (var variant in variants)
                yield return [command[0], variant];
    }

    [Theory, MemberData(nameof(Commands))]
    public void Help_does_not_offer_a_lookup_strategy(string command)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        Assert.Equal(0, Run(command, [command, "--help"], output, error));
        Assert.DoesNotContain("--university-lookup", output.ToString());
        Assert.Empty(error.ToString());
    }

    [Theory, MemberData(nameof(RemovedOptions))]
    public void Removed_selector_is_rejected_before_source_or_configuration(string command, string[] option)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var artifact = Path.Combine(Path.GetTempPath(), $"accounting-{Guid.NewGuid():N}.json");
        // No workbook exists. Rejection must precede lookup/settings and source access.
        var args = new[] { command, "import", "--file", "missing.xlsx", "--output", artifact }.Concat(option).ToArray();
        Assert.Equal(2, Run(command, args, output, error));
        using var result = JsonDocument.Parse(output.ToString());
        Assert.Equal("UnsupportedOption", result.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
        Assert.Equal(0, result.RootElement.GetProperty("sourceRowCount").GetInt32());
        Assert.Empty(error.ToString());
        Assert.False(File.Exists(artifact));
    }

    [Theory, MemberData(nameof(Commands))]
    public void Help_precedes_retired_option_rejection(string command)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        Assert.Equal(0, Run(command, [command, "import", "--help", "--university-lookup"], output, error));
    }

    [Theory, MemberData(nameof(Commands))]
    public void Removed_option_precedes_invalid_settings_in_an_isolated_process(string command)
    {
        var directory = Path.Combine(Path.GetTempPath(), $"accounting-option-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        try
        {
            File.WriteAllText(Path.Combine(directory, "appsettings.local.json"), "not valid json");
            var start = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = directory, RedirectStandardOutput = true, RedirectStandardError = true
            };
            foreach (var arg in new[] { typeof(CashFlowsCommand).Assembly.Location, command, "import",
                "--file", "missing.xlsx", "--output", "artifact.json", "--university-lookup", "legacy" })
                start.ArgumentList.Add(arg);
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(15000)) { process.Kill(entireProcessTree: true); Assert.Fail("CLI did not exit."); }
            Assert.Equal(2, process.ExitCode);
            Assert.Empty(stderr.GetAwaiter().GetResult());
            using var result = JsonDocument.Parse(stdout.GetAwaiter().GetResult());
            Assert.Equal("UnsupportedOption", result.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
            Assert.False(File.Exists(Path.Combine(directory, "artifact.json")));
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    [Theory, MemberData(nameof(Commands))]
    public void Option_text_inside_file_value_is_not_a_removed_option(string command)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        Assert.Equal(2, Run(command, [command, "import", "--file", "folder/--university-lookup=legacy.xlsx"], output, error));
        using var result = JsonDocument.Parse(output.ToString());
        Assert.Equal("MissingOutputPath", result.RootElement.GetProperty("issues")[0].GetProperty("code").GetString());
    }

    private static int Run(string command, string[] args, TextWriter output, TextWriter error) => command switch
    {
        "cash-flows" => CashFlowsCommand.Run(args, output, error),
        "tuitions-fees-income" => TuitionsFeesIncomeCommand.Run(args, output, error),
        "balance-sheet" => BalanceSheetCommand.Run(args, output, error),
        "web-address" => WebAddressCommand.Run(args, output, error),
        "related-ratio" => RelatedRatioCommand.Run(args, output, error),
        "financial-situation" => FinancialSituationCommand.Run(args, output, error),
        "private-all-incomes" => PrivateAllIncomesCommand.Run(args, output, error),
        "private-current-expenditure" => PrivateCurrentExpenditureCommand.Run(args, output, error),
        "private-capital-expenditure" => PrivateCapitalExpenditureCommand.Run(args, output, error),
        "balance-of-payments" => BalanceOfPaymentsCommand.Run(args, output, error),
        _ => throw new ArgumentOutOfRangeException(nameof(command))
    };
}
