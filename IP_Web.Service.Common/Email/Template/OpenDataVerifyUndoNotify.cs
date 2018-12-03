using IP_Web.Service.Common.Email.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Common.Email.Template
{
    public class OpenDataVerifyUndoNotify : IEmailNotification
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
<html>
<head>
    <title> 大專校院校務資訊公開 </title >
</head>
<body>
<p> 敬啟者 您好：</p>
 <p style = {'"'}margin-left:40px{'"'} >有關107年度大專校院校務資訊公開第一階段公布項目，{_view.Name}仍有{UndoReportListCount}張表冊尚未完成檢核，未完成檢核表冊之清單明細如下：</p>
{UndoReportList}
<p>請貴校務必於12/17下午5時前，完成相關表冊數據檢核及完成上傳核章總表。</p>
<br />
<p style = {'"'}margin-left:60px{'"'}>敬請 道安</p>
<br />
<p style ={'"'}float:right{'"'}>大專校院校務資訊公開作業小組 敬上</p>
<br />
<br />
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

        public string UnitKey { get; set; }

        public string UndoReportList { get; set; }

        public int UndoReportListCount { get; set; }

        public ContactInfo _view { get; set; }

        public OpenDataVerifyUndoNotify(ContactInfo view)
        {
            _view = view;
        }
    }
}