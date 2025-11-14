using IP_Web.Domain.Common.Email.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Email.Template
{
    public class UlistErrorNotify : IEmailNotification
    {
        private readonly string _correctionUrl;
        private readonly string _correctionDeadline;
        private readonly string _correctionDatabase;

        public string From { get; set; }
        public string Subject => _view.Subject;
        public string Body => GenerateEmailBody();
        public string DownloadFile { get; set; }
        public string To => _view.Email;
        public ContactInfo _view { get; set; }
        public string CC { get; set; }

        public UlistErrorNotify(
            ContactInfo view
            , string correctionDatabase
            , string correctionUrl
            , string correctionDeadline)
        {
            _view = view;
            _correctionUrl = correctionUrl;
            _correctionDeadline = correctionDeadline;
            _correctionDatabase = correctionDatabase;
        }

        private string GenerateEmailBody()
        {
            return $@"
<html>
<head>
    <title> 大專校院一覽表 </title>
</head>
<body>
<p> 敬啟者 您好：</p>
<p>1.學校所填報之資料將呈現於大專校院一覽表網站( https://udb.moe.edu.tw/ulist )，故懇請貴校協助確認資料正確性。</p>
<p>2.經檢核比對有疑義，請參閱【錯誤原因及來源資料表】，煩請再次確認是否正確無誤，謝謝。</p>
<p>3.關於學校/系所網址部分，經系統驗證判定為無效連結，若您確認在校務資料庫的網址資料是正確並且為有效連結，請您忽略網址錯誤的訊息，公開時將會以您最終填報在校務資料庫的資料呈現。</p>
<p>※如貴校需修正資料，請於即日起至{_correctionDeadline}，逕至{_correctionDatabase}( {_correctionUrl} )提出申請及修正，並於修正期間內修正完畢。</p>
<br />
<p style='margin-left:0px'>大專校院一覽表作業小組 敬上</p>
<table style='float:left'>
    <tr>
        <td>------------------------------------------------------------------</td>
    </tr>
    <tr>
        <td>大專校院一覽表作業小組</td>
    </tr>
    <tr>
        <td>Tel：05-5342601#5375</td>
    </tr>
    <tr>
        <td>E-Mail：heipuser@yuntech.edu.tw</td>
    </tr>
    <tr>
        <td>------------------------------------------------------------------</td>
    </tr>
</table>
</body>
</html>";
        }
    }
}