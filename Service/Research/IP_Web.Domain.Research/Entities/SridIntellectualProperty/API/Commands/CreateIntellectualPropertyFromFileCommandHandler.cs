using IP_Web.Domain.Research.Entities.SridIntellectualProperty.Domain;
using IP_Web.Domain.Research.Kernal.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SridIntellectualProperty.API.Commands
{
    public class CreateIntellectualPropertyFromFileCommandHandler : IRequestHandler<CreateIntellectualPropertyFromFileCommand, bool>
    {

        public List<IntellectualPropertyOperation> Report { get; set; }
        public CreateIntellectualPropertyFromFileCommandHandler()
        {

        }
        public Task<bool> Handle(CreateIntellectualPropertyFromFileCommand request, CancellationToken cancellationToken)
        {
            Report = new List<IntellectualPropertyOperation>();
            IntellectualPropertyOperation insertData;
            bool otherDataisExist = false;
            foreach (var data in request.IntellectualPropertys)
            {
                insertData = Report.Where(x => x.UniversityId == data.UniversityId && x.RepresentativeUnit==data.RepresentativeUnit && x.KindId == "Other").FirstOrDefault();
                otherDataisExist = insertData != null;
                if(!otherDataisExist)
                    insertData = IntellectualPropertyOperation.New(data.Year, data.UniversityId, data.UniversityName, data.Kind);
                insertData.DataSource = request.DataSource;
                string itemType = string.Empty;
                if (data.Kind == "其他項目說明" || data.Kind == "其他-項目說明")
                    itemType = "otherComment";
                if (data.Kind == "其他合計金額" || data.Kind == "其他-合計金額")
                    itemType = "otherDollar";
                insertData.SetRepresentativeUnit(data.RepresentativeUnit);
                foreach (var item in data.OrganizeList)
                {
                    switch (itemType)
                    {
                        case "otherComment":
                            insertData.SetComment(item.Name, item.Value);
                            break;
                        case "otherDollar":
                            insertData.SetOtherDollar(item.Name, decimal.Parse(item.Value));
                            break;
                        default:
                            insertData.AddOrganize(item.Name, decimal.Parse(item.Value));
                            break;
                    }
                }
                if (!otherDataisExist)
                    Report.Add(insertData);
            }

            return Task.FromResult(true);
        }
    }
}
