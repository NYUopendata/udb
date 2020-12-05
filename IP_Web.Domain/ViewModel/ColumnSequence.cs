using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ViewModel
{
    public interface IColumnIndex
    {
        int Number { get; }
    }
    [AttributeUsage(AttributeTargets.Property, Inherited = false)]
    public sealed class ColumnSequence : Attribute, IColumnIndex
    {
        private int _Number = -1;
        public int Number
        {
            get { return _Number; }
        }

        public ColumnSequence(int number) => (_Number )=(number);
    }
}
