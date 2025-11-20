using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation
{
    public sealed class InstituionalEvaluationRows : AbstractReportRow<InstituionalEvaluation>
    {
        public InstituionalEvaluationRows(int index, InstituionalEvaluation entity) : base(index, entity)
        {
        }

        protected override IEnumerable<IErrorResult> RowValidate()
        {
            return Enumerable.Empty<IErrorResult>();
        }
    }

    public class Cycle : ValueObject
    {
        public int Start { get; set; }
        public int End { get; set; }
        public int Seq { get; set; }

        public Cycle(int start, int end, int seq)
        {
            Start = start;
            End = end;
            Seq = seq;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Start;
            yield return End;
            yield return Seq;
        }
    }

    public class EvaluationItem : ValueObject
    {
        public string Name { get;}
        public string Value { get; }

        public EvaluationItem(string name, string value)
        {
            Name = name;
            Value = value;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Name;
            yield return Value;
        }
    }

    public class InstituionalEvaluation : ValueObject
    {
        public UniversityInfo University { get; }
        public Cycle Cycle { get; }
        public EvaluationItem Item { get; }

        internal InstituionalEvaluation(UniversityInfo university, int start,int end,int seq,string name,string value)
        {
            University = university;
            Cycle = new Cycle(start,end,seq);
            Item = new EvaluationItem(name,value);
        }

        public static InstituionalEvaluation CreateNew(UniversityInfo university, int start, int end, int seq, string name, string value)
            => new InstituionalEvaluation(university, start, end, seq, name, value);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return University;
            yield return Cycle;
            yield return Item;
        }
    }
}
