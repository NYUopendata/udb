using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Entity
{
    public class AssistantImplementation:ValueObject
    {
        public string Category { get; set; }
        public string Type { get; set; }
        public int Count { get; set; }
        public decimal NT { get; set; }
        public decimal Hour { get; set; }
        internal AssistantImplementation()
        {
        }

        public void UpdateCategory(string category) => Category = category;
        public void UpdateType(string type) => Type = type;
        public void UpdateCount(int count) => Count = count;
        public void UpdateNT(decimal money) => NT = money;
        public void UpdateHour(decimal hour) => Hour = hour;
        public static AssistantImplementation CreateNew() => new AssistantImplementation();

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Category;
            yield return Type;
            yield return Count;
            yield return NT;
            yield return Hour;
        }
    }
}
