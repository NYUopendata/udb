using ImportExcel.OpenDataInputModel.Shared.Flag;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace ImportExcel.OpenDataInputModel.Shared.Services
{
    public sealed class ExcelToCommandParserService : IExcelToCommandParser
    {
        public TCommand Parse<TCommand>(string[] columnValues, string[] contentHeaders, bool findByColumnAttribute = false)
            where TCommand : class, new()
        {
            ValidateInputs(columnValues, contentHeaders);
            var bindings = BuildBindings(typeof(TCommand), columnValues, contentHeaders, findByColumnAttribute);
            return ConstructInstance<TCommand>(bindings);
        }

        private void ValidateInputs(string[] columnValues, string[] contentHeaders)
        {
            if (columnValues == null) throw new ArgumentNullException(nameof(columnValues));
            if (contentHeaders == null) throw new ArgumentNullException(nameof(contentHeaders));
        }

        private IEnumerable<MemberBinding> BuildBindings(Type targetType, string[] columnValues, string[] contentHeaders, bool findByColumnAttribute)
        {
            var bindings = new List<MemberBinding>();
            foreach (var property in targetType.GetProperties())
            {
                var rawValue = GetRawValue(property, columnValues, contentHeaders, findByColumnAttribute);
                if (rawValue == null)
                    continue;

                var trimmed = rawValue.Trim('"').Trim();
                var value = ConvertValue(property, trimmed);
                bindings.Add(Expression.Bind(property, Expression.Constant(value, property.PropertyType)));
            }
            return bindings;
        }

        private string GetRawValue(PropertyInfo property, string[] columnValues, string[] contentHeaders, bool findByColumnAttribute)
        {
            if (findByColumnAttribute && property.CustomAttributes.Any(x => x.AttributeType == typeof(HeaderAttribute)))
            {
                foreach (var attr in property.CustomAttributes.Where(x => x.AttributeType == typeof(HeaderAttribute)))
                {
                    var headerName = attr.ConstructorArguments[0].Value?.ToString();
                    var pos = Array.IndexOf(contentHeaders, headerName);
                    if (pos >= 0)
                    {
                        return columnValues.Length > pos ? columnValues[pos] : null;
                    }
                }
            }
            else
            {
                var pos = Array.IndexOf(contentHeaders, property.Name);
                if (pos >= 0)
                {
                    return columnValues.Length > pos ? columnValues[pos] : null;
                }
            }
            return null;
        }

        private object ConvertValue(PropertyInfo property, string trimmed)
        {
            if (string.IsNullOrEmpty(trimmed))
            {
                return property.PropertyType.IsValueType
                    ? Activator.CreateInstance(property.PropertyType)
                    : string.Empty;
            }

            var converter = TypeDescriptor.GetConverter(property.PropertyType);
            try
            {
                var converted = converter.ConvertFrom(trimmed);
                if (converted == null)
                {
                    throw new FormatException($"Cannot convert value '{trimmed}' to {property.PropertyType.Name}");
                }
                return converted;
            }
            catch (Exception ex) when (!(ex is FormatException))
            {
                throw new FormatException($"Cannot convert value '{trimmed}' to {property.PropertyType.Name}", ex);
            }
        }

        private TCommand ConstructInstance<TCommand>(IEnumerable<MemberBinding> bindings) where TCommand : class, new()
        {
            var newExpression = Expression.New(typeof(TCommand));
            var memberInit = Expression.MemberInit(newExpression, bindings);
            var lambda = Expression.Lambda<Func<TCommand>>(memberInit).Compile();
            return lambda.Invoke();
        }
    }
}
