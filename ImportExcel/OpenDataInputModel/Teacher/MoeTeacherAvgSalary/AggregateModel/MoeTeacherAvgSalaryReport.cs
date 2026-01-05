using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Command;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.AggregateModel
{
    public class MoeTeacherAvgSalaryReport
    {
        public string Period { get; set; }
        public DataSource DataSource { get; set; }
        public string ImportType { get; set; }
        public string ReportState { get; set; }
        public string ApprovedBy { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<MoeTeacherAvgSalary> Rows => _rows.AsReadOnly();
        public List<MoeTeacherAvgSalary> _rows;

        private readonly IUniversityQueryService _university;
        private readonly Agent_Conn _agent;
        internal MoeTeacherAvgSalaryReport(
            IUniversityQueryService university
            ,Agent_Conn agent)
        {
            _rows = new List<MoeTeacherAvgSalary>();
            _university = university;
            _agent = agent;
        }

        public static MoeTeacherAvgSalaryReport CreateNew(IUniversityQueryService university,
           Agent_Conn agent
           ) => new MoeTeacherAvgSalaryReport(university, agent);

        public MoeTeacherAvgSalaryReport SetDataSource(string dataSource)
        {
            DataSource = DataSource.FromString(dataSource);
            return this;
        }

        public MoeTeacherAvgSalaryReport SetTrxDate(string trxDate)
        {
            TrxDate = trxDate;
            return this;
        }

        public void AddDataRow(CreateMoeTeacherAvgSalaryCommand command)
        {
            CreateMoeTeacherAvgSalaryCommandHandler create = 
                new CreateMoeTeacherAvgSalaryCommandHandler(_university);
            var entity = create.Handle(command);
            _rows.Add(entity);
        }

        public void BatchInsert(string[] keys)
        {
            BatchInsertMoeTeacherAvgSalaryCommandHandler insert = new BatchInsertMoeTeacherAvgSalaryCommandHandler(_agent);
            insert.Handle(new BatchInsertMoeTeacherAvgSalaryCommand()
            {
                Keys = keys,
                Rows = this.Rows,
                DataSource = this.DataSource.Id,
                TrxDate = this.TrxDate
            });
        }
    }
}
