using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ViewModel
{
    public abstract class AbstractViewModel : IFlattenValue
    {
        public abstract bool UseGenerateValues { get; }
        public int GetColumnNumber(string propertyName)
        {

            var type = this.GetType();
            var property = type.GetProperty(propertyName);
            var attr = (ColumnSequence[])property.GetCustomAttributes(typeof(ColumnSequence), false);
            if (0 < attr.Length)
                return attr[0].Number;
            else
                throw new NullReferenceException("ViewModel.GetColumnNumber() error: Attempt to retrieve the non-existent \"ColumnSequence\" attribute out of property \"" + propertyName + "\" in class ViewModel! You must define it before using it.");
        }

        public abstract IEnumerable<object> ManualFlattenValue();

        public IEnumerable<string> AutoFlattenValue(string[] columns)
        {
            foreach (var column in columns)
            {
                yield return GetValue(this, column);
            }
        }

        private string GetValue(object item, string propertyName)
        {
            var parameter = Expression.Parameter(item.GetType(), "x");
            var member = Expression.PropertyOrField(parameter, propertyName);
            var propertyInfo = member.Member as PropertyInfo;
            if (propertyInfo.GetValue(item, null) != null)
                return propertyInfo.GetValue(item, null).ToString();
            else
                return "";
        }
    }
}
