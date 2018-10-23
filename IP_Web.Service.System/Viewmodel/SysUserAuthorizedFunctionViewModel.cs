using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class SysUserAuthorizedFunctionViewModel
    {
        [Display(Name = "使用者識別碼")]
        public string USER_KEY { get; set; }
        [Display(Name = "使用者帳號")]
        public string USER_ID { get; set; }
        [Display(Name = "使用者名稱")]
        public string USER_NAME { get; set; }
        [Display(Name = "職稱")]
        public string JOB_TITLE { get; set; }
        [Display(Name = "電子郵件")]
        public string E_MAIL { get; set; }
        [Display(Name = "密碼")]
        public string PASSWORD { get; set; }
        [Display(Name = "IP位址")]
        public string IP_ADR { get; set; }
        [Display(Name = "群組識別碼")]
        public string USER_GROUP_KEY { get; set; }
        [Display(Name = "群組代碼")]
        public string USER_GROUP_ID { get; set; }
        [Display(Name = "群組名稱")]
        public string USER_GROUP_NAME { get; set; }
        [Display(Name = "功能識別碼")]
        public string FUNCTION_KEY { get; set; }
        [Display(Name = "功能代碼")]
        public string FUNCTION_ID { get; set; }
        [Display(Name = "功能名稱")]
        public string FUNCTION_NAME { get; set; }
        [Display(Name = "節點型態")]
        public string ROOT_TYPE { get; set; }
        [Display(Name = "父節點功能識別碼")]
        public string FATHER_FUNCTION_KEY { get; set; }
        [Display(Name = "子項目")]
        public string SUB_ITEM { get; set; }
        [Display(Name = "控制器")]
        public string CONTROLLER { get; set; }
        [Display(Name = "動作")]
        public string ACTION { get; set; }
        [Display(Name = "排序")]
        public int? SEQUENCE { get; set; }
    }
}
