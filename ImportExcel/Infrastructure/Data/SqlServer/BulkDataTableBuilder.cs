using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;

namespace ImportExcel.Infrastructure.Data.SqlServer
{
    internal static class BulkDataTableBuilder
    {
        public static DataTable FromEntities<T>(IEnumerable<T> entities, string tableName) where T : class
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
