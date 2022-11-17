using ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.Entity;
using ImportExcel.OpenDataInputModel.Shared.Command;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdMemberOfTheBoardRelativesByBlood.Commands
{
    public class BatchInsertMemberOfTheBoardRelativeByBloodCommand
    {
        public string DataSource { get; set; }

        public IEnumerable<MemberOfTheBoardRelativeByBlood> Rows { get; set; }

        public BatchInsertMemberOfTheBoardRelativeByBloodCommand()
        {

        }

        public BatchInsertMemberOfTheBoardRelativeByBloodCommand( string dataSource, IEnumerable<MemberOfTheBoardRelativeByBlood> rows)
        {
            Rows = rows;
            DataSource = dataSource;
        }
    }

        public class BatchInsertMemberOfTheBoardRelativeByBloodCommandCommandHandler
          : IEventHandler<BatchInsertMemberOfTheBoardRelativeByBloodCommand>
        {
            private Agent_Conn _agentRepository;
            public BatchInsertMemberOfTheBoardRelativeByBloodCommandCommandHandler(Agent_Conn agentRepository)
            {
                _agentRepository = agentRepository;
            }

            public void Handle(BatchInsertMemberOfTheBoardRelativeByBloodCommand request)
            {
                string trxDate = IPEntities.GetSysDateTime();
                int i = 0;
                DataTable insertDataTable = Data();
                insertDataTable.TableName = "sird_member_of_the_board_relatives_by_blood";
                foreach (var data in request.Rows)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["serial_number"] = 1;
                    dr["YEAR"] = data.Year.Value;
                    dr["DATA_SOURCE"] = request.DataSource;
                    dr["UNIVERSITY_KEY"] = data.University.Key;
                    dr["count"] = data.Count.Value;
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = trxDate;
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
                _agentRepository.ExecuteSqlBulkInsert(insertDataTable);
        }
            public DataTable Data()
            {
                DataTable obj = new DataTable();
                DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
                dc.AutoIncrement = true;
                obj.Columns.Add("serial_number", typeof(int));
                obj.Columns.Add("DATA_SOURCE");
                obj.Columns.Add("YEAR", typeof(int));
                obj.Columns.Add("UNIVERSITY_KEY");
                obj.Columns.Add("count", typeof(int));
                obj.Columns.Add("ACTIVE");
                obj.Columns.Add("TRX_DATE");
                obj.Columns.Add("TRX_USER_KEY");
                obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
                return obj;
            }
        }
    }
