using ImportExcel.Base;
using ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation.Commands;
using ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation.Dto;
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
    public partial class FrmInstituionalEvaluation : FrmImportBaseForm<InstituionalEvaluationDto>
    {
        public FrmInstituionalEvaluation(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence) : base(periodQueryService, universityQueryService, sysSequence)
        {

        }

        public override void Execute(IEnumerable<InstituionalEvaluationDto> commands)
        {
            var handler = new ImportInstituionalEvaluationsHandler(
                _universityQuery,
                _sysSequence,
                Agent_Conn.ActiveucClient,
                new InstituionalEvaluationImportSpecification());

            var command = new ImportInstituionalEvaluationsCommand(
                commands, base.FileName, IPEntities.GetSysDateTime());
            handler.Handle(command);
        }
    }
}
