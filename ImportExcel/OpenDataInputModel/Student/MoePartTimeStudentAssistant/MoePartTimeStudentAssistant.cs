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

        private List<AssistantDetail> _rows;

        public MoePartTimeStudentAssistant()
        {
            _rows = new List<AssistantDetail>();
        }
        public void AddEmploymentStituation(string assistantType, int count) => _rows.Add(AssistantDetail.FormValue(assistantType, count));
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
}
