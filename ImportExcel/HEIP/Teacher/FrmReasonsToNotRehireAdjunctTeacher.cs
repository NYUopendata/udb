using HEIP.Web.Api;
using ImportExcel.ExternalInputModel;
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

namespace ImportExcel
{
    public partial class FrmReasonsToNotRehireAdjunctTeacher : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmReasonsToNotRehireAdjunctTeacher()
        {
            InitializeComponent();
        }


        public FrmReasonsToNotRehireAdjunctTeacher(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet, ref table);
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

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            
            
            //                  
            string[] headerList = {"僅規劃單1學期開課", "課程調整無開課需求"
                    , "兼任教師專業與課程不符","原開設課程改由專任教師授課"
                    ,"原開設課程改由其他兼任教師授課","轉任校內專任教師"
                    ,"轉任校內其他","無繼續任教意願"
                    ,"教學滿意度不佳"
                    ,"因學生選課人數未達開課標準"
                    ,"轉任其他學校(機關或組織)專任職務，致無法授課"
                    ,"兼任教師本職機關未同意授課"
                     ,"未能配合課程安排時間"
                     ,"兼任教師個人健康因素，致無法授課"
                     ,"兼任教師個人生涯規劃，致無法授課"
                     ,"經學校聘任程序審議後，未通過聘任"
                    ,"死亡","其他因素"};

                    

            int headerIndex = 5;
            List<ReasonsToNotRehireAdjunctTeacher> requirementList = new List<ReasonsToNotRehireAdjunctTeacher>();
            foreach (string header in headerList)
            {
                IEnumerator rows = ISheet.GetRowEnumerator();
                IRow iheaderRow = ISheet.GetRow(0);
                while (rows.MoveNext())
                {
                    //DataRow dr = dt.NewRow();
                    IRow row = (IRow)rows.Current;
                    if (row.RowNum.Equals(0))
                        continue;
                    if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                    #region Cell填值
                    ReasonsToNotRehireAdjunctTeacher objRequirement = new ReasonsToNotRehireAdjunctTeacher();
                    foreach (ICell cell in row.Cells)
                    {
                        if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                            break;
                        string cellValue = dataFormatter.FormatCellValue(cell);
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                            objRequirement.YEAR = cellValue.ToString();
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
                        {
                            switch (cellValue.ToString())
                            {
                                case "上":
                                    objRequirement.SEMESTER = "1";
                                    break;
                                case "下":
                                    objRequirement.SEMESTER = "2";
                                    break;
                                default:
                                    objRequirement.SEMESTER = cellValue.ToString();
                                    break;
                            }
                        }
                        if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                        {
                            objRequirement.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                            objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                        }
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "兼任教師類別")
                        {
                            switch (cellValue.ToString())
                            {
                                case "未具本職":
                                    objRequirement.QUALIFICATION = "N";
                                    break;
                                case "具本職":
                                    objRequirement.QUALIFICATION = "Y";
                                    break;
                                default:
                                    objRequirement.QUALIFICATION = cellValue.ToString();
                                    break;
                            }
                        }
                        if (cell.ColumnIndex == headerIndex && iheaderRow.GetCell(headerIndex).ToString().Trim() == header)
                        {
                            cellValue =dataFormatter.FormatCellValue(row.Cells[headerIndex]).ToString();
                            //僅規劃單1學期開課：OnlyPlanOneterm
                            //課程調整無開課需求：NoRequirementForTeaching
                            //兼任教師專業與課程不符：DoNotMatchTeacherSpecialty
                            //原開設課程改由專任教師授課：ChangeToRegularTeacher
                            //原開設課程改由其他兼任教師授課：ChangeToAdjunctTeacher
                            //轉任校內專任教師：OnTransferToTheRegular
                            //轉任校內其他職務：OnTransferToOtherJob
                            //無繼續任教意願：TeacherDemotivated
                            //教學滿意度不佳：LowLevelOfTeacherSatisfaction

                            //因學生選課人數未達開課標準:
                            //轉任其他學校(機關或組織)專任職務，致無法授課:
                            //兼任教師本職機關未同意授課:
                            //未能配合課程安排時間:
                            //兼任教師個人健康因素，致無法授課:
                            //兼任教師個人生涯規劃，致無法授課:
                            //經學校聘任程序審議後，未通過聘任:

                            //死亡：Death
                            //其他因素：Other
                            switch (header)
                            {
                                case "僅規劃單1學期開課":
                                    objRequirement.REASON = "OnlyPlanOneterm";
                                    break;
                                case "課程調整無開課需求":
                                    objRequirement.REASON = "NoRequirementForTeaching";
                                    break;
                                case "兼任教師專業與課程不符":
                                    objRequirement.REASON = "DoNotMatchTeacherSpecialty";
                                    break;
                                case "原開設課程改由專任教師授課":
                                    objRequirement.REASON = "ChangeToRegularTeacher";
                                    break;
                                case "原開設課程改由其他兼任教師授課":
                                    objRequirement.REASON = "ChangeToAdjunctTeacher";
                                    break;
                                case "轉任校內專任教師":
                                    objRequirement.REASON = "OnTransferToTheRegular";
                                    break;
                                case "轉任校內其他":
                                    objRequirement.REASON = "OnTransferToOtherJob";
                                    break;
                                case "無繼續任教意願":
                                    objRequirement.REASON = "TeacherDemotivated";
                                    break;
                                case "教學滿意度不佳":
                                    objRequirement.REASON = "LowLevelOfTeacherSatisfaction";
                                    break;
                                case "因學生選課人數未達開課標準":
                                    objRequirement.REASON = "Aquorum is not constituted";
                                    break;
                                case "轉任其他學校(機關或組織)專任職務，致無法授課":
                                    objRequirement.REASON = "On Transfer";
                                    break;
                                case "兼任教師本職機關未同意授課":
                                    objRequirement.REASON = "Without the consent";
                                    break;
                                case "未能配合課程安排時間":
                                    objRequirement.REASON = "Incoagulable";
                                    break;
                                case "兼任教師個人健康因素，致無法授課":
                                    objRequirement.REASON = "Health factors";
                                    break;
                                case "兼任教師個人生涯規劃，致無法授課":
                                    objRequirement.REASON = "The career planning";
                                    break;
                                case "經學校聘任程序審議後，未通過聘任":
                                    objRequirement.REASON = "Fail";
                                    break;
                                case "死亡":
                                    objRequirement.REASON = "Death";
                                    break;
                                case "其他因素":
                                    objRequirement.REASON = "Other";
                                    break;
                                default:
                                    objRequirement.REASON = cellValue;
                                    break;
                            }
                            
                            objRequirement.COUNT =int.Parse(cellValue.ToString());
                            break;
                        }   
                    }
                    #endregion

                    requirementList.Add(objRequirement);
                    continue;
                }
                headerIndex++;
            }
            SqlobjExecute(requirementList);
            return true;
        }

        public void SqlobjExecute(List<ReasonsToNotRehireAdjunctTeacher> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count());
            int i = 0;
            foreach (ReasonsToNotRehireAdjunctTeacher obj in requirementList)
            {
                string Sql = string.Format(@"
                    INSERT INTO SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER
                    (REASONS_TO_NOT_REHIRE_KEY
                    ,REASONS_TO_NOT_REHIRE_SERIAL_KEY
                    ,RPT_MST_KEY
                    ,UNIVERSITY_KEY
                    ,QUALIFICATION
                    ,REASON
                    ,COUNT
                    ,HAVE_DATA
                    ,ACTIVE
                    ,TRX_DATE
                    ,TRX_USER_KEY
                    ,TRX_USER_SERIAL_KEY)
                    VALUES
                    ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')"
            , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1
            , obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.QUALIFICATION, obj.REASON, obj.COUNT, "Y"
            , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
                i++;
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            return obj;
        }
    }
}
