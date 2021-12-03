using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Command;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Validation;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.AppService
{
    public class DepartmentRegistrationRateAppService
    {
        public int? RowCount => _report?.Rows.Count();
        private readonly IUniversityQueryService _university;
        private readonly IPeriodQueryService _period;
        private readonly Agent_Conn _agentRepository;
        private DepartmentRegistrationRateReport _report;
        public DepartmentRegistrationRateAppService(IUniversityQueryService university
            , IPeriodQueryService period
            , Agent_Conn agentRepository)
        {
            _university = university;
            _period = period;
            _agentRepository = agentRepository;
        }
        public void CreateReport(CreateReportCommand command)
        {
            var handler = new CreateReportCommandHandler();
            _report = handler.Handle(command);
        }

        public void AddRow(CreateRowCommand command)
        {
            var handler = new CreateRowCommandHandler(_university, _period);
            var entity = handler.Handle(command);
            var validation = new DepartmentRegistrationRateValidation(entity);
            validation.Validate();
            _report.AddDataRow(entity);
        }

        public void BatchInsert(string[] keys)
        {
            var command = new BatchInsertRowCommand
            {
                Keys = keys,
                DataSource = _report.DataSource.Id,
                TrxDate = _report.TrxDate,
                Rows = _report.Rows
            };
            var handler = new BatchInsertRowCommandHandler(_agentRepository);
            handler.Handle(command);
        }
    }
}
