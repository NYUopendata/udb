using ImportExcel.OpenDataInputModel.Shared;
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
        public DataSource DataSource { get; set; }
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
        internal DelayGraduationReport(IUniversityQueryService university,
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

        public static DelayGraduationReport CreateNew (IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent
            ) => new DelayGraduationReport(university, eduSystem, period, agent);

        public  DelayGraduationReport SetDataSource(string dataSource)
        {
            DataSource = DataSource.FromString(dataSource);
            return this;
        }

        public DelayGraduationReport SetImportType(string importType)
        {
            ImportType = importType;
            return this;
        }

        public DelayGraduationReport SetTrxDate(string trxDate)
        {
            TrxDate = trxDate;
            return this;
        }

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
                DataSource=this.DataSource.Id,
                TrxDate=this.TrxDate
            });
        }
    }
}
