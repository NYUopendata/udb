using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.Command;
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

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmPartTimeTeacherRecruitment : FrmImportBaseForm<CreatePartTimeTeacherRecruitmentCommand>
    {
        public FrmPartTimeTeacherRecruitment()
        {
            
        }
        public override void Execute(IEnumerable<CreatePartTimeTeacherRecruitmentCommand> commands)
        {
            var report = new PartTimeTeacherRecruitmentReport(base.dataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreatePartTimeTeacherRecruitmentCommandHandler(_universityQuery);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertPartTimeTeacherRecruitmentCommand(report);
            var handler = new BatchInsertPartTimeTeacherRecruitmentCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
