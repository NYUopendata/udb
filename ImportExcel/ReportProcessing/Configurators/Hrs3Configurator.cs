using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrs3Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRS3";
        public override string FormTitle => "港澳生、陸生學生人數統計表";

        // No additional controls needed - title-only configuration
    }
}
