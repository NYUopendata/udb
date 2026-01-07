using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears.Commands
{
    public class FullTimeTeacherArrearsImportSpecification
    {
        private static readonly HashSet<string> ValidSemesters = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "1",
            "2",
            "上",
            "下"
        };

        private static readonly HashSet<string> ValidHasBackPay = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Y",
            "N",
            "是",
            "否"
        };

        public void Validate(ImportFullTimeTeacherArrearsCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            if (command.Rows == null)
                throw new ArgumentNullException(nameof(command.Rows), "Rows collection cannot be null");

            var rows = command.Rows.ToList();
            if (!rows.Any())
                throw new InvalidOperationException("No full-time teacher arrears data to import");

            var rowIndex = 0;
            foreach (var row in rows)
            {
                rowIndex++;
                if (row == null)
                {
                    throw new ValidationException($"Row {rowIndex} is null");
                }

                RequireField(row.Year, nameof(row.Year), rowIndex);
                RequireField(row.Semester, nameof(row.Semester), rowIndex);
                RequireField(row.UniversityId, nameof(row.UniversityId), rowIndex);
                RequireField(row.DepartmentId, nameof(row.DepartmentId), rowIndex);
                RequireField(row.DepartmentName, nameof(row.DepartmentName), rowIndex);
                RequireField(row.Name, nameof(row.Name), rowIndex);
                RequireField(row.HasBackPay, nameof(row.HasBackPay), rowIndex);

                if (!ValidSemesters.Contains(row.Semester?.Trim()))
                    throw new ValidationException("Semester must be 1, 2, 上, or 下");

                if (!ValidHasBackPay.Contains(row.HasBackPay?.Trim()))
                    throw new ValidationException("HasBackPay must be Y, N, 是, or 否");
            }
        }

        private static void RequireField(string value, string fieldName, int rowIndex)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationException($"Required field {fieldName} is missing or empty at row {rowIndex}");
        }
    }
}
