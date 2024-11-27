using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.Command;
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
    public partial class FrmRegularTeacherReducingTeachingHours : FrmImportBaseForm<CreateRegularTeacherReducingTeachingHoursCommand>
    {
        public FrmRegularTeacherReducingTeachingHours(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence) : base(periodQueryService, universityQueryService, sysSequence)
        {

        }
        public override void Execute(IEnumerable<CreateRegularTeacherReducingTeachingHoursCommand> commands)
        {
            var report = RegularTeacherReducingTeachingHoursReport.CreateNew(base.dataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateRegularTeacherReducingTeachingHoursCommandHandler(_universityQuery,_period);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertRegularTeacherReducingTeachingHoursCommand(report);
            var handler = new BatchInsertRegularTeacherReducingTeachingHoursCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
