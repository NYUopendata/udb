using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Linq.Expressions;

namespace IntellectualProperty.Unittests.DevelopTest.Builder
{

    public interface IFlattenValue
    {
        IEnumerable<object> ManualFlattenValue();
        IEnumerable<object> AutoFlattenValue(string[] columns);
    }
    public abstract class AbstractViewModel:IFlattenValue
    {
        public virtual bool UseGenerateValues{ get; set; }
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

        public IEnumerable<object> AutoFlattenValue(string[] columns)
        {
            foreach(var column in columns)
            {
                yield return GetValue(this,column);
            }
        }

        private IEnumerable<object> GetValueByPropertyInfo()
        {
            var type = this.GetType();
            var properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var colseq = properties
                .Select(x => new 
                { 
                    Property = x, 
                    Attribute = (ColumnSequence)Attribute.GetCustomAttribute(x, typeof(ColumnSequence), false) 
                })
                .Where(x=>x.Attribute!=null)
                .OrderBy(x => x.Attribute.Number)
                .Select(x => x.Property)
                .ToArray();
            foreach(var col in colseq)
            {
                yield return col.GetValue(this);
            }
        }

        private object GetValue(object item,string propertyName)
        {   
            var parameter = Expression.Parameter(item.GetType(),"x");
            var member = Expression.PropertyOrField(parameter, propertyName);
            var propertyInfo = member.Member as PropertyInfo;
            return propertyInfo.GetValue(item, null);
        }
    }

    public class ValueFlatten
    {
        public static IEnumerable<object> AutoFlattenValue(object property,string[] columns)
        {
            var parameter = Expression.Parameter(property.GetType(), "x");
            foreach(var column in columns)
            {
                var member = Expression.Property(parameter, column);
                yield return GetValue(member);
            }
        }

        private static object GetValue(MemberExpression member)
        {   
            var objectMember = Expression.Convert(member, typeof(object));
            var parameter =Expression.Parameter(objectMember.GetType());
            var getterLambda = Expression.Lambda<Func<object>>(objectMember,parameter);
            var getter = getterLambda.Compile();
            return getter();
        }

       
    }
}