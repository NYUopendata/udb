using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Command;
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
    public partial class FrmWorkingAfterRetirement : FrmImportBaseForm<CreateWorkingAfterRetirementCommand>
    {
        public override void Execute(IEnumerable<CreateWorkingAfterRetirementCommand> commands)
        {
            var report = new WorkingAfterRetirementReport(base.DataSource, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateWorkingAfterRetirementCommandHandler(_universityQuery);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertWorkingAfterRetirementCommand(report);
            var handler = new BatchInsertWorkingAfterRetirementCommandHandler(Agent_Conn.ActiveucClient);
            handler.Handle(batchInsertcommand);
        }
    }
}
