using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infrastructure.Helper.PageParameter
{
    public static class ParameterTranslate
    {
        public static P Deserialize<P>(string Parameter)
        {
            //JsonSerializerSettings Settings = new JsonSerializerSettings();
            //Settings.Converters.Add(new ParameterConverter());
            //Settings.TypeNameHandling = TypeNameHandling.All;
            //Settings.NullValueHandling = NullValueHandling.Ignore;
            //P parameters = JsonConvert.DeserializeObject<P>(Parameter, Settings);
            P parameters = JsonConvert.DeserializeObject<P>(Parameter);
            return parameters;
        }

        public static string Serialize<P>(this P Parameter)
        {
            string json = JsonConvert.SerializeObject(Parameter);
            return json;
        }
    }

    //public class ParameterConverter : JsonConverter
    //{
    //    public override bool CanConvert(Type objectType)
    //    {
    //        return objectType == typeof(IParameterRequest);
    //    }

    //    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    //    {
    //        var TranslateResult = new object();
    //        try
    //        {
    //            serializer.Deserialize(reader, typeof(IParameterRequest));
    //        }
    //        catch (Exception ex)
    //        {
    //        }
    //        return TranslateResult;
    //    }

    //    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    //    {
    //        serializer.Serialize(writer, value);
    //    }
    //}
}