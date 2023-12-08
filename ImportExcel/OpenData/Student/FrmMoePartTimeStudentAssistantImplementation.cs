using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Command;
using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Entity;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Research.Kernal.Event;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Asn1.Ocsp;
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
    public partial class FrmMoePartTimeStudentAssistantImplementation : BaseForm, InputDataAction<MoePartTimeStudentAssistant>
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

        public FrmMoePartTimeStudentAssistantImplementation()
        {
            InitializeComponent();
        }

        public FrmMoePartTimeStudentAssistantImplementation(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("ASSISTANT_IMPLEMENTATION_KEY");
            obj.Columns.Add("ASSISTANT_IMPLEMENTATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CATEGORY");
            obj.Columns.Add("TYPE");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("NT", typeof(decimal));
            obj.Columns.Add("HOUR", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Execute(IEnumerable<MoePartTimeStudentAssistant> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Sum(x => x.ImplementationList.Count()));
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach (var impl in data.ImplementationList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["ASSISTANT_IMPLEMENTATION_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["ASSISTANT_IMPLEMENTATION_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["CATEGORY"] = impl.Category;
                    dr["TYPE"] = impl.Type;
                    dr["COUNT"] = impl.Count;
                    dr["NT"] = impl.NT;
                    dr["HOUR"] = impl.Hour;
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
                if (openFileDialog.FileName.Contains("統計處"))
                    DataSource = "STAT";
                if (openFileDialog.FileName.Contains("會計處"))
                    DataSource = "ACCOUNTING";
                if (openFileDialog.FileName.Contains("教育部"))
                    DataSource = "MOE";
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
            List<MoePartTimeStudentAssistant> requirementList = new List<MoePartTimeStudentAssistant>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                MoePartTimeStudentAssistant objRequirement = new MoePartTimeStudentAssistant();
                var createAssistantImplementationCommand = new CreateAssistantImplementationFlattenFormatCommand();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string headerValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (headerValue.Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (headerValue.Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    if (headerValue.Equals("學校名稱"))
                        objRequirement.UniversityName = cellValue;

                    //工讀助學金純助學型人數
                    //工讀助學金純助學型金額
                    //工讀助學金純助學型時數
                    //工讀助學金勞僱型人數
                    //工讀助學金勞僱型金額
                    //工讀助學金勞僱型時數
                    //工讀助學金附服務負擔型人數
                    //工讀助學金附服務負擔型金額
                    //工讀助學金附服務負擔型時數
                    //生活助學金純助學型人數
                    //生活助學金純助學型金額
                    //生活助學金純助學型時數
                    //生活助學金附服務負擔型人數
                    //生活助學金附服務負擔型金額
                    //生活助學金附服務負擔型時數
                    if (headerValue.Equals("工讀助學金純助學型人數"))
                    {
                        createAssistantImplementationCommand.WorkStudyPureAssistanceNumber = int.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("工讀助學金純助學型金額"))
                    {
                        createAssistantImplementationCommand.WorkStudyPureAssistanceAmount = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("工讀助學金純助學型時數"))
                    {
                        createAssistantImplementationCommand.WorkStudyPureAssistanceHours = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("工讀助學金勞僱型人數"))
                    {
                        createAssistantImplementationCommand.WorkStudyLaborEmploymentNumber = int.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("工讀助學金勞僱型金額"))
                    {
                        createAssistantImplementationCommand.WorkStudyLaborEmploymentAmount = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("工讀助學金勞僱型時數"))
                    {
                        createAssistantImplementationCommand.WorkStudyLaborEmploymentHours = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("工讀助學金附服務負擔型人數"))
                    {
                        createAssistantImplementationCommand.WorkStudyServiceObligationNumber = int.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("工讀助學金附服務負擔型金額"))
                    {
                        createAssistantImplementationCommand.WorkStudyServiceObligationAmount = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("工讀助學金附服務負擔型時數"))
                    {
                        createAssistantImplementationCommand.WorkStudyServiceObligationHours = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("生活助學金純助學型人數"))
                    {
                        createAssistantImplementationCommand.LivingPureAssistanceNumber = int.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("生活助學金純助學型金額"))
                    {
                        createAssistantImplementationCommand.LivingPureAssistanceAmount = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("生活助學金純助學型時數"))
                    {
                        createAssistantImplementationCommand.LivingPureAssistanceHours = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("生活助學金附服務負擔型人數"))
                    {
                        createAssistantImplementationCommand.LivingServiceObligationNumber = int.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("生活助學金附服務負擔型金額"))
                    {
                        createAssistantImplementationCommand.LivingServiceObligationAmount = decimal.Parse(cellValue);
                        continue;
                    }
                    if (headerValue.Equals("生活助學金附服務負擔型時數"))
                    {
                        createAssistantImplementationCommand.LivingServiceObligationHours = decimal.Parse(cellValue);
                        continue;
                    }
                    //if (headerValue.Equals("助學金類別"))
                    //{
                    //    impl.UpdateCategory(cellValue);
                    //}
                    //if (headerValue.Equals("助學方式"))
                    //{
                    //    impl.UpdateType(cellValue);
                    //}
                    //if (headerValue.Equals("參與人數"))
                    //{
                    //    impl.UpdateCount(int.Parse(cellValue));
                    //}
                    //if (headerValue.Equals("領取金額"))
                    //{
                    //    impl.UpdateNT(decimal.Parse(cellValue));
                    //}
                    //if (headerValue.Equals("服務(工作)時數"))
                    //{
                    //    impl.UpdateHour(decimal.Parse(cellValue));
                    //}
                }
                objRequirement.AddImplementation("工讀助學金",
                "純助學型",
                createAssistantImplementationCommand.WorkStudyPureAssistanceNumber,
                createAssistantImplementationCommand.WorkStudyPureAssistanceAmount,
                createAssistantImplementationCommand.WorkStudyPureAssistanceHours);
                objRequirement.AddImplementation(
                    "工讀助學金",
                    "勞僱型",
                    createAssistantImplementationCommand.WorkStudyLaborEmploymentNumber,
                    createAssistantImplementationCommand.WorkStudyLaborEmploymentAmount,
                    createAssistantImplementationCommand.WorkStudyLaborEmploymentHours);
                objRequirement.AddImplementation(
                    "工讀助學金",
                    "附服務負擔型",
                    createAssistantImplementationCommand.WorkStudyServiceObligationNumber,
                    createAssistantImplementationCommand.WorkStudyServiceObligationAmount,
                    createAssistantImplementationCommand.WorkStudyServiceObligationHours);

                objRequirement.AddImplementation(
                    "生活助學金",
                "純助學型",
                    createAssistantImplementationCommand.LivingPureAssistanceNumber,
                    createAssistantImplementationCommand.LivingPureAssistanceAmount,
                    createAssistantImplementationCommand.LivingPureAssistanceHours);

                objRequirement.AddImplementation(
                    "生活助學金",
                "附服務負擔型",
                    createAssistantImplementationCommand.LivingServiceObligationNumber,
                    createAssistantImplementationCommand.LivingServiceObligationAmount,
                    createAssistantImplementationCommand.LivingServiceObligationHours);
                //objRequirement.AddImplementation(impl);

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
    }
}