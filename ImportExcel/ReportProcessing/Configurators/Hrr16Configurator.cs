using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr16Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR16";
        public override string FormTitle => "專任教師展演活動明細表(3月)";

        // No additional controls needed - title-only configuration
    }
}
