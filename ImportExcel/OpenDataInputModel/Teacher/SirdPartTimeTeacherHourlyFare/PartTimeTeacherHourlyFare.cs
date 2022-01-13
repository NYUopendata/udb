using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherHourlyFare
{
    public class PartTimeTeacherHourlyFare:BaseInputModel
    {
        public string PartTimeTeacherHourlyFareKey { get; set; }

        public int PartTimeTeacherHourlyFareSerialKey { get; set; }

        public string DataSource { get; set; }

        public string PeriodKey { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string UniversityKey { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string Timings { get; set; }

        public string SameAsPublicUniversity { get; set; }

        public string Date { get; set; }

        public IEnumerable<SalaryOfRank> Rows => _rows.AsReadOnly();

        private List<SalaryOfRank> _rows;

        public PartTimeTeacherHourlyFare()
        {
            _rows = new List<SalaryOfRank>();
        }
        public void AddSalaryOfRank(string rank, int salary) => _rows.Add(SalaryOfRank.FormValue(rank, salary));
    }

    public class SalaryOfRank
    {
        public string Rank { get; set; }

        public int Salary { get; set; }

        internal SalaryOfRank(string rank ,int salary)
        {
            Rank = rank;
            Salary = salary;
        }

        public static SalaryOfRank FormValue(string rank, int salary) => new SalaryOfRank(rank, salary);
    }

}
