using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming
{
    public class StudyProgramingSituation
    {
        public string StudyProgramingKey { get; set; }

        public int StudyProgramingSerialKey { get; set; }

        public string DataSource { get; set; }

        public string PeriodKey { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string UniversityKey { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public string EduSystemId { get; set; }

        public IEnumerable<DataItem> Rows => _rows.AsReadOnly();

        private List<DataItem> _rows;

        public StudyProgramingSituation()
        {
            _rows = new List<DataItem>();
        }
        public void AddDataItem(string dataType, int count) => _rows.Add(DataItem.FromValue(dataType, count));
    }

    public class DataItem
    {
        public string DataType { get; set; }

        public int Count { get; set; }

        internal DataItem(string dataType,int count)
        {
            DataType = dataType;
            Count = count;
        }

        public static DataItem FromValue(string dataType, int count) => new DataItem(dataType, count);
    }
}
