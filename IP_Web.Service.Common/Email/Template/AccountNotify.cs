using IP_Web.Service.Common.Email.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Common.Email.Template
{
    public class AccountNotify : IEmailNotification
    {
        private string _To { get; set; }
        public string To {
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

        public string Body => $@"<html>
<head >
    <title > 大專校院校務資訊公開 </title >
</head >
<body>
    <p>{_view.JobTitle} {_view.Name} 您好：</p>
    <p style = {'"'}margin-left:40px{'"'} >您的「大專校院校務資訊公開」之登入帳號已建立完成，
請依下方資訊登入大專校院校務資訊公開，(<a href = { '"' }https://udb.moe.edu.tw/{'"'} target={'"'}_blank{'"'}>https://udb.moe.edu.tw/</a>，並完成「密碼修改作業」
，即可使用資訊公開數據檢核作業。謝謝。</p>
<p>1.您的帳號: {_view.Account}</p>
<p>2.您的公務信箱: {_view.Email}</p>
<p>3.您的密碼: {_view.PassWord}</p>
<p>4.敬請配合遵守以下規範：</p>
<table>
    <thead>
        <th></th>
    </thead>
    <tbody>
        <tr>
            <td>
                    (1)請申請者於登入前先行更改登入密碼（請以「英數」至少8碼為設定）後，方可使用本平台。
            </td>
        </tr>
        <tr>
            <td>
                    (2)	本帳號因公務而設立，僅提供申請人本人使用，請配合遵守「台灣學術網路管理規範」，勿將帳號借予他人使用、或是有任何營利之行為
                    ，如經查覺有借用情形，即停止該帳號使用權，本小組將不予受理帳號申請。
            </td>
        </tr>
        <tr>
            <td>
                    (3)  帳號使用期限：107年12月12日至107年12月17日載止。
            </td>
        </tr>
        <tr>
            <td>
                    (4)	本大專校院校務資訊公開僅供資訊公開承辦人使用；職務調整時煩請知會本作業小組。
            </td>
        </tr>
        <tr>
            <td>

            </td>
        </tr>
    </tbody>
</table>
<br />
<p style = {'"'}margin-left:60px{'"'}>敬請 道安</p>
    <br />
<p style ={'"'}
float:right{'"'}>大專校院校務資訊公開作業小組 敬上</p>
<br />
<br/>
<br />
<table style ={'"'}float:right{'"'}>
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
            <td>Add：64002  雲林縣斗六市鎮南里16鄰大學路3段123號</td>
        </tr>
        <tr>
            <td>------------------------------------------------------------------</td>
        </tr>
    </table>
</body>
</html>";

        public string DownloadFile { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public string Email => _view.Email;

        public ContactInfo _view { get; set; }

        public AccountNotify(ContactInfo view)
        {
            _view = view;
        }
    }
}
