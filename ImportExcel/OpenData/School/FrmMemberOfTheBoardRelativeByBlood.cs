using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.AggregateModel;
using ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.Commands;
using ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.Entity;
using ImportExcel.Queries;
using ImportExcel.Registry;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Unity;

namespace ImportExcel.OpenData.School
{
    public partial class FrmMemberOfTheBoardRelativeByBlood : BaseForm, InputDataAction<MemberOfTheBoardRelativeByBlood>
    {
        public string DataSource = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private IUniversityQueryService _university;
        public FrmMemberOfTheBoardRelativeByBlood()
        {
            InitializeComponent();
            _university=UnityConfig.Container.Resolve<IUniversityQueryService>();
        }

        public FrmMemberOfTheBoardRelativeByBlood(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<MemberOfTheBoardRelativeByBlood> dataList)
        {
            throw new NotImplementedException();
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            if (FileName.Contains("專任"))
                Regular = Public.RegularTeacher.Full.ToString();
            if (FileName.Contains("兼任"))
                Regular = Public.RegularTeacher.Part.ToString();
            return true;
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
                this.FileName = openFileDialog.FileName;

                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
                        Initial();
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
            var report = MemberOfTheBoardRelativesByBloodReport.CreateNew(_university, Agent_Conn.ActiveucClient);
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值
                var command = new AddMemberOfTheBoardRelativeByBloodCommand();
                string PromoionType = string.Empty;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    //學年度 學校代碼   學校名稱 人數

                    if (HeaderValue == "學年度")
                        command.Year = cellValue.ToString();
                    if (HeaderValue.Trim() == "學校代碼")
                        command.UniversityId = cellValue.ToString().PadLeft(4, '0');
                    if (HeaderValue == "學校名稱")
                        command.UniversityName = cellValue.ToString();
                    if (HeaderValue.Trim() == "人數")
                        command.Count = cellValue.ToString();
                }
                report.AddDataRow(command);

                #endregion Cell填值
            }
            var batchInsertcommand = new BatchInsertMemberOfTheBoardRelativeByBloodCommand("MOE", report.Rows);
            report.BatchInsert(batchInsertcommand);
            return true;
        }
    }
}
