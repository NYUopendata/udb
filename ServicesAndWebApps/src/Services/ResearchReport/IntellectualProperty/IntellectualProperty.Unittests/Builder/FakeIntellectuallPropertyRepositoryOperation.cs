using IntellectualProperty.Domain.AggregatesModel;

namespace IntellectualProperty.Unittests.Builder
{
    public class FakeIntellectuallPropertyBuilder
    {
        public FakeIntellectuallPropertyBuilder()
        {
            
        }

        public static IntellectualPropertyOperation CreateFakeObject()
        {
             var data = new IntellectualPropertyOperation(109, "0002", "測試大學1", "現金金額") {
                IntellectualKey = "1234567",
                IntellectualSerialKey = 1,
                DataSource="Test1",
                UniversityKey = "0002132145",
                HaveData = "Y",
                Active = "N",
                TrxUserKey = "12345",
                TrxUserSerialKey = 1
            };
            Organize o1 = new Organize("A", "科技部", 1);
            Organize o2 = new Organize("B", "經濟部", 1);
            Organize o3 = new Organize("C", "農委會", 1);
            Organize o4 = new Organize("D", "內政部", 1);
            Organize o5 = new Organize("E", "衛生福利部", 1);
            Organize o6 = new Organize("H", "原子能委員會", 1);
            Organize o7 = new Organize("I", "勞動部", 1);
            Organize o8 = new Organize("J", "中研院", 1);
            Organize o9 = new Organize("K", "故宮博物院", 1);
            Organize o10 = new Organize("L", "其他部會", 1);
            Organize o11 = new Organize("M", "不須繳交科發基金之金額", 1);
            data.AddOrganize(o1);
            data.AddOrganize(o2);
            data.AddOrganize(o3);
            data.AddOrganize(o4);
            data.AddOrganize(o5);
            data.AddOrganize(o6);
            data.AddOrganize(o7);
            data.AddOrganize(o8);
            data.AddOrganize(o9);
            data.AddOrganize(o10);
            data.AddOrganize(o11);
            return data;
        }
    }
}