using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Entity
{
    public sealed class Salary: ValueObject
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

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return AssistantType;
            yield return SalaryType;
            yield return Count;
        }
    }

    public class AvgSalary:ValueObject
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

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return WorkingMonth;
        }
    }
}
