using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace OpenInfoUnitTest.Infrastructure
{
    public class Initial
    {
        public void VirtualContext()
        {
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
        }
        public void Service()
        {
            Services.GetStudentService();
        }
     
    
    }
}
