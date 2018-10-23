using ImportExcel.Interface;
using ImportExcel.StatExternalInputModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Globalization;
using System.Collections;
using HEIP.Web.Api;

namespace ImportExcel.StatService
{
    public partial class FrmStatISCED_F_DetialService : BaseForm, InputDataAction<StatISCED_F_Detial>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStatISCED_F_DetialService()
        {
            InitializeComponent();
        }

        public FrmStatISCED_F_DetialService(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }



        public bool Initial()
        {
            throw new NotImplementedException();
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
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet);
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

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<StatISCED_F_Detial> requirementList = new List<StatISCED_F_Detial>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StatISCED_F_Detial objRequirement = new StatISCED_F_Detial();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    //學校代碼 學校名稱    序號 序號名稱

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼")
                    {
                        objRequirement.STAT_UNIVERSITY_ID = cellValue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校名稱")
                    {
                        objRequirement.STAT_UNIVERSITY_NAME = cellValue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "序號")
                    {
                        objRequirement.DETIAL_ID = cellValue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "序號名稱")
                    {
                        objRequirement.DETIAL_NAME = cellValue;
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<StatISCED_F_Detial> dataList)
        {
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = api.GetSysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            foreach (var data in dataList)
            {
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public string CreateSql(StatISCED_F_Detial obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO STAT_ISCED_MTL
(ISCED_MTL_KEY
,ISCED_MTL_SERIAL_KEY
,STAT_UNIVERSITY_ID
,STAT_UNIVERSITY_NAME
,DETIAL_ID
,DETIAL_NAME
,ISCED_MTL_VER
,GENCODE
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')",
key
, 1
, obj.STAT_UNIVERSITY_ID
, obj.STAT_UNIVERSITY_NAME
, obj.DETIAL_ID == string.Empty ? "N" : obj.DETIAL_ID
, obj.DETIAL_NAME == string.Empty ? "N" : obj.DETIAL_NAME
, obj.ISCED_MTL_VER == 0 ? 1 : obj.ISCED_MTL_VER
, obj.GENCODE == string.Empty ? "N" : obj.GENCODE
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }
    }
}
