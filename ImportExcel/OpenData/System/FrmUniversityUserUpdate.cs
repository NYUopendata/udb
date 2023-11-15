using ImportExcel.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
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
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData.SystemSetting
{
    public partial class FrmUniversityUserUpdate : BaseForm, InputDataAction<SysUserViewModel>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmUniversityUserUpdate()
        {
            InitializeComponent();
        }

        public FrmUniversityUserUpdate(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<SysUserViewModel> dataList)
        {
            SysUserService userServier = new SysUserService();
            SysSequenceService Seq = new SysSequenceService();
            foreach (var user in dataList)
            {
                bool isDifferent = false;
                SysUserViewModel selectedUser = userServier.GetAll(x => x.ORGAN_ID.Equals(user.ORGAN_ID)).FirstOrDefault();
                if (selectedUser.USER_ID != user.USER_ID) isDifferent = true;
                if (selectedUser.E_MAIL != user.E_MAIL) isDifferent = true;
                if (selectedUser.TELEPHONE != user.TELEPHONE) isDifferent = true;
                if (selectedUser.EXTENSION != user.EXTENSION) isDifferent = true;
                if (isDifferent)
                {
                    selectedUser.USER_SERIAL_KEY = selectedUser.USER_SERIAL_KEY + 1;
                    selectedUser.USER_ID = user.USER_ID;
                    selectedUser.TELEPHONE = user.TELEPHONE;
                    selectedUser.EXTENSION = user.EXTENSION;
                    selectedUser.E_MAIL = user.E_MAIL;
                    selectedUser.LOCAL_HOST_IP = FrmRptQueryImport.GetLocalIPAddress();
                    selectedUser.TRX_DATE = Seq.GetSysDateTime();
                    selectedUser.TRX_USER_KEY = "Robot";
                    selectedUser.TRX_USER_SERIAL_KEY = 1;
                    selectedUser.TRX_MODE = "Modify";
                    selectedUser.LOCAL_HOST_IP = FrmRptQueryImport.GetLocalIPAddress(); ;
                    selectedUser.LOCAL_HOST_NAME = Dns.GetHostName();
                    userServier.Update(selectedUser);
                    Console.WriteLine($"學校代碼：{user.ORGAN_ID}；學校名稱：{user.ORGAN_NAME}；帳號{user.USER_ID}；聯絡電話{user.TELEPHONE}；分機：{user.EXTENSION}；電子信箱：{user.E_MAIL}");
                }
            }
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            if (FileName.Contains("學生人數"))
                StudentStatus = "Normal";
            if (FileName.Contains("畢業生"))
                StudentStatus = "Graduate";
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
            List<SysUserViewModel> requirementList = new List<SysUserViewModel>();
            Stopwatch s = new Stopwatch();
            s.Start();//開始計時
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SysUserViewModel objRequirement = new SysUserViewModel();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學校代碼")
                    {
                        objRequirement.ORGAN_ID = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue == "帳號")
                    {
                        objRequirement.USER_ID = cellValue.ToString();
                        continue;
                    }
                    if (HeaderValue == "電話")
                    {
                        PhoneNumber phone = new PhoneNumber();
                        if (cellValue.Contains("#"))
                            phone = SplitPhoneToArray(cellValue.ToString(), '#');
                        else if (cellValue.Contains("轉"))
                            phone = SplitPhoneToArray(cellValue.ToString(), '轉');
                        else
                            phone = SplitPhoneToArray(cellValue.ToString() + " ", ' ');
                        objRequirement.TELEPHONE = phone.Phone;
                        objRequirement.EXTENSION = phone.Extension;

                        continue;
                    }
                    if (HeaderValue == "電子信箱")
                    {
                        objRequirement.E_MAIL = cellValue.ToString();
                        continue;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            s.Stop();//停止計時
            Console.WriteLine("耗時共: " + (s.ElapsedMilliseconds).ToString() + "毫秒");
            Execute(requirementList);
            return true;
        }

        private struct PhoneNumber
        {
            public string Phone { get; private set; }
            public string Extension { get; private set; }

            internal PhoneNumber(string phone, string extension)
            {
                Phone = phone;
                Extension = extension;
            }

            public static PhoneNumber FromValue(string phone, string extension) => new PhoneNumber(phone, extension);
        }

        private PhoneNumber SplitPhoneToArray(string value, char separate)
        {
            string[] phonelegths = value.ToString().Split(separate);
            return PhoneNumber.FromValue(phonelegths[0].ToString(), phonelegths[1]?.ToString().Trim());
        }
    }
}