using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace OpenData.Models.ViewModel
{
    //學制(前端使用)    
    public class HeipEduSystemViewModel
    {
        [Display(Name = "學制編號")]
        public string HEIP_EDU_SYSTEM { get; set; }

        [Display(Name = "學制名稱")]
        public string HEIP_EDU_SYSTEM_NAME { get; set; }

        [Display(Name = "學位名稱")]
        public string LEVEL { get; set; }

        [Display(Name = "排序編號")]
        public int SORING_CODE { get; set; }
    }
}