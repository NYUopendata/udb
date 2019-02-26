using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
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
        public IEnumerable<EduSystemViewModel> EduSystem { get; set; }
        public IEnumerable<UniversityMtlViewModel> UniversityList { get; set; }
        public IEnumerable<StatIscedViewModel> StatISCEDLevel1 { get; set; }
        public IEnumerable<StatIscedViewModel> StatISCEDLevel2 { get; set; }
        public IEnumerable<StatUniversityRegistrationRateViewModel> UniversityRegistrationRateList { get; set; }
    }
}