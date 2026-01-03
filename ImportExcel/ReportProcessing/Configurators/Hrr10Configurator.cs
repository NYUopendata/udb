using ImportExcel.ReportProcessing;
using System;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr10Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR10";
        public override string FormTitle => "各種智慧財產權衍生運用總金額表(3月)";

        public override void ConfigureControls(GroupBox container, FormConfigurationContext context)
        {
            if (context?.SelectionChangedHandler == null)
                return;

            // Organize ComboBox
            ComboBox organize = new ComboBox();
            OrganizeCombo organizeCombo = new OrganizeCombo();
            organizeCombo.Binding("", organize, "IDNAME", "VALUE", -1, "請選擇");
            organize.Location = new System.Drawing.Point(10, 60);
            organize.SelectedIndexChanged += context.SelectionChangedHandler;
            container.Controls.Add(organize);
        }
    }
}
