using ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.Command;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.AggregateModel
{
    public class StudyProgramingSituationReport
    {
        public string Period { get; set; }
        public string DataSource { get; set; }
        public string ImportType { get; set; }
        public string ReportState { get; set; }
        public string ApprovedBy { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<StudyProgramingSituation> Rows => _rows.AsReadOnly();
        public List<StudyProgramingSituation> _rows;

        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        public StudyProgramingSituationReport(
            IUniversityQueryService university,
            IEduSystemQueryService eduSystem)
        {
            _rows = new List<StudyProgramingSituation>();
            _university = university;
            _eduSystem = eduSystem;
        }

        public void AddDataRow(CreateStudyProgramingSituationCommand command)
        {
            CreateStudyProgramingSituationCommandHandler create = new CreateStudyProgramingSituationCommandHandler(_university, _eduSystem);
            var entity=create.Handle(command);
            _rows.Add(entity);
        }
    }
}
