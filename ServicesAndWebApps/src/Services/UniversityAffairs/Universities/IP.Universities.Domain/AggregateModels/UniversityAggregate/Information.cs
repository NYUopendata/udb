using System;
using System.Collections.Generic;
using IP.Infrastructure.Domain.Kernal;

namespace IP.Universities.Domain.AggregateModels
{
    public sealed class Information : ValueObject
    {
        // public int Id { get;set; }
        public string StatId { get;  private set;}
        public string Comment { get; private set; }
        public string Url { get; private set;}

        public Information(string statId,string comment,string url)
        {
            if (string.IsNullOrEmpty(comment))
                throw new ArgumentNullException(nameof(comment));
            if (string.IsNullOrEmpty(url))
                throw new ArgumentNullException(nameof(url));
            StatId = statId;
            Comment = comment;
            Url=url;
        }

        protected override IEnumerable<object> GetAtomicValues()
        {
            yield return Comment;
            yield return Url;
        }
    }
}