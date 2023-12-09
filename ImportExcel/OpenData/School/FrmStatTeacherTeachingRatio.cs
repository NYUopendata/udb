using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.AggregateModel;
using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Commands;
using ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Command;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData.School
{
    public partial class FrmStatTeacherTeachingRatio : FrmImportBaseForm<CreateTeacherTeachingRatioCommand>
    {
        public override void Execute(IEnumerable<CreateTeacherTeachingRatioCommand> commands)
        {
            var report = new TeacherTeachingRatioReport(base.DataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateTeacherTeachingRatioCommandHandler(_universityQuery, _period);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertCommand = new BatchInsertTeacherTeachingRatioCommand(report);
            var handler = new BatchInsertTeacherTeachingRatioCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertCommand);
        }
    }
}