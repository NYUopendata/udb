using IP_Web.Service.Student.OpenData.ViewModel;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.ViewModel
{
    public class IndexViewModel
    {
        public IEnumerable<UniversityByAreaViewModel> AreaList { get; set; }
		public IEnumerable<UniversityByAreaViewModel> AreaUniversityList { get; set; }

		public IEnumerable<EduSystemViewModel> EduSystem { get; set; }
		public IQueryable<HeipEduSystemViewModel> EDU_SYSTEM_NAME { get; set; }
        public IEnumerable<UniversityMtlViewModel> UniversityList { get; set; }
        public IQueryable<SYS_DEP_CODE> SYS_DEP_CODE { get; set; }
        public IEnumerable<StatIscedViewModel> StatISCEDLevel1 { get; set; }
        public IEnumerable<StatIscedViewModel> StatISCEDLevel2 { get; set; }
        public IEnumerable<StatUniversityRegistrationRateViewModel> UNIVERSITY_REGISTRATION_RATE { get; set; }

        public string CityName { get; set; }
		public string CityID { get; set; }

        public IndexViewModel()
        {
            //Area = new Dictionary<string, string>();
            //Area.Add("N", "北部");
            //Area.Add("M", "中部");
            //Area.Add("S", "南部");
            //Area.Add("E", "東部");
            //Area.Add("O", "離島");
        }
    }
}