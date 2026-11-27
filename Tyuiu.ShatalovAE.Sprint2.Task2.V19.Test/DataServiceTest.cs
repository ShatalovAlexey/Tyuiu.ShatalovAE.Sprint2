using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShatalovAE.Sprint2.Task2.V19.Lib;

namespace Tyuiu.ShatalovAE.Sprint2.Task2.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();
            int x = 4;
            int y = 4;
            bool res = ds.CheckDotInShadedArea(x, y);
            Assert.AreEqual(true, res);
        }
    }
}
