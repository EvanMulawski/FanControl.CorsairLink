using CorsairLink.Devices.HydroPlatinum;

namespace CorsairLink.Tests.HydroPlatinum;

[TestClass]
public sealed class OneComputerDataReaderTests
{
    [TestMethod]
    public void GetState_ReturnsExpectedState()
    {
        // Arrange
        var data = TestUtils.ParseHexString("FF28100700C6482D23000800E8030000000800E80300940702FF0000FFE80A000000000000000000000000000000000000FB18000000000000000000000000DF");
        var sut = new OneComputerDataReader();

        // Act
        var state = (OneComputerDeviceState)sut.GetState(data);

        // Assert
        Assert.AreEqual(0x28, state.SequenceNumber);
        Assert.AreEqual(DeviceStatus.Success, state.Status);
        Assert.AreEqual(1, state.FirmwareVersionMajor);
        Assert.AreEqual(0, state.FirmwareVersionMinor);
        Assert.AreEqual(7, state.FirmwareVersionRevision);
        Assert.AreEqual(0, state.FanRpm);
        Assert.AreEqual(PumpMode.Performance, state.PumpMode);
        Assert.AreEqual(2792, state.PumpRpm);
        Assert.AreEqual(35.2f, state.LiquidTempCelsius);
        Assert.AreEqual(1940, state.GpuPumpRpm);
        Assert.AreEqual(25.0f, state.GpuLiquidTempCelsius);
    }

    [TestMethod]
    [DataRow("00", DeviceStatus.Success, true)]
    [DataRow("01", DeviceStatus.TempFail, false)]
    public void GetState_ReturnsDeviceStatus(string statusHex, DeviceStatus expectedStatus, bool expectedIsGpuUsingPump)
    {
        // Arrange
        var data = TestUtils.ParseHexString($"FF281007{statusHex}C6482D23000800E8030000000800E80300940702FF0000FFE80A000000000000000000000000000000000000FB18000000000000000000000000DF");
        var sut = new OneComputerDataReader();

        // Act
        var state = (OneComputerDeviceState)sut.GetState(data);

        // Assert
        Assert.AreEqual(expectedStatus, state.Status);
        Assert.AreEqual(1940, state.GpuPumpRpm);
        Assert.AreEqual(expectedIsGpuUsingPump, state.IsGpuUsingPump());
    }
}
