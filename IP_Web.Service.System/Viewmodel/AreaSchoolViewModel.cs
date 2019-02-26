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
    public class UniversityByAreaViewModel : BaseViewModel
    {
		[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
		public int SORTING_CODE { get; set; }

		[Key]
		[Display(Name = "識別碼")]
		[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
		public string UNIVERSITY_KEY { get; set; }

		[Display(Name = "統計處學校代碼")]
		public string UNIVERSITY_ID { get; set; }
		[Display(Name = "中文名稱")]
		public string UNIVERSITY_CHT_NAME { get; set; }
		[Display(Name = "地區代碼")]
		public string CITY_ID { get; set; }
		[Display(Name = "地區")]
		public string CITY_NAME { get; set; }
		[Display(Name = "公私立")]
		public string UNIVERSITY_KIND { get; set; }
		[Display(Name = "體制")]
		public string UNIVERSITY_TYPE { get; set; }

		//[Display(Name = "地區代碼")]
		//public string CITY_ID { get; set; }
		//[Display(Name = "地區")]
		//public string CITY_NAME { get; set; }

		public IEnumerable<UniversityByAreaViewModel> AreaList { get; set; }
		public IEnumerable<UniversityByAreaViewModel> UniversityList { get; set; }

	}
}