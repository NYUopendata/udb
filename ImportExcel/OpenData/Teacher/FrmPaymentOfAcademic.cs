using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.AgreegateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Commands;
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
    public partial class FrmPaymentOfAcademic : FrmImportBaseForm<CreatePaymentOfAcademicResearchCommand>
    {
        public override void Execute(IEnumerable<CreatePaymentOfAcademicResearchCommand> commands)
        {
            var report = PaymentOfAcademicResearchReport.CreateNew(base.DataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreatePaymentOfAcademicResearchCommandHandler(_universityQuery,_period);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertPaymentOfAcademicResearchCommand(report);
            var handler = new BatchInsertPaymentOfAcademicResearchCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
