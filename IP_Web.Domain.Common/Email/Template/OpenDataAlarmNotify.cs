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
            <p>資訊公開調整表冊如下，請重新下載確認：</p>
            <p>一、關於註冊率中「招生特色說明」欄位缺漏字已更新(共3張)：</p>
            <p>1.學12-1.新生(含境外生)註冊率-以「系(所)」統計</p>
            <p>2.學12-2.新生(含境外生)註冊率-以「校(含學制班別)」統計</p>
            <p>3.學12-3.新生(含境外生)註冊率-以「校」統計</p>
            <p>二、【一般大學、宗教研修學院】數據更新(共1張)：</p>
            <p>1.校17.學校課程數由專兼任教師授課數及其比率-以「校」統計</p>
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