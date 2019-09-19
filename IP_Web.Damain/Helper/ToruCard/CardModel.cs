using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using IP_Web.Domain.Helper.ToruCard.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.Helper.ToruCard
{
    public abstract class CardModel : ICardModel
    {
        public CardModel()
        {
            StatCardList = new List<OpenDataStatCard>();
        }

        public CardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId)
        {
            StatCardList = new List<OpenDataStatCard>();
            OrigenalSampleSource = origenalSampleSource;
            _currentObjectId = objectId;
            if (OrigenalSampleSource != null)
                if (OrigenalSampleSource.Any(x => x.ObjectId.Equals(_currentObjectId))) HaveTargetData = true;
            CurrentPeriod = OrigenalSampleSource.Max(x => x.Year).ToString();
        }

        public string CurrentObjectId => _currentObjectId;
        private string _currentObjectId { get; set; }

        public string AlertMessage { get; set; }

        public string CardTitle
        {
            get
            {
                if (string.IsNullOrEmpty(CurrentPeriod) && string.IsNullOrEmpty(ReportName))
                    return "未設定名稱與年度";
                else
                    return $"{CurrentPeriod}學年{ReportName}";
            }
        }

        public string Definition { get; set; }
        public string ReportName { get; set; }
        public string CurrentPeriod { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string ParameterRequest { get; set; }
        public bool HaveTargetData { get; set; }

        private bool _isMutiTarget { get; set; }
        public bool IsMutiTarget => _isMutiTarget;
        public string UnitOfMeasurement { get; set; }

        public bool HaveStatData { get; set; }

        public List<OpenDataStatCard> StatCardList { get; set; }

        public IEnumerable<IOpenDataSampleData> OrigenalSampleSource { get; set; }

        public void AddSampleData(IEnumerable<IOpenDataSampleData> sample, string objectId)
        {
            OpenDataStatCard statCard = new OpenDataStatCard(sample, objectId);
            StatCardList.Add(statCard);
        }

        public void AddSampleData(IEnumerable<IOpenDataSampleData> sample, string objectId, string targetName)
        {
            OpenDataStatCard statCard = new OpenDataStatCard(sample, objectId, targetName);
            StatCardList.Add(statCard);
            if (StatCardList.Count > 1)
                _isMutiTarget = true;
        }
    }
}