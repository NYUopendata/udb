using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdGraudatedMasterAndDoctorateThesisDataTables
{
    public const string MasterTableName = "dbo.GRAUDATEDMASTERANDDOCTORATETHESISMASTER";
    public const string DetailTableName = "dbo.GRAUDATEDMASTERANDDOCTORATETHESISDETAIL";

    public static DataTable CreateMaster(IEnumerable<SirdGraudatedMasterAndDoctorateThesisMasterDataModel> rows)
    {
        var table = CreateMasterSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RptSeq,
                row.GraudatedThesisMasterKey,
                row.GraudatedThesisMasterSerialKey,
                row.Year,
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.EduSystemId,
                row.Grouping,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY);
        }

        return table;
    }

    public static DataTable CreateDetail(IEnumerable<SirdGraudatedMasterAndDoctorateThesisDetailDataModel> rows)
    {
        var table = CreateDetailSchema();
        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RptSeq,
                row.GraudatedThesisDetailKey,
                row.GraudatedThesisDetailSerialKey,
                row.GraudatedThesisMasterKey,
                row.DataType,
                row.DataItem,
                row.Value);
        }

        return table;
    }

    private static DataTable CreateMasterSchema()
    {
        var table = new DataTable(MasterTableName);
        AddRequiredColumn<int>(table, "RptSeq");
        AddRequiredStringColumn(table, "GraudatedThesisMasterKey", 12);
        AddRequiredColumn<int>(table, "GraudatedThesisMasterSerialKey");
        AddRequiredStringColumn(table, "Year", 12);
        AddRequiredStringColumn(table, "DataSource", 12);
        AddRequiredStringColumn(table, "UniversityKey", 12);
        AddRequiredStringColumn(table, "CollegeName", 50);
        AddRequiredStringColumn(table, "DepartmentId", 12);
        AddRequiredStringColumn(table, "DepartmentName", 100);
        AddRequiredStringColumn(table, "EduSystemId", 12);
        AddRequiredStringColumn(table, "Grouping", 50);
        AddRequiredStringColumn(table, "HAVE_DATA", 1);
        AddRequiredStringColumn(table, "ACTIVE", 1);
        AddRequiredStringColumn(table, "TRX_DATE", 19);
        AddRequiredStringColumn(table, "TRX_USER_KEY", 12);
        AddRequiredColumn<int>(table, "TRX_USER_SERIAL_KEY");
        return table;
    }

    private static DataTable CreateDetailSchema()
    {
        var table = new DataTable(DetailTableName);
        AddRequiredColumn<int>(table, "RptSeq");
        AddRequiredStringColumn(table, "GraudatedThesisDetailKey", 12);
        AddRequiredColumn<int>(table, "GraudatedThesisDetailSerialKey");
        AddRequiredStringColumn(table, "GraudatedThesisMasterKey", 12);
        AddRequiredStringColumn(table, "DataType", 80);
        AddRequiredStringColumn(table, "DataItem", 50);
        AddRequiredColumn<decimal>(table, "Value");
        return table;
    }

    private static void AddRequiredColumn<T>(DataTable table, string name)
    {
        var column = table.Columns.Add(name, typeof(T));
        column.AllowDBNull = false;
    }

    private static void AddRequiredStringColumn(DataTable table, string name, int maxLength)
    {
        var column = table.Columns.Add(name, typeof(string));
        column.AllowDBNull = false;
        column.MaxLength = maxLength;
    }
}
