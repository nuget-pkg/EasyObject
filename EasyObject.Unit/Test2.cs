namespace TestProject1;

using System.Runtime.InteropServices;
using static Global.EasyObject;

[TestClass]
public sealed class Test2
{
    [TestMethod]
    public void TestMethod1()
    {
        var eo = FromObject(new { a = 123 });
        Echo(eo, "eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: """{"a":123}""");
    }
}
