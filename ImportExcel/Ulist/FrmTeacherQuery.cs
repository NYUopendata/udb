using IP_Web.DataAccess.IP;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;

namespace ImportExcel
{
    public partial class FrmTeacherQuery : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmTeacherQuery()
        {
            InitializeComponent();
        }

        public FrmTeacherQuery(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmTeacherQuery_Load(object sender, EventArgs e)
        {
            if (strAuto != "Y") return;
            try
            {
                ProcessSummary();
            }
            catch (Exception ex)
            {
            }
        }

        private class CreateTeacherInfoCommand
        {
            public string DataSource { get; set; }
            public OperationStage Stage { get; set; }
            public string Year { get; set; }

            public CreateTeacherInfoCommand()
            {
            }

            public CreateTeacherInfoCommand(string dataSource, OperationStage stage, string year)
            {
                DataSource = dataSource;
                Stage = stage;
                Year = year;
            }
        }

        private enum OperationStage
        {
            First, Second
        }

        public bool ProcessSummary()
        {
            List<CreateTeacherInfoCommand> cmds = new List<CreateTeacherInfoCommand>()
            {
                new CreateTeacherInfoCommand( "('Reg','Rel','Air')",OperationStage.Second,"114")
                ,new CreateTeacherInfoCommand("('Tech')",OperationStage.Second,"114")
            };
            foreach (var cmd in cmds)
            {
                Import(cmd.DataSource, cmd.Stage, cmd.Year);
            }
            return true;
        }

        private void Import(string dataSource, OperationStage stage, string year)
        {
            string SQL = string.Format(@"SELECT * FROM (
            SELECT DISTINCT
           RM.YEAR,
U.UNIVERSITY_KIND AS UKIND,
U.UNIVERSITY_TYPE AS UTYPE,
u.UNIVERSITY_KEY,
U.UNIVERSITY_ID,
SL1.DATA_NAME AS UNIVERSITY_KIND,
SL2.DATA_NAME AS UNIVERSITY_TYPE,
U.UNIVERSITY_NAME,
SUBSTRING(ISCED_ID, 1, 4) AS DEPARTMENT_ID,
DEPARTMENT_NAME,
SYS_B_TEACHER.TEACHER_KEY,
TEACHER_NAME,
CASE WHEN REGULAR='Full' THEN '專任' WHEN REGULAR='Part' THEN '兼任' END AS REGULAR,
REGULAR AS POSITION,
SYS_B_TEACHER.TRANSFER,
SL3.DATA_ID AS RANKNO,
RANK,
EXPERTISE,
SYS_B_DEPARTMENT.WEB_ADDRESS
,SYS_B_TEACHER.IMPORT_TYPE,
ISCED_ID
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY=RM.PERIOD_KEY
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_COLLEGE ON U.UNIVERSITY_KEY = SYS_B_COLLEGE.UNIVERSITY_KEY
JOIN SYS_B_COLLEGE_GROUP ON SYS_B_COLLEGE.COLLEGE_KEY = SYS_B_COLLEGE_GROUP.COLLEGE_KEY
JOIN SYS_B_DEPARTMENT ON SYS_B_COLLEGE_GROUP.DEPARTMENT_KEY = SYS_B_DEPARTMENT.DEPARTMENT_KEY
JOIN SYS_B_DEP_DET ON SYS_B_DEPARTMENT.DEPARTMENT_KEY = SYS_B_DEP_DET.DEPARTMENT_KEY
JOIN SYS_SYSTEM_DET on SYS_B_DEP_DET.DEP_DET_ID = SYS_SYSTEM_DET.SYSTEM_DET_KEY
JOIN SYS_B_DEP_TEA ON SYS_B_DEP_DET.DEPARTMENT_KEY = SYS_B_DEP_TEA.DEPARTMENT_KEY
JOIN SYS_B_TEACHER ON SYS_B_DEP_TEA.TEACHER_KEY = SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='Teacher'
LEFT JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_B_TEACHER.RANK = SL3.DATA_NAME AND SL3.DATA_TYPE = 'RANK'
WHERE
SL1.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y'
--AND SYS_B_COLLEGE.ACTIVE = 'Y' AND SYS_B_COLLEGE_GROUP.ACTIVE = 'Y' AND SYS_B_DEPARTMENT.ACTIVE = 'Y'
--AND SYS_B_DEP_DET.ACTIVE = 'Y' AND SYS_SYSTEM_DET.ACTIVE = 'Y' AND SYS_B_DEP_TEA.ACTIVE = 'Y' AND SYS_B_TEACHER.ACTIVE = 'Y'
--AND SL3.ACTIVE = 'Y'
AND U.UNIVERSITY_TYPE IN {1} AND RM.YEAR={0} AND U.IMPORT_TYPE='{2}'

union all

SELECT DISTINCT
RM.YEAR,
U.UNIVERSITY_KIND AS UKIND,
U.UNIVERSITY_TYPE AS UTYPE,
u.UNIVERSITY_KEY,
U.UNIVERSITY_ID,
SL1.DATA_NAME AS UNIVERSITY_KIND,
SL2.DATA_NAME AS UNIVERSITY_TYPE,
U.UNIVERSITY_NAME,
'' AS DID,
COLLEGE_NAME,
SYS_B_TEACHER.TEACHER_KEY,
TEACHER_NAME,
CASE WHEN SYS_B_COL_TEA.REGULAR='Full' THEN '專任' WHEN SYS_B_COL_TEA.REGULAR='Part' THEN '兼任' END AS REGULAR,
SYS_B_COL_TEA.REGULAR AS Position,
SYS_B_TEACHER.TRANSFER,
SL3.DATA_ID AS RankNO,
RANK,
EXPERTISE
,U.WEB_ADDRESS
,SYS_B_TEACHER.IMPORT_TYPE,
'' as ISCED_ID
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY=RM.PERIOD_KEY
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_COLLEGE ON U.UNIVERSITY_KEY = SYS_B_COLLEGE.UNIVERSITY_KEY
INNER JOIN SYS_B_COL_TEA  ON  SYS_B_COLLEGE.COLLEGE_KEY=SYS_B_COL_TEA.COLLEGE_KEY
INNER JOIN SYS_B_TEACHER  ON SYS_B_COL_TEA.TEACHER_KEY=SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='Teacher'
LEFT JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_B_TEACHER.RANK = SL3.DATA_NAME AND SL3.DATA_TYPE = 'RANK'
WHERE
SL1.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y'
--AND SYS_B_COLLEGE.ACTIVE = 'Y'  AND SYS_B_TEACHER.ACTIVE = 'Y'
AND SL3.ACTIVE = 'Y'
AND U.UNIVERSITY_TYPE IN {1} AND RM.YEAR={0} AND U.IMPORT_TYPE='{2}'

UNION ALL
--技專行政聘
SELECT DISTINCT
RM.YEAR,
U.UNIVERSITY_KIND AS UKIND,
U.UNIVERSITY_TYPE AS UTYPE,
u.UNIVERSITY_KEY,
U.UNIVERSITY_ID,
SL1.DATA_NAME AS UNIVERSITY_KIND,
SL2.DATA_NAME AS UNIVERSITY_TYPE,
U.UNIVERSITY_NAME,
'' AS DID,
SYS_B_TEACHER.ORGAN,
SYS_B_TEACHER.TEACHER_KEY,
TEACHER_NAME,
CASE WHEN SYS_B_UNI_TEA.REGULAR='Full' THEN '專任' WHEN SYS_B_UNI_TEA.REGULAR='Part' THEN '兼任' END AS REGULAR,
SYS_B_UNI_TEA.REGULAR AS Position,
SYS_B_TEACHER.TRANSFER,
SL3.DATA_ID AS RankNO,
RANK,
EXPERTISE
,U.WEB_ADDRESS
,SYS_B_TEACHER.IMPORT_TYPE,
'' as ISCED_ID
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY=RM.PERIOD_KEY
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_UNI_TEA ON U.UNIVERSITY_KEY = SYS_B_UNI_TEA.UNIVERSITY_KEY
JOIN SYS_B_TEACHER ON SYS_B_UNI_TEA.TEACHER_KEY = SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='Teacher'
LEFT JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_B_TEACHER.RANK = SL3.DATA_NAME AND SL3.DATA_TYPE = 'RANK'
WHERE
SL1.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y'
--AND SYS_B_TEACHER.ACTIVE = 'Y'
AND SL3.ACTIVE = 'Y'
AND U.UNIVERSITY_TYPE IN {1} AND RM.YEAR={0} AND U.IMPORT_TYPE='{2}'
) A
ORDER BY
UNIVERSITY_ID, UKIND DESC, UTYPE, DEPARTMENT_ID, DEPARTMENT_NAME, REGULAR DESC, TRANSFER, RANKNO, TEACHER_NAME", year, dataSource, stage.ToString());

            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");

            string InsertSql = string.Format("SELECT * FROM SYS_RPT_TEACHER_QUERY WHERE ACTIVE='1'");
            DataTable Insertdt = Agent_Conn.ActiveucClient.GetDataReader(InsertSql, "");
            List<string> InsertColumns = new List<string>();
            List<string> InsertValues = new List<string>();
            int i = 0;
            foreach (DataColumn Col in Insertdt.Columns)
            {
                InsertColumns.Add(Col.Caption);
                InsertValues.Add("N'{" + i + "}'");
                i++;
            }
            var seq = new SysSequenceService();

            string[] key = seq.GetsysKey("SEQ_RPT", Targetdt.Rows.Count);
            int keyNumber = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SYS_RPT_TEACHER_QUERY";
            foreach (DataRow Inputdr in Targetdt.Rows)
            {
                try
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["TEACHER_QUERY_KEY"] = key[keyNumber].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["TEACHER_QUERY_SERIAL_KEY"] = 1;
                    dr["YEAR"] = Inputdr["YEAR"].ToString();
                    dr["UKIND"] = Inputdr["UKIND"].ToString();
                    dr["UTYPE"] = Inputdr["UTYPE"].ToString();
                    dr["university_key"] = Inputdr["UNIVERSITY_KEY"].ToString();
                    dr["UNIVERSITY_ID"] = Inputdr["UNIVERSITY_ID"].ToString();
                    dr["UNIVERSITY_KIND"] = Inputdr["UNIVERSITY_KIND"].ToString();
                    dr["UNIVERSITY_TYPE"] = Inputdr["UNIVERSITY_TYPE"].ToString();
                    dr["UNIVERSITY_NAME"] = Inputdr["UNIVERSITY_NAME"].ToString();
                    dr["DEPARTMENT_ID"] = Inputdr["DEPARTMENT_ID"].ToString();
                    dr["isced_id"] = Inputdr["isced_id"].ToString();
                    dr["DEPARTMENT_NAME"] = Inputdr["DEPARTMENT_NAME"].ToString();
                    dr["TEACHER_KEY"] = Inputdr["TEACHER_KEY"].ToString();
                    dr["TEACHER_NAME"] = Inputdr["TEACHER_NAME"].ToString();
                    dr["REGULAR"] = Inputdr["REGULAR"].ToString();
                    dr["POSITION"] = Inputdr["POSITION"].ToString();
                    dr["TRANSFER"] = Inputdr["TRANSFER"].ToString();
                    dr["RANKNO"] = Inputdr["RANKNO"].ToString();
                    dr["RANK"] = Inputdr["RANK"].ToString();
                    dr["EXPERTISE"] = Inputdr["EXPERTISE"].ToString();
                    dr["WEB_ADDRESS"] = Inputdr["WEB_ADDRESS"].ToString();
                    dr["IMPORT_TYPE"] = Inputdr["IMPORT_TYPE"].ToString();
                    dr["CHECK_STATUS"] = Public.YN.N.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    keyNumber++;
                }
                catch (Exception ex)
                {
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("TEACHER_QUERY_KEY");
            obj.Columns.Add("TEACHER_QUERY_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("UKIND");
            obj.Columns.Add("UTYPE");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_KIND");
            obj.Columns.Add("UNIVERSITY_TYPE");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("TEACHER_NAME");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("POSITION");
            obj.Columns.Add("TRANSFER");
            obj.Columns.Add("RANKNO");
            obj.Columns.Add("RANK");
            obj.Columns.Add("EXPERTISE");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("IMPORT_TYPE");
            obj.Columns.Add("CHECK_STATUS");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("isced_id");
            obj.Columns.Add("university_key");
            return obj;
        }
    }
}