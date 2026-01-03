using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrf8Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRF8";
        public override string FormTitle => "教育經費收支預、決算統計表";

        // No additional controls needed - title-only configuration
    }
}
