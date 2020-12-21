using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.Entities
{
    public class EducationSystem:Enumeration
    {
        public static EducationSystem Regular = new EducationSystem(0, nameof(Regular).ToLowerInvariant());

        public static EducationSystem Tech = new EducationSystem(0, nameof(Tech).ToLowerInvariant());

        public static EducationSystem religion = new EducationSystem(0, nameof(religion).ToLowerInvariant());
        
        public static EducationSystem Open = new EducationSystem(0, nameof(Open).ToLowerInvariant());
        public EducationSystem(int id, string name) : base(id, name)
        {
        }

        public static IEnumerable<EducationSystem> List() => new[] { Regular, Tech, religion, Open };
    }
}