using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.Entity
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
                case "兼任行政職或執行專案計畫":
                    Id = 1;
                    break;
                case "論文指導教授":
                    Id = 2;
                    break;
                case "教學、研究、服務績效卓著者":
                    Id = 3;
                    break;
                case "新進或擔任客、講座":
                    Id = 4;
                    break;
                case "課程安排因素":
                    Id = 5;
                    break;
                case "申請休假、進修或研究等":
                    Id = 6;
                    break;
                case "借調或合聘教師":
                    Id = 7;
                    break;
                case "其他":
                    Id = 8;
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
