using ImportExcel.Ulist.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.AppService
{
    public interface IUlistAppService
    {
        //IReadOnlyDictionary<string, Univerty> UniversityList { get; }
        Dictionary<string, Univerty> UniversityList { get; set; }

        void AddUniversity(Ulists.V1.AddUniversity university);
    }
}
