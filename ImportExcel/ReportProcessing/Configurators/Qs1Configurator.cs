using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Qs1Configurator : FormConfiguratorBase
    {
        public override string ReportType => "QS1";
        public override string FormTitle => "一覽表停招";

        // No additional controls needed - title-only configuration
    }
}
