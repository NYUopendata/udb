using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class StatEduSystem : ValueObject
    {
        public string Dns { get; set; }
        public string Level { get; set; }
        protected StatEduSystem()
        {

        }

        internal StatEduSystem(string dns,string level)
        {
            Dns = dns;
            Level = level;
        }

        public static StatEduSystem FromString(string dns, string level)
            => new StatEduSystem(dns, level);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Dns;
            yield return Level;
        }
    }
}