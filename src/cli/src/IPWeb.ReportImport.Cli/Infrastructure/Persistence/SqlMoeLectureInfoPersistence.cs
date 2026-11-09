using System.Text;
using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;
public sealed class SqlMoeLectureInfoPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequence) : IMoeLectureInfoPersistence
{
    public MoeLectureInfoPersistenceResult Commit(MoeLectureInfoWritePlan plan, ImportRequest request)
    {
        if (plan.DryRun || request.DryRun || request.Target != ReportPersistenceTarget.Mssql)
            throw Failure("PersistenceTargetMismatch", "MSSQL requires explicit non-preview target.");
        using var context = factory.Create();
        using var schema = MoeLectureInfoDataTable.Create([]);
        var columns = context.Connection.Query<(string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity, int CodePage, int PrimaryKeyOrdinal)>("""
   SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
     COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0),COALESCE(pk.key_ordinal,0)
   FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
   OUTER APPLY (SELECT ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic
     ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id
     WHERE ix.object_id=c.object_id AND ix.is_primary_key=1 AND ic.column_id=c.column_id) pk
   WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
   """, new { TableName = schema.TableName }, context.Transaction).ToArray();
        if (columns.Length != schema.Columns.Count)
            throw Failure("TargetSchemaMismatch", "校4須符合17欄varchar/int、CP950、identity及複合PK離線profile。");
        for (var i = 0; i < columns.Length; i++)
        {
            var expected = schema.Columns[i];
            var actual = columns[i];
            var integer = expected.DataType == typeof(int);
            if (actual.Name != expected.ColumnName || actual.Type != (integer ? "int" : "varchar") || actual.Length != (integer ? 4 : expected.MaxLength) || actual.Precision != (integer ? 10 : 0) || actual.Scale != 0 || actual.Nullable || actual.Identity != (i == 0) || actual.CodePage != (integer ? 0 : 950) || actual.PrimaryKeyOrdinal != (i < 2 ? i + 1 : 0))
                throw Failure("TargetSchemaMismatch", "校4須符合17欄varchar/int、CP950、identity及複合PK離線profile。");
        }

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding(950, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        using (var values = MoeLectureInfoDataTable.Create(plan.Rows.Select(r => MoeLectureInfoDataModel.FromPlan(r, ""))))
        {
            foreach (System.Data.DataRow row in values.Rows)
                foreach (System.Data.DataColumn col in values.Columns)
                    if (col.DataType == typeof(string))
                        try
                        {
                            if (encoding.GetByteCount((string)row[col]) > col.MaxLength)
                                throw new EncoderFallbackException();
                        }
                        catch (EncoderFallbackException)
                        {
                            throw Failure("TargetTextEncodingMismatch", "文字不符合CP950或varchar byte長度。");
                        }
        }

        var current = context.Connection.ExecuteScalar<int?>($"SELECT CAST(NOW_VALUE AS int) FROM {DapperSysSequenceService.TableFor(sequence)} WITH (UPDLOCK, ROWLOCK) WHERE ID=@SeqId", new { SeqId = "SEQ_RPT" }, context.Transaction);
        if (current is null)
            throw Failure("SequenceMissing", "SEQ_RPT is required.");
        if (current.Value < 0 || plan.Rows.Count > int.MaxValue - current.Value)
            throw Failure("SequenceExhausted", "SEQ_RPT超出Int32。");
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count)
            throw Failure("SequenceAllocationMismatch", "配置序號數量不一致。");
        using var table = MoeLectureInfoDataTable.Create(plan.Rows.Select((r, i) => MoeLectureInfoDataModel.FromPlan(r, keys[i])));
        context.BulkInsert(table);
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, null, true);
    }

    private static AccountingImportException Failure(string code, string message) => new([new(code, message, null, null)]);
}
