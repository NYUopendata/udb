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

    public interface IOpenDataCardItem : ISataCardItem, IAnalysisCalculateItem
    {
        Dictionary<string, double> CurrentYearSource { get; }

        Dictionary<string, double> LastYearSource { get; }

        void CreateCurrentYearSource(int year);

        void CreateLastYearSource(int year);
    }
}