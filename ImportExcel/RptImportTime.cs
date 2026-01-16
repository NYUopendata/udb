using ImportExcel.Interface;
using ImportExcel.Infrastructure.Abstractions;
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
        private Func<IUnitOfWork> _unitOfWorkFactory;
        private Dictionary<string, Action> _processDateHandlers;
        private ReportProcessorFactory _processorFactory;
        public RptImportTime(
            IPeriodQueryService periodQueryService,
            IUniversityQueryService universityQueryService,
            InputDataAction<STAT_STUDENT_STATISTICS> FrmStatStudentStatistics,
            ISysSequenceService sysSequence,
            Func<IUnitOfWork> unitOfWorkFactory
            )
        {
            _university = universityQueryService;
            _sysSequence = sysSequence;
            _unitOfWorkFactory = unitOfWorkFactory;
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
                _unitOfWorkFactory,
                _statStudentStatistics);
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
