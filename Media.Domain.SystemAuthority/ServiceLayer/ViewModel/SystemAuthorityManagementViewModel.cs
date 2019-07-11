using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemAuthority.ServiceLayer.ViewModel
{
    public class SystemAuthorityManagementViewModel
	{
        [Display(Name = "UK_idno")]
        public string UK_idno { get; set; }

        [Display(Name = "UD_idno")]
        public string UD_idno { get; set; }
		      
        [Display(Name = "UD_upwd")]
        public string UD_upwd { get; set; }

        [Display(Name = "UD_dpwd")]
        public string UD_dpwd { get; set; }

        [Display(Name = "UD_guid")]
        public string UD_guid { get; set; }

        [Display(Name = "姓名")]
        public string UD_name { get; set; }

        [Display(Name = "姓別")]
        public string UD_sex { get; set; }

        [Display(Name = "單位")]
        public string UD_unit { get; set; }

        [Display(Name = "職稱")]
        public string UD_title { get; set; }

        [Display(Name = "電話")]
        public string UD_phone { get; set; }

		[Display(Name = "Mail")]
		public string UD_mail { get; set; }

		[Display(Name = "IP")]
		public string UD_ipv4 { get; set; }

		[Display(Name = "UD_rkey")]
		public string UD_rkey { get; set; }

		[Display(Name = "UD_level_ID")]
		public string UD_level_ID { get; set; }

		[Display(Name = "UD_level_NO")]
		public string UD_level_NO { get; set; }

		[Display(Name = "UD_status")]
		public string UD_status { get; set; }

		[Display(Name = "UD_user")]
		public string UD_user { get; set; }

		[Display(Name = "UD_time")]
		public DateTime UD_time { get; set; }

		[Display(Name = "UD_helper")]
		public string UD_helper { get; set; }

	}
}