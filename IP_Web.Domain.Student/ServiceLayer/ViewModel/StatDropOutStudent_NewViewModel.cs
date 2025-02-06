using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.Service.ReportBase.Specifications;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
	public class StatDropOutStudent_NewViewModel : AbstractViewModel, IHasUniversityId
	{
		[Display(Name = "學年度")]
		public int YEAR { get; set; }
		[Display(Name = "學期")]
		public int SEMESTER { get; set; }
		[Display(Name = "學校代碼")]
		public string UNIVERSITY_ID { get; set; }
        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }
        [Display(Name = "學系代碼")]
        public string ISCED_ID { get; set; }
        [Display(Name = "性別代碼")]
		public string GENDER_ID { get; set; }
        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }
        [Display(Name = "設立別")]
        public string BUILD_TYPE_NAME { get; set; }
        [Display(Name = "學校類別")]
        public string UNIVERSITY_TYPE_NAME { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "系所名稱")]
        public string ISCED_NAME { get; set; }

        [Display(Name = "學制班別")]
        public string HEIP_SYSTEM_NAME { get; set; }
        [Display(Name = "性別")]
		public string GENDER_NAME { get; set; }


		[Display(Name = "小計")]
		public int STU_SUBTOTAL { get; set; }

		[Display(Name = "小計")]
		public int SCH_SUBTOTAL { get; set; }

		[Display(Name = "成績不佳或曠課時數過多")]
		public int STUDIES { get; set; }

		[Display(Name = "操行成績低於標準")]
		public int CONDUCT { get; set; }

		[Display(Name = "逾期未註冊")]
		public int OVERDUE { get; set; }

		[Display(Name = "休學逾期未復學")]
		public int RESUMED { get; set; }

		[Display(Name = "懷孕")]
		public int PREGNANT { get; set; }

		[Display(Name = "育嬰")]
		public int PARENTAL { get; set; }

		[Display(Name = "傷病")]
		public int INJURIES { get; set; }

		[Display(Name = "工作")]
		public int WORK { get; set; }

		[Display(Name = "就讀學校、科系不符期待")]
		public int EXPECT { get; set; }

		[Display(Name = "經濟困難")]
		public string ECONOMY { get; set; }

		[Display(Name = "其他(不含死亡)")]
		public int STU_OTHER { get; set; }
		[Display(Name = "其他(不含開除學籍及死亡)")]
		public int SCH_OTHER { get; set; }

		[Display(Name = "有效資料")]
		public string ACTIVE { get; set; }
		[Display(Name = "排序")]
		public int SORTING_CODE { get; set; }

		[Display(Name = "在學學生數")]
		public int COUNT { get; set; }

		[Display(Name = "總計")]
		public int S_TOTAL { get; set; }

		public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
