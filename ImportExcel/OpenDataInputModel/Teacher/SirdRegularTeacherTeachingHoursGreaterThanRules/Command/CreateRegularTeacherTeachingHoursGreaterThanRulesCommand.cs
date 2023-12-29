using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHoursGreaterThanRules.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHoursGreaterThanRules.Command
{
    public struct CreateRegularTeacherTeachingHoursGreaterThanRulesCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學期")]
        public string Semester { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("學系代碼")]
        public string IscedId { get; set; }
        [Header("學系名稱")]
        public string DepartmentName { get; set; }
        [Header("聘書職級")]
        public string ContractRank { get; set; }
        [Header("因課程修讀學生人數較多")]
        public string Student { get; set; }
        [Header("因帶領學生校外實習或課程安排")]
        public string Internship { get; set; }
        [Header("因帶領學生畢業專題或論文指導")]
        public string Advisor { get; set; }
        [Header("其他")]
        public string Other { get; set; }
    }

    public class CreateRegularTeacherTeachingHoursGreaterThanRulesCommandHandler
    : IEventHandler<CreateRegularTeacherTeachingHoursGreaterThanRulesCommand, RegularTeacherTeachingHoursGreaterThanRules>
    {
        private IUniversityQueryService _university;
        private IPeriodQueryService _period;
        public CreateRegularTeacherTeachingHoursGreaterThanRulesCommandHandler(
            IUniversityQueryService university,
            IPeriodQueryService period)
        {
            _university = university;
            _period = period;
        }
        public RegularTeacherTeachingHoursGreaterThanRules Handle(CreateRegularTeacherTeachingHoursGreaterThanRulesCommand request)
        {
            var entity = RegularTeacherTeachingHoursGreaterThanRules.CreateNew(
                  Period.FromString(request.Year, request.Semester, _period)
                , UniversityInfo.FromString(request.UniversityId, _university)
                , AcademicDepartment.FromString(request.IscedId, request.DepartmentName)
                , ContractRank.FromValue(request.ContractRank));
            if(entity.IsCollectionScope()==false)
            {
                return null;
            }
            entity.AddReason("因課程修讀學生人數較多", request.Student);
            entity.AddReason("因帶領學生校外實習或課程安排", request.Internship);
            entity.AddReason("因帶領學生畢業專題或論文指導", request.Advisor);
            entity.AddReason("其他", request.Other);
            return entity;

        }
    }
}
