using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr15Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR15";
        public override string FormTitle => "專任教師發表專書(含創作作品集)資料明細表(3月)";

        // No additional controls needed - title-only configuration
    }
}
