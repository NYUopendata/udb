using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;

namespace OpenData.Areas.Backend.Models
{
    public class DigitalSignature
    {
        public void ExportCertToBase64()
        {
            var certificate = new System.Security.Cryptography.X509Certificates.X509Certificate2("c:\\temp\\Signing Cert.pfx", "XXXXXXXXXXXXXX", X509KeyStorageFlags.Exportable);

            StringBuilder builder = new StringBuilder();

            builder.AppendLine("-----BEGIN CERTIFICATE-----");
            builder.AppendLine(Convert.ToBase64String(certificate.Export(X509ContentType.Pkcs12, "XXXXXXXXXXXXXX"), Base64FormattingOptions.InsertLineBreaks));
            builder.AppendLine("-----END CERTIFICATE-----");

            Console.WriteLine(builder.ToString());


        }

        public void ImportCertFromBase64()
        {
            var rawSIgningCert = @"
          -----BEGIN CERTIFICATE-----
          MIIDLzCCAhegAwIBAgIQJAw.......
          -----END CERTIFICATE-----
          ";


            var certBytes = Encoding.UTF8.GetBytes(rawSIgningCert);
            var signingcert = new System.Security.Cryptography.X509Certificates.X509Certificate2(
            certBytes, "XXXXXXXXXXXXXX",
            System.Security.Cryptography.X509Certificates.X509KeyStorageFlags.Exportable);

        }

    }
}