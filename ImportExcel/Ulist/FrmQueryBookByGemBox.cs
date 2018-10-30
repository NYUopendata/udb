using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace ImportExcel.Ulist
{
    public partial class FrmQueryBookByGemBox : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string universityid, depid, detid;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmQueryBookByGemBox()
        {
            InitializeComponent();
        }

        public FrmQueryBookByGemBox(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }

        public bool ProcessSummary()
        {
            SaveFileDialog sf = new SaveFileDialog
            {
                DefaultExt = "docx",
                Filter = "Word Documents|*.docx|Excel Worksheets|*.xls|PowerPoint Presentations|*.ppt|Office Files|*.doc;*.xls;*.ppt|All Files|*.*",
                AddExtension = true,
                RestoreDirectory = true,
                SupportMultiDottedExtensions = true,
                OverwritePrompt = true
            };//使用存檔的對話框
            sf.AddExtension = true;
            sf.Title = "另存新檔";
            sf.InitialDirectory = @"C:/";
            object start = 0, end = 0;
            GemBoxDocument document = new GemBoxDocument();
            ////123
            if (document == null)//若無office程式則無法使用
                MessageBox.Show("無法建立word檔案!!");
            else
            {
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    string path = sf.FileName;
                    Stopwatch s = new Stopwatch();
                    //開始計時
                    s.Start();
                    document.ExportUlistBook(path);
                    ////停止計時
                    s.Stop();
                    var e = string.Format("GenerateTable It takes {0}", s.Elapsed.ToString());
                    Trace.WriteLine(e);
                    s.Reset();
                }
                sf.Dispose();//釋放
                sf = null;
            }
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }
    }
}