

using IntellectualProperty.API.Application.Commands;
using IntellectualProperty.API.Application.Model;
using System.Collections.Generic;

namespace IntellectualProperty.Unittests.API
{
    public class CreateIntellectualPropertyCommandHandlerTest
    {
        public CreateIntellectualPropertyCommandHandlerTest()
        {
            
        }

        private CreateIntellectualPropertyFromFileCommand FakeCreateIntellectualPropertyFromFileRequest(List<IntellectualPropertyDto> datas = null)
        {
            return new CreateIntellectualPropertyFromFileCommand("hedb",new List<IntellectualPropertyDto> { 
            new IntellectualPropertyDto("109","hedb","0001","國立測試大學","現金金額",new List<OrganizeItemDto>()
            {
                new OrganizeItemDto(){Name="科技部",Value="1"},
            }),


            });
        }
        
    }
}