using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Email.Template
{
    public class EmailErrorMessage
    {
        public const string Title = "【教育部】資訊公開重新調整數值公布事宜";
        public const string Content = "資訊公開調整表冊如下，請重新下載確認：\r\n一、關於註冊率中「招生特色說明」欄位缺漏字已更新(共3張)：\r\n1.學12-1.新生(含境外生)註冊率-以「系(所)」統計\r\n2.學12-2.新生(含境外生)註冊率-以「校(含學制班別)」統計\r\n3.學12-3.新生(含境外生)註冊率-以「校」統計\r\n\r\n二、【一般大學、宗教研修學院】數據更新(共1張)：\r\n1.校17.學校課程數由專兼任教師授課數及其比率-以「校」統計";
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
