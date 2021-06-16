using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using System;
using IP.Universities.Domain.Exceptions;

namespace IP.Universities.Domain.AggregateModels
{
    public class UniversityState:Enumeration
    {
        public static readonly UniversityState New = new UniversityState(0, nameof(New).ToLowerInvariant());

        /// <summary>
        /// 現存
        /// </summary>
        public static readonly UniversityState Current = new UniversityState(1, nameof(Current).ToLowerInvariant());

        /// <summary>
        /// 合併
        /// </summary>
        public static readonly UniversityState Mergered = new UniversityState(2, nameof(Mergered).ToLowerInvariant());

        /// <summary>
        /// 更名
        /// </summary>
        public static readonly UniversityState Rename = new UniversityState(3, nameof(Rename).ToLowerInvariant());

        /// <summary>
        /// 重新編碼
        /// </summary>
        public static readonly UniversityState Recode = new UniversityState(4, nameof(Recode).ToLowerInvariant());

        /// <summary>
        /// 改制
        /// </summary>
        public static readonly UniversityState Reorganized = new UniversityState(5, nameof(Reorganized).ToLowerInvariant());

        /// <summary>
        /// 停辦
        /// </summary>
        public static readonly UniversityState Close = new UniversityState(6, nameof(Close).ToLowerInvariant());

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

        public static implicit operator string(UniversityState state) => state.Name;

        public static IEnumerable<UniversityState> List() => new[] { New,Current, Mergered, Recode, Reorganized, Close };
    }
}