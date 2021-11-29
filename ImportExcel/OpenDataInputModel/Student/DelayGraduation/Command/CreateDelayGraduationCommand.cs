using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.DelayGraduation.Command
{
    public class CreateDelayGraduationCommand
    {
        public string Year { get; set; }
        public string Semester { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string College { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string EduSystemId { get; set; }
        public string EduSystemName { get; set; }
        public string Gender { get; set; }
        public string Identity { get; set; }
        public string DelayPeriod { get; set; }
        public string NotEnough { get; set; }
        public string DoNotPass { get; set; }
        public string DoubleMajor { get; set; }
        public string Minor { get; set; }
        public string CrossSchool { get; set; }
        public string StudyAbroad { get; set; }
        public string TeacherEducationProgram { get; set; }
        public string Sick { get; set; }
        public string Personal { get; set; }
        public string Other { get; set; }
    }

    public class CreateDelayGraduationCommandHandler :
        IEventHandler<CreateDelayGraduationCommand, DelayGraduation>
    {
        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        private IPeriodQueryService _period;
        public CreateDelayGraduationCommandHandler(
            IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period)
        {
            _university = university;
            _eduSystem = eduSystem;
            _period = period;
        }
        public DelayGraduation Handle(CreateDelayGraduationCommand request)
            =>DelayGraduation
            .CreateNew()
            .SetPeriod(Period.FromString(request.Year, request.Semester, _period))
            .SetUniversity(UniversityInfo.FromString(request.UniversityId, _university))
            .SetCollegeName(request.College)
            .SetDepartment(AcademicDepartment.FromString(request.DepartmentId, request.DepartmentName))
            .SetEduSystem(
                string.IsNullOrEmpty(request.EduSystemId)==true? 
                EduSystem.FromName(request.EduSystemName, _eduSystem) 
                : EduSystem.FromId(request.EduSystemId, _eduSystem))
            .SetGender(Gender.FromValue(request.Gender))
            .SetIdentity(request.Identity)
            .SetDelayTime(request.DelayPeriod)
            .AddFactor(nameof(request.NotEnough),request.NotEnough)
            .AddFactor(nameof(request.DoNotPass),request.DoNotPass)
            .AddFactor(nameof(request.DoubleMajor),request.DoubleMajor)
            .AddFactor(nameof(request.Minor),request.Minor)
            .AddFactor(nameof(request.CrossSchool),request.CrossSchool)
            .AddFactor(nameof(request.StudyAbroad),request.StudyAbroad)
            .AddFactor(nameof(request.Other),request.Other)
            .AddFactor(nameof(request.TeacherEducationProgram),request.TeacherEducationProgram)
            .AddFactor(nameof(request.Sick),request.Sick)
            .AddFactor(nameof(request.Personal),request.Personal);
    }
}
