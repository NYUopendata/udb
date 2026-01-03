using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.Interface
{
    /// <summary>
    /// Defines the contract for processing a specific report type.
    /// Each report type should have its own implementation of this interface.
    /// </summary>
    public interface IReportProcessor
    {
        /// <summary>
        /// Gets the unique identifier for the report type this processor handles.
        /// </summary>
        string ReportType { get; }

        /// <summary>
        /// Gets the display name of the form/report.
        /// </summary>
        string FormName { get; }

        /// <summary>
        /// Processes the report with the provided dynamic arguments.
        /// </summary>
        /// <param name="dynamicArgList">Dictionary containing dynamic arguments passed to the processor.</param>
        /// <returns>A Result indicating success or failure with error details.</returns>
        Result Process(Dictionary<string, string> dynamicArgList);
    }
}
