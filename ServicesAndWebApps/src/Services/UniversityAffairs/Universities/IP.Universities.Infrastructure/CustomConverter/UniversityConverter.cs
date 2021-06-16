using System;
using System.Reflection;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IP.Universities.Infrastructure.CustomConverter
{
    public class UniversityConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {

            return typeof(University)
                    .GetTypeInfo()
                    .IsAssignableFrom(objectType.GetTypeInfo());
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject item = JObject.Load(reader);
            var transferObj=new University(
                Category.FromName(item["Category"].ToString().ToLower()),
                EducationSystem.FromName(item["EducationSystem"].ToString().ToLower()),
                StatId.FromString(item["StatId"].ToString()),
                ChtName.FromString(item["ChtName"].ToString()),
                EngName.FromString(item["EngName"].ToString())
            );
            // transferObj.ChangeState(UniversityState.FromDisplayName<UniversityState>(item["State"].ToString().ToLower()));
            return transferObj;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}