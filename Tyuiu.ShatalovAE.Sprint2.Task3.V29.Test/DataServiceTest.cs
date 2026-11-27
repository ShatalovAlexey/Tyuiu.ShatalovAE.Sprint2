using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShatalovAE.Sprint2.Task3.V29.Lib;

namespace Tyuiu.ShatalovAE.Sprint2.Task3.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCondition1()
        {
            DataService ds = new DataService();
            Assert.AreEqual(486, ds.Calculate(2));
        }

        [TestMethod]
        public void ValidCondition2()
        {
            DataService ds = new DataService();
            Assert.AreEqual(1, ds.Calculate(0));
        }

        [TestMethod]
        public void ValidCondition3()
        {
            DataService ds = new DataService();
            Assert.AreEqual(2, ds.Calculate(1));
        }

        [TestMethod]
        public void ValidCondition4()
        {
            DataService ds = new DataService();
            Assert.AreEqual(-439.975, ds.Calculate(-40));
        }
    }
}
