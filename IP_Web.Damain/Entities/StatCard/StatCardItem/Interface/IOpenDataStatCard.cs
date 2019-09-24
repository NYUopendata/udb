using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.StatCardItem.Interface
{
    public enum StatCardType
    {
        University, Department, EduSystem
    }

    public interface IOpenDataStatCard : ISataCardItem
    {
        int CurrentYear { get; }

        string TargetName { get; }

        StatCardType CardType { get; }

        bool HaveTargetData { get; }
        Dictionary<string, double> CurrentYearSource { get; }
        Dictionary<string, double> LastYearSource { get; }

        void CreateCurrentYearSource();

        void CreateLastYearSource();
    }
}