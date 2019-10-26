using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class SysNoticeViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string NOTICE_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int NOTICE_SERIAL_KEY { get; set; }

        [Display(Name = "網站平台")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "網站平台為必填欄位")]
        public string WEB_SITE { get; set; }

        [Display(Name = "主旨")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "主旨為必填欄位")]
        public string NOTICE_TITLE { get; set; }

        [Display(Name = "敬啟")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "敬啟為必填欄位")]
        public string CONTENT_TITLE { get; set; }

        [Display(Name = "公告內容")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "公告內容為必填欄位")]
        public string NOTICE_CONTENT { get; set; }

        [Display(Name = "致意")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "致意為必填欄位")]
        public string REGARDS { get; set; }

        [Display(Name = "單位")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "單位為必填欄位")]
        public string UNIT { get; set; }

        [Display(Name = "檔案名稱")]
        [DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "分類群組為必填欄位")]
        public string FILE_NAME { get; set; }

        [Display(Name = "公告分類群組")]
        [DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "分類群組為必填欄位")]
        public string NOTICE_GROUP { get; set; }

        public IEnumerable<SysNoticeViewModel> SysNoticeList { get; set; }
        public IEnumerable<SysNoticeViewModel> SysNoticeKeyList { get; set; }

        public virtual IPagination<SYS_B_NOTICE> Noticelist { get; set; }
    }
}