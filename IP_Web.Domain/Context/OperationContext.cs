using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Context
{
    public class OperationContext : DapperDbContext
    {
        public OperationContext(string connectionString) : base(connectionString)
        {
        }
    }
}
