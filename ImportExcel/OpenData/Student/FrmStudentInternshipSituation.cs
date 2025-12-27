using ImportExcel.Base;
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

namespace ImportExcel.OpenData.Student
{
    public partial class FrmStudentInternshipSituation : FrmImportBaseForm<CreateStudentInternshipSituationCommand>
    {
        public override void Execute(IEnumerable<CreateStudentInternshipSituationCommand> commands)
        {
            var report = new StudentInternshipSituationReport(base.dataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateStudentInternshipSituationCommandHandler(_universityQuery, _edu);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertStudentInternshipSituationCommand(report);
            var handler = new BatchInsertStudentInternshipSituationCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
