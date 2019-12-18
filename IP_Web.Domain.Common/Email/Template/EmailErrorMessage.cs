using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Email.Template
{
    public class EmailErrorMessage
    {
        public const string Title = "資訊公開之教11 重新調整數值公布事宜";
        public const string Content = "經教育部技術及職業教育司108年12月16日通知，關於大專校院校務資訊公開之「教11.編制外專任教師數及其比率-以「校」統計數據」因目前專任教師數(不含其他教師)一欄位未包括編制外(專案教師、專業技術人員、專業技術教師)專任教師數(不包括其他教師)，爰進行重新調整公布數值，爰此，該表冊毋須於資訊公開平臺進行數據檢核。有關貴校前揭「教11」數據，將由教育部技術及職業教育司或技專校院校務資料庫另案與學校進行確認。";
        private Dictionary<string, MessageItem> MessageList;
        public EmailErrorMessage()
        {
        }
    }

    public class MessageItem
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public MessageItem(string title,string content)
        {
            Title = title;
            Content = content;
        }
    }
}
