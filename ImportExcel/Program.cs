using IP_Web.DataAccess.IP;
using Microsoft.Office.Core;
using System;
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

    }
}