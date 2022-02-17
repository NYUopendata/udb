using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.AggregateModel
{
    public class MoePartTimeStudentAssistantReport
    {
        public string Period { get; set; }
        public string DataSource { get; set; }
        public string ImportType { get; set; }
        public string ReportState { get; set; }
        public string ApprovedBy { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<MoePartTimeStudentAssistant> Datas => _datas.AsReadOnly();
        public List<MoePartTimeStudentAssistant> _datas;

        public MoePartTimeStudentAssistantReport()
        {
            _datas = new List<MoePartTimeStudentAssistant>();
        }

        public void AddData(MoePartTimeStudentAssistant entity) => _datas.Add(entity);
    }
}
