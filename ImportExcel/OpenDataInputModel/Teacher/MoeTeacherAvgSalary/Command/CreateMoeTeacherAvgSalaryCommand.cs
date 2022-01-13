using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Entity;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Command
{
    public class CreateMoeTeacherAvgSalaryCommand
    {
        public string Year { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string Organization { get; set; }
        public string TeacherType { get; set; }
        public string RegularProSalary { get; set; }
        public string RegularProRatio { get; set; }
        public string RegularApSalary { get; set; }
        public string RegularApRatio { get; set; }
        public string RegularAsstProfSalary { get; set; }
        public string RegularAsstProRatio { get; set; }
        public string RegularInstructorSalary { get; set; }
        public string RegularInstructorRatio { get; set; }
    }

    public class CreateMoeTeacherAvgSalaryCommandHandler : IEventHandler<CreateMoeTeacherAvgSalaryCommand, MoeTeacherAvgSalary>
    {
        private IUniversityQueryService _university;
        public CreateMoeTeacherAvgSalaryCommandHandler(IUniversityQueryService university)
        {
            _university = university;
        }
        public MoeTeacherAvgSalary Handle(CreateMoeTeacherAvgSalaryCommand request)
            => MoeTeacherAvgSalary.CreateNew(request.Year
                , UniversityInfo.FromString(request.UniversityId, _university)
                , Appointment.FromValue(request.Organization)
                , TeacherType.FromValue(request.TeacherType))
                .AddAvgSalary(
                    AvgSalary.CreateNew(
                        ContractRank.CreateProF()
                        , request.RegularProSalary
                        , request.RegularProRatio))
                .AddAvgSalary(
                    AvgSalary.CreateNew(
                        ContractRank.CreateAP()
                        , request.RegularApSalary
                        , request.RegularApRatio))
                .AddAvgSalary(
                    AvgSalary.CreateNew(
                        ContractRank.CreateAsstProf()
                        , request.RegularAsstProfSalary
                        , request.RegularAsstProRatio))
                .AddAvgSalary(
                    AvgSalary.CreateNew(
                        ContractRank.CreateInstructor()
                        , request.RegularInstructorSalary
                        , request.RegularInstructorRatio));
    }
}
