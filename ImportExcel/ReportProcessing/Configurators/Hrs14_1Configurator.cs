using ImportExcel.ReportProcessing;
using System;
using System.Data;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrs14_1Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRS14_1";
        public override string FormTitle => "畢業生人數統計表匯入作業";

        public override void ConfigureControls(GroupBox container, FormConfigurationContext context)
        {
            if (context?.AgentConnection == null || context.SelectionChangedHandler == null)
                return;

            // Status ComboBox
            ComboBox h14_1Status = new ComboBox();
            string h14_1sql = @"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='STUDENT_STATUS' AND ACTIVE='Y'";
            DataTable h14_1dt = context.AgentConnection.GetDataReader(h14_1sql, "");
            h14_1Status.DataSource = h14_1dt;
            h14_1Status.DisplayMember = "DATA_NAME";
            h14_1Status.ValueMember = "DATA_ID";
            h14_1Status.SelectedIndex = -1;
            h14_1Status.Location = new System.Drawing.Point(10, 30);
            h14_1Status.SelectedIndexChanged += context.SelectionChangedHandler;
            container.Controls.Add(h14_1Status);

            // Gender ComboBox
            ComboBox h14_1Gender = new ComboBox();
            GenderCombo h14_1Genderdata = new GenderCombo();
            h14_1Genderdata.Binding("", h14_1Gender, "IDNAME", "VALUE", -1, "請選擇");
            h14_1Gender.Location = new System.Drawing.Point(10, 60);
            h14_1Gender.SelectedIndexChanged += context.SelectionChangedHandler;
            container.Controls.Add(h14_1Gender);
        }
    }
}
