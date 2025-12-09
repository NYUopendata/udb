using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Command
{
    public class CreateRowCommand
    {
        public string Year { get;  set; }
        public string Semester { get;  set; }
        public string UniversityId { get;  set; }
        public string UniversityName { get;  set; }
        public string DepartmentId { get;  set; }
        public string DepartmentName { get;  set; }
        public string Dns { get;  set; }
        public string Level { get;  set; }
        public string Comment { get;  set; }
        public string Url { get;  set; }

        public string Published { get; set; }
        public string AllowedStudent { get; set; }
        public string KeepQualification { get; set; }
        public string ForeignRegister { get; set; }
        public string Register { get; set; }
        public string RegisterPercent { get; set; }
    }

    public class CreateRowCommandHandler : IEventHandler<CreateRowCommand, DepartmentRegistrationRate>
    {
        private IUniversityQueryService _university;
        private IPeriodQueryService _period;
        public CreateRowCommandHandler(IUniversityQueryService university
            , IPeriodQueryService period)
        {
            _university = university;
            _period = period;
        }
        public DepartmentRegistrationRate Handle(CreateRowCommand request)
            => DepartmentRegistrationRate.CreateNew(
               Period.FromString(request.Year,request.Semester,_period)
                ,UniversityInfo.FromString(request.UniversityId,_university)
                ,AcademicDepartment.FromString(request.DepartmentId,request.DepartmentName)
                ,StatEduSystem.FromString(request.Dns,request.Level)
                , Features.FromString(request.Comment,request.Url)
                ,Count.FromString(request.AllowedStudent)
                ,Count.FromString(request.KeepQualification)
                ,Count.FromString(request.ForeignRegister)
                ,Count.FromString(request.Register)
                ,Percent.Parse(request.RegisterPercent,false)
                );
    }
}
