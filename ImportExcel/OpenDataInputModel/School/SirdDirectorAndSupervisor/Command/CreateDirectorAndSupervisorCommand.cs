using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor.Command
{
    public class CreateDirectorAndSupervisorCommand
    {
        public string Year { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string CorporateName { get; set; }
        public string JobTitle { get; set; }
        public string Gender { get; set; }
        public string Name { get; set; }
        public string Period { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }

        public CreateDirectorAndSupervisorCommand()
        {

        }
    }

    public class CreateDirectorAndSupervisorCommandHandler
        : IEventHandler<CreateDirectorAndSupervisorCommand, DirectorAndSupervisor>
    {
        private IUniversityQueryService _university;
        public CreateDirectorAndSupervisorCommandHandler(IUniversityQueryService university)
        {
            _university = university;
        }
        public DirectorAndSupervisor Handle(CreateDirectorAndSupervisorCommand request)
        {
            DirectorAndSupervisor entity = new DirectorAndSupervisor();
            entity.Year = request.Year;
            entity.UniversityId = request.UniversityId;
            entity.UniversityName = request.UniversityName;
            entity.UniversityKey = _university.Find(request.UniversityId).UniversityKey;
            entity.CorporateName = request.CorporateName;
            entity.JobTitle = JobTitle.FromValue(request.JobTitle).Id;
            entity.Gender = Gender.FromValue( request.Gender).Id;
            entity.Name = request.Name;
            entity.Period = request.Period;
            entity.BeginDate = Date.FromValue( request.BeginDate);
            entity.EndDate = Date.FromValue(request.EndDate);
            return entity;
        }
    }
}
