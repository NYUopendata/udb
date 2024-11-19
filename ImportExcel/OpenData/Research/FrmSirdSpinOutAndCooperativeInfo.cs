using ImportExcel.Base;
using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.AggregateModel;
using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Commands;
using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Repository;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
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

        public FrmSirdSpinOutAndCooperativeInfo(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence):base(periodQueryService,universityQueryService,sysSequence)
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
            var report = SirdSpinOutAndCooperativeReport.CreateNew(base.dataSource, date);
            foreach (var command in commands)
            {
                var entityHandle = new CreateSpinOutAndCooperativeCommandHandler(_universityQuery);
                report.AddDataRow(entityHandle.Handle(command));
            }
            FillInWithZero(report);
            var batchInsertCommand = new BatchInsertSpinOutAndCooperativeCommand(report);
            var repository = new SpinOutAndCooperativeRepository(Agent_Conn.ActiveucClient);
            var handler = new BatchInsertSpinOutAndCooperativeCommandHandler(repository);
            handler.Handle(batchInsertCommand);
        }

        public void FillInWithZero(SirdSpinOutAndCooperativeReport report)
        {
            var universityType = report.DataSource.Value == "HEDB" ? "高教" : "技職";
            var universities = _universityQuery.UniversityList;
            if (universityType == "技職")
                universities = universities.Where(x => x.EducationSystem == "技專校院");
            else
                universities = universities.Where(x => x.EducationSystem != "技專校院");
            foreach (var university in universities)
            {
                var exist = report.Rows.Any(x => x.University.Id == university.UniversityId);
                if (!exist)
                {
                    var command = new CreateSpinOutAndCooperativeCommand()
                    {
                        UniversityId = university.UniversityId,
                        UniversityName = university.UniversityName,
                        Year = "112",
                        Count = "0",
                        Investment = base.FileName.Contains("衍生企業") ? "0" : "",
                        FeedbackFund = "0",
                        PartTime = "0",
                        Secondment = "0",
                        Undergraduate = "0",
                        Graduate = "0",
                    };
                    var entityHandle = new CreateSpinOutAndCooperativeCommandHandler(_universityQuery);
                    report.AddDataRow(entityHandle.Handle(command));
                }
            }
        }

        public ValueObject ToYear(string value)
                => AcademicYear.FromValue(value);

        public ValueObject ToUniversity(string value)
           => UniversityInfo.FromString(value, _universityQuery);

        public ValueObject ToCount(string value)
            => Count.FromString(value);

        public ValueObject ToCurrency(string value)
            => Currency.Parse(value);
    }
}