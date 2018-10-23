using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using System.IO;
using NPOI.SS.UserModel;

namespace ImportExcel
{
    public partial class FrmQuery1 : BaseForm, ImportAction
    {
        public event EventHandler DBUpdate;

        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        string universityid, depid, detid;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet Sheet;
        public FrmQuery1()
        {
            InitializeComponent();
        }
        public FrmQuery1(string strGet)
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
                   Sheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (Sheet == null)
                        continue;
                    try
                    {
                        StudentImport(Sheet, ref table);
                    }
                    catch (Exception ex)
                    {
                    }
                }


                workbook = null;
                Sheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            string ColType = string.Empty;
            string ColName = string.Empty;
            string strYear = string.Empty;
           
            foreach (string a in DynamicArgList.Keys)
            {
                ColName = a;
                ColType = DynamicArgList[a].ToString();
            }
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
                if (crow == null)
                    continue;
                bool Insert = true;
                
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "系統定義學校PK")
                        {
                            universityid = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            depid = crow.GetCell(j).ToString();
                           
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                        {
                            detid = crow.GetCell(j).ToString();

                        }
                    }
                }
                string err=string.Empty ;
                string Sql = string.Format(@"DELETE FROM SYS_B_DEP_DET
WHERE DEP_DET_KEY IN (
SELECT DD.DEP_DET_KEY
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_ID =C.UNIVERSITY_ID 
INNER JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY=CG.COLLEGE_KEY
INNER JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY =D.DEPARTMENT_KEY
INNER JOIN SYS_B_DEP_DET DD ON D.DEPARTMENT_KEY=DD.DEPARTMENT_KEY
INNER JOIN SYS_SYSTEM_DET SD ON DD.DEP_DET_ID=SD.SYSTEM_DET_KEY
WHERE U.UNIVERSITY_ID='{0}' AND D.DEPARTMENT_ID='{1}' AND SD.SCHOOL_SYSTEM='{2}')",universityid,depid,detid);
                Agent_Conn.ActiveucClient.SQLExec(Sql, 1, out err);
            }
            return true;
        }

        public void SqlExecute(DataTable data)
        {
           
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            return obj;
        }

        private void FrmQuery1_Load(object sender, EventArgs e)
        {
            if (strAuto != "Y") return;
            try
            {
                ProcessSummary();
            }
            catch (Exception ex)
            {
            }
        }
    }
}
