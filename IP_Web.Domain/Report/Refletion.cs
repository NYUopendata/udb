using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Report
{
    public static class Refletion
    {
        public static void GetMothod(string strClass ,string strMethod)
        {
            Type type;
            Object obj;

            type = Type.GetType("ExportExcel.Stage.AllList");
            obj = Activator.CreateInstance(type);

            MethodInfo method = type.GetMethod(strMethod, new Type[] { });
            object[] parameters = null;
            method.Invoke(obj, parameters);
        }
    }
}
