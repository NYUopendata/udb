using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Student.StudbStudentStatistics;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ImportExcel.OpenData.Student
{
    public partial class FrmStudbStudentStatistics : FrmImportBaseForm<CreateStudbStudentStatisticsCommand>
    {
        public FrmStudbStudentStatistics(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence) : base(periodQueryService, universityQueryService, sysSequence)
        {
            InitializeComponent();
        }

        public FrmStudbStudentStatistics()
        {
            InitializeComponent();
        }

        public override void Execute(IEnumerable<CreateStudbStudentStatisticsCommand> commands)
        {
            var report = new StudbStudentStatisticsReport(dataSource, IPEntities.GetSysDateTime());
            var createHandler = new CreateStudbStudentStatisticsCommandHandler(_universityQuery);
            foreach (var command in commands)
            {
                report.AddDataRow(createHandler.Handle(command));
            }

            var batchHandler = new BatchInsertStudbStudentStatisticsCommandHandler(Agent_Conn.ActiveucClient, _sysSequence);
            var batchCommand = new BatchInsertStudbStudentStatisticsCommand(report);
            batchHandler.Handle(batchCommand);
        }
    }
}