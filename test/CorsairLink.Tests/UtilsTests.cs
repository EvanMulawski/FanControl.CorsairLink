namespace CorsairLink.Tests;

[TestClass]
public sealed class UtilsTests
{
    [TestMethod]
    [DataRow(0, (byte)0)]
    [DataRow(20, (byte)51)]
    [DataRow(50, (byte)128)]
    [DataRow(100, (byte)255)]
    [DataRow(-1, (byte)0)]
    [DataRow(256, (byte)255)]
    public void ToFractionalByte_ReturnsExpectedValue(int intValue, byte expectedFractionalByteValue)
    {
        // Act
        var result = Utils.ToFractionalByte(intValue);

        // Assert
        Assert.AreEqual(expectedFractionalByteValue, result);
    }

    [TestMethod]
    [DataRow((byte)0, (byte)0)]
    [DataRow((byte)128, (byte)50)]
    [DataRow((byte)255, (byte)100)]
    public void FromFractionalByte_ReturnsExpectedValue(byte fractionalByteValue, byte expectedIntValue)
    {
        // Act
        var result = Utils.FromFractionalByte(fractionalByteValue);

        // Assert
        Assert.AreEqual(expectedIntValue, result);
    }
}
