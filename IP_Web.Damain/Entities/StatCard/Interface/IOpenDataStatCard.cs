using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.Interface
{
    public enum OpenDataStatCardType
    {
        University, Department, EduSystem
    }

    public interface IOpenDataStatCard : ISataCard
    {
        int CurrentYear { get; }

        string TargetName { get; }

        OpenDataStatCardType CardType { get; }

        bool HaveTargetData { get; }
        Dictionary<string, double> CurrentYearSource { get; }
        Dictionary<string, double> LastYearSource { get; }

        void CreateCurrentYearSource();

        void CreateLastYearSource();
    }
}