using ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor.Command;
using ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor.Validation;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor.AggregateModel
{
    public class DirectorAndSupervisorReport
    {
        public string Period { get; private set; }
        public string DataSource { get; private set; }
        public string ImportType { get; private set; }
        public string ReportState { get; private set; }
        public string ApprovedBy { get; private set; }
        public string TrxDate { get; private set; }
        public IEnumerable<DirectorAndSupervisor> Rows => _rows.AsReadOnly();
        public List<DirectorAndSupervisor> _rows;
        private IUniversityQueryService _university;
        private Agent_Conn _agentRepository;
        public DirectorAndSupervisorReport()
        {

        }
        internal DirectorAndSupervisorReport(IUniversityQueryService university, Agent_Conn agentRepository)
        {
            _rows = new List<DirectorAndSupervisor>();
            _university = university;
            _agentRepository = agentRepository;
        }

        public DirectorAndSupervisorReport SetDataSource(string value)
        { 
            DataSource = value;
            return this;
        }

        public void AddDataRow(CreateDirectorAndSupervisorCommand command)
        {
            CreateDirectorAndSupervisorCommandHandler create = new CreateDirectorAndSupervisorCommandHandler(_university);
            var entity = create.Handle(command);
            DirectorAndSupervisorValidation validation = new DirectorAndSupervisorValidation(entity);
            validation.Validate();
            if(entity.JobTitle== "Chairman" || entity.JobTitle== "Director" || entity.JobTitle == "Controller" || entity.JobTitle == "PublicController")
                _rows.Add(entity);
        }

        public void BatchInsert(BatchInsertDirectorAndSupervisorCommand command)
        {
            BatchInsertDirectorAndSupervisorCommandHandler batchInsert = new BatchInsertDirectorAndSupervisorCommandHandler(_agentRepository);
            batchInsert.Handle(command);
        }

        public static DirectorAndSupervisorReport CreateNew(IUniversityQueryService university, Agent_Conn agentRepository)=> new DirectorAndSupervisorReport(university, agentRepository);
    }
}
