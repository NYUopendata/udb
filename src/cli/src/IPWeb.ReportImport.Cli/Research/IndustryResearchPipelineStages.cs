using System.Globalization;
using IP.Report.Domain.Shared;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Research;

[Stage("Validate")]
public sealed class IndustryResearchValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<IndustryResearchSource, IndustryResearchValidated>
{
    internal static readonly string[] Headers = ["年度", "學校代碼", "學校名稱", "代表單位", "全校總經費",
    "政府部門資助產學合作計畫", "政府部門資助產學合作基礎/環境建構之補助計畫", "政府部門資助學術研究計畫", "政府部門資助委訓計畫", "政府部門資助其他計畫",
    "企業部門資助產學合作計畫", "企業部門資助產學合作基礎/環境建構之補助計畫", "企業部門資助委訓計畫",
    "其他單位資助產學合作計畫", "其他單位資助產學合作基礎/環境建構之補助計畫", "其他單位資助委訓計畫"];
    public IndustryResearchValidated Execute(IndustryResearchSource input)
    {
        if (!input.Headers.SequenceEqual(Headers))
            throw new AccountingImportException([new("InvalidHeaders", "Expected sixteen legacy columns in declared order.", 1, null)]);
        if (input.Rows.Count == 0)
            throw new AccountingImportException([new("MissingDataRows", "At least one source row is required.", null, null)]);
        if (input.Rows.Any(r => r.Cells.Count != 16))
            throw new AccountingImportException([new("InvalidRowWidth", "Expected sixteen cells.", null, null)]);
        return new(input);
    }
    ErrorCollection<IndustryResearchValidated> IStage<IndustryResearchSource, ErrorCollection<IndustryResearchValidated>>.Execute(IndustryResearchSource input)
        => AccountingSeedStageExecution.Execute("Validate", Execute, input, context ?? throw new InvalidOperationException("Context required."), x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class IndustryResearchApplyBusinessRulesStage(AccountingSeedPipelineContext? context = null, IndustryResearchWarningState? warnings = null)
    : IApplyBusinessRulesStage<IndustryResearchValidated, IndustryResearchRuled>
{
    public IndustryResearchRuled Execute(IndustryResearchValidated input)
    {
        var source = input.Source;
        var dataSource = string.Empty;
        if (source.FilePath.Contains("高教", StringComparison.Ordinal)) dataSource = "HEDB";
        if (source.FilePath.Contains("技專", StringComparison.Ordinal)) dataSource = "TVEDB";
        if (source.FilePath.Contains("統計處", StringComparison.Ordinal)) dataSource = "STAT";
        dataSource = IPWeb.ReportImport.Cli.Infrastructure.Normalization.DataSourceResolver.Resolve(context?.Request.FilePath ?? source.FilePath, source.FilePath, dataSource);
        var rows = new List<IndustryResearchBusinessRow>();
        var notes = new List<IndustryResearchWarning>();
        warnings?.Clear();
        var categories = new (string Fund, string Project)[] {
            ("T", "N"), ("G", "A"), ("G", "B"), ("G", "C"), ("G", "D"), ("G", "E1"),
            ("E", "A"), ("E", "B"), ("E", "D"), ("O", "A"), ("O", "B"), ("O", "D") };
        foreach (var row in source.Rows)
        {
            var cells = row.Cells;
            var textYear = cells[0].Trim();
            if (textYear.Length == 0) textYear = "0";
            if (!int.TryParse(textYear, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var year))
                throw new AccountingImportException([new("InvalidYear", "Year must convert to SQL Int32.", row.RowNumber, "年度")]);
            var id = UniversityCode.FromText(cells[1]).Value;
            var n = new decimal[12];
            for (var i = 0; i < n.Length; i++)
            {
                var field = IndustryResearchValidateStage.Headers[i + 4];
                n[i] = ParseAmount(cells[i + 4], row.RowNumber, field);
                if (n[i] >= 0) continue;
                var mapped = source.DeclaredSourceRows.TryGetValue(row.RowNumber, out var sourceRows);
                notes.Add(new("NegativeAmount", "計畫經費為負數，保留原值繼續匯入。", source.FilePath, source.SourceSheet,
                    source.NormalizedPath, source.NormalizedSheet, row.RowNumber,
                    mapped ? Array.AsReadOnly(sourceRows!.ToArray()) : Array.Empty<int>(),
                    mapped ? "manifest-declared" : "unavailable", year, id, cells[2].Trim(), field, cells[i + 4], n[i],
                    categories[i].Fund, categories[i].Project, Array.AsReadOnly(source.Headers.ToArray()), Array.AsReadOnly(cells.ToArray())));
                warnings?.Add(notes[^1]);
            }
            if (!source.UniversityKeys.TryGetValue(id, out var key))
                throw new AccountingImportException([new("MissingLookupSnapshot", "Source school was not materialized.", row.RowNumber, "學校代碼")]);
            rows.Add(new(row.RowNumber, year, key?.Trim() ?? "-", cells[3].Trim(),
                new(n[0],n[1],n[2],n[3],n[4],n[5],n[6],n[7],n[8],n[9],n[10],n[11])));
        }
        return new(dataSource, rows.AsReadOnly()) { Warnings = notes.AsReadOnly() };
    }
    private static decimal ParseAmount(string value, int row, string field)
    {
        const NumberStyles style = NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
        if (!decimal.TryParse(value.Trim(), style, CultureInfo.CurrentCulture, out var number))
            throw new AccountingImportException([new("InvalidAmount", "Amount does not match legacy decimal grammar.", row, field)]);
        return Math.Round(number, 0, MidpointRounding.AwayFromZero);
    }
    ErrorCollection<IndustryResearchRuled> IStage<IndustryResearchValidated, ErrorCollection<IndustryResearchRuled>>.Execute(IndustryResearchValidated input)
        => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context ?? throw new InvalidOperationException("Context required."), x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class IndustryResearchShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<IndustryResearchRuled, IndustryResearchShaped>
{
    public IndustryResearchShaped Execute(IndustryResearchRuled input)
    {
        var rows = new List<IndustryResearchTargetRow>(checked(input.Rows.Count * 12));
        foreach (var row in input.Rows)
        {
            var m = row.Metrics;
            var buckets = new (string Fund, string Project, decimal Amount)[] {
                ("T","N",m.Total), ("G","A",m.GovernmentCooperation), ("G","B",m.GovernmentInfrastructure),
                ("G","C",m.GovernmentResearch), ("G","D",m.GovernmentTraining), ("G","E1",m.GovernmentOther),
                ("E","A",m.EnterpriseCooperation), ("E","B",m.EnterpriseInfrastructure), ("E","D",m.EnterpriseTraining),
                ("O","A",m.OtherCooperation), ("O","B",m.OtherInfrastructure), ("O","D",m.OtherTraining) };
            foreach (var bucket in buckets)
            {
                if (bucket.Amount is > 999999999999m or < -999999999999m)
                    throw new AccountingImportException([new("AmountOutOfRange", "Rounded amount exceeds decimal(12,0).", row.SourceRowNumber, "NT")]);
                rows.Add(new(row.Year,input.DataSource,row.UniversityKey,row.RepresentativeUnit,bucket.Fund,bucket.Project,bucket.Amount));
            }
        }
        return new(rows.AsReadOnly()) { Warnings = input.Warnings };
    }
    ErrorCollection<IndustryResearchShaped> IStage<IndustryResearchRuled, ErrorCollection<IndustryResearchShaped>>.Execute(IndustryResearchRuled input)
        => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context ?? throw new InvalidOperationException("Context required."), x => x.Rows.Count, x => x.Rows.Count);
}
