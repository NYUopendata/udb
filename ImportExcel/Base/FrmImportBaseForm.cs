using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImportExcel.Interface;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace ImportExcel.Base
{
    public partial class FrmImportBaseForm<TImportEntity> : Form, InputDataAction<TImportEntity>
    {
        private string YearType;
        private string FileName;
        private string DataSource;
        private ISheet Sheet;
        private XSSFWorkbook workbook;

        public FrmImportBaseForm()
        {
            InitializeComponent();
        }

        public virtual bool Check()
        {
            return true;
        }

        public virtual void Execute(IEnumerable<TImportEntity> dataList)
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
            if (FileName.Contains("會計處"))
                DataSource = "ACCOUNTING";
            if (FileName.Contains("公校"))
                YearType = "FY";
            if (FileName.Contains("私校"))
                YearType = "SY";
            return true;
        }

        public virtual bool ProcessSummary()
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
                FileName = openFileDialog.FileName;
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    Sheet = workbook.GetSheetAt(i);

                    if (Sheet == null)
                        continue;
                    try
                    {
                        Initial();
                        StudentImport(Sheet);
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

        public virtual bool StudentImport(ISheet Sheet)
        {
            throw new NotImplementedException();
        }
    }
}