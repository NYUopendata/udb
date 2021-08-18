using AutoMapper;
using ImportExcel.Kernal.FileMapping;
using ImportExcel.UlistInputModel.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Mapping
{
    public class LocationCommandProfile : Profile
    {
        public LocationCommandProfile()
        {
            IMappingExpression<string[], AddLocationCommand> mappingExpression;
            mappingExpression = CreateMap<string[], AddLocationCommand>();
            mappingExpression.ForMember(d => d.Year, o => o.MapFrom(s => s[0]));
            mappingExpression.ForMember(d => d.ExternalId, o => o.MapFrom(s => s[1]));
            mappingExpression.ForMember(d => d.Name, o => o.MapFrom(s => s[2]));
            mappingExpression.ForMember(d => d.AreaId, o => o.MapFrom(s => s[3]));
            mappingExpression.ForMember(d => d.Category, o => o.MapFrom(s => s[4]));
            mappingExpression.ForMember(d => d.AreaName, o => o.MapFrom(s => s[5]));
            mappingExpression.ForMember(d => d.CityId, o => o.MapFrom(s => s[6]));
            mappingExpression.ForMember(d => d.PostCode, o => o.MapFrom(s => s[7]));
            mappingExpression.ForMember(d => d.Distinct, o => o.MapFrom(s => s[8]));
            mappingExpression.ForMember(d => d.Address, o => o.MapFrom(s => s[9]));
            mappingExpression.ForMember(d => d.AreaPhoneNumber, o => o.MapFrom(s => s[10]));
            mappingExpression.ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s[11])); 
            mappingExpression.ForMember(d => d.Extension, o => o.MapFrom(s => s[12]));
            mappingExpression.ForMember(d => d.AreaFaxNumber, o => o.MapFrom(s => s[13]));
            mappingExpression.ForMember(d => d.FaxNumber, o => o.MapFrom(s => s[14]));
            mappingExpression.ForMember(d => d.FaxExtension, o => o.MapFrom(s => s[15]));
        }
    }
    public class LocationMapping : AbstractFileMapping<AddLocationCommand>
    {
        public override string[] RequireHeaders => new string[] { "學年度","校庫學校唯一識別碼", "學校名稱","校庫校區唯一識別碼", "校區分類", "校區名稱", "縣市別代碼","郵遞區號", "鄉、鎮、市、區", "地址", "電話區碼", "電話號碼", "電話分機", "傳真區碼", "傳真號碼", "傳真分機" };

        public override string[] OptionalHeaders => new string[] { };

        public override void CreateDataFormFile(string[] contentHeaders, string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            LocationCommandProfile profile = new LocationCommandProfile();
            var config = new MapperConfiguration(cfg => {
                cfg.AddProfile<LocationCommandProfile>();
            });
            IMapper mapper = new Mapper(config);
            var model = mapper.Map<AddLocationCommand>(columnValues);
            AddRow(model);
        }
    }
}
