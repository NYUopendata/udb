using ImportExcel.OpenDataInputModel.Student.DelayGraduation.Command;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.DelayGraduation.AggregateModel
{
    public class DelayGraduationReport
    {
        public string Period { get; set; }
        public string DataSource { get; set; }
        public string ImportType { get; set; }
        public string ReportState { get; set; }
        public string ApprovedBy { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<DelayGraduation> Rows => _rows.AsReadOnly();
        public List<DelayGraduation> _rows;

        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        private IPeriodQueryService _period;
        private Agent_Conn _agent;
        public  DelayGraduationReport(IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent)
        {
            _rows = new List<DelayGraduation>();
            _university = university;
            _eduSystem = eduSystem;
            _period = period;
            _agent = agent;
        }

        internal DelayGraduationReport(IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent,
            string dataSource,string importType,string trxDate
            ):this(university,eduSystem,period, agent)
        {
            DataSource = dataSource;
            ImportType = importType;
            TrxDate = trxDate;
        }

        public static DelayGraduationReport CreateNew (IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent,
            string dataSource,
            string importType,
            string trxDate
            ) => new DelayGraduationReport(university, eduSystem, period, agent, dataSource,importType,trxDate);

        public void AddDataRow(CreateDelayGraduationCommand command)
        {
            CreateDelayGraduationCommandHandler create = new CreateDelayGraduationCommandHandler(_university, _eduSystem,_period);
            var entity = create.Handle(command);
            _rows.Add(entity);
        }

        public void BatchInsert(string[] keys)
        {
            BatchInsertDelayGraduationCommandHandler insert = new BatchInsertDelayGraduationCommandHandler(_agent);
            insert.Handle(new BatchInsertDelayGraduationCommand()
            {
                Keys=keys,
                Rows=this.Rows,
                DataSource=this.DataSource,
                TrxDate=this.TrxDate
            });
        }
    }
}
