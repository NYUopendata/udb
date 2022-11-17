using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Command
{
    public class CreateWorkingAfterRetirementCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("再任專任教師人數")]
        public string Regular { get; set; }
        [Header("再任專任職技人員人數")]
        public string Vocational { get; set; }
        [Header("再任專任研究人員人數")]
        public string Research { get; set; }
    }

    public class CreateWorkingAfterRetirementCommandHandler
    : IEventHandler<CreateWorkingAfterRetirementCommand, WorkingAfterRetirement>
    {
        private IUniversityQueryService _university;
        public CreateWorkingAfterRetirementCommandHandler(
            IUniversityQueryService university)
        {
            _university = university;
        }
        public WorkingAfterRetirement Handle(CreateWorkingAfterRetirementCommand request)
        {
            var entity = WorkingAfterRetirement.FromString(
                  AcademicYear.FromValue(request.Year)
                , UniversityInfo.FromString(request.UniversityId, _university));
            entity.AddPosition("再任專任教師人數", request.Regular);
            entity.AddPosition("再任專任職技人員人數", request.Vocational);
            entity.AddPosition("再任專任研究人員人數", request.Research);
            return entity;

        }
    }
}
