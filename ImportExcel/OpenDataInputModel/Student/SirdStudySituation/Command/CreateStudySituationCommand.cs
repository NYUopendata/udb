using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Command
{
    public class CreateStudySituationCommand
    {
        public string Year { get; set; }
        public string Semester { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string EduSystemId { get; set; }
        public string EduSystemName { get; set; }
        public string Gender { get; set; }
        public string Interscholastic { get; set; }
        public string Minor { get; set; }
        public string DoubleMajor { get; set; }
        public string Coures { get; set; }
    }

    public class CreateStudySituationCommandHandler : IEventHandler<CreateStudySituationCommand, StudySituation>
    {
        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        private IPeriodQueryService _period;
        public CreateStudySituationCommandHandler(IUniversityQueryService university
            , IEduSystemQueryService eduSystem
            , IPeriodQueryService period)
        {
            _university = university;
            _eduSystem = eduSystem;
            _period = period;
        }
        public StudySituation Handle(CreateStudySituationCommand request)
        {
            var entity = StudySituation.CreateNew(
                Period.FromString(request.Year, request.Semester, _period)
                , UniversityInfo.FromString(request.UniversityId, _university)
                , AcademicDepartment.FromString(request.DepartmentId, request.DepartmentName)
                ,string.IsNullOrEmpty(request.EduSystemId)? 
                EduSystem.FromName(request.EduSystemName, _eduSystem) :
                EduSystem.FromId(request.EduSystemId, _eduSystem)
                , Gender.FromValue(request.Gender));
            entity.AddSituation(SituationType.Interscholastic, request.Interscholastic);
            entity.AddSituation(SituationType.Minor, request.Minor);
            entity.AddSituation(SituationType.DoubleMajor, request.DoubleMajor);
            entity.AddSituation(SituationType.Coures, request.Coures);
            return entity;
        }
    }
}
