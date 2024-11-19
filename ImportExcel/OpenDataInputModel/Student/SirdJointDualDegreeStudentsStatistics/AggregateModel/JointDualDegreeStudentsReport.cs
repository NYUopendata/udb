using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Command;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.AggregateModel
{
    public class JointDualDegreeStudentReport
    {
        public string Period { get; set; }
        public DataSource DataSource { get; set; }
        public string ImportType { get; set; }
        public string ReportState { get; set; }
        public string ApprovedBy { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<JointDualDegreeStudent> Rows => _rows.AsReadOnly();
        public List<JointDualDegreeStudent> _rows;

        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        private IPeriodQueryService _period;
        private Agent_Conn _agent;
        internal JointDualDegreeStudentReport(IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent)
        {
            _rows = new List<JointDualDegreeStudent>();
            _university = university;
            _eduSystem = eduSystem;
            _period = period;
            _agent = agent;
        }

        public static JointDualDegreeStudentReport CreateNew(IUniversityQueryService university,
           IEduSystemQueryService eduSystem,
           IPeriodQueryService period,
           Agent_Conn agent
           ) => new JointDualDegreeStudentReport(university, eduSystem, period, agent);

        public JointDualDegreeStudentReport SetDataSource(string dataSource)
        {
            DataSource = DataSource.FromString(dataSource);
            return this;
        }

        public JointDualDegreeStudentReport SetImportType(string importType)
        {
            ImportType = importType;
            return this;
        }

        public JointDualDegreeStudentReport SetTrxDate(string trxDate)
        {
            TrxDate = trxDate;
            return this;
        }

        public void AddDataRow(CreateJointDualDegreeStudentCommand command)
        {
            CreateJointDualDegreeStudentCommandHandler create = new CreateJointDualDegreeStudentCommandHandler(_university, _eduSystem, _period);
            var entity = create.Handle(command);
            _rows.Add(entity);
        }

        public void BatchInsert(string[] keys)
        {
            BatchInsertJointDualDegreeStudentCommandHandler insert = new BatchInsertJointDualDegreeStudentCommandHandler(_agent);
            insert.Handle(new BatchInsertJointDualDegreeStudentCommand()
            {
                Keys = keys,
                Rows = this.Rows,
                DataSource = this.DataSource.Id,
                TrxDate = this.TrxDate
            });
        }
    }
}
