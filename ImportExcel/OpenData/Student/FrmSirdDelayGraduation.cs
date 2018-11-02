using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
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

namespace ImportExcel.OpenData
{
    public partial class FrmSirdDelayGraduation : BaseForm, InputDataAction<SIRD_DELAY_GRADUATION_STATISTICS>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdDelayGraduation()
        {
            InitializeComponent();
        }

        public FrmSirdDelayGraduation(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            return true;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                FileName = openFileDialog.FileName;
                Initial();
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
            List<SIRD_DELAY_GRADUATION_STATISTICS> requirementList = new List<SIRD_DELAY_GRADUATION_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_DELAY_GRADUATION_STATISTICS objRequirement = new SIRD_DELAY_GRADUATION_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.YEAR = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                objRequirement.SEMESTER = "1";
                                break;

                            case "下":
                                objRequirement.SEMESTER = "2";
                                break;

                            default:
                                objRequirement.SEMESTER = cellValue;
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue;
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學院名稱"))
                        objRequirement.COLLAGE_NAME = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("舊制統計處代碼"))
                        objRequirement.DEPARTMENT_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("新制統計處代碼"))
                        objRequirement.ISCED_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        objRequirement.DEPARTMENT_NAME = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyID(cellValue); ;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyName(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("性別"))
                    {
                        switch (cellValue)
                        {
                            case "男":
                                objRequirement.GENDER = "Male";
                                break;

                            case "女":
                                objRequirement.GENDER = "Female";
                                break;

                            default:
                                objRequirement.GENDER = cellValue.ToString().Trim();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身份類別"))
                    {
                        switch (cellValue)
                        {
                            case "原住民族學生":
                                objRequirement.STATUS = "Y";
                                break;

                            case "非原住民族學生":
                                objRequirement.STATUS = "N";
                                break;

                            default:
                                objRequirement.STATUS = cellValue;
                                break;
                        }
                    }
                    //dr["STATUS"] = crow.GetCell(j).ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("延長修業學期數"))
                        objRequirement.DELAY_TIME = cellValue;

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因畢業學分未修滿因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "1", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因未通過畢業門檻(條件)因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "2", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀雙主修因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "3", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀輔系因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "4", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀跨校學位因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "5", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因出國學習因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "6", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("其他因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "7", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀教育學程(學分學程)因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "8", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因病因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "9", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因個人因素"))
                    {
                        objRequirement.FactorList.Add(new Factor { FACTOR = "10", COUNT = int.Parse(cellValue) });
                        continue;
                    }
                }

                #endregion Cell填值

                if (string.IsNullOrEmpty(objRequirement.DEPARTMENT_ID))
                    objRequirement.DEPARTMENT_ID = "-";
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SIRD_DELAY_GRADUATION_STATISTICS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            int dataRowCount = dataList.FirstOrDefault().FactorList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_DELAY_GRADUATION_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var item in data.FactorList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["DELAY_GRADUATION_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["DELAY_GRADUATION_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["COLLAGE_NAME"] = data.COLLAGE_NAME;
                    dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID;
                    dr["ISCED_ID"] = data.ISCED_ID;
                    dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
                    dr["SYSTEM_ID"] = data.SYSTEM_ID;
                    dr["GENDER"] = data.GENDER;
                    dr["STATUS"] = data.STATUS;
                    dr["DELAY_TIME"] = data.DELAY_TIME;
                    dr["FACTOR"] = item.FACTOR;
                    dr["COUNT"] = item.COUNT;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("DELAY_GRADUATION_KEY");
            obj.Columns.Add("DELAY_GRADUATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("COLLAGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("DELAY_TIME", typeof(int));
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}