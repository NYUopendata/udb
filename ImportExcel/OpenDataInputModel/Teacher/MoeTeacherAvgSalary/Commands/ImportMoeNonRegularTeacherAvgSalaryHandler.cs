using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Command;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Dto;
using ImportExcel.Queries;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Commands
{
    public class ImportMoeNonRegularTeacherAvgSalaryHandler : IEventHandler<ImportMoeNonRegularTeacherAvgSalaryCommand>
    {
        private const int AvgSalaryRowsPerDto = 4;

        private readonly IUniversityQueryService _universityQueryService;
        private readonly ISysSequenceService _sysSequenceService;
        private readonly Agent_Conn _agentRepository;
        private readonly MoeNonRegularTeacherAvgSalaryImportSpecification _specification;
        private readonly bool _hasPercentSign;

        public ImportMoeNonRegularTeacherAvgSalaryHandler(
            IUniversityQueryService universityQueryService,
            ISysSequenceService sysSequenceService,
            Agent_Conn agentRepository,
            MoeNonRegularTeacherAvgSalaryImportSpecification specification,
            bool hasPercentSign)
        {
            _universityQueryService = universityQueryService;
            _sysSequenceService = sysSequenceService;
            _agentRepository = agentRepository;
            _specification = specification;
            _hasPercentSign = hasPercentSign;
        }

        public void Handle(ImportMoeNonRegularTeacherAvgSalaryCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            _specification.Validate(command);

            var rows = command.Rows.ToList();
            var report = MoeTeacherAvgSalaryReport.CreateNew(_universityQueryService, _agentRepository)
                .SetDataSource(command.DataSource)
                .SetTrxDate(command.TrxDate);

            foreach (var row in rows)
            {
                var createCommand = MapToCreateCommand(row);
                report.AddDataRow(createCommand);
            }

            var totalRows = rows.Count * AvgSalaryRowsPerDto;
            var keys = _sysSequenceService.GetsysKey("SEQ_RPT", totalRows);
            report.BatchInsert(keys);
        }

        private CreateMoeTeacherAvgSalaryCommand MapToCreateCommand(MoeNonRegularTeacherAvgSalaryDto row)
        {
            return new CreateMoeTeacherAvgSalaryCommand
            {
                Year = row.Year?.Trim(),
                UniversityId = PadUniversityId(row.UniversityId),
                UniversityName = row.UniversityName?.Trim(),
                Organization = row.Organization?.Trim(),
                TeacherType = row.TeacherType?.Trim(),
                RegularProSalary = TransformZeroToWu(row.RegularProSalary),
                RegularProRatio = TransformPercentage(row.RegularProRatio, _hasPercentSign),
                RegularApSalary = TransformZeroToWu(row.RegularApSalary),
                RegularApRatio = TransformPercentage(row.RegularApRatio, _hasPercentSign),
                RegularAsstProfSalary = TransformZeroToWu(row.RegularAsstProfSalary),
                RegularAsstProRatio = TransformPercentage(row.RegularAsstProRatio, _hasPercentSign),
                RegularInstructorSalary = TransformZeroToWu(row.RegularInstructorSalary),
                RegularInstructorRatio = TransformPercentage(row.RegularInstructorRatio, _hasPercentSign),
            };
        }

        private static string PadUniversityId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return value.Trim().PadLeft(4, '0');
        }

        private static string TransformZeroToWu(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            var trimmed = value.Trim();
            return trimmed == "0" ? "無" : trimmed;
        }

        private static string TransformPercentage(string value, bool hasPercentSign)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            var trimmed = value.Trim();
            if (trimmed == "0" || trimmed == "0%")
                return "無";

            var normalized = trimmed.TrimEnd('%');
            var percent = Percent.Parse(normalized, !hasPercentSign);
            if (percent == null)
                throw new ArgumentException($"{value} cannot transfer to decimal", nameof(value));

            return percent.Value == 0 ? "無" : percent.Value.ToString();
        }
    }
}
