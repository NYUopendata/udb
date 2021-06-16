using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;
using System;
using IP.Universities.Domain.Exceptions;

namespace IP.Universities.Domain.AggregateModels
{
    public class MileStone:Enumeration
    {
        public static readonly MileStone New = new MileStone(0, nameof(New).ToLowerInvariant());

        /// <summary>
        /// 現存
        /// </summary>
        public static readonly MileStone Current = new MileStone(1, nameof(Current).ToLowerInvariant());

        /// <summary>
        /// 合併
        /// </summary>
        public static readonly MileStone Mergered = new MileStone(2, nameof(Mergered).ToLowerInvariant());

        /// <summary>
        /// 更名
        /// </summary>
        public static readonly MileStone Rename = new MileStone(3, nameof(Rename).ToLowerInvariant());

        /// <summary>
        /// 重新編碼
        /// </summary>
        public static readonly MileStone Recode = new MileStone(4, nameof(Recode).ToLowerInvariant());

        /// <summary>
        /// 改制
        /// </summary>
        public static readonly MileStone Reorganized = new MileStone(5, nameof(Reorganized).ToLowerInvariant());

        /// <summary>
        /// 停辦
        /// </summary>
        public static readonly MileStone Close = new MileStone(6, nameof(Close).ToLowerInvariant());

        public MileStone(int id, string name) : base(id, name)
        {
        }

        public static MileStone FromName(string name)
        {
            var state = List().FirstOrDefault(x =>
                string.Equals(x.Name,name,StringComparison.CurrentCultureIgnoreCase));
            if (state == null)
            {
                throw new UniversityDomainException($"Possible values for MileStone: {String.Join(",", List().Select(s => s.Name))}");
            }

            return state;
        }

        public static implicit operator string(MileStone state) => state.Name;

        public static IEnumerable<MileStone> List() => new[] { New,Current, Mergered, Recode, Reorganized, Close };
    }
}