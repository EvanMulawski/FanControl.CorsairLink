using CorsairLink.Devices.HydroPlatinum;

namespace CorsairLink.Tests.HydroPlatinum
{
    [TestClass]
    public sealed class HydroPlatinumDataWriterTests
    {
        [TestMethod]
        [DataRow("FFE81120008C39BF1913039EE803333802039EE80333360202FF0000FF800A01000000000000039E0000334A0200000000000000000000000000000000000000", (byte)0x56)]
        [DataRow("3F88FF00FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF", (byte)0xE8)]
        public void CalculateChecksumByte_ShouldReturnExpectedChecksum(string packetString, byte expectedChecksum)
        {
            // Arrange
            var packet = TestUtils.ParseHexString(packetString);
            var sut = new HydroPlatinumDataWriter();

            // Act
            var result = sut.CalculateChecksumByte(packet);

            // Assert
            Assert.AreEqual(expectedChecksum, result);
        }

        [TestMethod]
        public void CreateCommandPacket_ShouldReturnExpectedPacket()
        {
            // Arrange
            byte command = 0xaa;
            byte sequenceNumber = 0x08;
            byte[] data = [0x01, 0x02, 0x03];
            var sut = new HydroPlatinumDataWriter();

            // Act
            var result = sut.CreateCommandPacket(0xaa, 0x08, data);
            var checksumByte = sut.CalculateChecksumByte(result);

            // Assert
            Assert.AreEqual(HydroPlatinumDataWriter.PAYLOAD_LENGTH, result[0]);
            Assert.AreEqual(command | sequenceNumber, result[1]);
            Assert.AreEqual(data[0], result[HydroPlatinumDataWriter.PAYLOAD_DATA_START_IDX]);
            Assert.AreEqual(data[1], result[HydroPlatinumDataWriter.PAYLOAD_DATA_START_IDX + 1]);
            Assert.AreEqual(data[2], result[HydroPlatinumDataWriter.PAYLOAD_DATA_START_IDX + 2]);
            Assert.AreEqual(checksumByte, result[HydroPlatinumDataWriter.PACKET_SIZE - 1]);
        }

        [TestMethod]
        public void CreateDefaultLightingColorData_ShouldReturnExpectedColorData()
        {
            // Arrange
            byte colorR = 64, colorG = 65, colorB = 66;
            var sut = new HydroPlatinumDataWriter();

            // Act
            var result = sut.CreateDefaultLightingColorData(colorR, colorG, colorB);

            // Assert
            for (int i = 0; i < result.Length; i++)
            {
                var c = i % 3;
                switch (c)
                {
                    case 0:
                        Assert.AreEqual(colorB, result[c]);
                        break;
                    case 1:
                        Assert.AreEqual(colorG, result[c]);
                        break;
                    case 2:
                        Assert.AreEqual(colorR, result[c]);
                        break;
                }
            }
        }
    }
}
