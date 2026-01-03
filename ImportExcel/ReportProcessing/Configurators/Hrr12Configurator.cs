using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr12Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR12";
        public override string FormTitle => "擔任產學合作計畫／委訓計畫主持人數統計表(3月)";

        // No additional controls needed - title-only configuration
    }
}
