using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.ViewModel
{
    public class ComboBoxViewModel : BaseViewModel
    {
        [Display(Name = "下拉式清單項目代碼")]
        public string DATA_ID { get; set; }

        [Display(Name = "下拉式清單項目名稱")]
        public string DATA_NAME { get; set; }

        [Display(Name = "排序")]
        public int SORTING_CODE { get; set; }
    }
}