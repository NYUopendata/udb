using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Command;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.DomainEvent;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Service
{
    public class StudySituationAppService
    {
        public int RowCount => _report.Rows.Sum(x=>x.Situations.Count());
        private readonly IUniversityQueryService _university;
        private readonly IEduSystemQueryService _eduSystem;
        private readonly IPeriodQueryService _period;
        private readonly Agent_Conn _agentRepository;
        private StudySituationReport _report;
        public StudySituationAppService(
            IUniversityQueryService university
            , IEduSystemQueryService eduSystem
            , IPeriodQueryService period
            , Agent_Conn agentRepository)
        {
            _university = university;
            _eduSystem = eduSystem;
            _period = period;
            _agentRepository = agentRepository;
        }

        public void CreateReport(CreateReportCommand command)
        {
            var handler = new CreateReportCommandHandler();
            _report= handler.Handle(command);
        }

        public void AddRow(CreateStudySituationCommand command)
        {
            var handler = new CreateStudySituationCommandHandler(_university,_eduSystem,_period);
            _report.AddDataRow(handler.Handle(command));
        }

        public void BatchInsert(string[] keys)
        {
            var command = new BatchInsertStudySituationCommand
            {
                Keys = keys,
                DataSource = _report.DataSource.Id,
                TrxDate = _report.TrxDate,
                Rows = _report.Rows
            };
            var handler = new BatchInsertStudySituationCommandHandler(_agentRepository);
            handler.Handle(command);
        }
    }
}
