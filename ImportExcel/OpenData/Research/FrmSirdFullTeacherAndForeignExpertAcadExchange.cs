using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Research;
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

namespace ImportExcel.OpenData.Research
{
    public partial class FrmSirdFullTeacherAndForeignExpertAcadExchange : BaseForm, InputDataAction<SirdFullTeacherAndForeignExpertAcadExchange>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdFullTeacherAndForeignExpertAcadExchange()
        {
            InitializeComponent();
        }

        public FrmSirdFullTeacherAndForeignExpertAcadExchange(string strGet)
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
            List<SirdFullTeacherAndForeignExpertAcadExchange> requirementList = new List<SirdFullTeacherAndForeignExpertAcadExchange>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdFullTeacherAndForeignExpertAcadExchange objRequirement = new SirdFullTeacherAndForeignExpertAcadExchange();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                    {
                        objRequirement.UniversityName = cellValue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("系所代碼"))
                        objRequirement.IscedId = cellValue == null ? "-" : cellValue;

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("系所名稱"))
                        objRequirement.DepartmentName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("國別代碼"))
                        objRequirement.NationArea = cellValue;
                    //國際學術研討會發表論文境外學者來訪人次 國際學術合作境外學者來訪人次  演講境外學者來訪人次 研習活動境外學者來訪人次    講學境外學者來訪人次
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("國際學術研討會發表論文境外學者來訪人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "ForeignVisit", ItemName = "A", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("國際學術合作境外學者來訪人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "ForeignVisit", ItemName = "B", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("演講境外學者來訪人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "ForeignVisit", ItemName = "C", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("研習活動境外學者來訪人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "ForeignVisit", ItemName = "D", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("講學境外學者來訪人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "ForeignVisit", ItemName = "E", Count = int.Parse(cellValue) });
                        continue;
                    }
                    //國際學術研討會發表論文專任教師參與人次 國際學術合作專任教師參與人次  演講專任教師參與人次 研習活動專任教師參與人次    講學專任教師參與人次

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("國際學術研討會發表論文專任教師參與人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "TeacherParticipate", ItemName = "A", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("國際學術合作專任教師參與人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "TeacherParticipate", ItemName = "B", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("演講專任教師參與人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "TeacherParticipate", ItemName = "C", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("研習活動專任教師參與人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "TeacherParticipate", ItemName = "D", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("講學專任教師參與人次"))
                    {
                        objRequirement.ActivitiesList.Add(new Activities { Object = "TeacherParticipate", ItemName = "E", Count = int.Parse(cellValue) });
                        continue;
                    }
                }

                #endregion Cell填值

                if (string.IsNullOrEmpty(objRequirement.UniversityKey))
                    Console.WriteLine(objRequirement.UniversityName);

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdFullTeacherAndForeignExpertAcadExchange> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().Year, "2");
            dataList.ToList().ForEach(x => x.Period = Mstkey);
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            int dataRowCount = dataList.FirstOrDefault().ActivitiesList.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_TEACHER_AND_FOREIGNEXPORT_ACADEXCHANGE";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var item in data.ActivitiesList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["ACADEXCHANGE_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["ACADEXCHANGE_SERIAL_KEY"] = 1;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["RPT_MST_KEY"] = data.Period;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["ISCED_ID"] = data.IscedId;
                    dr["DEPARTMENT_NAME"] = data.DepartmentName;
                    dr["NATION"] = data.NationArea;
                    dr["OBJECT"] = item.Object;
                    dr["ACTIVITIES"] = item.ItemName;
                    dr["COUNT"] = item.Count;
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
            obj.Columns.Add("ACADEXCHANGE_KEY");
            obj.Columns.Add("ACADEXCHANGE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("NATION");
            obj.Columns.Add("OBJECT");
            obj.Columns.Add("ACTIVITIES");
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