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
    public class StatIscedViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string ISCED_F_KEY { get; set; }

        [Required]
        [Display(Name = "修改次數")]
        public int ISCED_F_SERIAL_KEY { get; set; }

        //public string LEVEL { get; set; }

        public string ISCED_CURRENT_ID { get; set; }

        public string ISCED_PARENT_ID { get; set; }

        public string ISCED_PATH { get; set; }

        public string ISCED_LEVEL { get; set; }

        public string ISCED_ID { get; set; }

        public string CHT_NAME { get; set; }

        public string ENG_NAME { get; set; }

        public string FILED_TYPE { get; set; }

        public string COMMENT { get; set; }

        public int ISCED_VER { get; set; }

        public string GENCODE { get; set; }

        public IEnumerable<StatIscedViewModel> DetailedList { get; set; }
    }
}