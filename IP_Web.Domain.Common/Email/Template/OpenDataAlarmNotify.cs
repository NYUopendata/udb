using IP_Web.Domain.Common.Email.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Email.Template
{
    public class OpenDataAlarmNotify : IEmailNotification
    {
        private string _To { get; set; }

        public string To
        {
            get
            {
                if (string.IsNullOrEmpty(_To))
                    return ConfigurationManager.AppSettings["ContactFormTo"];
                else
                    return _To;
            }
            set { _To = value; }
        }

        public string Subject => _view.Subject;

        public string Body => $@"
<html >
<head>
    <title> 大專校院校務資訊公開 </title >
</head>
<body>
<p> 敬啟者 您好：</p>
<table>
    <tr>
        <td style = {'"'}text-indent: 2em;{'"'}>
            <p>有關教育部113學年度大專校院校務資訊公開平臺之資料檢核作業，教育部人事處修正【教14.公立學校、政府機關(構)退休再任私立學校人數-以「校」統計】數據，請儘速至檢核平臺【完整下載】確認，若有疑問請洽人事處洪偉傑先生02-77365943 。</p>
        </td>
    </tr>
</table>
<br/>
<p style ={'"'}margin-left:0px{'"'}>大專校院校務資訊公開作業小組 敬上</p>
<table style ={'"'}float:left{'"'}>
        <tr>
            <td>------------------------------------------------------------------</td>
        </tr>
        <tr>
            <td>大專校院校務資訊公開作業小組</td>
        </tr>
        <tr>
            <td>Tel：05-5342601#5370</td>
        </tr>
        <tr>
            <td>E-Mail：opendata@yuntech.edu.tw</td>
        </tr>
        <tr>
            <td>------------------------------------------------------------------</td>
        </tr>
    </table>
</body>
</html>";

        public string DownloadFile { get; set; }

        public string Email => _view.Email;

        public string UnitKey { get; set; }

        public string UndoReportList { get; set; }

        public string UndoReportListContent { get; set; }

        public string UndoUploadSignatureFileContent { get; set; }

        public ContactInfo _view { get; set; }
        public string CC { get; set; }

        public OpenDataAlarmNotify(ContactInfo view)
        {
            _view = view;
        }
    }
}