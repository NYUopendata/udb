using System.Linq;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using System;
using IP.Universities.Domain.Exceptions;

namespace IP.Universities.Domain.Entities
{
    public class UniversityState:Enumeration
    {
        /// <summary>
        /// 現存
        /// </summary>
        public static UniversityState Current = new UniversityState(1, nameof(Current).ToLowerInvariant());

        /// <summary>
        /// 合併
        /// </summary>
        public static UniversityState Mergered = new UniversityState(2, nameof(Mergered).ToLowerInvariant());

        /// <summary>
        /// 更名
        /// </summary>
        public static UniversityState Rename = new UniversityState(3, nameof(Rename).ToLowerInvariant());

        /// <summary>
        /// 重新編碼
        /// </summary>
        public static UniversityState Recode = new UniversityState(4, nameof(Recode).ToLowerInvariant());

        /// <summary>
        /// 改制
        /// </summary>
        public static UniversityState Reorganized = new UniversityState(5, nameof(Reorganized).ToLowerInvariant());

        /// <summary>
        /// 停辦
        /// </summary>
        public static UniversityState Close = new UniversityState(6, nameof(Close).ToLowerInvariant());

        public UniversityState(int id, string name) : base(id, name)
        {
        }

        public static UniversityState FromName(string name)
        {
            var state = List().FirstOrDefault(x =>
                string.Equals(x.Name,name,StringComparison.CurrentCultureIgnoreCase));
            if (state == null)
            {
                throw new UniversityDomainException($"Possible values for UniversityState: {String.Join(",", List().Select(s => s.Name))}");
            }

            return state;
        }

        public static IEnumerable<UniversityState> List() => new[] { Current, Mergered, Recode, Reorganized, Close };
    }
}