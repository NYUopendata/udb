using System;
using System.Data;

namespace ImportExcel.UnitTests.TestData
{
    public static class ReportDataTableBuilder
    {
        public static DataTable CreateSingleColumn(string tableName, string columnName, Type columnType, object value)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name is required.", nameof(tableName));
            if (string.IsNullOrWhiteSpace(columnName))
                throw new ArgumentException("Column name is required.", nameof(columnName));
            if (columnType == null)
                throw new ArgumentNullException(nameof(columnType));

            var table = new DataTable { TableName = tableName };
            table.Columns.Add(columnName, columnType);
            var row = table.NewRow();
            row[columnName] = value ?? DBNull.Value;
            table.Rows.Add(row);
            return table;
        }
    }
}
