using System.Collections.Generic;

namespace IP.Infrastructure.Domain.FileMapping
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