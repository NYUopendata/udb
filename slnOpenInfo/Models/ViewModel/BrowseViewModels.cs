using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.ViewModel
{
    public class BrowseViewModels
    {
        //[公告]
        public IQueryable<SYS_NOTICE_BOARD> NOTICE { get; set; }
        public IQueryable<IP_Web.DataAccess.Heip.SSYS_COMBOBOX_LIST> SSYS_COMBOBOX_LIST { get; set; }
        //public IQueryable<IP_Web.DataAccess.Heip.SSYS_COMBOBOX_LIST> Area_LIST { get; set; }
        public IQueryable<AreaCity> City_LIST { get; set; }
        public IQueryable<HeipEduSystemViewModel> EDU_SYSTEM_NAME { get; set; }
        public IQueryable<UniversityListViewModel> UNIVERSITY_LIST { get; set; }
        public IQueryable<SYS_DEP_CODE> SYS_DEP_CODE { get; set; }
        public IQueryable<QUERY_DEP_Area_View> SYS_DEP_Area { get; set; }
        public IQueryable<QUERY_DEP_Dis_View> SYS_DEP_Dis { get; set; }
        public List<IP_Web.Service.Student.OpenData.ViewModel.StatUniversityRegistrationRateViewModel> UNIVERSITY_REGISTRATION_RATE { get; set; }

        //public string xxx { get; set; }

        public BrowseViewModels()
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