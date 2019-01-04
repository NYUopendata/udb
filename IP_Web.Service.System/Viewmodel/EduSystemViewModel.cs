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
    public class EduSystemViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int SORTING_CODE { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string EDU_SYSTEM_KE { get; set; }

        [Required]
        [Display(Name = "修改次數")]
        public int EDU_SYSTEM_SERIAL_KEY { get; set; }       

        public string HEIP_EDU_SYSTEM { get; set; }

        public string HEIP_EDU_SYSTEM_NAME { get; set; }

        public string LEVEL { get; set; }

        public string BASIC_EDU_SYSTEM { get; set; }    

        public IEnumerable<EduSystemViewModel> UniversitybyEduSystemList { get; set; }
    }
}