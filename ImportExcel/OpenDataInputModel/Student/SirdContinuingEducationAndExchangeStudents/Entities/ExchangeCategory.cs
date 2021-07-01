using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities
{
    public class ExchangeCategory : ValueObject
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        protected ExchangeCategory() { }
        internal ExchangeCategory(int id,string name)
        {
            Id = id;
            Name = name;
        }

        public static ExchangeCategory NoCategory() => new ExchangeCategory();

        public static ExchangeCategory FromId(string id) => new ExchangeCategory(int.Parse(id), "");

        public static ExchangeCategory FromName(string name) => new ExchangeCategory(0, name);
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Name;
        }
    }
}
