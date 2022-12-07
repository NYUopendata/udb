using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.Command
{
    public class CreateRegularTeacherTeachingHoursCommand
    {
        [Header("學年度")]
        public string  Year { get; set; }
        [Header("學期")]
        public string Semester { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("聘書職級")]
        public string ContractRank { get; set; }
        [Header("教授")]
        public string Prof { get; set; }
        [Header("副教授")]
        public string AssociateProf { get; set; }
        [Header("助理教授")]
        public string AssistantProf { get; set; }
        [Header("講師")]
        public string Lectuere { get; set; } 
    }

    public class CreateRegularTeacherTeachingHoursCommandHandler
    : IEventHandler<CreateRegularTeacherTeachingHoursCommand, RegularTeacherTeachingHours>
    {
        private IUniversityQueryService _university;
        private IPeriodQueryService _period;
        public CreateRegularTeacherTeachingHoursCommandHandler(
            IUniversityQueryService university,
            IPeriodQueryService period)
        {
            _university = university;
            _period = period;
        }
        public RegularTeacherTeachingHours Handle(CreateRegularTeacherTeachingHoursCommand request)
        {
            var entity = RegularTeacherTeachingHours.CreateNew(
                  Period.FromString(request.Year, request.Semester, _period)
                , UniversityInfo.FromString(request.UniversityId, _university));
            entity.AddHour("教授", request.Prof);
            entity.AddHour("副教授", request.AssociateProf);
            entity.AddHour("助理教授", request.AssistantProf);
            entity.AddHour("講師", request.Lectuere);
            return entity;

        }
    }
}
