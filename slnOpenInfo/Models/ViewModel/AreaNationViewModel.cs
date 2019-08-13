using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace OpenData.Models.ViewModel
{
    //地區(前端使用)    
    public class AreaNationViewModel
    {
        [Display(Name = "地區編號")]
        public string AREA_ID { get; set; }

        [Display(Name = "地區名稱")]
        public string AREA_NAME { get; set; }


    }
}