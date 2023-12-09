using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Command;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.Command;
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
    public partial class FrmStatTeacherSerialNumber : FrmImportBaseForm<CreateTeacherSerialNumberCommand>
    {
        public override void Execute(IEnumerable<CreateTeacherSerialNumberCommand> commands)
        {
            var report = new StatTeacherSerialNumberReport(base.DataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateTeacherSerialNumberCommandHandler();
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertStatTeacherSerialNumberCommand(report);
            var handler = new BatchInsertStatTeacherSerialNumberCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}