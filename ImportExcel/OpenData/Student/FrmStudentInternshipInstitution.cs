using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Command;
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
    public partial class FrmStudentInternshipInstitution : FrmImportBaseForm<CreateStudentInternshipInstitutionCommand>
    {
        public override void Execute(IEnumerable<CreateStudentInternshipInstitutionCommand> commands)
        {
            var report = new StudentInternshipInstitutionReport(base.dataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateStudentInternshipInstitutionCommandHandler(_universityQuery, _edu);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertStudentInternshipInstitutionCommand(report);
            var handler = new BatchInsertStudentInternshipInstitutionCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
