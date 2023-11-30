using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Repository
{
    public interface ISpinOutAndCooperativeRepository
    {
        void BulkInsertData(DataTable dataTable);

        DataTable CreateMainDataTable();

        DataTable CreateChildDataTable();
    }
}