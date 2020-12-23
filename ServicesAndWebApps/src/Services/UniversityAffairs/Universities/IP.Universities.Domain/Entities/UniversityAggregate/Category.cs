using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.Entities
{
    public class Category:Enumeration
    {
        public static Category Public = new Category(0, nameof(Public).ToLowerInvariant());

        public static Category Private = new Category(0, nameof(Private).ToLowerInvariant());

        public Category(int id, string name) : base(id, name)
        {
        }

        public static IEnumerable<Category> List() => new[] { Public, Private};
    }
}