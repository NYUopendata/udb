using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.MoePartTimeStudentAssistant.Command
{
    public class BatchMoePartTimeStudentAssistantCommand
    {
        public string DataSource { get; set; }
        public IEnumerable<string> Keys { get; set; }

        public IEnumerable<MoePartTimeStudentAssistant> Rows { get; set; }

        public BatchMoePartTimeStudentAssistantCommand()
        {

        }

        public BatchMoePartTimeStudentAssistantCommand(string[] keys,string dataSource, IEnumerable<MoePartTimeStudentAssistant> rows)
        {
            Keys = keys;
            Rows = rows;
            DataSource = dataSource;
        }
    }
}
