using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using Microsoft.Office.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace ImportExcel
{
    internal static class Program
    {
        //<summary>
        //應用程式的主要進入點。
        //</summary>
        //[STAThread]
        //private static void Main()
        //{
        //    Application.EnableVisualStyles();
        //    Application.SetCompatibleTextRenderingDefault(false);
        //    Application.Run(new Form1());
        //}

        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Agent_Conn agentConn = new Agent_Conn();
            try
            {
                string strMode = "";
                string strRunType = "";
                if (args.Length > 0)
                {
                    for (int i = 0; i < args.Length; i++)
                    {
                        if (args[i].Substring(0, 2) == "-M")
                            strRunType = args[i];
                    }
                    string[] aryRunType = strRunType.Split(':');
                    if (aryRunType[1] == "A")
                    {
                        strMode = "Y";
                        string strTale = "";
                        for (int i = 0; i < args.Length; i++)
                        {
                            if (args[i].Substring(0, 2) == "-T")
                                strTale = args[i];
                        }
                        string[] aryAgent = strTale.Split(':');
                        for (int i = 1; i < aryAgent.Length; i++)
                        {
                            switch (aryAgent[i].ToUpper())
                            {
                                case Procedure.Heip_Rpt_Student14Agent:
                                    Application.Run(new FrmRptStudetnt14(strMode));
                                    break;
                            }
                        }
                    }
                    else
                        Application.Run(new AgentMain());
                }
            }
            catch (Exception ex)
            {
                agentConn.SetErrMsg(ex.Message);
                agentConn.WriteLog();
                agentConn.SetErrMsg(ex.StackTrace);
                agentConn.WriteLog();

                return;
            }
        }


        public static void CreateAuditResult()
        {
            UniversityMtlService mtl = new UniversityMtlService();
            SysUserService userService = new SysUserService();
            SysSequenceService seqService = new SysSequenceService();
            QaOpenDataStatAuditResultService auditResultService = new QaOpenDataStatAuditResultService( new QaOpenDataStatAuditResult(),new QaOpenDataStatAuditResultLog());
            IEnumerable<SysUserViewModel> users2 = userService.GetAll();
            IEnumerable <SysUserViewModel> users= userService.GetAll(x => x.ORGAN_ID != "N");
           
            foreach (var user in users)
            {
                string universityKey = "-";
                if (mtl.GetCurrentUniversityList().Any(x => x.STAT_UNIVERSITY_ID == user.ORGAN_ID))
                {
                    universityKey = mtl.GetCurrentUniversityList().Where(x => x.STAT_UNIVERSITY_ID == user.ORGAN_ID).FirstOrDefault().UNIVERSITY_KEY;
                }
                
                var alreadyAudit =auditResultService.GetAll(x => x.QA_OPENDATA_STAT_KEY == "00001745DD0D" && x.UNIVERSITY_KEY == universityKey);
                if(alreadyAudit==null || alreadyAudit.Count()==0 && universityKey != "-")
                {
                    QaOpenDataStatAuditResultViewModel auditModel = new QaOpenDataStatAuditResultViewModel();
                    auditModel.AUDIT_RESULT_KEY = seqService.GetsysKey("SEQ_RPT"); ;
                    auditModel.AUDIT_RESULT_SERIAL_KEY = 1;
                    auditModel.QA_OPENDATA_STAT_KEY = "00001745DD0D";
                    auditModel.ERROR_ID = "已檢核";
                    auditModel.COMMENT = "由教育部再另行確認";
                    auditModel.ACTIVE = "Y";
                    auditModel.TRX_MODE = "AddNew";
                    auditModel.TRX_DATE = seqService.GetSysDateTime();
                    auditModel.TRX_USER_KEY = user.USER_KEY;
                    auditModel.TRX_USER_SERIAL_KEY = 1;
                    auditModel.UNIVERSITY_KEY = universityKey;
                    auditModel.LOCAL_HOST_IP = "127.0.0.1";
                    auditModel.LOCAL_HOST_NAME = "Robot";
                    auditResultService.Add(auditModel);
                }
            }
        }

    }
}