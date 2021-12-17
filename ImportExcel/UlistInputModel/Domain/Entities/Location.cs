using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain.Entities
{
    public class Location
    {
        public string Id { get; private set; }

        public string Name { get; private set; } 

        public LocationCategory Category {get;private set;}

        public Address Address { get; private set; }
    
        public Telecom Phone { get; private set; }

        public Telecom Fax { get; private set; }

        public YesOrNo IsDelivered { get; private set; }

        public Location()
        {

        }

        internal Location(string id ,string name ,int category,Address address,Telecom phone,Telecom fax,string isdelivered)
        {
            Id = string.IsNullOrEmpty(id) ? Guid.NewGuid().ToString() : id;
            Name = name;
            Category = Enumeration.FromValue<LocationCategory>(category);
            Address = address;
            Phone = phone;
            Fax = fax;
            IsDelivered = YesOrNo.FromString(isdelivered);
        }

        public static Location Create(string id, string name, int category, Address address, Telecom phone, Telecom fax, string isDelivered)
            => new Location(id,name,category,address,phone,fax,isDelivered);

        public  IEnumerable<ValidationResult> Validate()
        {
            var errors = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Id))
                errors.Add(ValidationResult.CreateNew(nameof(Id), "校區代碼不可為空"));
            if(string.IsNullOrEmpty(Name))
                errors.Add(ValidationResult.CreateNew(nameof(Id), "校區名稱不可為空"));
            if (Address != null)
                errors.AddRange(Address.Validate());
            if (Phone != null)
                errors.AddRange(Phone.Validate());
            if (Fax != null)
                errors.AddRange(Fax.Validate());
            return errors;
        }
    }
}
