using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries
{
    public class UserVIewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
    public class UserQueries
    {
        public UserVIewModel GetUniversityEmail(string universityId)
        {
            var userList = new List<UserVIewModel>();
            var sql = $@"select USER_NAME,E_MAIL
from SYS_B_USER 
where ORGAN_ID='{universityId}'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            if (dt.Rows.Count > 0)
            {
                return new UserVIewModel()
                {
                    Name = dt.Rows[0]["USER_NAME"].ToString().Trim(),
                    Email = dt.Rows[0]["E_MAIL"].ToString().Trim(),
                };
            }
            else
                return null;
        }
    }
}
