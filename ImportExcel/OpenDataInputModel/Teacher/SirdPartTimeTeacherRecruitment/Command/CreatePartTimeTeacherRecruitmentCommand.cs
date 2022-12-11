using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.Command
{
    public class CreatePartTimeTeacherRecruitmentCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("具本職不予再聘人數")]
        public string HaveMajorJobNotRehire { get; set; }
        [Header("未具本職不予再聘人數")]
        public string NoMajorJobNotRehire { get; set; }
        [Header("具本職再聘人數")]
        public string HaveMajorJobRehire { get; set; }
        [Header("未具本職再聘人數")]
        public string NoMajorJobRehire { get; set; }
        [Header("具本職新聘人數")]
        public string HaveMajorJobNew { get; set; }
        [Header("未具本職新聘人數")]
        public string NoMajorJobNew { get; set; }
    }

    public class CreatePartTimeTeacherRecruitmentCommandHandler
 : IEventHandler<CreatePartTimeTeacherRecruitmentCommand, PartTimeTeacherRecruitment>
    {
        private IUniversityQueryService _university;
        public CreatePartTimeTeacherRecruitmentCommandHandler(
            IUniversityQueryService university)
        {
            _university = university;
        }
        public PartTimeTeacherRecruitment Handle(CreatePartTimeTeacherRecruitmentCommand request)
        {
            var entity = PartTimeTeacherRecruitment.FromString(
                  AcademicYear.FromValue(request.Year)
                , UniversityInfo.FromString(request.UniversityId, _university));
            entity.AddSituation("具本職不予再聘人數", request.HaveMajorJobNotRehire);
            entity.AddSituation("未具本職不予再聘人數", request.NoMajorJobNotRehire);
            entity.AddSituation("具本職再聘人數", request.HaveMajorJobRehire);
            entity.AddSituation("未具本職再聘人數", request.NoMajorJobRehire);
            entity.AddSituation("具本職新聘人數", request.HaveMajorJobNew);
            entity.AddSituation("未具本職新聘人數", request.NoMajorJobNew);
            return entity;

        }
    }
}
