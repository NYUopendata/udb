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
	public class UniversitybyISCEDViewModel : BaseViewModel
	{
		[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
		public int SORTING_CODE { get; set; }

		public int YEAR { get; set; }
		public int SEMESTER { get; set; }
		public string BUILD_TYPE_ID { get; set; }
		public string BUILD_TYPE_NAME { get; set; }
		public string UNIVERSITY_TYPE_ID { get; set; }
		public string UNIVERSITY_TYPE_NAME { get; set; }
		public string UNIVERSITY_ID { get; set; }
		public string UNIVERSITY_NAME { get; set; }
		public string ISCED_ID { get; set; }
		public string ISCED_NAME { get; set; }
		public string UNIVERSITY_KEY { get; set; }

		public IEnumerable<UniversitybyISCEDViewModel> GetFinUniversitybyISCEDList { get; set; }


	}
}