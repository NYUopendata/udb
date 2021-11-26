using ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.Entity;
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

        public IEnumerable<DataItem> DataItems => _dataItems.AsReadOnly();

        private List<DataItem> _dataItems;

        public StudyProgramingSituation()
        {
            _dataItems = new List<DataItem>();
        }

        public void AddNormalStudent(int count)=> _dataItems.Add(DataItem.FromValue("Total", count));

        public void AddProgramingStudent(int count) => _dataItems.Add(DataItem.FromValue("Programing", count));

        public void AddDigitalTechnologyStudent(int count) => _dataItems.Add(DataItem.FromValue("Micro", count));
    }


}
