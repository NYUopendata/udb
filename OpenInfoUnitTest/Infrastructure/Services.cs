using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using IP_Web.Service.ReportBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenInfoUnitTest.Infrastructure
{
    public static partial class Services
    {

        public static void GetStudentService()
        {
            sirdCollegeGrandPeopleService();
        }
        public static IEnumerable<SirdCollegeGrandPeopleViewModel> sirdCollegeGrandPeopleService()
        {
            ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();

            var result = new SirdCollegeGrandPeopleService(sirdCollegeGrand, new ReportDisplayFormService(), sirdCollegeGrandPeopleDefinitionCollection).GetAll();
            return result;        
        }

        public static void SirdCollegeGrandPeople(string[] checkSystem)
        {
            //Arrang
            //學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計(每年10月)     
            ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();

            IEnumerable<SirdCollegeGrandPeopleViewModel> sirdCollegeGrandPeople = (from s in new SirdCollegeGrandPeopleService(sirdCollegeGrand, new ReportDisplayFormService(), sirdCollegeGrandPeopleDefinitionCollection).GetAll()
                                                                                   select new SirdCollegeGrandPeopleViewModel
                                                                                   {
                                                                                       SYSTEM_ID = s.SYSTEM_ID,
                                                                                       SYSTEM_NAME = s.SYSTEM_NAME
                                                                                   }).GroupBy(x => x.SYSTEM_ID).ToList().FirstOrDefault();

            //Act           
        }
    }
}
