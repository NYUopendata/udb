using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.Interface
{
    /// <summary>
    /// Defines the contract for dynamically configuring form controls.
    /// Used for reports that require custom UI elements (ComboBoxes, TextBoxes, etc.).
    /// </summary>
    public interface IFormConfigurator
    {
        /// <summary>
        /// Gets the report type this configurator handles.
        /// </summary>
        string ReportType { get; }

        /// <summary>
        /// Gets the title to display for the configured form.
        /// </summary>
        string FormTitle { get; }

        /// <summary>
        /// Configures the controls within the provided container.
        /// </summary>
        /// <param name="container">The GroupBox or Panel to add controls to.</param>
        void ConfigureControls(GroupBox container);

        /// <summary>
        /// Configures the controls within the provided container with additional context.
        /// </summary>
        /// <param name="container">The GroupBox or Panel to add controls to.</param>
        /// <param name="context">Additional context for configuration (database access, event handlers, etc.).</param>
        void ConfigureControls(GroupBox container, FormConfigurationContext context);
    }
}
