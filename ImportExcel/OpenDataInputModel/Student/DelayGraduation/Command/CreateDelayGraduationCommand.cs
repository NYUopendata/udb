using ImportExcel.OpenDataInputModel.Shared.Command;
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

    public class CreateCreateDelayGraduationCommandHandler :
        IEventHandler<CreateDelayGraduationCommand, DelayGraduation>
    {
        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        public CreateCreateDelayGraduationCommandHandler(
            IUniversityQueryService university,
            IEduSystemQueryService eduSystem)
        {
            _university = university;
            _eduSystem = eduSystem;
        }
        public DelayGraduation Handle(CreateDelayGraduationCommand request)
        {
            throw new NotImplementedException();
        }
    }
}
