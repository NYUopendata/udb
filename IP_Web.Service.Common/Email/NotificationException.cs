using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Common.Email
{
    public class NotificationException : Exception
    {
        private string _Message;
        public string ErrorMessage { get { return _Message; } set { _Message = value; } }

        public NotificationException(string Message)
        {
            _Message = Message;
        }
    }
}
