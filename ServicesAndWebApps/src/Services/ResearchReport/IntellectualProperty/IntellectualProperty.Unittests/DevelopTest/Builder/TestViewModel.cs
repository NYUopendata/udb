using System.Collections.Generic;

namespace IntellectualProperty.Unittests.DevelopTest.Builder
{
    public class TestViewModel:AbstractViewModel
    {
        [ColumnSequence(0)]
        public int Year{ get; set; }
        [ColumnSequence(3)]
        public string BuildType{ get; set; }
        [ColumnSequence(10)]
        public string UniversityType{ get; set; }
        [ColumnSequence(1)]
        public string UniversityId{ get; set; }
        [ColumnSequence(4)]
        public string UniversityName{ get; set; }
        [ColumnSequence(5)]
        public int Male{ get; set; }
        [ColumnSequence(6)]
        public int Female{ get; set; }
        [ColumnSequence(7)]
        public int Total{ get; set; }

        public override IEnumerable<object> ManualFlattenValue()
        {
            yield return Year;
            yield return BuildType;
            yield return UniversityType;
            yield return UniversityId;
            yield return UniversityName;
            yield return Male;
            yield return Female;
            yield return Total;
        }
    }

    public class TestViewModelBuilder
    {
        public static List<TestViewModel> CreateTestData(int count)
        {
            List<TestViewModel> list = new List<TestViewModel>();
            for (int i = 0; i < count;i++)
            {
                list.Add(new TestViewModel() { Year=109,BuildType="Public",UniversityType="Tech",UniversityId="0001",UniversityName="test of university",Male=1,Female=2,Total=3});         
                }
            return list;
        }
    }
}