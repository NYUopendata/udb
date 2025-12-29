using ImportExcel.OpenDataInputModel.Shared.Flag;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;

namespace ImportExcel.OpenDataInputModel.Shared.Services
{
    public sealed class ExcelToCommandParserService : IExcelToCommandParser
    {
        public TCommand Parse<TCommand>(string[] columnValues, string[] contentHeaders, bool findByColumnAttribute = false)
            where TCommand : class, new()
        {
            if (columnValues == null) throw new ArgumentNullException(nameof(columnValues));
            if (contentHeaders == null) throw new ArgumentNullException(nameof(contentHeaders));

            var targetType = typeof(TCommand);
            var newExpression = Expression.New(targetType);
            var bindings = new List<MemberBinding>();

            foreach (var property in targetType.GetProperties())
            {
                string rawValue = null;
                if (findByColumnAttribute && property.CustomAttributes.Any(x => x.AttributeType == typeof(HeaderAttribute)))
                {
                    foreach (var attr in property.CustomAttributes.Where(x => x.AttributeType == typeof(HeaderAttribute)))
                    {
                        var headerName = attr.ConstructorArguments[0].Value?.ToString();
                        var pos = Array.IndexOf(contentHeaders, headerName);
                        if (pos >= 0)
                        {
                            rawValue = columnValues.Length > pos ? columnValues[pos] : null;
                            break;
                        }
                    }
                }
                else
                {
                    var pos = Array.IndexOf(contentHeaders, property.Name);
                    if (pos >= 0)
                    {
                        rawValue = columnValues.Length > pos ? columnValues[pos] : null;
                    }
                }

                if (rawValue == null)
                {
                    continue; // ignore missing columns
                }

                var trimmed = rawValue.Trim('"').Trim();

                // 空值：給預設值（值型別為 default，參考型別給空字串）
                if (string.IsNullOrEmpty(trimmed))
                {
                    object defaultValue = property.PropertyType.IsValueType
                        ? Activator.CreateInstance(property.PropertyType)
                        : string.Empty;
                    bindings.Add(Expression.Bind(property, Expression.Constant(defaultValue, property.PropertyType)));
                    continue;
                }

                var converter = TypeDescriptor.GetConverter(property.PropertyType);
                try
                {
                    var converted = converter.ConvertFrom(trimmed);
                    if (converted == null)
                    {
                        throw new FormatException($"Cannot convert value '{trimmed}' to {property.PropertyType.Name}");
                    }
                    bindings.Add(Expression.Bind(property, Expression.Constant(converted, property.PropertyType)));
                }
                catch (Exception ex) when (!(ex is FormatException))
                {
                    throw new FormatException($"Cannot convert value '{trimmed}' to {property.PropertyType.Name}", ex);
                }
            }

            var memberInit = Expression.MemberInit(newExpression, bindings);
            var lambda = Expression.Lambda<Func<TCommand>>(memberInit).Compile();
            return lambda.Invoke();
        }
    }
}
