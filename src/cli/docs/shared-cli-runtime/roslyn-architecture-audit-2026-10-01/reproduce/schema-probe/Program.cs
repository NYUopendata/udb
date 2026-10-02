using System.Data;
using System.Reflection;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

var studentStatistics = args.Contains("--student-statistics");
var dropout = args.Contains("--dropout");
var suspension = args.Contains("--suspension");
var accommodation = args.Contains("--accommodation");
var assistance = args.Contains("--assistance");
var table = studentStatistics ? StudbStudentStatisticsDataTable.Create([]) : dropout ? StudbDropoutDataTable.Create([]) : suspension ? StudbSuspensionDataTable.Create([]) : accommodation ? StatAccommodationStatusDataTable.Create([]) : assistance ? SirdAssistancesForStudentDataTable.Create([]) : StatForeignStudentStatisticsDataTable.Create([]);
var modelType = studentStatistics ? typeof(StudbStudentStatisticsDataModel) : dropout ? typeof(StudbDropoutDataModel) : suspension ? typeof(StudbSuspensionDataModel) : accommodation ? typeof(StatAccommodationStatusDataModel) : assistance ? typeof(SirdAssistancesForStudentDataModel) : typeof(StatForeignStudentStatisticsDataModel);
// Read-only probe for an existing slice; this never constructs an importer or persistence adapter.
var modelOption = Array.IndexOf(args, "--model");
if (modelOption >= 0)
{
    var tableOption = Array.IndexOf(args, "--table-type");
    if (modelOption + 1 >= args.Length || tableOption < 0 || tableOption + 1 >= args.Length)
        throw new ArgumentException("--model and --table-type both require an existing persistence type name.");
    var assembly = typeof(StatForeignStudentStatisticsDataModel).Assembly;
    const string prefix = "IPWeb.AccountingImport.Cli.Infrastructure.Persistence.";
    modelType = assembly.GetType(prefix + args[modelOption + 1], throwOnError: true)!;
    var tableType = assembly.GetType(prefix + args[tableOption + 1], throwOnError: true)!;
    var factoryOption = Array.IndexOf(args, "--factory-method");
    if (factoryOption >= 0 && factoryOption + 1 >= args.Length)
        throw new ArgumentException("--factory-method requires an existing public factory method name.");
    var factoryMethod = factoryOption >= 0 ? args[factoryOption + 1] : "Create";
    var create = tableType.GetMethods(BindingFlags.Public | BindingFlags.Static)
        .Single(method => method.Name == factoryMethod && method.GetParameters().Length == 1);
    table = (DataTable)create.Invoke(null, [Array.CreateInstance(modelType, 0)])!;
}
var nullability = new NullabilityInfoContext();
var columns = table.Columns.Cast<DataColumn>().Select(column => new
{
    name = column.ColumnName,
    clrType = column.DataType.Name,
    nullable = column.AllowDBNull,
    maxLength = column.MaxLength,
}).ToArray();
var model = modelType.GetProperties().Select(property => new
{
    name = property.Name,
    clrType = (Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType).Name,
    nullable = nullability.Create(property).ReadState == NullabilityState.Nullable,
}).ToArray();
Console.WriteLine(JsonSerializer.Serialize(new { columns, model }, new JsonSerializerOptions { WriteIndented = true }));
