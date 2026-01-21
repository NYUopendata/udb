using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.OpenDataInputModel.Evaluation.Commands;
using ImportExcel.OpenDataInputModel.Evaluation.Dto;
using ImportExcel.Queries;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Evaluation.AppService
{
    public class InstituionalEvaluationAppService
    {
        private readonly IUniversityQueryService _universityQueryService;
        private readonly ISysSequenceService _sysSequenceService;
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;

        public InstituionalEvaluationAppService(
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequenceService,
            Func<IUnitOfWork> unitOfWorkFactory)
        {
            _universityQueryService = universityQueryService;
            _sysSequenceService = sysSequenceService;
            _unitOfWorkFactory = unitOfWorkFactory;
        }

        public void Import(IEnumerable<InstituionalEvaluationDto> rows, string fileName, string trxDate)
        {
            var handler = new ImportInstituionalEvaluationsHandler(
                _universityQueryService,
                _sysSequenceService,
                _unitOfWorkFactory,
                new InstituionalEvaluationImportSpecification());

            var command = new ImportInstituionalEvaluationsCommand(rows, fileName, trxDate);
            handler.Handle(command);
        }
    }
}
