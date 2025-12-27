using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherNotRehireReason.Entity
{
    public class NotRehireReason:ValueObject
    {
        public int Id { get; }
        public string Value { get; }
        public Count Count { get;}

        internal NotRehireReason(string value,string count)
        {
            Value = value;
            switch(value)
            {
                case "僅規劃單一學期開課":
                    Id = 1;
                    break;
                case "課程調整無開課需求":
                    Id = 2;
                    break;
                case "兼任教師專業與課程不符":
                    Id = 3;
                    break;
                case "原開設課程改由專任教師授課":
                    Id = 4;
                    break;
                case "原開設課程改由其他兼任教師授課":
                    Id = 5;
                    break;
                case "轉任校內專任教師":
                    Id = 6;
                    break;
                case "轉任校內其他職務":
                    Id = 7;
                    break;
                case "無繼續任教意願":
                    Id = 8;
                    break;
                case "教學滿意度不佳":
                    Id = 9;
                    break;
                case "因學生選課人數未達開課標準":
                    Id = 10;
                    break;
                case "轉任其他學校(機關或組織)專任職務":
                    Id = 11;
                    break;
                case "兼任教師本職機關未同意授課":
                    Id = 12;
                    break;
                case "未能配合課程安排時間":
                    Id = 13;
                    break;
                case "兼任教師個人健康因素":
                    Id = 14;
                    break;
                case "兼任教師個人生涯規劃":
                    Id = 15;
                    break;
                case "經學校聘任程序審議後，未通過聘任":
                    Id = 16;
                    break;
                case "死亡":
                    Id = 17;
                    break;
                case "其他因素":
                    Id = 18;
                    break;
                default:
                    Id = -1;
                    break;
            }
            Count = Count.FromString(count);
        }

        public static NotRehireReason FromString(string value, string count)
            => new NotRehireReason(value, count);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
            yield return Count;
        }
    }
}
