using Xunit;
using System;
using System.Linq.Expressions;
using Xunit.Abstractions;
using System.Collections;
using System.Linq;
using System.Reflection;

namespace IP.OpenData.University.Domain.UnitTest.ExpressionTree
{
    public class PropertyContext
    {

        public static void WriteToConsole<TObj, TMember>(TObj obj, Expression<Func<TObj, TMember>> expression)
        {
            MemberExpression memberExpr = (MemberExpression)expression.Body;
            string memberName = memberExpr.Member.Name;
            Func<TObj, TMember> compiledDelegate = expression.Compile();
            TMember value = compiledDelegate(obj);

            Console.WriteLine($"{memberName}: {value}");
        }

        public static Func<object> CreateExpression<T>(object item,string propertyName)
        {
            var arg = Expression.Parameter(typeof(T));
            var expr = Expression.Property(arg, propertyName);
            return Expression.Lambda<Func<object>>(expr, arg).Compile();
        }

        public static object Getter<T>(object item ,string propertyName)
        {
            var parameter = Expression.Parameter(typeof(T),"x");
            var member = Expression.PropertyOrField(parameter, propertyName);
            var propertyInfo = member.Member as PropertyInfo;
            return propertyInfo.GetValue(item, null);
            // var propertyValue = ((ConstantExpression)((BinaryExpression)member.Body).Right).Value;
            // var objectMember = Expression.Convert(member, typeof(object));
            // var getterLambda =Expression.Lambda<Func<T,object>>(objectMember);
            // var getter = getterLambda.Compile();
            // return getter;
        }

        //Unary operator Sample
        public static Func<object, bool> IsNullOrEmpty()
        {
            //x
            var parameter = Expression.Parameter(typeof(object), "x");
            //x=>x.ToString()
            var toStringExpr =Expression.Call(parameter, parameter.Type.GetMethod("ToString", new Type[]{}));
            var isNullOrEmptyMethod = typeof(string).GetMethod(nameof(string.IsNullOrEmpty));
            //x=>!String.IsNullOrEmpty(x.ToString())
            var condition = Expression.Not(Expression.Call(isNullOrEmptyMethod, toStringExpr));
            var lambda = Expression.Lambda<Func<object,bool>>(condition, parameter);
            var code = lambda.ToString();
            return lambda.Compile();
        }

        // Binary operator Sample
        public static Func<object,bool> IsNullOrEmpty(string arg)
        {
            //x
            var parameter = Expression.Parameter(typeof(object), "x");
            //x=>x.ToString()
            var toStringExpr =Expression.Call(parameter, parameter.Type.GetMethod("ToString", new Type[]{}));
            //arg
            var EqualClause = Expression.Constant(arg,typeof(string));
            //x=>x.ToString()==arg
            var condition = Expression.Equal(toStringExpr,EqualClause);
            var lambda = Expression.Lambda<Func<object,bool>>(condition, parameter);
            var code = lambda.ToString();
            return lambda.Compile();
        }

        //Ternary operators Sample
        public static Func<object, string> IsNullOrEmpty(string arg1,string arg2)
        {
            //x
            var parameter = Expression.Parameter(typeof(object), "x");
            //x.ToString()
            var toStringExpr =Expression.Call(parameter, parameter.Type.GetMethod("ToString", new Type[]{}));
            var isNullOrEmptyMethod = typeof(string).GetMethod(nameof(string.IsNullOrEmpty));
            //!string.IsNullOrEmpty(x.ToString())
            var condition = Expression.Not(Expression.Call(isNullOrEmptyMethod, toStringExpr));
            //true:arg1
            var trueClause = Expression.Constant(arg1,typeof(string));
            //false:arg2
            var falseClause = Expression.Constant(arg2, typeof(string));
            //!string.IsNullOrEmpty(x.ToString())? arg1:arg2;
            var conditional = Expression.Condition(condition, trueClause, falseClause);
            var lambda = Expression.Lambda<Func<object,string>>(conditional, parameter);
            var code = lambda.ToString();
            return lambda.Compile();
        }
    }

    public class ExpressionTreeTest
    {
        public ExpressionTreeTest()
        {
            
        }

        internal class Test{

            public int Year{ get; set; }
        }


        [Theory]
        [InlineData("",false)]
        [InlineData("Test",true)]
        [Trait("Expression","GetterByPropertyName")]
        public void Expression_GetterByPropertyName_ShouldBeReturnValue(string parameter,bool expected)
        {
            //Given
            Test test = new Test();
            test.Year = 109;
            
            //When
            // var propertyValue = PropertyContext.Getter<Test>("Year");
            //Then
            // Assert.Equal(test.Year.ToString(),propertyValue.ToString());
        }
        

        [Theory]
        [InlineData("",false)]
        [InlineData("Test",true)]
        [Trait("Expression","IsNullOrEmptyUnaryOperator")]
        public void Expression_IsNullOrEmpty_UnaryOperator_ShouldBeReturnBool(string parameter,bool expected)
        {
            //Given
            var property = PropertyContext.IsNullOrEmpty();
            //When
            bool actual = property(parameter);
            //Then
            Assert.Equal(expected,actual);
        }

        [Theory]
        [InlineData("","123",false)]
        [InlineData("Test","Test",true)]
        [Trait("Expression","IsNullOrEmptyBinaryOperator")]
        public void Expression_IsNullOrEmpty_BinaryOperator_ShouldBeReturnBool(string parameter,string arg,bool expected)
        {
            //Given
            var property = PropertyContext.IsNullOrEmpty(arg);
            //When
            bool actual = property(parameter);
            //Then
            Assert.Equal(expected,actual);
        }

        [Theory]
        [InlineData("","Yes","No","No")]
        [InlineData("Test","Yes","No","Yes")]
        [Trait("Expression","IsNullOrEmptyTernaryOperator")]
        public void Expression_IsNullOrEmpty_TernaryOperators_ShouldBeReturnCorrectArgs(string parameter,string arg1,string arg2,string expected)
        {
            //Given
             var property = PropertyContext.IsNullOrEmpty(arg1,arg2);
            //When
            string actual = property(parameter);
            //Then
            Assert.Equal(expected, actual);
        }
    }
}