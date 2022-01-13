using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Command
{
    public class CreateJointDualDegreeStudentCommandHandler : IEventHandler<CreateJointDualDegreeStudentCommand, JointDualDegreeStudent>
    {
        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        private IPeriodQueryService _period;
        public CreateJointDualDegreeStudentCommandHandler(
            IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period)
        {
            _university = university;
            _eduSystem = eduSystem;
            _period = period;
        }
        public JointDualDegreeStudent Handle(CreateJointDualDegreeStudentCommand request)
            => JointDualDegreeStudent
                .CreateNew()
                .SetPeriod(Period.FromString(request.Year, request.Semester, _period))
                .SetUniversity(UniversityInfo.FromString(request.UniversityId, _university))
                .SetCollege(request.College)
                .SetDepartment(AcademicDepartment.FromString(request.DepartmentId, request.DepartmentName))
                .SetEduSystem(string.IsNullOrEmpty(request.EduSystemId) == true ?
                EduSystem.FromName(request.EduSystemName, _eduSystem)
                : EduSystem.FromId(request.EduSystemId, _eduSystem))
                .SetNation(Nation.FromString(request.NationId, request.NationName))
                .SetCooperationUnit(CooperationUnit.FromValue(request.CooperationChtName, request.CopperationEngName))
                .SetDegree(string.IsNullOrEmpty(request.DegreeId) == true ?
                AcademicDegree.FromValue(request.DegreeName)
                : AcademicDegree.FromId(request.DegreeId))
                .AddStudyDetail(nameof(request.MaleOfNativeStudent)
                , Count.Parse(request.MaleOfNativeStudent)
                , Count.Parse(request.MaleOfOppositeStudent)
                , Count.Parse(request.MaleOfNativeStudentEarend)
                , Count.Parse(request.MaleOfOppositeStudentEarend))
                .AddStudyDetail(nameof(request.FemaleOfNativeStudent)
                , Count.Parse(request.FemaleOfNativeStudent)
                , Count.Parse(request.FemaleOfOppositeStudent)
                , Count.Parse(request.FemaleOfNatioveStudentEarend)
                , Count.Parse(request.FemaleOfOppositeStudentEarend));
    }
}
