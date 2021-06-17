using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using IP.Infrastructure.Domain.Event;
using IP.Universities.Domain.Event;
using IP.Universities.Domain.Kernel;

namespace IP.Universities.Domain.AggregateModels.UlistAggregate
{
    public class History : Entity
    {
        public MileStone MileStone { get; private set; }

        public string Date { get; private set;}

        public string Comment { get; private set;}

        protected History(){}

        public History(Action<INotification> applier):base(applier)
        {

        }

        internal History(string mileStone,string date,string comment)
        {
            MileStone =MileStone.FromName(mileStone);
            Date = date;
            Comment = comment;
        }

        // public static History FromString(string mileStone,string date,string comment)
        // {
        //     if(string.IsNullOrEmpty(mileStone))
        //         throw new ArgumentNullException("MileStone cannot be null");
        //     if(string.IsNullOrEmpty(date))
        //         throw new ArgumentNullException("Date cannot be null");
        //     if(MileStone.FromName(mileStone)==null)
        //         throw new ArgumentException("MileStone format invalid");
        //     string pattern = @"^([1][9]\d{2}\/([0]\d|[1][0-2])(\/([0-2]\d|[3][0-1]))?)$|^([2][0]\d{2}\/([0]\d|[1][0-2])(\/([0-2]\d|[3][0-1]))?)$";
        //     if(!Regex.IsMatch(date,pattern))
        //         throw new ArgumentException("Date format invalid");
        //     return new History(mileStone, date, comment);
        // }
        public void Validate()
        {
            if(string.IsNullOrEmpty(MileStone))
                throw new ArgumentNullException("MileStone cannot be null");
            if(string.IsNullOrEmpty(Date))
                throw new ArgumentNullException("Date cannot be null");
            string pattern = @"^([1][9]\d{2}\/([0]\d|[1][0-2])(\/([0-2]\d|[3][0-1]))?)$|^([2][0]\d{2}\/([0]\d|[1][0-2])(\/([0-2]\d|[3][0-1]))?)$";
            if(!Regex.IsMatch(Date,pattern))
                throw new ArgumentException("Date format invalid");
        }

        protected override void When(INotification @event)
        {
            switch(@event)
            {
                case HistoryCreated e:
                    MileStone = MileStone.FromName(e.MileStone);
                    Date = e.Date;
                    Comment = e.Comment;
                    break;
            }
        }
    }
}