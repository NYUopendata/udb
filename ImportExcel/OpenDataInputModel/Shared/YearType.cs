using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class YearType : Enumeration
    {
        public static readonly YearType AcademicYear = new YearType(1, "SY");
        public static readonly YearType FinancialYear = new YearType(2, "FY");

        public YearType(int id, string name) : base(id, name)
        {
        }
    }
}