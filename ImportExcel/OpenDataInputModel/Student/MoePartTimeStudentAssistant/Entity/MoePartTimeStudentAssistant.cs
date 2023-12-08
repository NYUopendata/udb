using ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Entity;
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
        public IEnumerable<AssistantImplementation> ImplementationList => _implementations.AsReadOnly();
        public IEnumerable<AvgSalary> AvgSalaries => _avgSalaries.AsReadOnly();

        private List<AvgSalary> _avgSalaries;

        private List<AssistantImplementation> _implementations;

        private List<AssistantDetail> _rows;

        public MoePartTimeStudentAssistant()
        {
            _rows = new List<AssistantDetail>();
            _implementations = new List<AssistantImplementation>();
            _avgSalaries = new List<AvgSalary>();
        }

        public void AddEmploymentStituation(string assistantType, int count) => _rows.Add(AssistantDetail.FormValue(assistantType, count));

        public void AddImplementation(AssistantImplementation impl) => _implementations.Add(impl);

        public void AddImplementation(string category, string type, int count, decimal nt, decimal hour)
        {
            _implementations.Add(AssistantImplementation.CreateNew(category, type, count, nt, hour));
        }

        public void AddAvgSalary(AvgSalary salary) => _avgSalaries.Add(salary);
    }
}