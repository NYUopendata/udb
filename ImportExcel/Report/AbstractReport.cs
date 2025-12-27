using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using Infrastructure.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Report
{
    public interface IReport<TRow> : IValidate
    {
        void AddDataRow(TRow entity);
    }

    public abstract class AbstractReport<TEntity> : IReport<TEntity>, IAggregateRoot
        where TEntity : IReportRow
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
        protected IEnumerable<IErrorResult> _errors => _errorResults.AsReadOnly();
        private readonly List<IErrorResult> _errorResults;

        protected AbstractReport(string dataSource, string trxDate)
        {
            DataSource = DataSource.FromString(dataSource);
            TrxDate = trxDate;
            _rows = new List<TEntity>();
            _errorResults = new List<IErrorResult>();
        }

        public void AddDataRow(TEntity entity)
        {
            _rows.Add(entity);
        }

        public IEnumerable<IErrorResult> Validate()
        {
            _rows.ForEach(row =>
            {
                IValidate validateRow = row as IValidate;
                _errorResults.AddRange(validateRow.Validate());
            });
            return _errorResults;
        }
    }
}