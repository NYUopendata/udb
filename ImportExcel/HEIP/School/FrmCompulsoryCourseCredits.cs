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
    public partial class FrmCompulsoryCourseCredits : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmCompulsoryCourseCredits()
        {
            InitializeComponent();
        }


        public FrmCompulsoryCourseCredits(string strGet)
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
            List<CompulsoryCourseCredits> requirementList = new List<CompulsoryCourseCredits>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                CompulsoryCourseCredits objRequirement = new CompulsoryCourseCredits();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學院")
                    {
                        objRequirement.COLLAGE_NAME = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系代碼")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "新制學系代碼")
                    {
                        objRequirement.ISCED_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制代碼")
                        objRequirement.DEP_DET_ID = Public.GetSchoolSystembyID(cellValue.ToString().Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制名稱")
                        objRequirement.DEP_DET_ID = Public.GetSchoolSystembyName(cellValue.ToString().Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期專業必修學分實際開設學分數")
                    {
                        objRequirement.COMPULSORY_CREDITS = decimal.Parse(cellValue.ToString());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期專業選修學分實際開設學分數")
                    {
                        objRequirement.ELECTIVE_CREDITS = decimal.Parse(cellValue.ToString());
                    }
                }
                #endregion
                requirementList.Add(objRequirement);

            }
            SqlobjExecute(requirementList);
            return true;
        }

        public void SqlobjExecute(List<CompulsoryCourseCredits> requirementList)
        {
            try
            {
                List<string> lstsql = new List<string>();
                string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
                requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
                SysSeq api = new SysSeq();
                string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count());
                int i = 0;
                foreach (CompulsoryCourseCredits obj in requirementList)
                {
                    string Sql = string.Format(@"
                    INSERT INTO SBR_COMPULSORY_COURSE_CREDITS
                    (COURSE_CREDITS_KEY
                    ,COURSE_CREDITS_SERIAL_KEY
                    ,RPT_MST_KEY
                    ,UNIVERSITY_KEY
                    ,COLLAGE_NAME
                    ,DEPARTMENT_ID
                    ,DEPARTMENT_NAME
                    ,DEP_DET_ID
                    ,COMPULSORY_CREDITS
                    ,ELECTIVE_CREDITS
                    ,HAVE_DATA
                    ,ACTIVE
                    ,TRX_DATE
                    ,TRX_USER_KEY
                    ,TRX_USER_SERIAL_KEY,ISCED_ID)
                    VALUES
                    ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
            , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1
            , obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.COLLAGE_NAME, obj.DEPARTMENT_ID==string.Empty?"N": obj.DEPARTMENT_ID, obj.DEPARTMENT_NAME, obj.DEP_DET_ID,obj.COMPULSORY_CREDITS,obj.ELECTIVE_CREDITS, "Y"
            , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1,obj.ISCED_ID);
                    i++;
                    lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            }
            catch(Exception ex)
            {

            }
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
