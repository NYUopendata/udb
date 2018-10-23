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
            // Usage sample

            try

            {
                // Sign text
                byte[] signature = Sign("Test", "cn=my cert subject");
                // Verify signature. Testcert.cer corresponds to "cn=my cert subject"
                if (Verify("Test", signature, @"E:\Doc\testcert.cer"))

                {
                    Console.WriteLine("Signature verified");
                }
                else
                {
                    Console.WriteLine("ERROR: Signature not valid!");
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine("EXCEPTION: " + ex.Message);
            }
            //Console.ReadKey();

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

        static byte[] Sign(string text, string certSubject)

        {

            // Access Personal (MY) certificate store of current user

            X509Store my = new X509Store(StoreName.My, StoreLocation.CurrentUser);

            my.Open(OpenFlags.ReadOnly);


            // Find the certificate we'll use to sign

            RSACryptoServiceProvider csp = null;

            foreach (X509Certificate2 cert in my.Certificates)

            {

                if (cert.Subject.Contains(certSubject))

                {

                    // We found it.

                    // Get its associated CSP and private key

                    csp = (RSACryptoServiceProvider)cert.PrivateKey;

                }

            }

            if (csp == null)

            {

                throw new Exception("No valid cert was found");

            }


            // Hash the data

            SHA1Managed sha1 = new SHA1Managed();

            UnicodeEncoding encoding = new UnicodeEncoding();

            byte[] data = encoding.GetBytes(text);

            byte[] hash = sha1.ComputeHash(data);


            // Sign the hash

            return csp.SignHash(hash, CryptoConfig.MapNameToOID("SHA1"));

        }


        static bool Verify(string text, byte[] signature, string certPath)

        {

            // Load the certificate we'll use to verify the signature from a file

            X509Certificate2 cert = new X509Certificate2(certPath);

            // Note:

            // If we want to use the client cert in an ASP.NET app, we may use something like this instead:

            // X509Certificate2 cert = new X509Certificate2(Request.ClientCertificate.Certificate);


            // Get its associated CSP and public key

            RSACryptoServiceProvider csp = (RSACryptoServiceProvider)cert.PublicKey.Key;


            // Hash the data

            SHA1Managed sha1 = new SHA1Managed();

            UnicodeEncoding encoding = new UnicodeEncoding();

            byte[] data = encoding.GetBytes(text);

            byte[] hash = sha1.ComputeHash(data);


            // Verify the signature with the hash

            return csp.VerifyHash(hash, CryptoConfig.MapNameToOID("SHA1"), signature);

        }


    }
}