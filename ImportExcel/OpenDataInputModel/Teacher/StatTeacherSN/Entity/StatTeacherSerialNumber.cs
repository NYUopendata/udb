using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.Entity
{
    public class StatTeacherSerialNumber : ReportRow
    {
        public AcademicYear Year { get; }
        public string SerialNumber { get; }

        internal StatTeacherSerialNumber(string year, string serialNumber)
        {
            Year = AcademicYear.FromValue(year);
            SerialNumber = serialNumber;
        }

        public static StatTeacherSerialNumber CreateNew(string year, string serialNumber)
            => new StatTeacherSerialNumber(year, serialNumber);

        public override void Validate()
        {
            throw new NotImplementedException();
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}