using ImportExcel.ReportProcessing;
using System;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrr8Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRR8";
        public override string FormTitle => "學校產學合作單位統計表(3月)";

        public override void ConfigureControls(GroupBox container, FormConfigurationContext context)
        {
            if (context?.SelectionChangedHandler == null)
                return;

            // ProjectKind ComboBox
            ComboBox projectKind = new ComboBox();
            Research8Combo_PROJECT_KIND projectKindCombo = new Research8Combo_PROJECT_KIND();
            projectKindCombo.Binding("", projectKind, "IDNAME", "VALUE", -1, "請選擇");
            projectKind.Location = new System.Drawing.Point(10, 60);
            projectKind.SelectedIndexChanged += context.SelectionChangedHandler;
            container.Controls.Add(projectKind);

            // Object ComboBox
            ComboBox obj = new ComboBox();
            Research8Combo_OBJECT objectCombo = new Research8Combo_OBJECT();
            objectCombo.Binding("", obj, "IDNAME", "VALUE", -1, "請選擇");
            obj.Location = new System.Drawing.Point(10, 90);
            obj.SelectedIndexChanged += context.SelectionChangedHandler;
            container.Controls.Add(obj);
        }
    }
}
