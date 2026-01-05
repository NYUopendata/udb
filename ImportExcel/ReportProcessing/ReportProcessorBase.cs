using ImportExcel.Interface;
using System;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Base class for all report processors, providing common functionality.
    /// Derived classes should implement the ProcessInternal method to provide
    /// specific processing logic for their report type.
    /// </summary>
    public abstract class ReportProcessorBase : IReportProcessor
    {
        /// <summary>
        /// Gets the report type identifier.
        /// </summary>
        public abstract string ReportType { get; }

        /// <summary>
        /// Gets the display name of the form/report.
        /// </summary>
        public abstract string FormName { get; }

        /// <summary>
        /// Processes the report with the provided dynamic arguments.
        /// This method handles common pre/post processing and delegates
        /// to ProcessInternal for specific logic.
        /// </summary>
        /// <param name="dynamicArgList">Dictionary containing dynamic arguments.</param>
        /// <returns>A Result indicating success or failure with error details.</returns>
        public Result Process(Dictionary<string, string> dynamicArgList)
        {
            try
            {
                // Validate arguments
                var validationResult = ValidateArguments(dynamicArgList);
                if (!validationResult.Success)
                {
                    return validationResult;
                }

                // Process the report
                ProcessInternal(dynamicArgList);

                // Return success
                return Result.Ok();
            }
            catch (Exception ex)
            {
                HandleError(ex);
                return Result.Fail($"{FormName} processing failed: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Derived classes implement this method to provide report-specific processing logic.
        /// </summary>
        /// <param name="dynamicArgList">Dictionary containing dynamic arguments.</param>
        protected abstract void ProcessInternal(Dictionary<string, string> dynamicArgList);

        /// <summary>
        /// Validates the provided arguments before processing.
        /// Override in derived classes to add specific validation logic.
        /// </summary>
        /// <param name="dynamicArgList">Dictionary containing dynamic arguments.</param>
        /// <returns>A Result indicating whether validation passed or failed.</returns>
        protected virtual Result ValidateArguments(Dictionary<string, string> dynamicArgList)
        {
            if (dynamicArgList == null)
            {
                return Result.Fail($"Dynamic argument list cannot be null for {ReportType}");
            }

            return Result.Ok();
        }

        /// <summary>
        /// Handles errors that occur during processing.
        /// Override in derived classes to add custom error handling.
        /// </summary>
        /// <param name="ex">The exception that occurred.</param>
        protected virtual void HandleError(Exception ex)
        {
            // Log error (can be enhanced with logging framework)
            System.Diagnostics.Debug.WriteLine($"Error processing {ReportType}: {ex.Message}");
        }
    }
}
