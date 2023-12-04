using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Areas.Backend.Models
{
    public class VerifyNotificatoinViewModel
    {
        public int FinlishedCount { get; set; }
        public int UnFinlishedCount { get; set; }
        public string ValidationUnfinishedNotifyDate => "12/19(二)";
        public string UploadFileUnfinishedNotifyDate => "12/21(四)";
        public string ValidationDeadline => "12/21(四)";
    }
}