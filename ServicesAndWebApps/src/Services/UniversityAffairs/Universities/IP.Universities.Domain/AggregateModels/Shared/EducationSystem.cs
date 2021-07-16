using System;
using System.Collections.Generic;
using System.Linq;
using IP.Infrastructure.Domain.Kernal;
using IP.Universities.Domain.Exceptions;

namespace IP.Universities.Domain.AggregateModels.Shared
{
    public class EducationSystem:Enumeration
    {
        public static EducationSystem Regular = new EducationSystem(0, nameof(Regular).ToLowerInvariant());

        public static EducationSystem Tech = new EducationSystem(0, nameof(Tech).ToLowerInvariant());

        public static EducationSystem Religion = new EducationSystem(0, nameof(Religion).ToLowerInvariant());
        
        public static EducationSystem Open = new EducationSystem(0, nameof(Open).ToLowerInvariant());
        public EducationSystem(int id, string name) : base(id, name)
        {
        }

        public static EducationSystem FromName(string name)
        {
            var edu=List().FirstOrDefault(x=>
            string.Equals(x.Name,name,StringComparison.CurrentCultureIgnoreCase));
            if (edu == null)
            {
                throw new UniversityDomainException($"Possible values for EducationSystem: {String.Join(",", List().Select(s => s.Name))}");
            }

            return edu;
        }

        public static IEnumerable<EducationSystem> List() => new[] { Regular, Tech, Religion, Open };
    }
}