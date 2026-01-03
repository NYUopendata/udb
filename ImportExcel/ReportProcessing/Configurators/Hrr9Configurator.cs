using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr9Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR9";
        public override string FormTitle => "專利、新品種、授權件數表(3月)";

        // No additional controls needed - title-only configuration
    }
}
