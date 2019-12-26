using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Teacher;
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

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmSirdUniversityUnqualifiedAcadDirector : BaseForm, InputDataAction<SirdUniversityUnqualifiedAcadDirector>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdUniversityUnqualifiedAcadDirector()
        {
            InitializeComponent();
        }

        public FrmSirdUniversityUnqualifiedAcadDirector(string strGet)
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
            if (FileName.Contains("教育部"))
                DataSource = "MOE";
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
            List<SirdUniversityUnqualifiedAcadDirector> requirementList = new List<SirdUniversityUnqualifiedAcadDirector>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdUniversityUnqualifiedAcadDirector objRequirement = new SirdUniversityUnqualifiedAcadDirector();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("單位主管類別"))
                    {
                        switch (cellValue)
                        {
                            case "學術(學院)主管":
                                objRequirement.ManagerType = "Col";
                                break;

                            case "學術(系、所、學位學程)主管":
                                objRequirement.ManagerType = "Dept";
                                break;

                            case "學術(科)主管":
                                objRequirement.ManagerType = "Div";
                                break;

                            default:
                                break;
                        }
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("單位名稱"))
                        objRequirement.Organize = cellValue;

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("備註"))
                        objRequirement.Comment = cellValue;
                }

                #endregion Cell填值

                if (requirementList.Any(x => x.UniversityKey.Equals(objRequirement.UniversityKey) && x.Organize.Equals(objRequirement.Organize)))
                    Console.WriteLine($"學校代碼：{objRequirement.UniversityId }；學校名稱：{objRequirement.UniversityName}；單位名稱{objRequirement.Organize}");
                else
                    requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdUniversityUnqualifiedAcadDirector> dataList)
        {
            DataSource = "MOE";
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_UNQUALIFIED_ACAD_DIRECTOR";
            int i = 0;
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["UNQUALIFIED_DIRECTOR_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["UNQUALIFIED_DIRECTOR_SERIAL_KEY"] = 1;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["YEAR"] = data.Year;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["UNIT_NAME"] = data.Organize;
                dr["MANAGER_TYPE"] = data.ManagerType;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                dr["COMMENT"] = data.Comment;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("UNQUALIFIED_DIRECTOR_KEY");
            obj.Columns.Add("UNQUALIFIED_DIRECTOR_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIT_NAME");
            obj.Columns.Add("MANAGER_TYPE");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("COMMENT");
            return obj;
        }
    }
}