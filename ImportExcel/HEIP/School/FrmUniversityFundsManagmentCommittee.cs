using HEIP.Web.Api;
using ImportExcel.ExternalInputModel;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class FrmUniversityFundsManagmentCommittee : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmUniversityFundsManagmentCommittee()
        {
            InitializeComponent();
        }


        public FrmUniversityFundsManagmentCommittee(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet, ref table);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<UniversityFundsManagmentCommittee> requirementList = new List<UniversityFundsManagmentCommittee>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                UniversityFundsManagmentCommittee objRequirement = new UniversityFundsManagmentCommittee();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                        objRequirement.YEAR = cellValue.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
                    {
                        switch (cellValue.ToString())
                        {
                            case "上":
                                objRequirement.SEMESTER = "1";
                                break;
                            case "下":
                                objRequirement.SEMESTER = "2";
                                break;
                            default:
                                objRequirement.SEMESTER = cellValue.ToString();
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    //性別 委員聘用方式  委員代表身分別 本屆屆數
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "性別")
                    {
                        switch (cellValue.ToString())
                        {
                            case "男":
                                objRequirement.GENDER = "Male";
                                break;
                            case "女":
                                objRequirement.GENDER = "Female";
                                break;
                            default:
                                objRequirement.GENDER = cellValue.ToString();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "委員代表身分別")
                    {
                        //校長: Principal
                        //校內專業人士:Inter Professionals
                        //校外專業人士: External Professionals
                        //校內教職員: Staff
                        //其他:Other
                        switch (cellValue.ToString())
                        {
                            case "校長":
                                objRequirement.DEPUTY = "Principal";
                                break;
                            case "校內專業人士":
                                objRequirement.DEPUTY = "Inter Professionals";
                                break;
                            case "校外專業人士":
                                objRequirement.DEPUTY = "External Professionals";
                                break;
                            case "校內教職員":
                                objRequirement.DEPUTY = "Staff";
                                break;
                            case "其他":
                                objRequirement.DEPUTY = "Other";
                                break;
                            default:
                                objRequirement.DEPUTY = cellValue.ToString();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "本屆屆數")
                        objRequirement.PERIOD = cellValue.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "男生人數")
                        objRequirement.MALE_COUNT = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "女生人數")
                        objRequirement.FEMALE_COUNT = int.Parse(cellValue.ToString());
                }
                requirementList.Add(objRequirement);
                #endregion
            }
            SqlobjExecute(requirementList);
            return true;
        }
        public void SqlobjExecute(List<UniversityFundsManagmentCommittee> requirementList)
        {
            List<string> lstsql = new List<string>();

            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            SysSeq api = new SysSeq();
            if (DataSource.Equals("TVEDB"))
            {
                string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count() * 2);
                int i = 0;
                foreach (UniversityFundsManagmentCommittee obj in requirementList)
                {
                    lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Male", obj.MALE_COUNT));
                    i++;
                    lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Female", obj.FEMALE_COUNT));
                    i++;

                }
            }
            else if (DataSource.Equals("HEDB"))
            {
                List<UniversityFundsManagmentCommittee> hedbQuery = (from hedb in requirementList
                                                                               group hedb by new
                                                                               {
                                                                                   hedb.YEAR
                                                                               ,
                                                                                   hedb.SEMESTER
                                                                               ,
                                                                                   hedb.RPT_MST_KEY
                                                                               ,
                                                                                   hedb.UNIVERSITY_KEY
                                                                               ,
                                                                                   hedb.DEPUTY
                                                                               ,
                                                                                   hedb.PERIOD
                                                                               ,
                                                                                   hedb.GENDER
                                                                               } into g
                                                                               select new UniversityFundsManagmentCommittee()
                                                                               {
                                                                                   YEAR = g.Key.YEAR,
                                                                                   SEMESTER = g.Key.SEMESTER,
                                                                                   RPT_MST_KEY = g.Key.RPT_MST_KEY,
                                                                                   UNIVERSITY_KEY = g.Key.UNIVERSITY_KEY,
                                                                                   DEPUTY = g.Key.DEPUTY,
                                                                                   PERIOD = g.Key.PERIOD,
                                                                                   GENDER = g.Key.GENDER,
                                                                                   COUNT = g.Count()
                                                                               }).ToList();
                string[] key = IPEntities.GetsysKey("SEQ_RPT", hedbQuery.Count());
                int i = 0;
                foreach (UniversityFundsManagmentCommittee obj in hedbQuery)
                {
                    lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), obj.GENDER, obj.COUNT));
                    i++;
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public string CreateSql(UniversityFundsManagmentCommittee obj, string key, string gender, int Count)
        {
            string Sql = string.Format(@"INSERT INTO SBR_UNIVERSITY_FUNDS_MANAGEMENT_COMMITTEE
(FUNDS_MANAGEMENT_KEY
,FUNDS_MANAGEMENT_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,DEPUTY
,PERIOD
,GENDER
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')",
key
, 1
, obj.RPT_MST_KEY
, obj.UNIVERSITY_KEY
, obj.DEPUTY
, obj.PERIOD
, gender
, Count
, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            return obj;
        }
    }
}
