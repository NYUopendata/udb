using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.Entities
{
    public sealed class Location : ValueObject
    {
        public int Id { get; set; }
        public string StatId{ get; private set; }
        public string LocationType { get; private set; }

        public string Name { get; private set; }

        public string CityName { get; private set; }

        public string ZipCode { get; private set; }

        public string Distinct { get; private set; }

        public string DetailAddress { get; private set; }

        public Location(string statId,string locationType,string name,string cityName,string zipCode,string distinct,string detailAddress)
        {
            StatId = statId;
            LocationType = locationType;
            Name = name;
            CityName = cityName;
            ZipCode = zipCode;
            Distinct = distinct;
            DetailAddress = detailAddress;
        }
        
        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return LocationType;
            yield return Name;
            yield return CityName;
            yield return ZipCode;
            yield return Distinct;
            yield return DetailAddress;
        }
    }
}