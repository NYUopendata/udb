using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.School;
using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.AggregateModel;
using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Commands;
using ImportExcel.Specifications;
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
            var report = new TeacherTeachingRatioReport(base.dataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateTeacherTeachingRatioCommandHandler(_universityQuery, _period);
                var inactiveUniversity = new InactiveSchoolSpecification<CreateTeacherTeachingRatioCommand>(_universityQuery, x=>x.UniversityId);
                if (inactiveUniversity.IsSatisfiedBy(command))
                    report.AddDataRow(entityHandle.Handle(command)); ;
                
            }
            var batchInsertCommand = new BatchInsertTeacherTeachingRatioCommand(report);
            var handler = new BatchInsertTeacherTeachingRatioCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertCommand);
        }
    }
}