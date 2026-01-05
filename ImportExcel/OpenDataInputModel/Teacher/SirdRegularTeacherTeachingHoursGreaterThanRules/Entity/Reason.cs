using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHoursGreaterThanRules.Entity
{
    public class Reason : ValueObject
    {
        public string Value { get;}
        public int Id { get;}
        public decimal Count { get;}

        internal Reason(string value,string count)
        {
            Value = value;
            Count = decimal.Parse(count);
            switch (value)
            {
                case "因課程修讀學生人數較多":
                    Id = 1;
                    break;
                case "因帶領學生校外實習或課程安排":
                    Id = 2;
                    break;
                case "因帶領學生畢業專題或論文指導":
                    Id = 3;
                    break;
                case "其他":
                    Id = 4;
                    break;
                default:
                    Id = -1 ;
                    break;
            };
        }

        public static Reason FromString(string value,string count)
                => new Reason(value,count);

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
