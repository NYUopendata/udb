using System;
using System.Collections.Generic;
using System.Linq;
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

        public IEnumerable<string> AutoFlattenValue()
        {
            var type = this.GetType();
            var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var colseq = properties
                .Select(x => new
                {
                    Property = x,
                    Attribute = (ColumnSequence)Attribute.GetCustomAttribute(x, typeof(ColumnSequence), false)
                })
                .Where(x => x.Attribute != null)
                .OrderBy(x => x.Attribute.Number)
                .Select(x => x.Property)
                .ToArray();
            foreach (var col in colseq)
            {
                yield return col.GetValue(this).ToString();
            }
        }
    }
}
