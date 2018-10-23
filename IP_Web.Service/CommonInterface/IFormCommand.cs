using IP_Web.Model.Base;
using IP_Web.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.CommonInterface
{
    interface IFormCommand
    {
        IResult Create(BaseTable instance);

        IResult Update(BaseTable instance);

        IResult Delete(string PrimaryKey);
    }
}
