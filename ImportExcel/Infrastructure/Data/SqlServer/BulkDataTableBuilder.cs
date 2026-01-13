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
            var properties = GetMappableProperties(typeof(T));
            var table = CreateTable(tableName, properties);
            AddRows(table, entityList, properties);
            return table;
        }

        private static PropertyInfo[] GetMappableProperties(Type entityType)
        {
            return entityType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(prop => prop.CanRead && prop.GetIndexParameters().Length == 0)
                .ToArray();
        }

        private static DataTable CreateTable(string tableName, IEnumerable<PropertyInfo> properties)
        {
            var table = new DataTable(tableName);
            foreach (var property in properties)
            {
                table.Columns.Add(property.Name, GetColumnType(property.PropertyType));
            }

            return table;
        }

        private static void AddRows<T>(DataTable table, IEnumerable<T> entities, IEnumerable<PropertyInfo> properties)
            where T : class
        {
            foreach (var entity in entities)
            {
                var row = table.NewRow();
                foreach (var property in properties)
                {
                    row[property.Name] = property.GetValue(entity, null) ?? DBNull.Value;
                }

                table.Rows.Add(row);
            }
        }

        private static Type GetColumnType(Type propertyType)
        {
            var targetType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
            return targetType.IsEnum ? Enum.GetUnderlyingType(targetType) : targetType;
        }
    }
}
