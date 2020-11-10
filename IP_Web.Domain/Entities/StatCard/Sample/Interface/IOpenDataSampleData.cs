using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.Sample.Interface
{
    public interface IOpenDataSampleData : ISampleData
    {
        int Year { get; set; }
        string BuildType { get; set; }
        //string IscedId { get; set; }
        //string EduSystemId { get; set; }
    }
}