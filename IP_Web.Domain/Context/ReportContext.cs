using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Context
{
    public class ReportContext : DapperDbContext
    {
        public ReportContext(string connectionString) : base(connectionString)
        {
        }
    }
}
