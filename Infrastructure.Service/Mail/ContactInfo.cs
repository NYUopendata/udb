using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Service.Mail
{
    public class ContactInfo
    {
        public string Name { get; set; }
        public string JobTitle { get; set; }

        //[Required, ValidateEmail(ErrorMessage = "電子郵件格式錯誤")]
        public string Email { get; set; }

        public string Subject { get; set; }
        public string Message { get; set; }
        public string FileName { get; set; }
        public string Account { get; set; }
        public string PassWord { get; set; }
    }
}