using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrs8DConfigurator : FormConfiguratorBase
    {
        public override string ReportType => "HRS8D";
        public override string FormTitle => "整合平台匯入作業";

        // No additional controls needed - title-only configuration
    }
}
