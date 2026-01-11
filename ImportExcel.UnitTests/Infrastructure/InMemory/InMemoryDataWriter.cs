using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using ImportExcel.Infrastructure.Abstractions;

namespace ImportExcel.UnitTests.Infrastructure.InMemory
{
    internal sealed class InMemoryDataWriter : IReportRepository
    {
        private readonly InMemoryUnitOfWorkState _state;

        public InMemoryDataWriter(InMemoryUnitOfWorkState state)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        public void BulkInsertReport(DataTable dataTable)
        {
            if (dataTable == null)
                throw new ArgumentNullException(nameof(dataTable));
            if (string.IsNullOrWhiteSpace(dataTable.TableName))
                throw new ArgumentException("Table name is required.", nameof(dataTable));

            _state.PendingTables.Add(dataTable.Copy());
        }

        public void BulkInsertReport<T>(IEnumerable<T> entities, string tableName) where T : class
        {
            var dataTable = BuildDataTable(entities, tableName);
            BulkInsertReport(dataTable);
        }

        private static DataTable BuildDataTable<T>(IEnumerable<T> entities, string tableName) where T : class
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name is required.", nameof(tableName));

            var entityList = entities.ToList();
            var properties = typeof(T)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(prop => prop.CanRead)
                .ToArray();

            var table = new DataTable(tableName);
            foreach (var property in properties)
            {
                var columnType = GetColumnType(property.PropertyType);
                table.Columns.Add(property.Name, columnType);
            }

            foreach (var entity in entityList)
            {
                var row = table.NewRow();
                foreach (var property in properties)
                {
                    var value = property.GetValue(entity, null);
                    row[property.Name] = value ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }

        private static Type GetColumnType(Type propertyType)
        {
            var targetType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
            return targetType.IsEnum ? Enum.GetUnderlyingType(targetType) : targetType;
        }
    }
}
