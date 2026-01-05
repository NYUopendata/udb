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
    public class SirdProlongedStudyStudentViewModel: AbstractViewModel, IHasUniversityId

    {
        [Display(Name = "學年度")]
        public int Year { get; set; }

        //[Display(Name = "學期")]
        //public int Semester { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "設立別")]
        public string University_Kind { get; set; }

        [Display(Name = "學校類別")]
        public string University_Type { get; set; }

        [Display(Name = "學校名稱")]
        public string University_Name { get; set; }

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        /// <summary>
        /// 公私立代碼
        /// </summary>
        [Display(Name = "公私立代碼")]
        public string BUILD_TYPE_ID { get; set; }
        /// <summary>
        /// 體制代碼
        /// </summary>
        [Display(Name = "體制代碼")]
        public string UNIVERSITY_TYPE_ID { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制代碼")]
        public string HEIP_SYSTEM_ID { get; set; }

        [Display(Name = "學制班別(日間)")]
        public string System_Name { get; set; }

        [Display(Name = "性別代碼")]
        public string Gender_ID { get; set; }

        [Display(Name = "性別")]
        public string Gender { get; set; }

        [Display(Name = "小計")]
        public Nullable<int> Factor_count { get; set; }

        [Display(Name = "因畢業學分未修滿因素")]
        public Nullable<int> Factor1 { get; set; }

        [Display(Name = "因未通過畢業門檻(條件)因素")]
        public Nullable<int> Factor2 { get; set; }

        [Display(Name = "因修讀雙主修因素")]
        public Nullable<int> Factor3 { get; set; }

        [Display(Name = "因修讀輔系因素")]
        public Nullable<int> Factor4 { get; set; }

        [Display(Name = "因修讀跨校學位因素")]
        public Nullable<int> Factor5 { get; set; }

        [Display(Name = "因出國學習因素")]
        public Nullable<int> Factor6 { get; set; }

        [Display(Name = "其他因素")]
        public Nullable<int> Factor7 { get; set; }

		[Display(Name = "因修讀教育學程(學分學程)因素")]
		public string Factor8 { get; set; }

		[Display(Name = "有效資料")]
        public string ACTIVE { get; set; }

        [Display(Name = "學制排序")]
        public Nullable<int> SORTING_CODE { get; set; }

        public override bool UseGenerateValues => true;

        public override IEnumerable<object> ManualFlattenValue()
        {
            throw new NotImplementedException();
        }
    }
}
