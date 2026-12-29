using CorsairLink.Devices.HydroPlatinum;

namespace CorsairLink.Tests.HydroPlatinum;

[TestClass]
public sealed class HydroPlatinumDataReaderTests
{
    [TestMethod]
    public void GetState_ReturnsExpectedState_WhenDeviceHasThreeFans()
    {
        // Arrange
        var data = TestUtils.ParseHexString("FFE81120008C39BF1913039EE803333802039EE80333360202FF0000FF800A01000000000000039E0000334A0200000000000000000000000000000000000056");
        var sut = new HydroPlatinumDataReader(fanCount: 3);

        // Act
        var state = sut.GetState(data);

        // Assert
        Assert.AreEqual(0xE8, state.SequenceNumber);
        Assert.AreEqual(DeviceStatus.Success, state.Status);
        Assert.AreEqual(1, state.FirmwareVersionMajor);
        Assert.AreEqual(1, state.FirmwareVersionMinor);
        Assert.AreEqual(32, state.FirmwareVersionRevision);
        Assert.AreEqual(3, state.FanRpm.Length);
        Assert.AreEqual(568, state.FanRpm[0]);
        Assert.AreEqual(566, state.FanRpm[1]);
        Assert.AreEqual(586, state.FanRpm[2]);
        Assert.AreEqual(PumpMode.Performance, state.PumpMode);
        Assert.AreEqual(2688, state.PumpRpm);
        Assert.AreEqual(25.7f, state.LiquidTempCelsius);
    }

    [TestMethod]
    public void GetState_ReturnsExpectedState_WhenDeviceHasTwoFans()
    {
        // Arrange
        var data = TestUtils.ParseHexString("FFE81120008C39BF1913039EE803333802039EE80333360202FF0000FF800A01000000000000039E000000000000000000000000000000000000000000000056");
        var sut = new HydroPlatinumDataReader(fanCount: 2);

        // Act
        var state = sut.GetState(data);

        // Assert
        Assert.AreEqual(0xE8, state.SequenceNumber);
        Assert.AreEqual(DeviceStatus.Success, state.Status);
        Assert.AreEqual(1, state.FirmwareVersionMajor);
        Assert.AreEqual(1, state.FirmwareVersionMinor);
        Assert.AreEqual(32, state.FirmwareVersionRevision);
        Assert.AreEqual(2, state.FanRpm.Length);
        Assert.AreEqual(568, state.FanRpm[0]);
        Assert.AreEqual(566, state.FanRpm[1]);
        Assert.AreEqual(PumpMode.Performance, state.PumpMode);
        Assert.AreEqual(2688, state.PumpRpm);
        Assert.AreEqual(25.7f, state.LiquidTempCelsius);
    }
}
