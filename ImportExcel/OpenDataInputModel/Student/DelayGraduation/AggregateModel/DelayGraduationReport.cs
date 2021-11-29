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
        public DelayGraduationReport(IUniversityQueryService university,
            IEduSystemQueryService eduSystem)
        {
            _rows = new List<DelayGraduation>();
            _university = university;
            _eduSystem = eduSystem;
        }

        public void AddDataRow(CreateDelayGraduationCommand command)
        {
            CreateCreateDelayGraduationCommandHandler create = new CreateCreateDelayGraduationCommandHandler(_university, _eduSystem);
            var entity = create.Handle(command);
            _rows.Add(entity);
        }
    }
}
