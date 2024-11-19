using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.Commands;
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
    public partial class FrmPrivateUniversityBackPay : FrmImportBaseForm<CreatePrivateUniversityBackPayCommand>
    {
        public override void Execute(IEnumerable<CreatePrivateUniversityBackPayCommand> commands)
        {
            var report = PrivateUniversityBackPayReport.CreateNew(base.dataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreatePrivateUniversityBackPayCommandHandler(_universityQuery);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertPrivateUniversityBackPayCommand(report);
            var handler = new BatchInsertPrivateUniversityBackPayCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
