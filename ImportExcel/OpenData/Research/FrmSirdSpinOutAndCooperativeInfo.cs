using ImportExcel.Base;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.AggregateModel;
using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Commands;
using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Repository;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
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
    public partial class FrmSirdSpinOutAndCooperativeInfo : FrmImportBaseForm<CreateSpinOutAndCooperativeCommand>
    {
        public Dictionary<string, string> DynamicArgList;

        public FrmSirdSpinOutAndCooperativeInfo()
        {
            Columns = new Dictionary<string, Func<string, ValueObject>>()
            {
                {"年度",ToYear},
                {"學校代碼",ToUniversity},
                {"衍生企業數",ToCount},
                {"衍生企業資本額組成之學校資源投入總金額",ToCurrency},
                {"衍生企業回饋學校之總金額",ToCurrency},
                {"合作企業新事業部門總數",ToCount},
                {"合作企業新事業部門回饋學校之總金額",ToCurrency},
                {"專任教師兼職",ToCount},
                {"專任教師借調",ToCount},
                {"在學學生",ToCount},
                {"畢業學生",ToCount},
            };
            InitializeComponent();
        }

        public FrmSirdSpinOutAndCooperativeInfo(string strGet)
        {
            InitializeComponent();
        }

        public override void Execute(IEnumerable<CreateSpinOutAndCooperativeCommand> commands)
        {
            var date = IPEntities.GetSysDateTime();
            var report = SirdSpinOutAndCooperativeReport.CreateNew(base.DataSource, date);
            foreach (var command in commands)
            {
                var entityHandle = new CreateSpinOutAndCooperativeCommandHandler(_universityQuery);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertCommand = new BatchInsertSpinOutAndCooperativeCommand(report);
            var repository = new SpinOutAndCooperativeRepository(Agent_Conn.ActiveucClient);
            var handler = new BatchInsertSpinOutAndCooperativeCommandHandler(repository);
            handler.Handle(batchInsertCommand);
        }

        public ValueObject ToYear(string value)
                => AcademicYear.FromValue(value);

        public ValueObject ToUniversity(string value)
           => UniversityInfo.FromString(value, _universityQuery);

        public ValueObject ToCount(string value)
            => Count.Parse(value);

        public ValueObject ToCurrency(string value)
            => Currency.Parse(value);
    }
}