using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrs4Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRS4";
        public override string FormTitle => "整合平台匯入作業";

        // No additional controls needed - title-only configuration
    }
}
