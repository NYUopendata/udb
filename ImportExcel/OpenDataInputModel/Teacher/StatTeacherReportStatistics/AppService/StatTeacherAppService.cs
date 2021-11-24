using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherDetailStatistics;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics.Models;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics.AppService
{
    public class StatTeacherAppService
    {
        public IEnumerable<StatTeacherIntegationReport> Rows => _rows.AsReadOnly();

        private readonly List<StatTeacherIntegationReport> _rows;

        public string Approved { get; private set; }

        private IPeriodQueryService _periodQuery;

        private IUniversityQueryService _universityQuery;

        public StatTeacherAppService()
        {
            _periodQuery = new PeriodQuerySerivce();
            _universityQuery = new UniversityQuerySerivce();
        }

        public void AddRow(StatTeacherIntegationDto dto)
            => _rows.Add(StatTeacherIntegationReport.CreateNew(dto.RowIndex,
                Period.FromString(dto.Year,"1", _periodQuery),
                UniversityInfo.FromString(dto.UniversityId, _universityQuery),
                AcademicDepartment.FromString(dto.DepartmentId, dto.DepartmentName),
                Regular.FromString(dto.Regular),
                Nation.FromString(dto.Nation,dto.NationName),
                Organization.FromValue(dto.Organization),
                AgeGroup.FromValue(dto.Age),
                Education.FromValue(dto.Education),
                TeacherType.FromValue(dto.Education),
                ContractRank.FromValue(dto.ContrackRank),
                Gender.FromValue(dto.Gender),
                Number.Create(Count.Parse(dto.Count))
                ));
    }
}
