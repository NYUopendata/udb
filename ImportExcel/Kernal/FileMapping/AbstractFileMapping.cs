using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Kernal.FileMapping
{
    public abstract class AbstractFileMapping<TEntity> : IFileMapping<TEntity>
    where TEntity:class
    {
        public abstract string[] RequireHeaders { get; }

        public abstract string[] OptionalHeaders { get; }

        public IReadOnlyCollection<TEntity> DataList => _dataList.AsReadOnly();

        private List<TEntity> _dataList { get; set; }

        protected AbstractFileMapping()
        {
            _dataList = new List<TEntity>();
        }

        public void AddRow(TEntity entity)
            =>_dataList.Add(entity);

        public abstract void CreateDataFormFile(string[] contentHeaders, string[] columnValues);

        public string[] GetContentHeader(string[] contentHeader)
        {
            if (RequireHeaders == null)
                throw new ArgumentException("RequireHeader can't be null", nameof(RequireHeaders));
            if (OptionalHeaders == null && contentHeader.Count() < RequireHeaders.Count())
                throw new Exception($"requiredHeader count '{ RequireHeaders.Count()}' is bigger then csv header count '{contentHeader.Count()}'");
            if (contentHeader.Count() > (RequireHeaders.Count() + (OptionalHeaders == null ? 0 : OptionalHeaders.Count())))
                throw new Exception($"csv header count '{contentHeader.Count()}'  is larger  then required '{RequireHeaders.Count()}' and optional '{OptionalHeaders.Count()}' headers count");
            foreach (var requiredHeader in new HashSet<string>(RequireHeaders))
            {
                if (!contentHeader.Contains(requiredHeader))
                    throw new Exception($"does not contain required header '{requiredHeader}'");
            }
            return contentHeader.ToArray();
        }
    }
}
