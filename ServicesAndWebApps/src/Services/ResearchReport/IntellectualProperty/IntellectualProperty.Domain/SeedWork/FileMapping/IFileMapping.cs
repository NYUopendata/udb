using System.Collections.Generic;
namespace IntellectualProperty.Domain.SeedWork.FileMapping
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