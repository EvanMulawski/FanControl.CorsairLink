using CorsairLink.Devices;

namespace CorsairLink.Tests.Coolit
{
    [TestClass]
    public sealed class CoolitDeviceTests
    {
        [TestMethod]
        [DataRow((byte)0xfb, (byte)0x16, (short)22)]
        [DataRow((byte)0x3d, (byte)0xb2, default)]
        public void ParseTemperatureSensorValue_ShouldReturnCorrectTemperature_WhenDataBytesEqualPositiveNumber(byte byte3, byte byte4, short? expected)
        {
            // Arrange
            var data = new byte[] { 0x00, 0x00, 0x00, byte3, byte4 };

            // Act
            var result = CoolitDevice.ParseTemperatureSensorValue(data);

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow((byte)0x00, (byte)0x00)]
        [DataRow((byte)0x01, (byte)0x02)]
        [DataRow((byte)0x32, (byte)0x7f)]
        [DataRow((byte)0x64, (byte)0xff)]
        [DataRow((byte)0xff, (byte)0xff)]
        public void CreateFanPowerValue_ShouldReturnExpectedValue(byte percent, byte expected)
        {
            // Act
            var result = CoolitDevice.CreateFanPowerValue(percent);

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}
