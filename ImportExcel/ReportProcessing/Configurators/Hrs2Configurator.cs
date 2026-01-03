using ImportExcel.ReportProcessing;
using System;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrs2Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRS2";
        public override string FormTitle => "原住民人數統計表匯入作業";

        public override void ConfigureControls(GroupBox container, FormConfigurationContext context)
        {
            if (context?.SelectionChangedHandler == null)
                return;

            // Grade ComboBox
            ComboBox grade = new ComboBox();
            GradeCombo gradedata = new GradeCombo();
            gradedata.Binding("", grade, "IDNAME", "VALUE", -1, "請選擇");
            grade.SelectedIndexChanged += context.SelectionChangedHandler;
            grade.Location = new System.Drawing.Point(10, 30);
            container.Controls.Add(grade);

            // Gender ComboBox
            ComboBox gender = new ComboBox();
            GenderCombo genderdata = new GenderCombo();
            genderdata.Binding("", gender, "IDNAME", "VALUE", -1, "請選擇");
            gender.Location = new System.Drawing.Point(10, 60);
            gender.SelectedIndexChanged += context.SelectionChangedHandler;
            container.Controls.Add(gender);
        }
    }
}
