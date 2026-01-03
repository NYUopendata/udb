using ImportExcel.ReportProcessing;
using System;
using System.Data;
using System.Windows.Forms;

namespace ImportExcel.ReportProcessing.Configurators
{
    public class Hrs14Configurator : FormConfiguratorBase
    {
        public override string ReportType => "HRS14";
        public override string FormTitle => "畢業生人數統計表匯入作業";

        public override void ConfigureControls(GroupBox container, FormConfigurationContext context)
        {
            if (context?.AgentConnection == null || context.SelectionChangedHandler == null)
                return;

            // Status ComboBox
            ComboBox status = new ComboBox();
            string sql = @"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='STUDENT_STATUS' AND ACTIVE='Y'";
            DataTable dt = context.AgentConnection.GetDataReader(sql, "");
            status.DataSource = dt;
            status.DisplayMember = "DATA_NAME";
            status.ValueMember = "DATA_ID";
            status.SelectedIndex = -1;
            status.Location = new System.Drawing.Point(10, 30);
            status.SelectedIndexChanged += context.SelectionChangedHandler;
            container.Controls.Add(status);

            // Gender ComboBox
            ComboBox h14Gender = new ComboBox();
            GenderCombo h14Genderdata = new GenderCombo();
            h14Genderdata.Binding("", h14Gender, "IDNAME", "VALUE", -1, "請選擇");
            h14Gender.Location = new System.Drawing.Point(10, 60);
            h14Gender.SelectedIndexChanged += context.SelectionChangedHandler;
            container.Controls.Add(h14Gender);
        }
    }
}
