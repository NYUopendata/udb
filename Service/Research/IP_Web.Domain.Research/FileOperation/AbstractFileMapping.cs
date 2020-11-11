using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.FileOperation
{
    public abstract class AbstractFileMapping<TEntity> : IFileMapping<TEntity>
    where TEntity:class
    {
        protected string[] _requireHeaders { get; set; }
        public string[] RequireHeaders => _requireHeaders;

        protected string[] _optionalHeaders { get; set; }
        public string[] OptionalHeaders => _optionalHeaders;

        public IReadOnlyCollection<TEntity> DataList => _dataList.AsReadOnly();

        protected List<TEntity> _dataList { get; set; }

        protected AbstractFileMapping()
        {
            _dataList = new List<TEntity>();
            CreateRequireHeaders();
            CreateOptionalHeaders();
        }

        public abstract void CreateDataFormFile(string[] contentHeaders, string[] columnValues);

        public string[] GetContentHeader(string[] contentHeader)
        {
            if (_requireHeaders == null)
                throw new ArgumentException("RequireHeader can't be null", nameof(RequireHeaders));
            if (_optionalHeaders == null && contentHeader.Count() < _requireHeaders.Count())
                throw new Exception($"requiredHeader count '{ RequireHeaders.Count()}' is bigger then csv header count '{contentHeader.Count()}'");
            if (contentHeader.Count() > (_requireHeaders.Count() + (_optionalHeaders == null ? 0 : _optionalHeaders.Count())))
                throw new Exception($"csv header count '{contentHeader.Count()}'  is larger  then required '{_requireHeaders.Count()}' and optional '{_optionalHeaders.Count()}' headers count");
            foreach (var requiredHeader in new HashSet<string>(_requireHeaders))
            {
                if (!contentHeader.Contains(requiredHeader))
                    throw new Exception($"does not contain required header '{requiredHeader}'");
            }
            return contentHeader.ToArray();
        }

        public abstract  void  CreateRequireHeaders();

        public abstract void CreateOptionalHeaders();
    }
}
