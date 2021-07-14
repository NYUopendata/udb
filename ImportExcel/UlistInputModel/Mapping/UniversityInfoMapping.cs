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
    public class UniversityInfoProfile : Profile
    {
        public UniversityInfoProfile()
        {
            IMappingExpression<string[], UniversityInfoCommand> mappingExpression;
            mappingExpression = CreateMap<string[], UniversityInfoCommand>();
            mappingExpression.ForMember(d => d.Year, o => o.MapFrom(s => s[0]));
            mappingExpression.ForMember(d => d.Id, o => o.MapFrom(s => s[1]));
            mappingExpression.ForMember(d => d.ExternalId, o => o.MapFrom(s => s[2]));
            mappingExpression.ForMember(d => d.Name, o => o.MapFrom(s => s[3]));
            mappingExpression.ForMember(d => d.EnglishName, o => o.MapFrom(s => s[4]));
            mappingExpression.ForMember(d => d.BuildType, o => o.MapFrom(s => s[5]));
            mappingExpression.ForMember(d => d.UniversityType, o => o.MapFrom(s => s[6]));
            mappingExpression.ForMember(d => d.WebAddress, o => o.MapFrom(s => s[7]));
            mappingExpression.ForMember(d => d.Hisotry, o => o.MapFrom(s => s[8]));
        }
    }
    public class UniversityInfoMapping : AbstractFileMapping<UniversityInfoCommand>
    {
        public UniversityInfoMapping() : base()
        {

        }
        public override string[] RequireHeaders => new string[] { "學年度", "校庫學校唯一識別碼", "學校代碼", "學校中文名稱", "學校英文名稱", "國私立", "學校類別", "學校網址", "學校簡史" };
        public override string[] OptionalHeaders => new string[] { };

        public override void CreateDataFormFile(string[] contentHeaders, string[] columnValues)
        {
            string[] headers = GetContentHeader(contentHeaders);
            UniversityInfoProfile profile = new UniversityInfoProfile();
            var config = new MapperConfiguration(cfg => {
                cfg.AddProfile<UniversityInfoProfile>();
                });
            IMapper mapper = new Mapper(config);
            var model = mapper.Map<UniversityInfoCommand>(columnValues);
            AddRow(model);
        }
    }
}
