using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Commands
{
    public class MoeNonRegularTeacherAvgSalaryImportSpecification
    {
        private static readonly HashSet<string> ValidOrganizations = new HashSet<string>
        {
            "編制內",
            "編制外",
        };

        public void Validate(ImportMoeNonRegularTeacherAvgSalaryCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            if (command.Rows == null)
                throw new ArgumentNullException(nameof(command.Rows), "Rows collection cannot be null");

            var rows = command.Rows.ToList();
            if (!rows.Any())
                throw new InvalidOperationException("No teacher average salary data to import");

            foreach (var row in rows)
            {
                if (row == null)
                    throw new ValidationException("Required field Row is missing or empty");

                ValidateRequiredField(nameof(row.Year), row.Year);
                ValidateRequiredField(nameof(row.UniversityId), row.UniversityId);
                ValidateRequiredField(nameof(row.Organization), row.Organization);
                ValidateRequiredField(nameof(row.TeacherType), row.TeacherType);
                ValidateRequiredField(nameof(row.RegularProSalary), row.RegularProSalary);
                ValidateRequiredField(nameof(row.RegularProRatio), row.RegularProRatio);
                ValidateRequiredField(nameof(row.RegularApSalary), row.RegularApSalary);
                ValidateRequiredField(nameof(row.RegularApRatio), row.RegularApRatio);
                ValidateRequiredField(nameof(row.RegularAsstProfSalary), row.RegularAsstProfSalary);
                ValidateRequiredField(nameof(row.RegularAsstProRatio), row.RegularAsstProRatio);
                ValidateRequiredField(nameof(row.RegularInstructorSalary), row.RegularInstructorSalary);
                ValidateRequiredField(nameof(row.RegularInstructorRatio), row.RegularInstructorRatio);

                var organization = row.Organization?.Trim();
                if (!string.IsNullOrEmpty(organization) && !ValidOrganizations.Contains(organization))
                    throw new ValidationException("Organization must be 編制內 or 編制外");
            }
        }

        private static void ValidateRequiredField(string fieldName, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationException($"Required field {fieldName} is missing or empty");
        }
    }
}
