using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr13Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR13";
        public override string FormTitle => "專任教師發表專業學術期刊或學報論文統計表(3月)";

        // No additional controls needed - title-only configuration
    }
}
