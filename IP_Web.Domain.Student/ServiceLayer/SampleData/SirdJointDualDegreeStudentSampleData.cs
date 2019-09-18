using IP_Web.Domain.Entities.StatCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.SampleData
{
    public class SirdJointDualDegreeStudentSampleData : OpenDataSampleData
    {
        public string Semester { get; set; }

        public double Native { get; set; }

        public double Foreign { get; set; }
    }
}