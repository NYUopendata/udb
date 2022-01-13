using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Email.Template
{
    public class EmailErrorMessage
    {
        public const string Title = "資訊公開之教1-5 	教1-5.專任教師數-以「校(編制內外、學位別)」統計 重新調整數值公布事宜";
        public const string Content = "數據中碩士、博士的數據錯置，目前已重新修正數據，請重新下載【教1-5.專任教師數-以「校(編制內外、學位別)」統計】此表冊。";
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
