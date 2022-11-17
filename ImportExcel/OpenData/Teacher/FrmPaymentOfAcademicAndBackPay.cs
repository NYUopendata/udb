using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearchAndBackPay.AgreegateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearchAndBackPay.Commands;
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
    public partial class FrmPaymentOfAcademicAndBackPay : FrmImportBaseForm<CreatePaymentOfAcademicResearchAndBackPayCommand>
    {
        public override void Execute(IEnumerable<CreatePaymentOfAcademicResearchAndBackPayCommand> commands)
        {
            var report = PaymentOfAcademicResearchAndBackPayReport.CreateNew(base.DataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreatePaymentOfAcademicResearchAndBackPayCommandHandler(_universityQuery);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertPaymentOfAcademicResearchAndBackPayCommand(report);
            var handler = new BatchInsertPaymentOfAcademicResearchAndBackPayCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
