using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public abstract class AbstractReport<TEntity>
    {
        public string Period { get; set; }
        public DataSource DataSource { get; set; }
        public string ImportType { get; set; }
        public string ReportState { get; set; }
        public string ApprovedBy { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<TEntity> Rows => _rows.AsReadOnly();
        public List<TEntity> _rows;

        protected AbstractReport()
        {
            _rows = new List<TEntity>();
        }

        public void SetDataSource(string dataSource)=>DataSource = DataSource.FromValue(dataSource);
        public void SetTrxDate(string date) => TrxDate = date;
    }
}
