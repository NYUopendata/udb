using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr3Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR3";
        public override string FormTitle => "專任教師獲Fellow會士、院士榮譽獎項統計表";

        // No additional controls needed - title-only configuration
    }
}
