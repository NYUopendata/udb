using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class HrsC1Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRSC1";
        public override string FormTitle => "校舍建築物（含自有宿舍）面積統計表";

        // No additional controls needed - title-only configuration
    }
}
