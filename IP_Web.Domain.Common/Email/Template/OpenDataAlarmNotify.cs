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
                有關「教 9. 私立學校編制內專任教師平均支給數額與公立學校給數額比較表 (校)」欄位「編制內專任教師支給數額之平均支給數額」
，原提供數據「僅呈現學術研究加給部分」，爰重新提供加計學校聘任「編制內」【包括一般教師、專業技術人員與專業及技術教師】
各聘任職級之【教授；副教授；助理教授；講師(聘書職級)】本薪最低一級數額，請貴校儘速逕至「大專校院資訊公開平臺」下載更新後數據確認，
完成資料下載及數據檢核者，請以「電子郵件」寄至kt0711@mail.moe.gov.tw信箱，並回復「已收到數據更新通知並重新檢核數據無誤」。
        </td>
    </tr>
</table>
<br />
<p>如有疑義，請洽02-77366347教育部郭小姐。</p>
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