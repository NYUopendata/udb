using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Entity
{
    public class AssistantImplementation : ValueObject
    {
        public string Category { get; }
        public string Type { get; }
        public int Count { get; }
        public decimal NT { get; }
        public decimal Hour { get; }

        internal AssistantImplementation(string category, string type, int count, decimal nt, decimal hour)
        {
            Category = category;
            Type = type;
            Count = count;
            NT = nt;
            Hour = hour;
        }

        public static AssistantImplementation CreateNew(string category, string type, int count, decimal nt, decimal hour)
            => new AssistantImplementation(category, type, count, nt, hour);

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