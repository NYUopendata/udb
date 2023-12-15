using Infrastructure.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public interface IReport<TRow>
    {
        void AddDataRow(TRow entity);
    }

    public abstract class AbstractReport<TEntity> : IReport<TEntity>, IAggregateRoot
    {
        public string RootId => "";
        public string Period { get; set; }
        public DataSource DataSource { get; set; }
        public string ImportType { get; set; }
        public string ReportState { get; set; }
        public string ApprovedBy { get; set; }
        public string TrxDate { get; set; }
        public IEnumerable<TEntity> Rows => _rows.AsReadOnly();
        private readonly List<TEntity> _rows;

        protected AbstractReport(string dataSource, string trxDate)
        {
            DataSource = DataSource.FromValue(dataSource);
            TrxDate = trxDate;
            _rows = new List<TEntity>();
        }

        public void SetDataSource(string dataSource) => DataSource = DataSource.FromValue(dataSource);

        public void SetTrxDate(string date) => TrxDate = date;

        public void AddDataRow(TEntity entity)
        {
            _rows.Add(entity);
        }
    }
}