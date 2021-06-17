using IP.Infrastructure.Domain.Event;

namespace IP.Universities.Domain.Event
{
    public class HistoryCreated:INotification
    {
        public string MileStone { get; private set; }

        public string Date { get; private set; }

        public string Comment { get; private set; }

        public HistoryCreated(string mileStone,string date,string comment)
        {
            MileStone = mileStone;
            Date = date;
            Comment = comment;
        }
    }
}