using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Student;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData.Student
{
    public partial class FrmSirdGraudatedMasterAndDoctorateThesis  : BaseForm, InputDataAction<SirdGraudatedMasterAndDoctorateThesisMaster>
    {

        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdGraudatedMasterAndDoctorateThesis()
        {
            InitializeComponent();
        }

        public FrmSirdGraudatedMasterAndDoctorateThesis(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<SirdGraudatedMasterAndDoctorateThesisMaster> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            int masterRowCount = dataList.Count();
            int dataRowCount = masterRowCount*dataList.FirstOrDefault().GraudatedMasterAndDoctorateThesisDetailList.Count();
          
            string[] key = IPEntities.GetsysKey("SEQ_RPT", masterRowCount + dataRowCount);
            int i = 0;
            DataTable insertMasterDataTable = MasterData();
            DataTable insertDetailDataTable = DetailData();
            insertMasterDataTable.TableName = "GraudatedMasterAndDoctorateThesisMaster";
            insertDetailDataTable.TableName = "GraudatedMasterAndDoctorateThesisDetail";
            foreach (var data in dataList)
            {
                DataRow masterdr = insertMasterDataTable.NewRow();
                masterdr["GraudatedThesisMasterKey"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                masterdr["GraudatedThesisMasterSerialKey"] = 1;
                masterdr["Year"] = data.Year;
                masterdr["DataSource"] = data.DataSource;
                masterdr["UniversityKey"] = data.UniversityKey;
                masterdr["CollegeName"] = data.CollegeName;
                masterdr["DepartmentId"] = data.DepartmentId;
                masterdr["DepartmentName"] = data.DepartmentName;
                masterdr["EduSystemId"] = data.EduSystemId;
                masterdr["Grouping"] = data.Grouping ==null ?"-": data.Grouping;
                masterdr["HAVE_DATA"] = Public.YN.Y.ToString();
                masterdr["ACTIVE"] = Public.YN.N.ToString();
                masterdr["TRX_DATE"] = IPEntities.GetSysDateTime();
                masterdr["TRX_USER_KEY"] = "Robot";
                masterdr["TRX_USER_SERIAL_KEY"] = 1;
                insertMasterDataTable.Rows.Add(masterdr);
                i++;
                foreach (var detail in data.GraudatedMasterAndDoctorateThesisDetailList)
                {
                    DataRow detaildr = insertDetailDataTable.NewRow();
                    detaildr["GraudatedThesisDetailKey"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    detaildr["GraudatedThesisDetailSerialKey"] = 1;
                    detaildr["GraudatedThesisMasterKey"] = masterdr["GraudatedThesisMasterKey"];
                    detaildr["DataType"] = detail.DataType;
                    detaildr["DataItem"] = detail.DataItem;
                    detaildr["Value"] = detail.Value;
                    insertDetailDataTable.Rows.Add(detaildr);
                    i++;
                }
            }
            string Error = string.Empty;
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertMasterDataTable);
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDetailDataTable);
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
            List<SirdGraudatedMasterAndDoctorateThesisMaster> requirementList = new List<SirdGraudatedMasterAndDoctorateThesisMaster>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdGraudatedMasterAndDoctorateThesisMaster objRequirement = new SirdGraudatedMasterAndDoctorateThesisMaster();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
                    {
                        objRequirement.Year = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId.ToString());
                        continue;
                    }
                    if (HeaderValue.Trim() == "學校名稱")
                    {
                        objRequirement.UniversityName = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學院名稱")
                    {
                        objRequirement.CollegeName = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學系代碼")
                    {
                        objRequirement.DepartmentId = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue.Trim() == "學系名稱")
                    {
                        objRequirement.DepartmentName = cellValue.ToString();
                        continue;
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        objRequirement.EduSystemId = Public.GetSchoolSystembyID(cellValue); ;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                    {
                        objRequirement.EduSystemId = Public.GetSchoolSystembyName(cellValue);
                        objRequirement.EdusystemName = cellValue;
                    }


                    if (HeaderValue.Trim() == "學籍分組")
                    {
                        objRequirement.Grouping = cellValue.ToString();
                        continue;
                    }

                    if (HeaderValue.Trim() == "畢業生總人數")
                    {
                        objRequirement.AddThesisDetail("GraudatedCount", "A", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "課程必修或畢業條件(A1)")
                    {
                        objRequirement.AddThesisDetail("AcademicResearchEthicsEducation", "A1", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "自主修讀(A2)")
                    {
                        objRequirement.AddThesisDetail("AcademicResearchEthicsEducation", "A2", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "無修讀(A3)")
                    {
                        objRequirement.AddThesisDetail("AcademicResearchEthicsEducation", "A3", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "修習比率(%)(B) =[(A1 + A2) / A] * 100 %")
                    {
                        objRequirement.AddThesisDetail("AcademicResearchEthicsEducation", "B", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "公開件數(C1)")
                    {
                        objRequirement.AddThesisDetail("Thesis", "C1", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "延後公開件數(C2)")
                    {
                        objRequirement.AddThesisDetail("Thesis", "C2", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "不公開件數(C3)")
                    {
                        objRequirement.AddThesisDetail("Thesis", "C3", cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "延後及不公開比率(%)(D) =[(C2 + C3) / A] * 100 %")
                    {
                        objRequirement.AddThesisDetail("Thesis", "D", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "符合各學位考試委員職級之教師或院士(E)")
                    {
                        objRequirement.AddThesisDetail("ExaminationCommittee", "E", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "有博士學位且學術有成就(F)")
                    {
                        objRequirement.AddThesisDetail("ExaminationCommittee", "F", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "屬稀少或特殊性考試委員(G)")
                    {
                        objRequirement.AddThesisDetail("ExaminationCommittee", "G", cellValue);
                        continue;
                    }

                    if (HeaderValue.Trim() == "遴聘稀少或特殊條件之考試委員人次比率(%)(H) =[G / (E + F + G)] * 100 %")
                    {
                        objRequirement.AddThesisDetail("ExaminationCommittee", "H", cellValue);
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
                string[] GraudatedCount = { "A"};
                string[] AcademicResearchEthicsEducation = {  "A1", "A2", "A3" };
                string[] Thesis = { "C1", "C2", "C3" };
                decimal GraudatedTotal, AcademicResearchEthicsEducationTotal, ThesisTotal;
                GraudatedTotal = objRequirement.GraudatedMasterAndDoctorateThesisDetailList.Where(a => GraudatedCount.Contains(a.DataItem)).FirstOrDefault().Value;
                AcademicResearchEthicsEducationTotal = objRequirement.GraudatedMasterAndDoctorateThesisDetailList.Where(x => AcademicResearchEthicsEducation.Contains(x.DataItem)).Sum(x => x.Value);
                ThesisTotal = objRequirement.GraudatedMasterAndDoctorateThesisDetailList.Where(x => Thesis.Contains(x.DataItem)).Sum(x => x.Value);
                if(GraudatedTotal!= AcademicResearchEthicsEducationTotal)
                {
                    Console.WriteLine($"學年度：{objRequirement.Year},學校代碼：{objRequirement.UniversityId},學校名稱：{objRequirement.UniversityName},單位代碼：{objRequirement.DepartmentId},單位名稱：{objRequirement.DepartmentName},學制代碼：{objRequirement.EduSystemId},學制班別：{objRequirement.EdusystemName},學籍分組：{objRequirement.Grouping},錯誤原因：{"A系列加總與畢業總人數不符"}");
                }
                if (GraudatedTotal != ThesisTotal)
                {
                    Console.WriteLine($"學年度：{objRequirement.Year},學校代碼：{objRequirement.UniversityId},學校名稱：{objRequirement.UniversityName},單位代碼：{objRequirement.DepartmentId},單位名稱：{objRequirement.DepartmentName},學制代碼：{objRequirement.EduSystemId},學制班別：{objRequirement.EdusystemName},學籍分組：{objRequirement.Grouping},錯誤原因：{"C系列加總與畢業總人數不符"}");
                }

            }
            Execute(requirementList);
            return true;
        }

        public DataTable MasterData()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("GraudatedThesisMasterKey");
            obj.Columns.Add("GraudatedThesisMasterSerialKey", typeof(int));
            obj.Columns.Add("Year");
            obj.Columns.Add("DataSource");
            obj.Columns.Add("UniversityKey");
            obj.Columns.Add("CollegeName");
            obj.Columns.Add("DepartmentId");
            obj.Columns.Add("DepartmentName");
            obj.Columns.Add("EduSystemId");
            obj.Columns.Add("Grouping");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public DataTable DetailData()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("GraudatedThesisDetailKey");
            obj.Columns.Add("GraudatedThesisDetailSerialKey", typeof(int));
            obj.Columns.Add("GraudatedThesisMasterKey");
            obj.Columns.Add("DataType");
            obj.Columns.Add("DataItem");
            obj.Columns.Add("Value", typeof(decimal));
            return obj;
        }
    }
}
