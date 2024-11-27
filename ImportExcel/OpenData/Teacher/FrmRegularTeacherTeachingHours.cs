using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.Command;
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
    public partial class FrmRegularTeacherTeachingHours : FrmImportBaseForm<CreateRegularTeacherTeachingHoursCommand>
    {
        public FrmRegularTeacherTeachingHours(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence) : base(periodQueryService, universityQueryService, sysSequence)
        {

        }
        public override void Execute(IEnumerable<CreateRegularTeacherTeachingHoursCommand> commands)
        {
            var report = RegularTeacherTeachingHoursReport.CreateNew(base.dataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateRegularTeacherTeachingHoursCommandHandler(_universityQuery, _period);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertRegularTeacherTeachingHoursCommand(report);
            var handler = new BatchInsertRegularTeacherTeachingHoursCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
