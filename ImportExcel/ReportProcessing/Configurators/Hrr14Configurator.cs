using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr14Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR14";
        public override string FormTitle => "專任教師發表研討會論文明細表(3月)";

        // No additional controls needed - title-only configuration
    }
}
