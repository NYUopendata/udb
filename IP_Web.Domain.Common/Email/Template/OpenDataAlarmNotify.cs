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

        public string From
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
            <p>接獲教育部通知，本次檢核表冊中學20數據有誤，檢核平臺已重新更新數據，請各校於檢核平臺檢核作業中第3頁【學20.學生實習情形-以「系(所)」統計】點選開始檢核進入明細資料後下載.xlsx檔案，謝謝。</p>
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

        public string To => _view.Email;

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