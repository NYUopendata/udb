using System.Runtime.CompilerServices;
using System.Linq;
using System;
using Xunit;
using IntellectualProperty.Unittests.DevelopTest.Builder;

namespace IntellectualProperty.Unittests.Domain
{
    public class ViewModelExportTest
    {
        [Fact]
        [Trait("ViewModel","AutoFlattenValue")]
        public void AutoFlattenValue()
        {
            
            //Given
            var data=TestViewModelBuilder.CreateTestData(1);
            string[] exportColumns = new string[]{"Year","BuildType","UniversityType","UniversityId","UniversityName","Male","Female","Total" };
            //When
            
            Console.WriteLine(string.Join(",",data.FirstOrDefault().AutoFlattenValue(exportColumns)));
            // foreach(IFlattenValue row in data)
            // {
            //     Console.WriteLine(string.Join(",",row.AutoFlattenValue(exportColumns).ToArray()));
            // }
            //Then
        }

        [Fact]
        [Trait("ViewModel","ManualFlattenValue")]
        public void GetAtomicValues()
        {
            //Given
            var data=TestViewModelBuilder.CreateTestData(10);

            //When
            foreach(IFlattenValue row in data)
            {
                Console.WriteLine(string.Join(",",row.ManualFlattenValue().ToArray()));
            }
            //Then
        }

        
    }
}