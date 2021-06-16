using System.Security.AccessControl;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{

    public enum LocationType
    {
        Main,Branch,Area,OutCampus
    }
    public sealed class Location : ValueObject
    {
        public int Id { get; set; }
        public StatId StatId{ get; set; }
        public LocationType LocationType { get; private set; }

        public string Name { get; private set; }

        public string CityName { get; private set; }

        public string ZipCode { get; private set; }

        public string Distinct { get; private set; }

        public string DetailAddress { get; private set; }

        public Phone Phone { get;private set;}

        public Fax Fax { get; private set;}

        public bool IsOfficialLetterAddress { get; private set; }

        public Location(LocationType locationType, string name, string cityName
        , string zipCode, string distinct, string detailAddress
        ,bool isOfficialLetterAddress=false)
        {
            LocationType = locationType;
            Name = name;
            CityName = cityName;
            ZipCode = zipCode;
            Distinct = distinct;
            DetailAddress = detailAddress;
            IsOfficialLetterAddress = isOfficialLetterAddress;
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