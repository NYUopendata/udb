using ImportExcel.Kernal.Error;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Report
{
    public class TestReportRow : AbstractReportRow<FakeEntity>
    {
        public TestReportRow(int index, FakeEntity entity) : base(index, entity)
        {

        }

        protected override IEnumerable<IErrorResult> RowValidate()
        {
            if (Row.Department.Name == "測試學系" && Row.Count.Value == 1)
            {
                _errors.Add(ErrorResult.Validation("Test Custom", "測試學系的學生數不可等於1"));
            }
            return _errors;
        }
    }
}
