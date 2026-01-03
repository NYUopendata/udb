using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr2Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR2";
        public override string FormTitle => "專任教師獲頒榮譽獎項統計表";

        // No additional controls needed - title-only configuration
    }
}
