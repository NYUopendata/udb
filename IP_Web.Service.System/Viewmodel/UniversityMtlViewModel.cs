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
    public class UniversityMtlViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int UNIVERSITY_SERIAL_KEY { get; set; }
        [Display(Name = "統計處學校代碼")]
        public string STAT_UNIVERSITY_ID { get; set; }
        [Display(Name = "資料來源學校識別碼")]
        public string EXTERNAL_UNIVERSITY_ID { get; set; }
        [Display(Name = "變更關聯識別碼")]
        public string UNIVERSITY_GROUP_KEY { get; set; }
        [Display(Name = "中文名稱")]
        public string UNIVERSITY_CHT_NAME { get; set; }
        [Display(Name = "英文名稱")]
        public string UNIVERSITY_ENG_NAME { get; set; }
        [Display(Name = "公私立")]
        public string BUILD_TYPE { get; set; }
        [Display(Name = "體制")]
        public string UNIVERSITY_TYPE { get; set; }
        [Display(Name = "經營狀況")]
        public string UNIVERSITY_STATE { get; set; }
        [Display(Name = "變更次數")]
        public int UNIVERSITY_VERSION { get; set; }

		public IEnumerable<UniversityMtlViewModel> GetUniversityMtlList { get; set; }

    }
}
