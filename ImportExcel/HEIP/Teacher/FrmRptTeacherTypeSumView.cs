using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptTeacherTypeSumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptTeacherTypeSumView()
        {
            InitializeComponent();
        }

        private void FrmRptTeacherTypeSumView_Load(object sender, EventArgs e)
        {
        }

        public bool ProcessSummary()
        {
            List<string> YearList = new List<string>();
            YearList.Add("106");

            List<string> Condition = new List<string>();
            Condition.Add("1");
            foreach (string Year in YearList)
            {
                foreach (string Semester in Condition)
                {
                    string SQL = string.Format(@"
SELECT YEAR,SEMESTER
,UKIND,SL3.DATA_NAME AS UNIVERSITY_TYPE

,UTYPE,SL4.DATA_NAME AS UNIVERSITY_KIND
,sum(ISNULL(d_4_count,0)) as FULL_A
,sum(ISNULL(d_5_count,0)) as FULL_B
,sum(ISNULL(d_6_count,0)) as FULL_C
,sum(ISNULL(d_7_count,0)) as FULL_D
,sum(ISNULL(d_8_count,0)) as FULL_E
,sum(ISNULL(d_9_count,0)) as FULL_F
,sum(ISNULL(Full運動教練,0)) as FULL_G
,sum(ISNULL(d_10_count,0)) as PART_A
,sum(ISNULL(d_11_count,0)) as PART_B
,sum(ISNULL(d_12_count,0)) as PART_C
,sum(ISNULL(d_13_count,0)) as PART_D
,sum(ISNULL(d_14_count,0)) as PART_E
,sum(ISNULL(d_15_count,0)) as PART_F
,sum(ISNULL(Part運動教練,0)) as PART_G
FROM
(
	select
	YEAR,SEMESTER,
	case when UTYPE = 'rel' then 'Reg' else UTYPE end as UTYPE
	,UKIND
	,case when POSITION = 'Full' and D_13_COUNT = '教授' then COUNT(d_4_count) end AS d_4_count
	,case when POSITION = 'Full' and D_13_COUNT = '副教授' then COUNT(d_4_count) end AS d_5_count
	,case when POSITION = 'Full' and D_13_COUNT = '助理教授' then COUNT(d_4_count) end AS d_6_count
	,case when POSITION = 'Full' and D_13_COUNT = '講師' then COUNT(d_4_count) end AS d_7_count
	,case when POSITION = 'Full' and D_13_COUNT = '86年03月21日前之助教' then COUNT(d_4_count) end AS d_8_count
	,case when POSITION = 'Full' and D_13_COUNT = '軍護教師' then COUNT(d_4_count) end AS d_9_count
	,case when POSITION = 'Full' and D_13_COUNT = '運動教練' then COUNT(d_4_count) end AS Full運動教練
	,case when POSITION = 'Part' and D_13_COUNT = '教授' then COUNT(d_4_count) end AS d_10_count
	,case when POSITION = 'Part' and D_13_COUNT = '副教授' then COUNT(d_4_count) end AS d_11_count
	,case when POSITION = 'Part' and D_13_COUNT = '助理教授' then COUNT(d_4_count) end AS d_12_count
	,case when POSITION = 'Part' and D_13_COUNT = '講師' then COUNT(d_4_count) end AS d_13_count
	,case when POSITION = 'Part' and D_13_COUNT = '86年03月21日前之助教' then COUNT(d_4_count) end AS d_14_count
	,case when POSITION = 'Part' and D_13_COUNT = '軍護教師' then COUNT(d_4_count) end AS d_15_count
	,case when POSITION = 'Part' and D_13_COUNT = '運動教練' then COUNT(d_4_count) end AS Part運動教練
	from SYS_RPT_T1_SUM_VIEW
	where YEAR={0} and SEMESTER={1}
	group by UTYPE,UKIND,POSITION,D_13_COUNT,YEAR,SEMESTER
)A
INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON UPPER(A.UKIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
INNER JOIN SSYS_COMBOBOX_LIST AS SL4 ON A.UTYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
group by UTYPE,UKIND,SL3.DATA_NAME,SL4.DATA_NAME,YEAR,SEMESTER
order by UTYPE,UKIND DESC

--select * from SYS_RPT_T1_SUM_VIEW", Year, Semester);
                    DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
                    string InsertSql = string.Format("SELECT * FROM SYS_RPT_T1_TYPE_SUM_VIEW WHERE ACTIVE='1'");
                    DataTable Insertdt = Agent_Conn.ActiveucClient.GetDataReader(InsertSql, "");
                    List<string> InsertColumns = new List<string>();
                    List<string> InsertValues = new List<string>();
                    int i = 0;
                    foreach (DataColumn Col in Insertdt.Columns)
                    {
                        InsertColumns.Add(Col.Caption);
                        InsertValues.Add("'{" + i + "}'");
                        i++;
                    }

                    List<string> lstsql = new List<string>();
                    string[] key = IPEntities.GetsysKey("SEQ_RPT", Targetdt.Rows.Count);
                    int j = 0;
                    foreach (DataRow dr in Targetdt.Rows)
                    {
                        try
                        {
                            //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                            string Sql = string.Format(@"INSERT INTO SYS_RPT_T1_TYPE_SUM_VIEW({0})VALUES({1})"
                                , string.Join(",", InsertColumns.ToArray())
                                , string.Join(",", InsertValues.ToArray()));
                            ArrayList Values = new ArrayList();
                            Values.Add(key[j]);
                            j++;
                            foreach (object obj in dr.ItemArray)
                            {
                                Values.Add(obj.ToString().Replace("'", "''"));
                            }
                            Values.Add('N');
                            Values.Add(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                            Values.Add("auto");
                            Values.Add(1);
                            string ExecSql = string.Format(Sql, Values.ToArray());
                            lstsql.Add(ExecSql);
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    string Error = string.Empty;
                    Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
                }
            }
            return true;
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
            throw new NotImplementedException();
        }
    }
}