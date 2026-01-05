using System;
using System.ComponentModel;
using System.Linq;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Extension methods for ReportType enum operations.
    /// </summary>
    public static class ReportTypeExtensions
    {
        /// <summary>
        /// Gets the Description attribute value from the enum member.
        /// </summary>
        public static string GetDescription(this ReportType reportType)
        {
            var field = reportType.GetType().GetField(reportType.ToString());
            if (field == null) return reportType.ToString();

            var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            return attribute?.Description ?? reportType.ToString();
        }

        /// <summary>
        /// Parses a string into a ReportType enum value by matching the Description attribute.
        /// </summary>
        /// <param name="reportTypeString">The string representation of the report type.</param>
        /// <returns>The corresponding ReportType enum value.</returns>
        /// <exception cref="ArgumentException">Thrown when no matching report type is found.</exception>
        public static ReportType ParseFromString(string reportTypeString)
        {
            var type = typeof(ReportType);
            foreach (var field in type.GetFields())
            {
                if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                {
                    if (attribute.Description == reportTypeString)
                        return (ReportType)field.GetValue(null);
                }
                else
                {
                    if (field.Name == reportTypeString)
                        return (ReportType)field.GetValue(null);
                }
            }

            throw new ArgumentException($"Report type '{reportTypeString}' is not supported.", nameof(reportTypeString));
        }

        /// <summary>
        /// Tries to parse a string into a ReportType enum value.
        /// </summary>
        public static bool TryParseFromString(string reportTypeString, out ReportType reportType)
        {
            try
            {
                reportType = ParseFromString(reportTypeString);
                return true;
            }
            catch
            {
                reportType = default;
                return false;
            }
        }
    }
}
