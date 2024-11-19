using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class History:ValueObject
    {
        public MileStone MileStone { get; private set; }

        public string Date { get; private set; }

        public string Comment { get; private set; }

        internal History(string milestone, string date, string comment)
            => (MileStone, Date, Comment) = (MileStone.FromString(milestone),ConverDate(date), comment);

        public static History FromString(string milestone, string date, string comment)
            => new History(milestone, date, comment);

        public string ConverDate(string date)
        {
            if (string.IsNullOrEmpty(date) == false)
                return date;
           DateTime.TryParse(date, out DateTime historyDate);
           return historyDate.ToString("yyyy/MM");
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return MileStone.Value;
            yield return Date;
            yield return Comment;
        }
    }
}
