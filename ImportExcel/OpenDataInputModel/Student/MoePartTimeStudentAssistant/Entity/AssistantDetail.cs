using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Entity
{
    public class AssistantDetail:ValueObject
    {
        public string AssistantType { get; set; }
        public int Count { get; set; }

        internal AssistantDetail(string assistantType, int count)
        {
            AssistantType = assistantType;
            Count = count;
        }

        public static AssistantDetail FormValue(string assistantType, int count) => new AssistantDetail(assistantType, count);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return AssistantType;
            yield return Count;
        }
    }
}
