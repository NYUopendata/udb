using System.Data;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdGraudatedMasterAndDoctorateThesisPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    Func<DateTime>? clock = null,
    IReportBatchService? batch = null) : ISirdGraudatedMasterAndDoctorateThesisPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public SirdGraudatedMasterAndDoctorateThesisPersistenceResult Commit(
        SirdGraudatedMasterAndDoctorateThesisWritePlan writePlan,
        SirdGraudatedMasterAndDoctorateThesisImportRequest request)
    {
        using var context = contextFactory.Create();
        // 表冊批次：批號只蓋主表；明細沿主表鍵承接（設計：child 不加 BATCH_ID）。
        var batchStart = ReportBatchScope.Prepare(batch, context, writePlan.PrimaryTableName, writePlan.MasterRows.Count,
            writePlan.MasterRows.Select(r => (int.Parse(r.Year, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture), (int?)null)),
            writePlan.MasterRows.Select(r => r.DataSource), request.SourceManifestPath);
        var preparedRowCount = writePlan.MasterRows.Count + writePlan.DetailRows.Count;
        var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", preparedRowCount);
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var masterRptSeqOffset = ReadNextRptSeq(context, writePlan.PrimaryTableName);
        var detailRptSeqOffset = ReadNextRptSeq(context, writePlan.DetailTableName);
        var detailLookup = writePlan.DetailRows.ToLookup(row => row.TemporaryMasterKey);

        var keyIndex = 0;
        var masterRows = new List<SirdGraudatedMasterAndDoctorateThesisMasterDataModel>(writePlan.MasterRows.Count);
        var detailRows = new List<SirdGraudatedMasterAndDoctorateThesisDetailDataModel>(writePlan.DetailRows.Count);
        foreach (var masterRow in writePlan.MasterRows)
        {
            var actualMasterKey = keys[keyIndex++];
            masterRows.Add(new SirdGraudatedMasterAndDoctorateThesisMasterDataModel(
                RptSeq: checked(masterRow.RptSeq + masterRptSeqOffset),
                GraudatedThesisMasterKey: actualMasterKey,
                GraudatedThesisMasterSerialKey: masterRow.GraudatedThesisMasterSerialKey,
                Year: masterRow.Year,
                DataSource: masterRow.DataSource,
                UniversityKey: masterRow.UniversityKey,
                CollegeName: masterRow.CollegeName,
                DepartmentId: masterRow.DepartmentId,
                DepartmentName: masterRow.DepartmentName,
                EduSystemId: masterRow.EducationSystemId,
                Grouping: masterRow.Grouping,
                HAVE_DATA: masterRow.HaveData,
                ACTIVE: masterRow.Active,
                TRX_DATE: trxDate,
                TRX_USER_KEY: masterRow.TransactionUserKey,
                TRX_USER_SERIAL_KEY: masterRow.TransactionUserSerialKey));

            foreach (var detailRow in detailLookup[masterRow.TemporaryMasterKey])
            {
                detailRows.Add(new SirdGraudatedMasterAndDoctorateThesisDetailDataModel(
                    RptSeq: checked(detailRow.RptSeq + detailRptSeqOffset),
                    GraudatedThesisDetailKey: keys[keyIndex++],
                    GraudatedThesisDetailSerialKey: detailRow.GraudatedThesisDetailSerialKey,
                    GraudatedThesisMasterKey: actualMasterKey,
                    DataType: detailRow.DataType,
                    DataItem: detailRow.DataItem,
                    Value: detailRow.Value));
            }
        }

        var masterTable = SirdGraudatedMasterAndDoctorateThesisDataTables.CreateMaster(masterRows);
        var detailTable = SirdGraudatedMasterAndDoctorateThesisDataTables.CreateDetail(detailRows);
        var batchHandle = ReportBatchScope.Begin(batch, context, batchStart, masterTable);
        context.BulkInsert(masterTable);
        context.BulkInsert(detailTable);
        ReportBatchScope.Complete(batch, context, batchHandle, writePlan.MasterRows.Count);
        context.Commit();

        return new SirdGraudatedMasterAndDoctorateThesisPersistenceResult(
            Provider: "mssql",
            PrimaryTableName: writePlan.PrimaryTableName,
            DetailTableName: writePlan.DetailTableName,
            PreparedRowCount: preparedRowCount,
            CommittedRowCount: preparedRowCount,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }

    private static int ReadNextRptSeq(IAccountingDbContext context, string tableName)
    {
        if (string.IsNullOrWhiteSpace(tableName) || tableName.Any(static ch => !(char.IsLetterOrDigit(ch) || ch == '_')))
        {
            throw new InvalidOperationException($"Unsupported table name '{tableName}'.");
        }

        using var command = context.Connection.CreateCommand();
        command.Transaction = context.Transaction;
        command.CommandText = $"SELECT ISNULL(MAX([RptSeq]), -1) + 1 FROM [dbo].[{tableName}]";
        var scalar = command.ExecuteScalar();
        return scalar switch
        {
            null or DBNull => 0,
            int value => value,
            long value => checked((int)value),
            short value => value,
            byte value => value,
            _ => Convert.ToInt32(scalar, System.Globalization.CultureInfo.InvariantCulture),
        };
    }
}
