using ImportExcel.Domain.System;
using System;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing
{
    /// <summary>
    /// Provides contextual dependencies needed by form configurators for creating dynamic controls.
    /// </summary>
    public class FormConfigurationContext
    {
        /// <summary>
        /// Database connection for querying data sources (ComboBox populations, etc.).
        /// </summary>
        public Agent_Conn AgentConnection { get; set; }

        /// <summary>
        /// Event handler for ComboBox selection changes to update DynamicArgList.
        /// </summary>
        public EventHandler SelectionChangedHandler { get; set; }

        /// <summary>
        /// Dynamic argument list for passing selected values to processors.
        /// </summary>
        public Dictionary<string, string> DynamicArgList { get; set; }
    }
}
