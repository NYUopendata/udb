using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Commands
{
    public class CreateTeacherTeachingRatioCommand
    {
        [Header("學年度")]
        public string Year { get; set; }

        [Header("學期")]
        public string Semester { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("專任教師授課數必修")]
        public string FullTimeTeacherRequiredCourses { get; set; }

        [Header("專任教師授課數選修")]
        public string FullTimeTeacherElectiveCourses { get; set; }

        [Header("兼任教師授課數必修")]
        public string PartTimeTeacherRequiredCourses { get; set; }

        [Header("兼任教師授課數選修")]
        public string PartTimeTeacherElectiveCourses { get; set; }

        [Header("專任教師授課比率")]
        public string FullTimeTeacherAllocationRatio { get; set; }

        [Header("兼任教師授課比率")]
        public string PartTimeTeacherAllocationRatio { get; set; }
    }

    public class CreateTeacherTeachingRatioCommandHandler
      : IEventHandler<CreateTeacherTeachingRatioCommand, TeacherTeachingRatio>
    {
        private readonly IUniversityQueryService _university;
        private readonly IPeriodQueryService _period;

        public CreateTeacherTeachingRatioCommandHandler(IUniversityQueryService university, IPeriodQueryService period)
        {
            _university = university;
            _period = period;
        }

        public TeacherTeachingRatio Handle(CreateTeacherTeachingRatioCommand command)
        {
            var entity = new TeacherTeachingRatio(
                               Period.FromString(command.Year, command.Semester, _period),
                                              UniversityInfo.FromString(command.UniversityId, _university));
            entity.SetFullTimeTeacherTeachingRatio(command.FullTimeTeacherAllocationRatio);
            entity.SetPartTimeTeacherTeachingRatio(command.PartTimeTeacherAllocationRatio);
            entity.AddCourseTeachingAllocation(EmploymentType.FullTime(), CourseType.Required, command.FullTimeTeacherRequiredCourses);
            entity.AddCourseTeachingAllocation(EmploymentType.FullTime(), CourseType.Elective, command.FullTimeTeacherElectiveCourses);
            entity.AddCourseTeachingAllocation(EmploymentType.PartTime(), CourseType.Required, command.PartTimeTeacherRequiredCourses);
            entity.AddCourseTeachingAllocation(EmploymentType.PartTime()
                , CourseType.Elective, command.PartTimeTeacherRequiredCourses);
            return entity;
        }
    }
}