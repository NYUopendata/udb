using ImportExcel.OpenDataInputModel.Evaluation.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ImportExcel.UnitTests.Evaluation
{
    [TestClass]
    public class InstituionalEvaluationTests
    {
        [TestMethod]
        public void test_instituionalevaluation_createnew_maps_properties()
        {
            var universityViewModel = new UniversityViewModel(
                buildType: "Public",
                educationSystem: "General",
                key: "U001",
                id: "0001",
                name: "Test University",
                isOld: "N",
                state: "CURRENT");
            var university = UniversityInfo.FromString(universityViewModel);

            var evaluation = InstituionalEvaluation.CreateNew(
                university,
                name: "Test University",
                start: 2020,
                end: 2024,
                seq: 2,
                itemName: "Item A",
                value: "99");

            Assert.IsNotNull(evaluation);
            Assert.IsNotNull(evaluation.University);
            Assert.AreEqual("0001", evaluation.University.Id);
            Assert.AreEqual("U001", evaluation.University.Key);
            Assert.AreEqual("Test University", evaluation.University.Name);
            Assert.AreEqual("Public", evaluation.University.BuildType);
            Assert.AreEqual("General", evaluation.University.EducationSystem);
            Assert.AreEqual("CURRENT", evaluation.University.State);
            Assert.AreEqual("Test University", evaluation.Name);
            Assert.IsNotNull(evaluation.Cycle);
            Assert.AreEqual(2020, evaluation.Cycle.Start);
            Assert.AreEqual(2024, evaluation.Cycle.End);
            Assert.AreEqual(2, evaluation.Cycle.Seq);
            Assert.IsNotNull(evaluation.Item);
            Assert.AreEqual("Item A", evaluation.Item.Name);
            Assert.AreEqual("99", evaluation.Item.Value);
        }
    }
}
