using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class HrsC2Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRSC2";
        public override string FormTitle => "校地校舍面積統計表 ";

        // No additional controls needed - title-only configuration
    }
}
