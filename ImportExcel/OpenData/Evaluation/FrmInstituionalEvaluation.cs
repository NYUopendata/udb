using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.AggregateModel;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData.Evaluation
{
    public partial class FrmInstituionalEvaluation : FrmImportBaseForm<CreateInstituionalEvaluationCommand>
    {
        public FrmInstituionalEvaluation(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence) : base(periodQueryService, universityQueryService, sysSequence)
        {

        }

        public override void Execute(IEnumerable<CreateInstituionalEvaluationCommand> commands)
        {
            var report = new InstituionalEvaluationReport(base.FileName, IPEntities.GetSysDateTime());
            foreach (var command in commands)
            {
                var entityHandle = new CreateInstituionalEvaluationCommandHandler(_universityQuery);
                report.AddDataRow(entityHandle.Handle(command));
            }
            var batchInsertcommand = new BatchInsertInstituionalEvaluationCommand(report);
            var handler = new BatchInsertInstituionalEvaluationCommandHandler(Agent_Conn.ActiveucClient, _sysSequence);
            handler.Handle(batchInsertcommand);
        }
    }
}
