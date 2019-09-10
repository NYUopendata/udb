using IP_Web.Domain.Entities.StatCard.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard
{
    public struct OpenDataSampleData : IOpenDataSampleData
    {
        public int Year { get; set; }
        public string BuildType { get; set; }
        public string ObjectId { get; set; }
        public string IscedId { get; set; }
        public string EduSystemId { get; set; }

        public double Total { get; set; }
    }
}