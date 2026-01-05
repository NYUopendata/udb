using ImportExcel.Interface;
using ImportExcel.OpenData;
using ImportExcel.OpenData.Evaluation;
using ImportExcel.OpenData.Research;
using ImportExcel.OpenData.School;
using ImportExcel.OpenData.Student;
using ImportExcel.OpenData.SystemSetting;
using ImportExcel.OpenData.Teacher;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using ImportExcel.StatService;
using ImportExcel.Ulist;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Windows.Forms;

namespace ImportExcel
{
    public enum ConnectionName
    {
        None = 0,
        IP_Conn = 1,
        HEIP_Conn = 2,
    }

    public partial class RptImportTime : Form
    {
        public string strSumType = "";         //補登類型
        private string strFormName = "";                //畫面名稱
        private Dictionary<string, string> DynamicArgList;
        private Agent_Conn AC = new Agent_Conn();
        private IUniversityQueryService _university;
        private IEduSystemQueryService _eduSystem;
        private IPeriodQueryService _period;
        private InputDataAction<STAT_STUDENT_STATISTICS> _statStudentStatistics;
        private ISysSequenceService _sysSequence;
        private Dictionary<string, Action> _processDateHandlers;
        private ReportProcessorFactory _processorFactory;
        private FormConfiguratorFactory _configuratorFactory;
        public RptImportTime(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            InputDataAction<STAT_STUDENT_STATISTICS> FrmStatStudentStatistics,
            ISysSequenceService sysSequence
            )
        {
            _university = universityQueryService;
            _sysSequence = sysSequence;
            string defaultConnection = ConfigurationManager.AppSettings["DefaultConnectionStringName"];
            if (defaultConnection == ConnectionName.HEIP_Conn.ToString())
            {
                
                _eduSystem = new EduSystemQuerySerivce();
                _period = periodQueryService;
            }
            InitializeComponent();
            _statStudentStatistics = FrmStatStudentStatistics;

            // Initialize the processor factory with registered processors
            _processorFactory = new ReportProcessorFactory();
            ReportProcessorConfiguration.RegisterAllProcessors(
                _processorFactory,
                _university,
                _eduSystem,
                _period,
                AC,
                _sysSequence,
                _statStudentStatistics);

            // Initialize the configurator factory with registered configurators
            _configuratorFactory = new FormConfiguratorFactory();
            FormConfiguratorConfiguration.RegisterAllConfigurators(_configuratorFactory);
        }

        #region Close Form

        private void CloseForm(string strErrType)
        {
            if (strErrType == "Err")
            {
                MessageBox.Show(this, AC.ShowErrMsg(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (strErrType == "OK")
            {
                MessageBox.Show(this, AC.ShowErrMsg(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        #endregion Close Form

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (!AC.DisConnDB())
            {
                CloseForm("Err");
                return;
            }

            AC.SetErrMsg(strFormName + "結束");
            AC.WriteLog();
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            AC.SetErrMsg(strFormName + " Agent Start!");
            AC.WriteLog();

            #region CheckData

            if (!CheckData())
            {
                CloseForm("Err");
                return;
            }

            #endregion CheckData

            #region PROCESS RESUMMARY

            ProcessDate(sender, e);

            #endregion PROCESS RESUMMARY
        }

        private void ProcessDate(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            // Try using the new factory pattern first
            if (_processorFactory != null && _processorFactory.IsRegistered(strSumType))
            {
                try
                {
                    var processor = _processorFactory.Create(strSumType);
                    var result = processor.Process(DynamicArgList);

                    Cursor.Current = Cursors.Arrow;

                    if (result.Success)
                    {
                        AC.SetErrMsg(strFormName + " 處理成功");
                        AC.WriteLog();
                        CloseForm("OK");
                    }
                    else
                    {
                        AC.SetErrMsg(strFormName + " 處理失敗: " + result.ErrorMessage);
                        AC.WriteLog();
                        CloseForm("Err");
                    }

                    return;
                }
                catch (Exception ex)
                {
                    AC.SetErrMsg(strFormName + " Factory Err:" + ex.Message);
                    AC.WriteLog();
                    CloseForm("Err");
                    Cursor.Current = Cursors.Arrow;
                    return;
                }
            }

            // If no processor is registered, log error and return
            AC.SetErrMsg(strFormName + " 未註冊處理器: " + strSumType);
            AC.WriteLog();
            CloseForm("Err");
            Cursor.Current = Cursors.Arrow;
        }

        #region Check Redo Input Data

        private bool CheckData()
        {
            return true;
        }

        #endregion Check Redo Input Data

        private void ShowFormName()
        {
            // Try using the new configurator factory first
            if (_configuratorFactory != null && _configuratorFactory.IsRegistered(strSumType))
            {
                try
                {
                    var configurator = _configuratorFactory.Create(strSumType);
                    strFormName = configurator.FormTitle;

                    // Create context for complex configurators
                    var context = new FormConfigurationContext
                    {
                        AgentConnection = AC,
                        SelectionChangedHandler = new EventHandler(ComboBox_SelectedIndexChanged),
                        DynamicArgList = DynamicArgList
                    };

                    // Configure controls (simple configurators ignore the context)
                    configurator.ConfigureControls(RptConditionGroup, context);

                    this.Text = strFormName;
                    return;
                }
                catch (Exception ex)
                {
                    // Log error and fall back to default
                    System.Diagnostics.Debug.WriteLine($"Configurator error for {strSumType}: {ex.Message}");
                }
            }

            // If no configurator registered, use default title
            strFormName = "整合平台匯入作業";
            this.Text = strFormName;
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox DropdownList = (ComboBox)sender;
            string Text = DropdownList.Text.ToString();
            string Value = DropdownList.SelectedValue.ToString();
            if (!DynamicArgList.ContainsKey(Text))
                DynamicArgList.Add(Text, Value);
        }

        private void RptImportTime_Load(object sender, EventArgs e)
        {
            try
            {
                ShowFormName(); //顯示表單名稱
                DynamicArgList = new Dictionary<string, string>();

                #region WriteLog

                AC.SetErrMsg(strFormName + "開啟");
                AC.WriteLog();

                #endregion WriteLog

                #region ConnDB

                if (!AC.ConnDb())
                {
                    CloseForm("Err");
                    return;
                }

                #endregion ConnDB

                return;
            }
            catch (Exception ex)
            {
                #region proecess err

                AC.SetErrMsg(strFormName + " Err:" + ex.Message);
                AC.WriteLog();
                CloseForm("Err");

                #endregion proecess err
            }
        }
    }
}
