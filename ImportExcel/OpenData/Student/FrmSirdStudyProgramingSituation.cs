using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming;
using ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.Command;
using ImportExcel.Queries;
using ImportExcel.Registry;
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
using Unity;

namespace ImportExcel.OpenData.Student
{
    public partial class FrmSirdStudyProgramingSituation : BaseForm, InputDataAction<StudyProgramingSituation>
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
        private IUniversityQueryService _university;
        public FrmSirdStudyProgramingSituation()
        {
            _university = UnityConfig.Container.Resolve<IUniversityQueryService>();
            InitializeComponent();
        }

        public FrmSirdStudyProgramingSituation(string strGet)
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

        public void Execute(IEnumerable<StudyProgramingSituation> dataList)
        {
            BatchInsertStudyProgramingSituationCommand batchInsertcommand = new BatchInsertStudyProgramingSituationCommand(IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * 3), DataSource, dataList);
            BatchInsertStudyProgramingSituationCommandHandler batchInsert = new BatchInsertStudyProgramingSituationCommandHandler(Agent_Conn.ActiveucClient);
            batchInsert.Handle(batchInsertcommand);
        }

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            StudyProgramingSituationReport report = new StudyProgramingSituationReport(_university, new EduSystemQuerySerivce());
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                CreateStudyProgramingSituationCommand command = new CreateStudyProgramingSituationCommand();
                
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        command.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                command.Semester = "1";
                                break;

                            case "下":
                                command.Semester = "2";
                                break;

                            default:
                                command.Semester = cellValue;
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                        command.UniversityId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        command.UniversityName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("單位代碼"))
                        command.DepartmentId = cellValue.Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("單位名稱"))
                        command.DepartmentName = cellValue.Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        command.EduSystemId =cellValue ;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        command.EduSystemName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("正式學籍之在學學生總人數"))
                        command.NormalStudent = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("曾修讀程式設計課程學生人數"))
                        command.ProgramingStudent = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("數位科技微學程學生人數"))
                        command.DigitalTechnologyStudent = cellValue;
                }
                report.AddDataRow(command);
                #endregion Cell填值
            }
            Execute(report.Rows);
            return true;
        }
    }
}
