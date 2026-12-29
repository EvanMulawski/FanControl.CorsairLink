using CorsairLink.Devices;

namespace CorsairLink.Tests.HydroAsetek;

[TestClass]
public sealed class HydroAsetekProDeviceTests
{
    [TestMethod]
    public void GenerateChecksum_ShouldReturnExpectedCrc16Bytes()
    {
        // Arrange
        byte[] bytes = new byte[] {
            0x64, 0x64, 0x64, 0x64, 0x64, 0x64, 0x64, 0x64,
            0x64, 0x64, 0x64, 0x64, 0x64, 0x64, 0x64, 0x64,
            0x64, 0x64, 0x64,
        };

        // Act
        var result = HydroAsetekProDevice.GenerateChecksum(bytes);

        // Assert
        Assert.AreEqual(63835, result);
    }
}
