using CorsairLink.Devices.CommanderCore;

namespace CorsairLink.Tests.CommanderCore;

[TestClass]
public sealed class CommanderCoreDataReaderTests
{
    [TestMethod]
    public void GetFirmwareVersion_ReturnsHumanReadableVersionString()
    {
        // Arrange
        var data = TestUtils.ParseHexString("000200020BDD0000000100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");

        // Act
        var firmwareVersion = CommanderCoreDataReader.GetFirmwareVersion(data);

        // Assert
        Assert.AreEqual("2.11.221", firmwareVersion);
    }

    [TestMethod]
    public void GetSpeedSensors_ReturnsAllSpeedSensors()
    {
        // Arrange
        var connectedSpeedsData = TestUtils.ParseHexString("000800090007070707070701010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
        var speedsData = TestUtils.ParseHexString("000800060007940AD703BC03BB03C0030000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");

        // Act
        var sensors = CommanderCoreDataReader.GetSpeedSensors(connectedSpeedsData, speedsData);

        // Assert
        Assert.AreEqual(7, sensors.Count);
        Assert.AreEqual(5, sensors.ElementAt(5).Channel);
        Assert.IsFalse(sensors.ElementAt(5).IsConnected);
        Assert.AreEqual(default, sensors.ElementAt(5).Rpm);
        Assert.AreEqual(0, sensors.ElementAt(0).Channel);
        Assert.IsTrue(sensors.ElementAt(0).IsConnected);
        Assert.AreEqual(2708, sensors.ElementAt(0).Rpm);
    }

    [TestMethod]
    public void GetTemperatureSensors_ReturnsAllTemperatureSensors()
    {
        // Arrange
        var data = TestUtils.ParseHexString("000800100002000602010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");

        // Act
        var sensors = CommanderCoreDataReader.GetTemperatureSensors(data);

        // Assert
        Assert.AreEqual(2, sensors.Count);
        Assert.AreEqual(1, sensors.ElementAt(1).Channel);
        Assert.IsFalse(sensors.ElementAt(1).IsConnected);
        Assert.AreEqual(default, sensors.ElementAt(1).TempCelsius);
        Assert.AreEqual(0, sensors.ElementAt(0).Channel);
        Assert.IsTrue(sensors.ElementAt(0).IsConnected);
        Assert.AreEqual(51.8f, sensors.ElementAt(0).TempCelsius!.Value, 0.1f);
    }

    [TestMethod]
    public void GetSpeedSensors_ReturnsAllSpeedSensorsForCommanderDuoArgbMode()
    {
        // Arrange
        var connectedSpeedsData = TestUtils.ParseHexString("00080009000203030000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
        var speedsData = TestUtils.ParseHexString("00080006000264046704000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");

        // Act
        var sensors = CommanderCoreDataReader.GetSpeedSensors(connectedSpeedsData, speedsData);

        // Assert
        Assert.AreEqual(2, sensors.Count);
        Assert.AreEqual(0, sensors.ElementAt(0).Channel);
        Assert.IsTrue(sensors.ElementAt(0).IsConnected);
        Assert.AreEqual(1124, sensors.ElementAt(0).Rpm);
        Assert.AreEqual(1, sensors.ElementAt(1).Channel);
        Assert.IsTrue(sensors.ElementAt(1).IsConnected);
        Assert.AreEqual(1127, sensors.ElementAt(1).Rpm);
    }
}
