using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant
{
    public class MoePartTimeStudentAssistant
    {
        public string Year { get; set; }
        public string DataSource { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string UniversityKey { get; set; }
        public IEnumerable<AssistantDetail> Rows => _rows.AsReadOnly();
        public IEnumerable<AssitantImplementation> ImplementationList => _implementations.AsReadOnly();
        public IEnumerable<AvgSalary> AvgSalaries => _avgSalaries.AsReadOnly();

        private List<AvgSalary> _avgSalaries;

        private List<AssitantImplementation> _implementations;

        private List<AssistantDetail> _rows;

        public MoePartTimeStudentAssistant()
        {
            _rows = new List<AssistantDetail>();
            _implementations = new List<AssitantImplementation>();
            _avgSalaries = new List<AvgSalary>();
        }
        public void AddEmploymentStituation(string assistantType, int count) => _rows.Add(AssistantDetail.FormValue(assistantType, count));

        public void AddImplementation(AssitantImplementation impl) => _implementations.Add(impl);

        public void AddAvgSalary(AvgSalary salary) => _avgSalaries.Add(salary);
    }

    public class AssistantDetail
    {
        public string AssistantType { get; set; }
        public int Count { get; set; }

        internal AssistantDetail(string assistantType,int count)
        {
            AssistantType = assistantType;
            Count = count;
        }

        public static AssistantDetail FormValue(string assistantType, int count) => new AssistantDetail(assistantType, count);
    }

    public class AssitantImplementation
    {
        public string Category { get; set; }
        public string Type { get; set; }
        public int Count { get; set; }

        public decimal NT { get; set; }

        public decimal Hour { get; set; }

        internal AssitantImplementation()
        {
        }

        public void UpdateCategory(string category) => Category = category;
        public void UpdateType(string type) => Type = type;
        public void UpdateCount(int count) => Count = count;
        public void UpdateNT(decimal money) => NT = money;
        public void UpdateHour(decimal hour) => Hour = hour;
        public static AssitantImplementation CreateNew() => new AssitantImplementation();
    }

    public sealed class Salary
    {
        public string AssistantType { get; set; }
        public string SalaryType { get; set; }
        public int Count { get; set; }

        public Salary(string type, string salary, int count)
        {
            AssistantType = type;
            SalaryType = salary;
            Count = count;
        }

        public static Salary FromValue(string type, string salary, int count) => new Salary(type, salary, count);
    }

    public class AvgSalary
    {
        public string WorkingMonth { get; set; }

        public IEnumerable<Salary> Salaries => _salaries.AsReadOnly();

        private List<Salary> _salaries;

        public AvgSalary()
        {
            _salaries = new List<Salary>();
        }
        public void UpdateWorkingMonth(string month) => WorkingMonth = month;

        public void AddSalary(Salary salary) => _salaries.Add(salary);

    }
}
