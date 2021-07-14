using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Kernal.FileMapping
{
    public interface IFileMapping<TEntity>
    where TEntity : class
    {
        string[] RequireHeaders { get; }

        string[] OptionalHeaders { get; }

        IReadOnlyCollection<TEntity> DataList { get; }

        string[] GetContentHeader(string[] contentHeader);

        void CreateDataFormFile(string[] contentHeaders, string[] columnValues);
    }
    
}
