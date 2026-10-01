using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class StatAccommodationStatusDataTable
{
    public const string TableName = "dbo.STAT_ACCOMMODATION_STATUS";
    public static DataTable Create(IEnumerable<StatAccommodationStatusDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows) table.Rows.Add(
                row.RPT_SEQ,
                row.ACCOMMODATION_KEY,
                row.ACCOMMODATION_SERIAL_KEY,
                row.DATA_SOURCE,
                row.RPT_MST_KEY,
                row.UNIVERSITY_KEY,
                (object?)row.COUNTY_ID ?? DBNull.Value,
                row.NUMBER_OF_APPLICANTS,
                row.OWNERS_RESIDENCE_MALE,
                row.OWNERS_RESIDENCE_FEMALE,
                row.RENT_RESIDENCE_MALE,
                row.RENT_RESIDENCE_FEMALE,
                row.RESIDENCE_PERCENT,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                (object?)row.GRADE ?? DBNull.Value,
                (object?)row.OUTSIDE_RESIDENCE_MALE ?? DBNull.Value,
                (object?)row.OUTSIDE_RESIDENCE_FEMALE ?? DBNull.Value);
        return table;
    }
    private static DataTable CreateSchema()
    {
        var table = new DataTable(TableName);
        var rpt_seq = table.Columns.Add("RPT_SEQ", typeof(int));
        rpt_seq.AllowDBNull = false;
        var accommodation_key = table.Columns.Add("ACCOMMODATION_KEY", typeof(string));
        accommodation_key.AllowDBNull = false;
        accommodation_key.MaxLength = 12;
        var accommodation_serial_key = table.Columns.Add("ACCOMMODATION_SERIAL_KEY", typeof(int));
        accommodation_serial_key.AllowDBNull = false;
        var data_source = table.Columns.Add("DATA_SOURCE", typeof(string));
        data_source.AllowDBNull = false;
        data_source.MaxLength = 12;
        var rpt_mst_key = table.Columns.Add("RPT_MST_KEY", typeof(string));
        rpt_mst_key.AllowDBNull = false;
        rpt_mst_key.MaxLength = 12;
        var university_key = table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        university_key.AllowDBNull = false;
        university_key.MaxLength = 12;
        var county_id = table.Columns.Add("COUNTY_ID", typeof(string));
        county_id.AllowDBNull = true;
        county_id.MaxLength = 12;
        var number_of_applicants = table.Columns.Add("NUMBER_OF_APPLICANTS", typeof(int));
        number_of_applicants.AllowDBNull = false;
        var owners_residence_male = table.Columns.Add("OWNERS_RESIDENCE_MALE", typeof(int));
        owners_residence_male.AllowDBNull = false;
        var owners_residence_female = table.Columns.Add("OWNERS_RESIDENCE_FEMALE", typeof(int));
        owners_residence_female.AllowDBNull = false;
        var rent_residence_male = table.Columns.Add("RENT_RESIDENCE_MALE", typeof(int));
        rent_residence_male.AllowDBNull = false;
        var rent_residence_female = table.Columns.Add("RENT_RESIDENCE_FEMALE", typeof(int));
        rent_residence_female.AllowDBNull = false;
        var residence_percent = table.Columns.Add("RESIDENCE_PERCENT", typeof(decimal));
        residence_percent.AllowDBNull = false;
        var have_data = table.Columns.Add("HAVE_DATA", typeof(string));
        have_data.AllowDBNull = false;
        have_data.MaxLength = 1;
        var active = table.Columns.Add("ACTIVE", typeof(string));
        active.AllowDBNull = false;
        active.MaxLength = 1;
        var trx_date = table.Columns.Add("TRX_DATE", typeof(string));
        trx_date.AllowDBNull = false;
        trx_date.MaxLength = 19;
        var trx_user_key = table.Columns.Add("TRX_USER_KEY", typeof(string));
        trx_user_key.AllowDBNull = false;
        trx_user_key.MaxLength = 12;
        var trx_user_serial_key = table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        trx_user_serial_key.AllowDBNull = false;
        var grade = table.Columns.Add("GRADE", typeof(string));
        grade.AllowDBNull = true;
        grade.MaxLength = 12;
        var outside_residence_male = table.Columns.Add("OUTSIDE_RESIDENCE_MALE", typeof(int));
        outside_residence_male.AllowDBNull = true;
        var outside_residence_female = table.Columns.Add("OUTSIDE_RESIDENCE_FEMALE", typeof(int));
        outside_residence_female.AllowDBNull = true;
        return table;
    }
}
