using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Kernal
{
    public abstract class Entity
    {
        private int _Id{get;set;}

        public virtual int Id { get { return _Id; }protected set { _Id = value; } }
    }
}
