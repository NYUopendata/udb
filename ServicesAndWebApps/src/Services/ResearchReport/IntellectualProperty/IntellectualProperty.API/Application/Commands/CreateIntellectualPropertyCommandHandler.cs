using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IntellectualProperty.Domain.AggregatesModel;
using IntellectualProperty.Domain.SeedWork.Event;

namespace IntellectualProperty.API.Application.Commands
{
    public class CreateIntellectualPropertyFromFileCommandHandler : IRequestHandler<CreateIntellectualPropertyFromFileCommand, bool>
    {
        public List<IntellectualPropertyOperation> Report { get; set; }

        private IIntellectualPropertyRepository _repository { get;}
        public CreateIntellectualPropertyFromFileCommandHandler(IIntellectualPropertyRepository repository)
        {
            _repository = repository;
        }
        public Task<bool> Handle(CreateIntellectualPropertyFromFileCommand request, CancellationToken cancellationToken)
        {
            Report = new List<IntellectualPropertyOperation>();
            IntellectualPropertyOperation insertData;
            bool otherDataisExist = false;
            foreach (var data in request.IntellectualProperties)
            {
                insertData = Report.Where(x => x.UniversityId == data.UniversityId && x.KindId == "Other").FirstOrDefault();
                otherDataisExist = insertData != null;
                if(!otherDataisExist)
                    insertData = IntellectualPropertyOperation.New(int.Parse(data.Year), data.UniversityId, data.UniversityName, data.Kind);
                insertData.DataSource = request.DataSource;
                string itemType = string.Empty;
                if (data.Kind == "其他項目說明" || data.Kind == "其他-項目說明")
                    itemType = "otherComment";
                if (data.Kind == "其他項目金額" || data.Kind == "其他-合計金額")
                    itemType = "otherDollar";
                foreach (var item in data.OrganizeList)
                {
                    switch (itemType)
                    {
                        case "otherComment":
                            insertData.AddOrganize(item.Name, item.Value);
                            break;
                        case "otherDollar":
                            insertData.AddOrganize(item.Name, decimal.Parse(item.Value));
                            break;
                    }
                }
                if (!otherDataisExist)
                {
                    Report.Add(insertData);
                    _repository.Add(insertData);
                }
                    
            }
            _repository.UnitOfWork.SaveChangesAsync();
            return Task.FromResult(true);
        }
    }
}