using IP_Web.Domain.Entities.StatCard.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard
{
    public class OpenDataSampleData : SampleData, IOpenDataSampleData
    {
        public int Year { get; set; }

        public string Semester { get; set; }
        public string BuildType { get; set; }
        public string ItemType { get; set; }
    }
}