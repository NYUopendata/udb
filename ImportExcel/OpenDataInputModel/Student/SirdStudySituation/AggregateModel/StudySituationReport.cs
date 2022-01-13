using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudySituation.AggregateModel
{
    public class StudySituationReport: AbstractReport<StudySituation>
    {
        public static StudySituationReport CreateNew(string dataSource,string trxDate)
        {
            var aggregate = new StudySituationReport();
            aggregate.SetDataSource(dataSource);
            aggregate.SetTrxDate(trxDate);
            return aggregate;
        }
       
        public void AddDataRow(StudySituation entity)
            =>_rows.Add(entity);
    }
}
