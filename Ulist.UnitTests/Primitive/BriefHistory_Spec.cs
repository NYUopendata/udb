using ImportExcel.UlistInputModel.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class BriefHistory_Spec
    {
        [Fact]
        [Trait("history","new")]
        public void Test_new_briefhistory()
        {
            var content = @"政治大學於民國16年創立，民國43年在臺復校，迄今歷經93年，為全臺第一所復校的公立大學。現有10個學院、行政單位設有6處、5室、1館、5中心、3輔助教學單位，另設有性別平等教育委員會與10個研究中心。  面對未來高教激烈的國際競爭，本校目前以12項願景規劃，積極提昇教育品質與追求學術卓越：   一、培育兼具本土扎根與國際視野的人才   二、培育跨領域多元能力的人才   三、推動與國外大學之合作   四、推動與國內大學及中研院之合作   五、推動與政府及企業之合作   六、數位學習與教育   七、教師聘任應多元攬才並尊重系所專業   八、創造優質學術成長環境   九、改善行政人員工作條件   十、建構優質學習與工作環境   十一、強化校友服務   十二、廣開財源，健全財務  身為臺灣具指標意義的人文與社會科學大學，本校致力在國際化與多元文化環境薰陶下，培養出具備嶄新國際視野的社會人才，朝向頂尖華人社會科學大學邁進。本校不只是臺灣的大學、亞洲的大學，更應該是全世界的大學，讓有中英文甚至其他語言能力的優秀青年齊聚政大，畢業後在世界各地發光發熱。";
            var briefHistory = BriefHistory.FromString(content);

            var errors=briefHistory.Validate();

            Assert.NotNull(briefHistory);
            Assert.Equal(content, briefHistory.Value);
            Assert.True(errors.Count() == 0);
        }

        [Fact]
        [Trait("history","no_history")]
        public void Test_no_briefhistory()
        {
            var history = BriefHistory.NoHistory();

            Assert.NotNull(history);
            Assert.Null(history.Value);
        }

        [Fact]
        [Trait("history","empty_content")]
        public void Test_validate_when_content_is_null()
        {
            string content = "";
            var history = BriefHistory.FromString(content);

            var errors=history.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Description == "簡史不可空白");
        }

        [Fact]
        [Trait("history","error_characters")]
        public void Test_validate_when_content_contain_error_characters()
        {
            string error_content = @"'壹、五專簡介本校由創辦人楊鳳和、趙新財（敏惠）夫婦於民國五十四年捐資創校。秉承「為國育才」宗旨，配合社會護理人員的需求，於民國五十四年設立四年制護理助產科，培育護理人才，培養學生發揮南丁格爾的博愛精神為社會服務。民國七十九年改制為三年制護理科，由楊茂崑先生出任董事長。民國八十三年由沈秀春女士接任董事長。本校於民國九十二年八月改制為『敏惠醫護管理專科學校』，民國九十四年獲教育部核准增設幼兒保育科，民國九十六年再獲教育部核[准美容保健科及牙體技術科。 &lt;br&gt;
貳、教學特色本校重視全人教育，培育學生具備『人文關懷的素養、專業前瞻的規劃、國際合作的視野』。並落實學生人文藝術陶冶、發展優質校園文化；提昇專業宏觀、拓展國際交流；結合社會資源，推動終身教育學習為目標。本校自創校以來始終秉持『勤、儉、誠、樸』認真、穩健、踏實的辦學精神，無論校務運作及教學均有卓越績效，廣受各界好評。";

            var history = BriefHistory.FromString(error_content);

            var errors = history.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Description == "簡史含有其他不知名符號");
        }
    }
}
