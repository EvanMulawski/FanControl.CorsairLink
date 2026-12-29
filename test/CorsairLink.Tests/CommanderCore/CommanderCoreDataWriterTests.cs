using CorsairLink.Devices.CommanderCore;

namespace CorsairLink.Tests.CommanderCore;

[TestClass]
public sealed class CommanderCoreDataWriterTests
{
    [TestMethod]
    public void CreateSoftwareSpeedFixedPercentData_ReturnsSingleZeroByte_WhenChannelSpeedsEmpty()
    {
        // Arrange
        var channelSpeeds = new Dictionary<int, byte>
        {

        };

        // Act
        var data = CommanderCoreDataWriter.CreateSoftwareSpeedFixedPercentData(channelSpeeds);

        // Assert
        Assert.AreEqual("00", data.ToHexString());
    }

    [TestMethod]
    public void CreateSoftwareSpeedFixedPercentData_ReturnsExpectedBytes_WhenChannelSpeedsNotEmpty()
    {
        // Arrange
        var channelSpeeds = new Dictionary<int, byte>
        {
            { 0, 0x32 },
            { 1, 0x64 },
        };

        // Act
        var data = CommanderCoreDataWriter.CreateSoftwareSpeedFixedPercentData(channelSpeeds);

        // Assert
        Assert.AreEqual("020000320001006400", data.ToHexString());
    }

    [TestMethod]
    public void CreateCommandPacket_ReturnsExpectedBytes()
    {
        // Arrange
        var bufferSize = 64;
        byte[] command = [0xEE, 0xFF];
        byte[] data = [0x01, 0x02, 0x03, 0x04, 0x05, 0x06];

        // Act
        var packet = CommanderCoreDataWriter.CreateCommandPacket(bufferSize, command, data);
        var packetCommand = packet.AsSpan(2, command.Length).ToArray();
        var packetData = packet.AsSpan(2 + command.Length, data.Length).ToArray();

        // Assert
        Assert.AreEqual(bufferSize, packet.Length);
        Assert.AreEqual(0x00, packet[0]);
        Assert.AreEqual(0x08, packet[1]);
        CollectionAssert.AreEqual(command, packetCommand);
        CollectionAssert.AreEqual(data, packetData);
    }
}
