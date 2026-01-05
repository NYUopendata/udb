using IP_Web.DataAccess.IP;
using IP_Web.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportBase.Specifications
{
    public class CurrentStateSpecification<T> : SpecificationBase<T>
        where T : IHasUniversityId
    {
        private static readonly string[] ClosedUniversityIds = new string[]
        {
            "0016", "0026", "0027", "0034", "0038", "0040", "0136", "0137", "0142", "0220",
            "1058", "1059", "1066", "1067", "1068", "1074", "1077", "1081", "1134", "1147",
            "1150", "1154", "1159", "1164", "1165", "1166", "1176", "1179", "1181", "1182",
            "1184", "1187", "1188", "1189", "1190", "1191", "1192", "1197", "1281", "1288",
            "1290", "1R01", "3001", "3102"
        };
        public CurrentStateSpecification()
        : base(x => !ClosedUniversityIds.Contains(x.UNIVERSITY_ID))
        {
        }
    }
}
