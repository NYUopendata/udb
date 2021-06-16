using System;
using System.Reflection;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IP.Universities.Infrastructure.CustomConverter
{
    public class LocationConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return typeof(Location)
                    .GetTypeInfo()
                    .IsAssignableFrom(objectType.GetTypeInfo());
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject item = JObject.Load(reader);

            // LocationType locationType;
            // if(item["LocationType"].ToString().Equals("0"))
            //     locationType = LocationType.Main;
            // if(item["LocationType"].ToString()=="1")
            //     locationType = LocationType.Branch;
            // if(item["LocationType"].ToString().Equals("2"))
            //     locationType = LocationType.Area;
            // if(item["LocationType"].ToString().Equals("3"))
            //     locationType = LocationType.OutCampus;
            var transferObj = new Location(LocationType.Main,
            item["Name"].ToString(),
            item["CityName"].ToString(),
            item["ZipCode"].ToString(),
            item["Distinct"].ToString(),
            item["DetailAddress"].ToString(),
            item["IsOfficialLetterAddress"].ToString()=="Y"?true:false);
            transferObj.StatId = StatId.University(item["UniversityStatId"].ToString());
            return transferObj;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}