using ImportExcel.OpenDataInputModel.Teacher.StatTeacherDetailStatistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics.AppService
{
    public class StatTeacherAppService
    {
        public IEnumerable<StatTeacherDetailReport> Rows => _rows.AsReadOnly();

        private readonly List<StatTeacherDetailReport> _rows;

        public string Approved { get; private set; }

        public StatTeacherAppService()
        {

        }
    }
}
