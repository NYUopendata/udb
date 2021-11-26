using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Command;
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

namespace ImportExcel.OpenData.Student
{
    public partial class FrmMoePartTimeStudentAssistant : BaseForm, InputDataAction<MoePartTimeStudentAssistant>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmMoePartTimeStudentAssistant()
        {
            InitializeComponent();
        }

        public FrmMoePartTimeStudentAssistant(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<MoePartTimeStudentAssistant> dataList)
        {
            BatchMoePartTimeStudentAssistantCommand batchInsertcommand = new BatchMoePartTimeStudentAssistantCommand(IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * 2), DataSource, dataList);
            BatchMoePartTimeStudentAssistantCommandHandler batchInsert = new BatchMoePartTimeStudentAssistantCommandHandler(Agent_Conn.ActiveucClient);
            batchInsert.Handle(batchInsertcommand);
            //dataList.ToList().ForEach(x => x.DataSource = DataSource);
            //string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count()*2);
            //DataTable insertDataTable = Data();
            //insertDataTable.TableName = "MOE_PART_TIME_STUDENT_ASSISTANT";
            //int i = 0;
            //foreach (var data in dataList)
            //{
            //    foreach(var detail in data.Rows)
            //    {
            //        DataRow dr = insertDataTable.NewRow();
            //        dr["STUDENT_ASSISTANT_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
            //        dr["STUDENT_ASSISTANT_SERIAL_KEY"] = 1;
            //        dr["YEAR"] = data.Year;
            //        dr["DATA_SOURCE"] = data.DataSource;
            //        dr["UNIVERSITY_KEY"] = data.UniversityKey;
            //        dr["ASSISTANT_TYPE"] = detail.AssistantType;
            //        dr["COUNT"] = detail.Count;
            //        dr["HAVE_DATA"] = Public.YN.Y.ToString();
            //        dr["ACTIVE"] = Public.YN.N.ToString();
            //        dr["TRX_DATE"] = IPEntities.GetSysDateTime();
            //        dr["TRX_USER_KEY"] = "Robot";
            //        dr["TRX_USER_SERIAL_KEY"] = 1;
            //        insertDataTable.Rows.Add(dr);
            //        i++;
            //    }
            //}
            //string Error = string.Empty;
            //Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public bool Initial()
        {
            throw new NotImplementedException();
        }

        //public DataTable Data()
        //{
        //    DataTable obj = new DataTable();
        //    DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
        //    dc.AutoIncrement = true;
        //    obj.Columns.Add("STUDENT_ASSISTANT_KEY");
        //    obj.Columns.Add("STUDENT_ASSISTANT_SERIAL_KEY", typeof(int));
        //    obj.Columns.Add("YEAR");
        //    obj.Columns.Add("DATA_SOURCE");
        //    obj.Columns.Add("UNIVERSITY_KEY");
        //    obj.Columns.Add("ASSISTANT_TYPE");
        //    obj.Columns.Add("COUNT", typeof(int));
        //    obj.Columns.Add("HAVE_DATA");
        //    obj.Columns.Add("ACTIVE");
        //    obj.Columns.Add("TRX_DATE");
        //    obj.Columns.Add("TRX_USER_KEY");
        //    obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        //    return obj;
        //}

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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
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
            MoePartTimeStudentAssistantReport moePartTimeStudentAssistantReport = new MoePartTimeStudentAssistantReport();
            CreateMoePartTimeStudentAssistantCommandHandler handler = new CreateMoePartTimeStudentAssistantCommandHandler(moePartTimeStudentAssistantReport);
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                CreateMoePartTimeStudentAssistantCommand command = new CreateMoePartTimeStudentAssistantCommand();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string headerValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (headerValue.Equals("學年度"))
                        command.Year = cellValue;
                    if (headerValue.Equals("學校代碼"))
                    {
                        command.UniversityId = cellValue;
                        command.UniversityKey = Public.GetUniversityKey(command.UniversityId);
                    }
                    if (headerValue.Equals("學校名稱"))
                        command.UniversityName = cellValue;
                    if (headerValue.Equals("獎助生人數"))
                    {
                        command.Award = cellValue;
                    }
                    if (headerValue.Equals("勞僱型學生兼任助理人數"))
                    {
                        command.Labor = cellValue;
                    }
                }
                #endregion Cell填值
                handler.Handle(command);
            }
            Execute(moePartTimeStudentAssistantReport.Datas);
            return true;
        }
    }
}
