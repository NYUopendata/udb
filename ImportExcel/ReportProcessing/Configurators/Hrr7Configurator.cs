using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr7Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR7";
        public override string FormTitle => "學校承接產學計畫經費統計表";

        // No additional controls needed - title-only configuration
    }
}
