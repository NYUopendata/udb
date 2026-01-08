using System;
using System.Collections.Generic;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Commands
{
    /// <summary>
    /// Pre-import validation rules for MOE non-regular teacher statistics.
    /// Validates command integrity, required fields, data formats, and business rules.
    /// </summary>
    public class MoeNonRegularTeacherStatisticsImportSpecification
    {
        private static readonly string[] ValidDataSources = { "HEDB", "TVEDB", "STAT", "ACCOUNTING", "MOE" };

        public void Validate(ImportMoeNonRegularTeacherStatisticsCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command), "Command cannot be null");

            if (command.Rows == null)
                throw new ArgumentNullException(nameof(command.Rows), "Rows collection cannot be null");

            var rowsList = command.Rows.ToList();
            if (!rowsList.Any())
                throw new InvalidOperationException("No MOE non-regular teacher statistics data to import");

            ValidateDataSource(command.DataSource);

            int rowNumber = 1;
            foreach (var dto in rowsList)
            {
                try
                {
                    ValidateRequiredFields(dto);
                    ValidateYear(dto.Year);
                    ValidateNumericFields(dto);
                    rowNumber++;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Validation failed at row {rowNumber}: {ex.Message}", ex);
                }
            }
        }

        private void ValidateDataSource(string dataSource)
        {
            if (string.IsNullOrWhiteSpace(dataSource))
                throw new ArgumentException("DataSource cannot be null or empty");

            if (!ValidDataSources.Contains(dataSource, StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    $"Invalid DataSource value: {dataSource}. Must be one of: {string.Join(", ", ValidDataSources)}");
            }
        }

        private void ValidateRequiredFields(Dto.MoeNonRegularTeacherStatisticsDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Year))
                throw new ArgumentException("Year is required");

            if (string.IsNullOrWhiteSpace(dto.UniversityId))
                throw new ArgumentException("UniversityId is required");

            if (string.IsNullOrWhiteSpace(dto.TeacherType))
                throw new ArgumentException("TeacherType is required");

            if (string.IsNullOrWhiteSpace(dto.RegularTeacher))
                throw new ArgumentException("RegularTeacher is required");

            if (string.IsNullOrWhiteSpace(dto.NonRegularTeacher))
                throw new ArgumentException("NonRegularTeacher is required");

            if (string.IsNullOrWhiteSpace(dto.NonRegularProf))
                throw new ArgumentException("NonRegularProf is required");

            if (string.IsNullOrWhiteSpace(dto.NonRegularAp))
                throw new ArgumentException("NonRegularAp is required");

            if (string.IsNullOrWhiteSpace(dto.NonRegularAsstProf))
                throw new ArgumentException("NonRegularAsstProf is required");

            if (string.IsNullOrWhiteSpace(dto.NonRegularInstructor))
                throw new ArgumentException("NonRegularInstructor is required");

            if (string.IsNullOrWhiteSpace(dto.NonRegularRatio))
                throw new ArgumentException("NonRegularRatio is required");
        }

        private void ValidateYear(string year)
        {
            if (!int.TryParse(year, out int yearValue) || yearValue <= 0)
            {
                throw new ArgumentException($"Year must be a positive integer. Invalid value: {year}");
            }
        }

        private void ValidateNumericFields(Dto.MoeNonRegularTeacherStatisticsDto dto)
        {
            ValidateIntegerField(dto.RegularTeacher, "RegularTeacher");
            ValidateIntegerField(dto.NonRegularTeacher, "NonRegularTeacher");
            ValidateIntegerField(dto.NonRegularProf, "NonRegularProf");
            ValidateIntegerField(dto.NonRegularAp, "NonRegularAp");
            ValidateIntegerField(dto.NonRegularAsstProf, "NonRegularAsstProf");
            ValidateIntegerField(dto.NonRegularInstructor, "NonRegularInstructor");
        }

        private void ValidateIntegerField(string value, string fieldName)
        {
            if (!int.TryParse(value, out int intValue))
            {
                throw new ArgumentException($"{fieldName} must be a valid integer. Invalid value: {value}");
            }

            if (intValue < 0)
            {
                throw new ArgumentException($"{fieldName} must be non-negative. Invalid value: {intValue}");
            }
        }
    }
}
