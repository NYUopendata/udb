using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Report
{
    public class FakeEntity : ValueObject
    {
        public AcademicYear Year { get; }
        public StatId StatId { get; }
        public AcademicDepartment Department { get; }
        public Count Count { get; }

        internal FakeEntity(
            string year,
            string statId,
            string departmentId,
            string departmentName,
            string count)
        {
            Year = AcademicYear.FromValue(year);
            StatId = StatId.University(statId);
            Department = AcademicDepartment.FromString(departmentId, departmentName);
            Count = Count.FromString(count);
        }

        public static FakeEntity CreateNew(
            string year,
            string statId,
            string departmentId,
            string departmentName,
            string count)
            => new FakeEntity(
                year,
                statId,
                departmentId,
                departmentName,
                count);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Year.Value;
            yield return StatId.Value;
            yield return Department.ISCED;
            yield return Department.Name;
            yield return Count.Value;
        }
    }
}
