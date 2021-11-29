using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation.Entity;
using ImportExcel.OpenDataInputModel.Student.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.DelayGraduation
{
    public class DelayGraduation
    {
        public Period Period { get; set; }

        public UniversityInfo University { get; set; }

        public string College { get; set; }

        public AcademicDepartment Department { get; set; }

        public EduSystem EduSystem { get; set; }

        public Gender Gender { get; set; }

        public string Identity { get; set; }
        public string DelayTime { get; set; }

        public IEnumerable<DelayFactor> DelayFactors => _delayFactors.AsReadOnly();

        private List<DelayFactor> _delayFactors;

        public DelayGraduation()
        {
            _delayFactors = new List<DelayFactor>();
        }

        public void AddFactor(string factor, int count) => _delayFactors.Add(DelayFactor.FromValue(factor, count));
    }
}
