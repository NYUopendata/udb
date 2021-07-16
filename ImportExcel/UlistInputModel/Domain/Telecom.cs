using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class Telecom
    {
        public string AreaNumber { get; private set; }

        public string Number { get; private set; }

        public string Extension { get; private set; }
    }
}
