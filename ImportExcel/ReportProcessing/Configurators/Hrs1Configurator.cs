using ImportExcel.ReportProcessing;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrs1Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRS1";
        public override string FormTitle => "正式學籍在學學生、轉學生、延畢生人數、全學年均在國外";

        // No additional controls needed - title-only configuration
    }
}
