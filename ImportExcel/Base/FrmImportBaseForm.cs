using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ImportExcel.Interface;
using ImportExcel.Kernal;
using ImportExcel.OpenData.Financial;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Shared.Services;
using ImportExcel.Queries;
using ImportExcel.Registry;
using IP_Web.Domain.System;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.Interface;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Unity;

namespace ImportExcel.Base
{
    public partial class FrmImportBaseForm<TImportEntity> : Form, InputDataAction<TImportEntity>
        where TImportEntity : class, new()
    {
        public string strAuto = "";
        private string YearType;
        protected string FileName;
        protected string dataSource;
        protected IReadOnlyList<string> HeaderNames { get; private set; }
        protected ISheet _sheet;
        protected TImportEntity _entity;
        protected XSSFWorkbook workbook;
        protected Dictionary<string, Func<string, ValueObject>> Columns;
        protected IUniversityQueryService _universityQuery;
        protected IPeriodQueryService _period;
        protected IEduSystemQueryService _edu;
        protected ISysSequenceService _sysSequence;
        protected IExcelToCommandParser _commandParser;
        public FrmImportBaseForm()
        {
            _universityQuery = UnityConfig.Container.Resolve<IUniversityQueryService>();;
            _period = UnityConfig.Container.Resolve<IPeriodQueryService>(); ;
            _sysSequence = UnityConfig.Container.Resolve<ISysSequenceService>();
            _edu = new EduSystemQuerySerivce();
            _commandParser = new ExcelToCommandParserService();
            InitializeComponent();
        }

        protected FrmImportBaseForm(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence)
        {
            _universityQuery = universityQueryService;
            _period = periodQueryService;
            _edu = new EduSystemQuerySerivce();
            _sysSequence = sysSequence;
            _commandParser = new ExcelToCommandParserService();
            InitializeComponent();
        }

        public FrmImportBaseForm(string strMode)
        {
            InitializeComponent();
            strAuto = strMode;
        }

        public virtual bool Check()
        {
            return true;
        }

        public virtual void Execute(IEnumerable<TImportEntity> commands)
        {
            throw new NotImplementedException();
        }

        public bool Initial()
        {
            dataSource = DataSource.FromString(FileName).Id;
            YearType = FinancialMethod.GetYearType(FileName);
            if (string.IsNullOrEmpty(dataSource))
                dataSource = "MOE";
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
                    _sheet = workbook.GetSheetAt(i);

                    if (_sheet == null)
                        continue;
                    try
                    {
                        Initial();
                        StudentImport(_sheet);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                workbook = null;
                _sheet = null;
            }
            return true;
        }

        public virtual ValueObject Read(int index, string header, string cell)
        {
            if (Columns.ContainsKey(header))
                return Columns[header](cell);
            return null;
        }

        public virtual bool StudentImport(ISheet sheet)
        {
            List<ValueObject> cols = new List<ValueObject>();
            List<TImportEntity> entities = new List<TImportEntity>();
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = sheet.GetRow(0);
            var headers = iheaderRow.Cells.Select(x => dataFormatter.FormatCellValue(x)).ToArray();
            HeaderNames = headers;
            IEnumerator rows = sheet.GetRowEnumerator();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                var values = row.Cells.Select(x => dataFormatter.FormatCellValue(x)).ToArray();
                var command = _commandParser.Parse<TImportEntity>(values, headers, true);
                entities.Add(command);

                #endregion Cell填值
            }
            Execute(entities);
            return true;
        }
    }
}
