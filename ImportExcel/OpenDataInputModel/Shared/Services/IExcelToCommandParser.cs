using System;

namespace ImportExcel.OpenDataInputModel.Shared.Services
{
    public interface IExcelToCommandParser
    {
        /// <summary>
        /// Parses a row into a command; when findByColumnAttribute is true, any HeaderAttribute values can match.
        /// </summary>
        TCommand Parse<TCommand>(string[] columnValues, string[] contentHeaders, bool findByColumnAttribute = false)
            where TCommand : class, new();
    }
}
