using IP_Web.Domain.Common.Email.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Email.Template
{
    public class HedbUlistErrorNotify:IEmailNotification
    {
        private string _To { get; set; }

        public string To { get; set; }

        public string Subject => _view.Subject;

        public string Body => $@"
<html>
<head>
    <title> 大專校院校務資訊公開 </title >
</head>
<body>
<p> 敬啟者 您好：</p>
<p>1.學校所填報之資料將呈現於大專校院一覽表網站(https://ulist.moe.gov.tw/Home/index)，故懇請貴校協助確認資料正確性。</p>
<p>2.經檢核比對有疑義，請參閱檢核結果及備註欄位說明，煩請再次確認是否正確無誤，謝謝。</p>
<p>※如貴校需修正資料，請由「貴校業務總承辦人」於即日起至110年11月22日下午5時止，逕至校務資料庫資訊網(https://hedb.moe.edu.tw/)提出「統一修正申請」，並於統一修正期間內修正完畢。</p>
<br />
<p style ={'"'}margin-left:0px{'"'}>大專校院校務一覽表作業小組 敬上</p>
<table style ={'"'}float:left{'"'}>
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
            <td>Add：64002  雲林縣斗六市鎮南里16鄰大學路3段123號</td>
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

        public HedbUlistErrorNotify(ContactInfo view)
        {
            _view = view;
        }
    }
    public class TechUlistErrorNotify : IEmailNotification
    {
        private string _To { get; set; }

        public string To { get; set; }

        public string Subject => _view.Subject;

        public string Body => $@"
<html>
<head>
    <title> 大專校院校務資訊公開 </title >
</head>
<body>
<p> 敬啟者 您好：</p>
<p>1.學校所填報之資料將呈現於大專校院一覽表網站(https://ulist.moe.gov.tw/Home/index)，故懇請貴校協助確認資料正確性。</p>
<p>2.經檢核比對有疑義，請參閱檢核結果及備註欄位說明，煩請再次確認是否正確無誤，謝謝。</p>
<p>※如貴校需修正資料，請於即日起至110年11月22日，逕至校務基本資料庫資訊網(https://www.tvedb.yuntech.edu.tw/)提出申請及修正，並於修正期間內修正完畢。</p>
<br />
<p style ={'"'}margin-left:0px{'"'}>大專校院校務一覽表作業小組 敬上</p>
<table style ={'"'}float:left{'"'}>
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
            <td>Add：64002  雲林縣斗六市鎮南里16鄰大學路3段123號</td>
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

        public TechUlistErrorNotify(ContactInfo view)
        {
            _view = view;
        }
    }
}
