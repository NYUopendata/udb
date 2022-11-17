using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Command
{
    public class CreateStudentInternshipSituationCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("學系代碼")]
        public string IscedId { get; set; }
        [Header("學系名稱")]
        public string DepartmentName { get; set; }
        [Header("學制名稱")]
        public string EducationSystemName { get; set; }
        [Header("寒假實習人次男")]
        public string NumberOfMaleAtWinter { get; set; }
        [Header("寒假實習人次女")]
        public string NumberOfFemaleAtWinter { get; set; }
        [Header("寒假實習總時數")]
        public string TotalHoursAtWinter { get; set; }
        [Header("暑假實習人次男")]
        public string NumberOfMaleAtSummer { get; set; }
        [Header("暑假實習人次女")]
        public string NumberOfFemaleAtSummer { get; set; }
        [Header("暑假實習總時數")]
        public string TotalHoursAtSummer { get; set; }
        [Header("全學期/單一學期實習人次男")]
        public string NumberOfMaleAtSemester { get; set; }
        [Header("全學期/單一學期實習人次女")]
        public string NumberOfFemaleAtSemester { get; set; }
        [Header("全學期/單一學期實習總時數")]
        public string TotalHoursAtSemester { get; set; }
        [Header("學期期間實習人次男")]
        public string NumberOfMaleAtInSemester { get; set; }
        [Header("學期期間實習人次女")]
        public string NumberOfFemaleAtInSemester { get; set; }
        [Header("學期期間實習總時數")]
        public string TotalHoursAtInSemester { get; set; }
        [Header("全學年實習人次男")]
        public string NumberOfMaleAtYear { get; set; }
        [Header("全學年實習人次女")]
        public string NumberOfFemaleAtYear { get; set; }
        [Header("全學年實習總時數")]
        public string TotalHoursAtYear { get; set; }
    }

    public class CreateStudentInternshipSituationCommandHandler
      : IEventHandler<CreateStudentInternshipSituationCommand, StudentInternshipSituation>
    {
        private IUniversityQueryService _university;
        private IEduSystemQueryService _edu;
        public CreateStudentInternshipSituationCommandHandler(IUniversityQueryService university, IEduSystemQueryService edu)
        {
            _university = university;
            _edu = edu;
        }
        public StudentInternshipSituation Handle(CreateStudentInternshipSituationCommand request)
        {
            var entity = StudentInternshipSituation.CreateNew(
                AcademicYear.FromValue(request.Year)
                , UniversityInfo.FromString(request.UniversityId, _university)
                , AcademicDepartment.FromString(request.IscedId, request.DepartmentName)
                , EduSystem.FromName(request.EducationSystemName, _edu));
            entity.AddPeriodStat("寒假實習人次男", request.NumberOfMaleAtWinter);
            entity.AddPeriodStat("寒假實習人次女", request.NumberOfFemaleAtWinter);
            entity.AddTotalHour("寒假實習總時數", request.TotalHoursAtWinter);

            entity.AddPeriodStat("暑假實習人次男", request.NumberOfMaleAtSummer);
            entity.AddPeriodStat("暑假實習人次女", request.NumberOfFemaleAtSummer);
            entity.AddTotalHour("暑假實習總時數", request.TotalHoursAtSummer);

            entity.AddPeriodStat("全學期/單一學期實習人次男", request.NumberOfMaleAtSemester);
            entity.AddPeriodStat("全學期/單一學期實習人次女", request.NumberOfFemaleAtSemester);
            entity.AddTotalHour("全學期/單一學期實習總時數", request.TotalHoursAtSemester);

            entity.AddPeriodStat("學期期間實習人次男", request.NumberOfMaleAtInSemester);
            entity.AddPeriodStat("學期期間實習人次女", request.NumberOfFemaleAtInSemester);
            entity.AddTotalHour("學期期間實習總時數", request.TotalHoursAtInSemester);

            entity.AddPeriodStat("全學年實習人次男", request.NumberOfMaleAtYear);
            entity.AddPeriodStat("全學年實習人次女", request.NumberOfFemaleAtYear);
            entity.AddTotalHour("全學年實習總時數", request.TotalHoursAtYear);

            return entity;

        }
    }
}
