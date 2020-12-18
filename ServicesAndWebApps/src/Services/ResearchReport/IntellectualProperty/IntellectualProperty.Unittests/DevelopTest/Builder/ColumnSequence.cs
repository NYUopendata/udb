using System;

namespace IntellectualProperty.Unittests.DevelopTest.Builder
{
    public interface IColumnIndex
    {
        int Number{ get;}
    }
    [AttributeUsage(AttributeTargets.Property, Inherited = false)]
    public class ColumnSequence : Attribute,IColumnIndex
    {
        private int _Number = -1;
        public int Number
        {
            get { return _Number; }
        }

        public ColumnSequence(int number)
        {
            this._Number = number;
        }
    }
}