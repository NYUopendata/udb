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
    public partial class FrmSirdInternationalUniversityCollaboration : BaseForm, InputDataAction<SirdInternationalUniversityCollaboration>
    {
        public string DataSource = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdInternationalUniversityCollaboration()
        {
            InitializeComponent();
        }

        public FrmSirdInternationalUniversityCollaboration(string strGet)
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
            List<SirdInternationalUniversityCollaboration> requirementList = new List<SirdInternationalUniversityCollaboration>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdInternationalUniversityCollaboration objRequirement = new SirdInternationalUniversityCollaboration();
                string PromoionType = string.Empty;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    //學年度 學校代碼   學校名稱 學校財團法人名稱    類別 性別  姓名 本屆屆數    本屆任期起日 本屆任期迄日

                    if (HeaderValue == "學年度")
                    {
                        objRequirement.Year = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId.ToString());
                    }
                    if (HeaderValue == "合作國別(地區)代碼")
                    {
                        objRequirement.NationId = cellValue.ToString();
                    }

                    //建立姊妹校數：PartnerUiveristy
                    //建立跨國學位合作：JointDualDegree
                    //學術合作交流計畫：AcademicExchange

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("與國外及兩岸大學建立姊妹校數"))
                    {
                        objRequirement.CollaborationItemList.Add(new CollaborationItem { Item = "PartnerUiveristy", NT = "-", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("建立跨國學位合作(雙聯學制)學校數"))
                    {
                        objRequirement.CollaborationItemList.Add(new CollaborationItem { Item = "JointDualDegree", NT = "-", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("與國外及兩岸學校進行學術合作交流計畫件數"))
                    {
                        objRequirement.CollaborationItemList.Add(new CollaborationItem { Item = "AcademicExchange", Count = int.Parse(cellValue) });
                        continue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("與國外及兩岸學校進行學術合作交流計畫金額"))
                    {
                        objRequirement.CollaborationItemList.Where(x => x.Item.Equals("AcademicExchange")).SingleOrDefault().NT = cellValue;
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdInternationalUniversityCollaboration> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            int dataRowCount = dataList.FirstOrDefault().CollaborationItemList.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION	";
            foreach (var data in dataList)
            {
                foreach (var item in data.CollaborationItemList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["COLLABORATION_KEY"] = key[i];
                    dr["COLLABORATION_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["NATION_ID"] = data.NationId;
                    dr["COLLABORATION_ITEM"] = item.Item;
                    dr["COUNT"] = item.Count;
                    dr["NT"] = item.NT;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
            }
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("COLLABORATION_KEY");
            obj.Columns.Add("COLLABORATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("NATION_ID");
            obj.Columns.Add("COLLABORATION_ITEM");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("NT");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}