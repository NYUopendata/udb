using ImportExcel.Base;
using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.OpenDataInputModel.Evaluation.Commands;
using ImportExcel.OpenDataInputModel.Evaluation.Dto;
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
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;

        public FrmInstituionalEvaluation(IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequence,
            Func<IUnitOfWork> unitOfWorkFactory) : base(periodQueryService, universityQueryService, sysSequence)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
        }

        public override void Execute(IEnumerable<InstituionalEvaluationDto> commands)
        {
            var handler = new ImportInstituionalEvaluationsHandler(
                _universityQuery,
                _sysSequence,
                _unitOfWorkFactory,
                new InstituionalEvaluationImportSpecification());

            var command = new ImportInstituionalEvaluationsCommand(
                commands, base.FileName, IPEntities.GetSysDateTime());
            handler.Handle(command);
        }
    }
}
