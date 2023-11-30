using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Repository
{
    public sealed class SpinOutAndCooperativeRepository : ISpinOutAndCooperativeRepository
    {
        private readonly Agent_Conn _agentRepository;

        public SpinOutAndCooperativeRepository(Agent_Conn agentRepository)
        {
            _agentRepository = agentRepository;
        }

        public void BulkInsertData(DataTable dataTable)
        {
            _agentRepository.ExecuteSqlBulkInsert(dataTable);
        }

        public DataTable CreateMainDataTable()
        {
            DataTable main = new DataTable();
            DataColumn dc = main.Columns.Add("RPT_SEQ", typeof(int));
            main.TableName = "sird_spin_out_and_cooperative_info";
            dc.AutoIncrement = true;
            main.Columns.Add("serial_number", typeof(int));
            main.Columns.Add("YEAR", typeof(int));
            main.Columns.Add("id");
            main.Columns.Add("DATA_SOURCE");
            main.Columns.Add("university_key");
            main.Columns.Add("category", typeof(int));
            main.Columns.Add("count", typeof(int));
            main.Columns.Add("investment", typeof(decimal));
            main.Columns.Add("feedback_fund", typeof(decimal));
            main.Columns.Add("ACTIVE");
            main.Columns.Add("TRX_DATE");
            main.Columns.Add("TRX_USER_KEY");
            main.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return main;
        }

        public DataTable CreateChildDataTable()
        {
            DataTable child = new DataTable();
            child.TableName = "sird_spin_out_and_cooperative_employees";
            DataColumn dc = child.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            child.Columns.Add("serial_number", typeof(int));
            child.Columns.Add("info_id");
            child.Columns.Add("employees");
            child.Columns.Add("count", typeof(int));
            child.Columns.Add("ACTIVE");
            child.Columns.Add("TRX_DATE");
            child.Columns.Add("TRX_USER_KEY");
            child.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return child;
        }
    }
}