using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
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
        public string Id { get; set; }
        public string ExternalId { get; private set; }

        public string Name { get; private set; } 

        public AreaType Category {get;private set;}

        public Address Address { get; private set; }
    
        public Telecom Phone { get; private set; }

        public Telecom Fax { get; private set; }

        public YesOrNo IsDelivered { get; private set; }

        public Location()
        {

        }

        internal Location(string id ,string name ,string category,Address address,Telecom phone,Telecom fax,string isdelivered)
        {
            ExternalId = string.IsNullOrEmpty(id) ? Guid.NewGuid().ToString() : id;
            Name = name;
            Category = AreaType.FromString(category);
            Address = address;
            Phone = phone;
            Fax = fax;
            IsDelivered = YesOrNo.FromString(isdelivered);
        }

        public static Location Create(string id, string name, string category, Address address, Telecom phone, Telecom fax, string isDelivered)
            => new Location(id,name,category,address,phone,fax,isDelivered);

        public  IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            if (string.IsNullOrEmpty(ExternalId))
                errors.Add(ErrorResult.Validation(nameof(ExternalId), "校區代碼不可為空"));
            if(string.IsNullOrEmpty(Name))
                errors.Add(ErrorResult.Validation(nameof(ExternalId), "校區名稱不可為空"));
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
