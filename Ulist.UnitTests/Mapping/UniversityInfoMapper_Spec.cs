using ImportExcel.UlistInputModel.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Mapping
{
    public class UniversityInfoMapper_Spec
    {
        [Fact]
        public void Test_require_header()
        {
            var header = new string[]{"學年度", "校庫學校唯一識別碼", "學校代碼",
            "學校中文名稱"    ,"學校英文名稱","國私立" ,"學校類別","學校網址","學校簡史"};

            var mapper = new UniversityInfoMapping();

            Assert.Equal(header, mapper.RequireHeaders);
        }

        [Fact]
        public void Test_mapping()
        {
            var values = new string[] { "109" , "0001", "0001" , "國立政治大學", "National Chengchi Universerity", "公立" , "一般大學", "http://www.nccu.edu.tw", "政治大學於民國16年創立，民國43年在臺復校，迄今歷經93年，為全臺第一所復校的公立大學。現有10個學院、行政單位設有6處、5室、1館、5中心、3輔助教學單位，另設有性別平等教育委員會與10個研究中心。  面對未來高教激烈的國際競爭，本校目前以12項願景規劃，積極提昇教育品質與追求學術卓越：   一、培育兼具本土扎根與國際視野的人才   二、培育跨領域多元能力的人才   三、推動與國外大學之合作   四、推動與國內大學及中研院之合作   五、推動與政府及企業之合作   六、數位學習與教育   七、教師聘任應多元攬才並尊重系所專業   八、創造優質學術成長環境   九、改善行政人員工作條件   十、建構優質學習與工作環境   十一、強化校友服務   十二、廣開財源，健全財務  身為臺灣具指標意義的人文與社會科學大學，本校致力在國際化與多元文化環境薰陶下，培養出具備嶄新國際視野的社會人才，朝向頂尖華人社會科學大學邁進。本校不只是臺灣的大學、亞洲的大學，更應該是全世界的大學，讓有中英文甚至其他語言能力的優秀青年齊聚政大，畢業後在世界各地發光發熱。" };
            var headers = new string[] { "學年度", "校庫學校唯一識別碼", "學校代碼", "學校中文名稱", "學校英文名稱", "國私立", "學校類別", "學校網址", "學校簡史" };
            var row = new UniversityInfoMapping();
            row.CreateDataFormFile(headers,values);

            var entity = row.DataList.FirstOrDefault();
            Assert.Equal(values[0],entity.Year);
            Assert.Equal(values[1], entity.Id);
            Assert.Equal(values[2], entity.ExternalId);
            Assert.Equal(values[3], entity.Name);
            Assert.Equal(values[4], entity.EnglishName);
            Assert.Equal(values[5], entity.BuildType);
            Assert.Equal(values[6], entity.UniversityType);
            Assert.Equal(values[7], entity.WebAddress);
            Assert.Equal(values[8], entity.Hisotry);
        }
    }
}
