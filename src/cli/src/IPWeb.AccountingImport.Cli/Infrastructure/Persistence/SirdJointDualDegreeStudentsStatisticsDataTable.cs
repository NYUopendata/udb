using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdJointDualDegreeStudentsStatisticsDataTable
{
    public static DataTable Create(IEnumerable<SirdJointDualDegreeStudentsStatisticsDataModel> rows)
    {
        var table = new DataTable("dbo.SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS");
        table.Columns.Add(new DataColumn("RPT_SEQ", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("JOINT_DUAL_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("JOINT_DUAL_SERIAL_KEY", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("RPT_MST_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DATA_SOURCE", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("UNIVERSITY_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("COLLEGE_NAME", typeof(string)) { MaxLength = 100, AllowDBNull = false });
        table.Columns.Add(new DataColumn("ISCED_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("EXTERNAL_DEPARTMENT_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DEPARTMENT_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DEPARTMENT_NAME", typeof(string)) { MaxLength = 100, AllowDBNull = false });
        table.Columns.Add(new DataColumn("SYSTEM_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("AREA", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("COOPERATION_NAME", typeof(string)) { MaxLength = 250, AllowDBNull = false });
        table.Columns.Add(new DataColumn("COOPERATION_E_NAME", typeof(string)) { MaxLength = 250, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DEGREE", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("GENDER", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("NATIVE_COUNT", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("OPPOSITE_COUNT", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("T_NATIVE_COUNT", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("T_OPPOSITE_COUNT", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("HAVE_DATA", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("ACTIVE", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_DATE", typeof(string)) { MaxLength = 19, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_USER_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_USER_SERIAL_KEY", typeof(int)) { AllowDBNull = false });

        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.JOINT_DUAL_KEY,
                row.JOINT_DUAL_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.COLLEGE_NAME,
                row.ISCED_ID,
                row.EXTERNAL_DEPARTMENT_ID,
                row.DEPARTMENT_ID,
                row.DEPARTMENT_NAME,
                row.SYSTEM_ID,
                row.AREA,
                row.COOPERATION_NAME,
                row.COOPERATION_E_NAME,
                row.DEGREE,
                row.GENDER,
                row.NATIVE_COUNT,
                row.OPPOSITE_COUNT,
                row.T_NATIVE_COUNT,
                row.T_OPPOSITE_COUNT,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY);
        }

        return table;
    }
}
