using System;
using System.Reflection;
using IP.Universities.Domain.Entities;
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
            var transferObj=University.CreateNew(Category.FromDisplayName<Category>(item["Category"].ToString().ToLower()),
            EducationSystem.FromDisplayName<EducationSystem>(item["EducationSystem"].ToString().ToLower()),
            item["ExternalId"].ToString(),
            item["StatId"].ToString(),
            item["ChtName"].ToString(),
            item["EngName"].ToString()
            );
            transferObj.ChangeState(UniversityState.FromDisplayName<UniversityState>(item["StateId"].ToString().ToLower()));
            return transferObj;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}