using System;

namespace ImportExcel.OpenDataInputModel.Shared.Services
{
    public interface IExcelToCommandParser
    {
        TCommand Parse<TCommand>(string[] columnValues, string[] contentHeaders, bool findByColumnAttribute = false)
            where TCommand : class, new();
    }
}
