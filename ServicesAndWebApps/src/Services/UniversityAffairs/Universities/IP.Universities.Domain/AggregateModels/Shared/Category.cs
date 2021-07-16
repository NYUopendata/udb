using System.Linq;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using System;
using IP.Universities.Domain.Exceptions;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    public class Category:Enumeration
    {
        public static Category Public = new Category(0, nameof(Public).ToLowerInvariant());

        public static Category Private = new Category(0, nameof(Private).ToLowerInvariant());

        public Category(int id, string name) : base(id, name)
        {

        }

        public static Category FromName(string name)
        {
            var category=List().FirstOrDefault(x=>
            string.Equals(x.Name,name,StringComparison.CurrentCultureIgnoreCase));
            if (category == null)
            {
                throw new UniversityDomainException($"Possible values for Category: {String.Join(",", List().Select(s => s.Name))}");
            }

            return category;
        }

        public static IEnumerable<Category> List() => new[] { Public, Private};
    }
}