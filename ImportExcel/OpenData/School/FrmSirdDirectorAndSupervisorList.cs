using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.School;
using ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor.AggregateModel;
using ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor.Command;
using ImportExcel.Queries;
using ImportExcel.Registry;
using IP_Web.DataAccess.IP;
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
    public partial class FrmSirdDirectorAndSupervisorList : BaseForm, InputDataAction<DirectorAndSupervisor>
    {
        public string DataSource = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private IUniversityQueryService _university;
        public FrmSirdDirectorAndSupervisorList()
        {
            InitializeComponent();
            _university =UnityConfig.Container.Resolve<IUniversityQueryService>();
        }

        public FrmSirdDirectorAndSupervisorList(string strGet)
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
            var report = DirectorAndSupervisorReport
                .CreateNew(_university, Agent_Conn.ActiveucClient)
                .SetDataSource(DataSource);

            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值
                var command = new CreateDirectorAndSupervisorCommand();
                string PromoionType = string.Empty;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    //學年度 學校代碼   學校名稱 學校財團法人名稱    類別 性別  姓名 本屆屆數    本屆任期起日 本屆任期迄日

                    if (HeaderValue == "學年度")
                        command.Year = cellValue.ToString();
                    if (HeaderValue.Trim() == "學校代碼")
                        command.UniversityId = cellValue.ToString().PadLeft(4, '0');
                    if (HeaderValue == "學校名稱")
                        command.UniversityName = cellValue.ToString();
                    if (HeaderValue.Trim() == "學校財團法人名稱")
                        command.CorporateName = cellValue.ToString();
                    if (HeaderValue.Trim() == "類別")
                        command.JobTitle = cellValue.ToString();
                    if (HeaderValue.Trim() == "性別")
                        command.Gender = cellValue.ToString();
                    if (HeaderValue.Trim() == "姓名")
                    {
                        command.Name = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "本屆屆數")
                    {
                        if (string.IsNullOrEmpty(cellValue))
                            command.Period = "-";
                        else
                            command.Period = cellValue;
                    }
                    if (HeaderValue.Trim() == "本屆任期起日")
                        command.BeginDate = cellValue;
                    if (HeaderValue.Trim() == "本屆任期迄日")
                        command.EndDate = cellValue;
                }
                report.AddDataRow(command);

                #endregion Cell填值


                //if (requirementList.Any(x => x.UniversityId.Equals(objRequirement.UniversityId) && x.Name.Equals(objRequirement.Name)
                //&& x.Status.Equals(objRequirement.Status) && x.Gender.Equals(objRequirement.Gender) && x.Period.Equals(objRequirement.Period)))
                //{
                //    string ErrorMsg = $"資料行：{row.RowNum + 1}行重覆,姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},本屆任期起日{objRequirement.BeginDate},本屆任期迄日：{objRequirement.EndDate},行重覆";
                //    Console.WriteLine(ErrorMsg);
                //    Agent_Conn.ActiveucClient.SetErrMsg(ErrorMsg);
                //    Agent_Conn.ActiveucClient.WriteLog();
                //}
            }
            var batchInsertcommand = new BatchInsertDirectorAndSupervisorCommand(IPEntities.GetsysKey("SEQ_RPT", report.Rows.Count()), report.DataSource, report.Rows);
            report.BatchInsert(batchInsertcommand);
            return true;
        }

        public void Execute(IEnumerable<DirectorAndSupervisor> dataList)
        {
            
        }
    }
}