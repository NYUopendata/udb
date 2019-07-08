using Infrastructure.Form.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Form
{
    public class FormDataRequest : IFormDataRequest
    {
        public FormDataRequest()
        {
            ValueList = new Dictionary<string, object>();
        }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string PrimaryKey { get; set; }
        public Dictionary<string, object> ValueList { get; set; }
        public string FilterParameters { get; set; }
    }
}