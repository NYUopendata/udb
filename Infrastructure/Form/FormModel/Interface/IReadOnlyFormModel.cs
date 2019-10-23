using Infrastructure.Form.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Form.FormModel.Interface
{
    public interface IReadOnlyFormModel<TViewModel> : IFilterFormModel, IFormData<TViewModel>, IReadOnlyFormInfo, IFormDataRequest
    {
    }
}