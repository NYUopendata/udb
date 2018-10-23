using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Interface
{
    public interface InputDataAction<T>
    {
        bool Initial();
        bool Check();
        bool ProcessSummary();

        bool StudentImport(ISheet Sheet);

        void Execute(IEnumerable<T> dataList);

    }
}
