using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.Entity;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.Command
{
    public class CreateTeacherSerialNumberCommand
    {
        [Header("學年度")]
        public string Year { get; set; }

        [Header("教師流水號")]
        public string SerialNumber { get; set; }
    }

    public class CreateTeacherSerialNumberCommandHandler
   : IEventHandler<CreateTeacherSerialNumberCommand, StatTeacherSerialNumber>
    {
        public StatTeacherSerialNumber Handle(CreateTeacherSerialNumberCommand request)
        {
            var entity = StatTeacherSerialNumber.CreateNew(
                  request.Year
                , request.SerialNumber);
            return entity;
        }
    }
}