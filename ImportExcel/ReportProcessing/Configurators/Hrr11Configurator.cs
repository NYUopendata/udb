using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr11Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR11";
        public override string FormTitle => "新創公司數統計表(3月)";

        // No additional controls needed - title-only configuration
    }
}
