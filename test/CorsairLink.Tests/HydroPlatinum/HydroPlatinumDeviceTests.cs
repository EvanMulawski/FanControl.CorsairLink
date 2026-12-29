using CorsairLink.Devices;

namespace CorsairLink.Tests.HydroPlatinum;

[TestClass]
public sealed class HydroPlatinumDeviceTests
{
    private const string ThreeFanStatePacket = "FFE81120008C39BF1913039EE803333802039EE80333360202FF0000FF800A01000000000000039E0000334A0200000000000000000000000000000000000056";

    // a three-fan refresh writes the state command and then two cooling commands
    [TestMethod]
    [DataRow(2)]
    [DataRow(3)]
    public void Refresh_Should_Throw_When_CoolingWriteFails(int failingWrite)
    {
        // Arrange
        var proxy = new FaultyDeviceProxy(TestUtils.ParseHexString(ThreeFanStatePacket));
        var device = CreateConnectedDevice(proxy);
        proxy.FailOnWrite(failingWrite);

        // Act
        var exception = Assert.ThrowsExactly<CorsairLinkDeviceException>(() => device.Refresh());

        // Assert
        Assert.AreEqual("Write failure.", exception.Message);
        Assert.AreSame(proxy.WriteException, exception.InnerException);
    }

    [TestMethod]
    public void Refresh_Should_ThrowWithoutReading_When_StateWriteFails()
    {
        // Arrange
        var proxy = new FaultyDeviceProxy(TestUtils.ParseHexString(ThreeFanStatePacket));
        var device = CreateConnectedDevice(proxy);
        var readCountBeforeRefresh = proxy.ReadCount;
        proxy.FailOnWrite(1);

        // Act
        var exception = Assert.ThrowsExactly<CorsairLinkDeviceException>(() => device.Refresh());

        // Assert
        Assert.AreEqual("Write failure.", exception.Message);
        Assert.AreSame(proxy.WriteException, exception.InnerException);
        Assert.AreEqual(readCountBeforeRefresh, proxy.ReadCount);
    }

    [TestMethod]
    public void Refresh_Should_ThrowReadFailure_When_StateReadFails()
    {
        // Arrange
        var proxy = new FaultyDeviceProxy(TestUtils.ParseHexString(ThreeFanStatePacket));
        var device = CreateConnectedDevice(proxy);
        proxy.FailOnNextRead();

        // Act
        var exception = Assert.ThrowsExactly<CorsairLinkDeviceException>(() => device.Refresh());

        // Assert
        Assert.AreEqual("Read failure.", exception.Message);
        Assert.AreSame(proxy.ReadException, exception.InnerException);
    }

    [TestMethod]
    public void Refresh_Should_Succeed_When_WritesRecover()
    {
        // Arrange
        var proxy = new FaultyDeviceProxy(TestUtils.ParseHexString(ThreeFanStatePacket));
        var device = CreateConnectedDevice(proxy);
        proxy.FailOnWrite(2);
        _ = Assert.ThrowsExactly<CorsairLinkDeviceException>(() => device.Refresh());
        var writeCountBeforeRefresh = proxy.WriteCount;

        // Act
        device.Refresh();

        // Assert
        Assert.AreEqual(writeCountBeforeRefresh + 3, proxy.WriteCount);
    }

    private static HydroPlatinumDevice CreateConnectedDevice(IHidDeviceProxy proxy)
    {
        var options = new HydroPlatinumDeviceOptions { FanChannelCount = 3 };
        var device = new HydroPlatinumDevice(proxy, new TestGuardManager(), options, new FakeLogger());
        Assert.IsTrue(device.Connect());
        return device;
    }

    private sealed class FaultyDeviceProxy : IHidDeviceProxy
    {
        private readonly byte[] _response;
        private int? _writesUntilFailure;
        private bool _failOnNextRead;

        public FaultyDeviceProxy(byte[] response)
        {
            _response = response;
        }

        public Exception WriteException { get; } = new IOException("Simulated write failure.");
        public Exception ReadException { get; } = new TimeoutException("Simulated read failure.");
        public int WriteCount { get; private set; }
        public int ReadCount { get; private set; }

        public void FailOnWrite(int writeNumber) => _writesUntilFailure = writeNumber;

        public void FailOnNextRead() => _failOnNextRead = true;

        public void Write(byte[] buffer)
        {
            WriteCount++;

            if (_writesUntilFailure is not null && --_writesUntilFailure == 0)
            {
                _writesUntilFailure = null;
                throw WriteException;
            }
        }

        public void Read(byte[] buffer)
        {
            ReadCount++;

            if (_failOnNextRead)
            {
                _failOnNextRead = false;
                throw ReadException;
            }

            // [0] is the report id
            _response.CopyTo(buffer, 1);
        }

        public (bool Opened, Exception? Exception) Open() => (true, default);

        public HidDeviceInfo GetDeviceInfo() => new("\\\\test", 0, 0, "Test", "1234567890");

        public void Close()
        {
        }

        public void ClearEnqueuedReports()
        {
        }

        public void GetFeature(byte[] buffer)
        {
        }

        public void OnReconnect(Action? reconnectAction)
        {
        }

        public void WriteDirect(byte[] buffer)
        {
        }
    }
}
