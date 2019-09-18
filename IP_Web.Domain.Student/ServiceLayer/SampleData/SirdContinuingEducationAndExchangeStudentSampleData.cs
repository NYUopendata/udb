using IP_Web.Domain.Entities.StatCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.SampleData
{
    public class SirdContinuingEducationAndExchangeStudentSampleData : OpenDataSampleData
    {
        public string Semester { get; set; }
        public double ExpiredTerm { get; set; }

        public double UnexpiredTerm { get; set; }
    }
}