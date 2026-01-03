using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrf1Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRF1";
        public override string FormTitle => "收支餘絀預、決算表";

        // No additional controls needed - title-only configuration
    }
}
