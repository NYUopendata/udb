using HEIP.Web.Api;
using ImportExcel.Interface;
using ImportExcel.StatExternalInputModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ImportExcel.StatService
{
    public partial class FrmStatISCED_FService : BaseForm, InputDataAction<StatISCED_F>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStatISCED_FService()
        {
            InitializeComponent();
        }

        public FrmStatISCED_FService(string strGet)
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

        public bool Initial()
        {
            throw new NotImplementedException();
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<StatISCED_F> requirementList = new List<StatISCED_F>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StatISCED_F objRequirement = new StatISCED_F();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    //學科代碼 學科名稱    簡介

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學科代碼")
                    {

                       
                        
                        //Public.getStrInt(cellValue.ToString(), out name);
                        //name = cellValue.Replace(name, "");
                        objRequirement.ISCED_ID = cellValue;
                        objRequirement.LEVEL = Public.TransFerHierarchyID(objRequirement.ISCED_ID);
                        
                        //
                       
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學科名稱")
                    {
                        string name = string.Empty;
                        string filedType = string.Empty;
                        objRequirement.FILED_TYPE = Public.getStrStatTreeNodeName(cellValue.ToString(), out filedType);
                        name = cellValue.Replace(filedType, "");
                        objRequirement.CHT_NAME = name;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "簡介")
                    {
                        objRequirement.COMMENT = cellValue;
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<StatISCED_F> dataList)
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
            string UpdateSql = @"UPDATE
    Table_A
SET
    Table_A.ISCED_PARENT_ID = Table_B.ParentID,
    Table_A.ISCED_PATH  = Table_B.ISCED_Path,
    Table_A.ISCED_LEVEL  = Table_B.ISCED_Level
FROM
    STAT_ISCED AS Table_A
    INNER JOIN (select CAST(LEVEL AS nvarchar(20)) as ID, 
       CAST(LEVEL.GetAncestor(1) AS nvarchar(20))as ParentID,  
       CAST(LEVEL.ToString() AS nvarchar(20)) as ISCED_Path,
       CAST(LEVEL.GetLevel() AS nvarchar(20)) as ISCED_Level,
       ISCED_ID,
       CHT_NAME,
       FILED_TYPE		
from STAT_ISCED) AS Table_B
        ON Table_A.ISCED_ID = Table_B.ISCED_ID";
            lstsql.Add(UpdateSql);
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
        public string CreateSql(StatISCED_F obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO STAT_ISCED
(ISCED_F_KEY
,ISCED_F_SERIAL_KEY
,LEVEL
,ISCED_ID
,CHT_NAME
,ENG_NAME
,FILED_TYPE
,COMMENT
,ISCED_VER
,GENCODE
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')",
key
, 1
, obj.LEVEL
, obj.ISCED_ID
, obj.CHT_NAME == string.Empty ? "N" : obj.CHT_NAME
, obj.ENG_NAME == string.Empty ? "N" : obj.ENG_NAME
, obj.FILED_TYPE == string.Empty ? "N" : obj.FILED_TYPE
, obj.COMMENT == string.Empty ? "N" : obj.COMMENT
, obj.ISCED_VER == 0 ? 1 : obj.ISCED_VER
, obj.GENCODE == string.Empty ? "N" : obj.GENCODE
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }
    }
}