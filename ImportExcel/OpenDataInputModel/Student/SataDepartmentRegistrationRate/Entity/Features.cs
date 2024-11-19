using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Entity
{
    public class Features : ValueObject
    {
        public string Comment { get; private set; }
        public string Url { get; private set; }
        protected Features()
        {

        }

        internal Features(string comment,string url)
        {
            Comment = comment;
            Url = url;
        }

        public static Features FromString(string comment, string url)
            => new Features(comment, url);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Comment;
            yield return Url;
        }
    }
}
