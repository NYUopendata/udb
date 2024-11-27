using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHoursGreaterThanRules.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHoursGreaterThanRules.Command;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmRegularTeacherTeachingHoursGreaterThanRules : FrmImportBaseForm<CreateRegularTeacherTeachingHoursGreaterThanRulesCommand>
    {
        public FrmRegularTeacherTeachingHoursGreaterThanRules(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence) : base(periodQueryService, universityQueryService, sysSequence)
        {

        }
        public override void Execute(IEnumerable<CreateRegularTeacherTeachingHoursGreaterThanRulesCommand> commands)
        {
            var report = RegularTeacherTeachingHoursGreaterThanRulesReport.CreateNew(base.dataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateRegularTeacherTeachingHoursGreaterThanRulesCommandHandler(_universityQuery, _period);
                var row = entityHandle.Handle(command);
                if(row !=null)
                    report.AddDataRow(row);
            }
            var batchInsertCommand = new BatchInsertRegularTeacherTeachingHoursGreaterThanRulesCommand(report);
            var handler = new BatchInsertRegularTeacherTeachingHoursGreaterThanRulesCommandCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertCommand);
        }
    }
}
