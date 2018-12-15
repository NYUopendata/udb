using IP_Web.Service.Common.Email.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Common.Email.Template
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
<html>
<head>
    <title> 大專校院校務資訊公開 </title >
</head>
<body>
<p> 敬啟者 您好：</p>
 <p style = {'"'}margin-left:40px{'"'} >由於臨時接獲資料來源提供單位更新以下表件相關數據，請貴校重新進行數據檢核作業流程。</p>
<P>有關貴校以下表件數據需於107年12月14日下午20時重新更新與調整，爰此，請貴校重新檢核數值，作為教育部12月底公布之資訊：</P>
<br />
<p>1. 學5.日間學制本國學生出國進修交流人數-以「系(所)」統計</p>
<br />
<p>2. 教4-1.專任教師每週授課時數-以「系(所)」統計</p>
<br/>
<p>3. 教4-2.專任教師每週授課時數-以「校」統計</p>
<br/>
<p>4. 教10.公私立大專校院編制外專任教師平均支給數額與公立學校支給數額比較表-以「校」統計</p>
<br />
<P>以上說明，造成不便請多多包涵</P>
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