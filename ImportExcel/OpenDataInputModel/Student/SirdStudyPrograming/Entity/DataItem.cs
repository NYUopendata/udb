using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.Entity
{
    public class DataItem:ValueObject
    {
        public string DataType { get; set; }

        public int Count { get; set; }

        internal DataItem(string dataType, int count)
        {
            DataType = dataType;
            Count = count;
        }

        public static DataItem FromValue(string dataType, int count) => new DataItem(dataType, count);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return DataType;
            yield return Count;
        }
    }
}
