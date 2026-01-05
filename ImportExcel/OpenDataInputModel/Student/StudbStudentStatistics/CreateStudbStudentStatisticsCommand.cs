using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.Queries;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Student.StudbStudentStatistics
{
    public class CreateStudbStudentStatisticsCommand : IEventRequest
    {
        [Header("學年度")]
        public int Year { get; set; }

        [Header("學校代碼")]
        public string UniversityId { get; set; }

        [Header("博士班")]
        public int Doctor { get; set; }

        [Header("碩士班(日間)")]
        public int MasterDay { get; set; }

        [Header("碩士在職專班")]
        public int MasterInservice { get; set; }

        [Header("學士班(日間)")]
        public int BachelorDay { get; set; }

        [Header("學士班(進修)")]
        public int BachelorEvening { get; set; }

        [Header("二專(日間)")]
        public int TwoYearDay { get; set; }

        [Header("二專(進修)")]
        public int TwoYearEvening { get; set; }

        [Header("五專")]
        public int FiveYear { get; set; }
    }

    public class CreateStudbStudentStatisticsCommandHandler
        : IEventHandler<CreateStudbStudentStatisticsCommand, StudbStudentStatisticsRow>
    {
        private readonly IUniversityQueryService _universityQueryService;

        public CreateStudbStudentStatisticsCommandHandler(IUniversityQueryService universityQueryService)
        {
            _universityQueryService = universityQueryService;
        }

        public StudbStudentStatisticsRow Handle(CreateStudbStudentStatisticsCommand request)
        {
            var university = UniversityInfo.FromString(request.UniversityId, _universityQueryService);
            var details = new List<StudentProgramCount>
            {
                new StudentProgramCount("D", request.Doctor),
                new StudentProgramCount("MR", request.MasterDay),
                new StudentProgramCount("MT", request.MasterInservice),
                new StudentProgramCount("4R", request.BachelorDay),
                new StudentProgramCount("4T", request.BachelorEvening),
                new StudentProgramCount("2R", request.TwoYearDay),
                new StudentProgramCount("2T", request.TwoYearEvening),
                new StudentProgramCount("5", request.FiveYear)
            };
            var entity = StudbStudentStatistic.Create(university, request.Year, details);
            return new StudbStudentStatisticsRow(0, entity);
        }
    }
}
