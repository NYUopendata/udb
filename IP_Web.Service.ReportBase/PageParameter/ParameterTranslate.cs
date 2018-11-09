using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Service.ReportBase.PageParameter
{
    public static class ParameterTranslate
    {
        public static P Deserialize<P>(string Parameter)
        {
            P parameters = JsonConvert.DeserializeObject<P>(Parameter);
            return parameters;
        }

        public static string Serialize<P>(this P Parameter)
        {
            string json = JsonConvert.SerializeObject(Parameter);
            return json;
        }
    }
}