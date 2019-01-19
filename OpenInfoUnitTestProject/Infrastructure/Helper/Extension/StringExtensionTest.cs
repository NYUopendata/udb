using System;
using IP_Web.Domain.Helper.Extension;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OpenInfoUnitTestProject.Infrastructure.Helper.Extension
{
    [TestClass]
    public class StringExtensionTest
    {
        [TestMethod]
        [DataRow("日本語&#x5B66;力&#x30C6;&#x30B9;&#x30C8;(日本語能力試驗)")]
        public void HtmlDecodeString(string Param)
        {
            //Arrang
            string ExceptValue = "日本語学力テスト(日本語能力試驗)";
            string ActualValue = string.Empty;
            HtmlDecoder deocde = new HtmlDecoder();
            //Act
            ActualValue = deocde.HtmlDecodeCorrectString(Param);
            //Assert
            Assert.AreEqual(ExceptValue, ActualValue);
        }
    }
}