using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Command
{
    public class CreateRowCommand
    {
        public string Year { get; set; }
        public string Semester { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string ServiceKind { get; set; }

        public string HaveLicense { get; set; }
        public string Counselor { get; set; }
        public string EmploymentCounselor { get; set; }
    }

    public class CreateRowCommandHandler : IEventHandler<CreateRowCommand, EmploymentCounselor>
    {
        private IUniversityQueryService _university;
        private IPeriodQueryService _period;
        public CreateRowCommandHandler(
            IUniversityQueryService university
            , IPeriodQueryService period)
        {
            _university = university;
            _period = period;
        }
        public EmploymentCounselor Handle(CreateRowCommand request)
        => EmploymentCounselor.CreateNew(
                Period.FromString(request.Year,request.Semester,_period)
                ,UniversityInfo.FromString(request.UniversityId,_university)
                ,EmploymentType.FromString(request.ServiceKind)
                ,YesOrNo.FromString(request.HaveLicense)
                ,Count.Parse(request.Counselor)
                ,Count.Parse(request.EmploymentCounselor));
    }
}
