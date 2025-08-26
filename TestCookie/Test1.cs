using System.Net;

namespace TestCookie
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Cookie c = new Cookie("Cookie", "Chocolate Chip");
            Assert.AreEqual("Cookie", c.Name);
        }
    }
}
