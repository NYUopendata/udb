using ImportExcel.Interface;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Base class for form configurators that provides common functionality.
    /// </summary>
    public abstract class FormConfiguratorBase : IFormConfigurator
    {
        public abstract string ReportType { get; }
        public abstract string FormTitle { get; }

        /// <summary>
        /// Configures controls for the form. Base implementation does nothing (title-only).
        /// </summary>
        public virtual void ConfigureControls(GroupBox container)
        {
            // Default: no controls to add (title-only configuration)
        }

        /// <summary>
        /// Configures controls for the form with additional context.
        /// Base implementation delegates to the parameterless version.
        /// </summary>
        public virtual void ConfigureControls(GroupBox container, FormConfigurationContext context)
        {
            // Default: delegate to parameterless version (for simple configurators)
            ConfigureControls(container);
        }
    }
}
