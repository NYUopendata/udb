using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.Command
{
    public class CreateStudyProgramingSituationCommandHandler : IEventHandler<CreateStudyProgramingSituationCommand, StudyProgramingSituation>
    {
        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        public CreateStudyProgramingSituationCommandHandler(
            IUniversityQueryService university,
            IEduSystemQueryService eduSystem)
        {
            _university = university;
            _eduSystem = eduSystem;
        }
        public StudyProgramingSituation Handle(CreateStudyProgramingSituationCommand request)
        {
            StudyProgramingSituation entity = new StudyProgramingSituation();
            entity.Year = request.Year;
            entity.Semester = request.Semester;
            entity.UniversityId = request.UniversityId;
            entity.UniversityName = request.UniversityName;
            entity.UniversityKey = _university.Find(request.UniversityId).UniversityKey;
            entity.DepartmentId = request.DepartmentId;
            entity.DepartmentName = request.DepartmentName;
            if (!string.IsNullOrEmpty(request.EduSystemId))
                entity.EduSystemId = _eduSystem.FindById(request.EduSystemId).Key;
            else
                entity.EduSystemId = _eduSystem.FindByName(request.EduSystemName).Key;
            entity.AddNormalStudent(int.Parse(request.NormalStudent));
            entity.AddProgramingStudent(int.Parse(request.ProgramingStudent));
            entity.AddDigitalTechnologyStudent(int.Parse(request.DigitalTechnologyStudent));
            return entity;
        }
    }
}
