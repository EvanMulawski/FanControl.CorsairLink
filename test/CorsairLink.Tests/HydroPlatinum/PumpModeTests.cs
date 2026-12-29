using CorsairLink.Devices;
using CorsairLink.Devices.HydroPlatinum;

namespace CorsairLink.Tests.HydroPlatinum
{
    [TestClass]
    public sealed class PumpModeTests
    {
        [TestMethod]
        [DataRow(0, PumpMode.Quiet)]
        [DataRow(33, PumpMode.Quiet)]
        [DataRow(34, PumpMode.Balanced)]
        [DataRow(67, PumpMode.Balanced)]
        [DataRow(68, PumpMode.Performance)]
        [DataRow(100, PumpMode.Performance)]
        public void GetPumpMode_ShouldReturnExpectedPumpMode(int requestedPowerPercent, PumpMode expectedPumpMode)
        {
            // Arrange
            var requestedPower = Utils.ToFractionalByte(requestedPowerPercent);

            // Act
            var result = HydroPlatinumDevice.GetPumpMode(requestedPower);

            // Assert
            Assert.AreEqual(expectedPumpMode, result);
        }
    }
}
