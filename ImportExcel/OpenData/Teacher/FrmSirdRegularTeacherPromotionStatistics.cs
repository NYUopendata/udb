using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Teacher;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmSirdRegularTeacherPromotionStatistics : BaseForm, InputDataAction<SirdRegularTeacherPromotionStatistics>
    {
        public string DataSource = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdRegularTeacherPromotionStatistics()
        {
            InitializeComponent();
        }

        public FrmSirdRegularTeacherPromotionStatistics(string strGet)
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
            List<SirdRegularTeacherPromotionStatistics> requirementList = new List<SirdRegularTeacherPromotionStatistics>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdRegularTeacherPromotionStatistics objRequirement = new SirdRegularTeacherPromotionStatistics();
                string PromoionType = string.Empty;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();

                    if (HeaderValue == "學年度")
                    {
                        objRequirement.Year = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId.ToString());
                    }
                    if (HeaderValue.Trim() == "是否為教育部全部授權自審學校")
                    {
                        switch (cellValue)
                        {
                            case "是":
                                objRequirement.MoeAuthorize = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.MoeAuthorize = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.MoeAuthorize = cellValue.ToString();
                                break;
                        }
                    }
                    //升等方式 申請升等人數  升等等級及人數
                    if (HeaderValue.Trim() == "升等方式")
                    {
                        //專門著作:AcademicWork
                        //教學實務(技術報告):Pedagogical
                        //學位論文(文憑送審):Thesis
                        //應用科技(技術報告):AppliedTech
                        //藝術作品(作品及成就):ArtWork
                        //體育成就(作品及成就):Sports

                        switch (cellValue)
                        {
                            case "專門著作":
                                PromoionType = "AcademicWork";
                                break;

                            case "專門著作(學術)":
                                PromoionType = "AcademicWork-Academic";
                                break;

                            case "專門著作(教學實踐研究)":
                                PromoionType = "AcademicWork-PedagogicalPractice";
                                break;

                            case "教學實踐研究(技術報告)":
                                PromoionType = "Pedagogical";
                                break;

                            case "學位論文(文憑送審)":
                                PromoionType = "Thesis";
                                break;

                            case "技術研發(技術報告)":
                                PromoionType = "AppliedTech";
                                break;

                            case "文藝創作展演(作品及成就)":
                                PromoionType = "ArtWork";
                                break;

                            case "體育競賽(作品及成就)":
                                PromoionType = "Sports";
                                break;
                        }
                        objRequirement.PromotionInfoList.Add(new PromotionInfo { Id = row.RowNum, PromotionType = PromoionType });
                    }

                    if (HeaderValue.Trim() == "申請升等人數")
                    {
                        objRequirement.PromotionInfoList.Where(x => x.Id.Equals(row.RowNum)).SingleOrDefault().PromotionStatus = "A";
                        objRequirement.PromotionInfoList.Where(x => x.Id.Equals(row.RowNum)).SingleOrDefault().Rank = "-";
                        objRequirement.PromotionInfoList.Where(x => x.Id.Equals(row.RowNum)).SingleOrDefault().Count = int.Parse(cellValue);
                        continue;
                    }
                    if (HeaderValue.Trim() == "升等教授人數")
                    {
                        objRequirement.PromotionInfoList.Add(new PromotionInfo { PromotionType = PromoionType, PromotionStatus = "B", Rank = "Prof.", Count = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "升等副教授人數")
                    {
                        objRequirement.PromotionInfoList.Add(new PromotionInfo { PromotionType = PromoionType, PromotionStatus = "B", Rank = "A.P.", Count = int.Parse(cellValue) });
                    }
                    if (HeaderValue.Trim() == "升等助理教授人數")
                    {
                        objRequirement.PromotionInfoList.Add(new PromotionInfo { PromotionType = PromoionType, PromotionStatus = "B", Rank = "Asst.Prof.", Count = int.Parse(cellValue) });
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdRegularTeacherPromotionStatistics> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            //dataList.ToList().ForEach(x => x.STATUS = "Normal");
            int dataRowCount = dataList.FirstOrDefault().PromotionInfoList.Count();
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var promotionInfo in data.PromotionInfoList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["TEACHER_PROMOTION_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["TEACHER_PROMOTION_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.Year;
                    dr["DATA_SOURCE"] = data.DataSource;
                    dr["UNIVERSITY_KEY"] = data.UniversityKey;
                    dr["MOE_AUTHORIZE"] = data.MoeAuthorize;
                    dr["PROMOTION_TYPE"] = promotionInfo.PromotionType;
                    dr["PROMOTION_STATUS"] = promotionInfo.PromotionStatus;
                    dr["RANK"] = promotionInfo.Rank;
                    dr["COUNT"] = promotionInfo.Count;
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
            obj.Columns.Add("TEACHER_PROMOTION_KEY");
            obj.Columns.Add("TEACHER_PROMOTION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("MOE_AUTHORIZE");
            obj.Columns.Add("PROMOTION_TYPE");
            obj.Columns.Add("PROMOTION_STATUS");
            obj.Columns.Add("RANK");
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