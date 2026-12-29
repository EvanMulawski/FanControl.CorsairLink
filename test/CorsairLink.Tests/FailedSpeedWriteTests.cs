using CorsairLink.Asetek;
using CorsairLink.Devices;
using CorsairLink.Devices.ICueLink;
using CorsairLink.FlexUsb;

namespace CorsairLink.Tests;

/// <summary>
/// A requested speed that could not be written must be written again on the next refresh.
/// </summary>
[TestClass]
public sealed class FailedSpeedWriteTests
{
    private const int RequestedPercent = 70;

    [TestMethod]
    [DataRow(1)]
    [DataRow(3)]
    public void CommanderPro_Should_RetrySpeeds_When_WriteFails(int failingWrite)
    {
        var writes = new WriteMonitor(x => x[1] == 0x23);
        var proxy = new FakeHidDeviceProxy(writes, (_, _) => { });
        var device = new CommanderProDevice(proxy, new TestGuardManager(), new FakeLogger());

        AssertRetried(device, channel: 0, writes, new IOException(), expectedValue: RequestedPercent, failingWrite);
    }

    [TestMethod]
    public void Coolit_Should_RetrySpeeds_When_WriteFails()
    {
        var writes = new WriteMonitor(x => x[3] == 0x06 && x[4] == 0x13);
        var proxy = new FakeHidDeviceProxy(writes, (_, response) => response[3] = 0x40 /* H100i GT */);
        var device = new CoolitDevice(proxy, new TestGuardManager(), new FakeLogger());

        AssertRetried(device, channel: 0, writes, new IOException(), CoolitDevice.CreateFanPowerValue(RequestedPercent));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CommanderCore_Should_RetrySpeeds_When_WriteFails(bool isTimeout)
    {
        var writes = new WriteMonitor(x => x[2] == 0x06 && x[3] == 0xfc);
        var device = new CommanderCoreDevice(
            new FakeHidDeviceProxy(writes, CreateCommanderCoreResponder()),
            new TestGuardManager(),
            new CommanderCoreDeviceOptions(),
            new FakeLogger());

        AssertRetried(device, channel: 0, writes, CreateException(isTimeout), RequestedPercent);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ICueLinkHub_Should_RetrySpeeds_When_WriteFails(bool isTimeout)
    {
        var writes = new WriteMonitor(x => x[3] == 0x06 && x[4] == 0x01);
        var device = new ICueLinkHubDevice(
            new FakeHidDeviceProxy(writes, CreateLinkHubResponder()),
            new TestGuardManager(),
            new ICueLinkHubDeviceOptions(),
            new FakeLogger());

        AssertRetried(device, channel: 1, writes, CreateException(isTimeout), RequestedPercent);
    }

    [TestMethod]
    public void HidPsu_Should_RetrySpeed_When_SpeedWriteFails()
    {
        var writes = new WriteMonitor(x => x[1] == 0x02 && x[2] == 0x3b);

        AssertRetried(CreateHidPsu(writes), channel: 0, writes, new IOException(), RequestedPercent);
    }

    [TestMethod]
    public void HidPsu_Should_RetryFanControlMode_When_ModeWriteFails()
    {
        var writes = new WriteMonitor(x => x[1] == 0x02 && x[2] == 0xf0);

        AssertRetried(CreateHidPsu(writes), channel: 0, writes, new IOException(), expectedValue: 0x01 /* manual */);
    }

    [TestMethod]
    public void FlexUsbPsu_Should_RetrySpeed_When_SpeedWriteFails()
    {
        var writes = new WriteMonitor(x => x[0] == (byte)CommandCode.FAN_COMMAND_1);

        AssertRetried(CreateFlexUsbPsu(writes), channel: 0, writes, new IOException(), RequestedPercent);
    }

    [TestMethod]
    public void FlexUsbPsu_Should_RetryFanControlMode_When_ModeWriteFails()
    {
        var writes = new WriteMonitor(x => x[0] == (byte)CommandCode.FAN_INDEX);

        AssertRetried(CreateFlexUsbPsu(writes), channel: 0, writes, new IOException(), expectedValue: 0x01 /* manual */);
    }

    [TestMethod]
    public void HydroAsetek_Should_RetryPumpSpeed_When_WriteFails()
    {
        var writes = new WriteMonitor(x => x[0] == HydroAsetekDevice.Commands.SetPumpPower);
        var proxy = new FakeAsetekDeviceProxy(writes, commandIndex: 11);
        var device = new HydroAsetekDevice(proxy, new TestGuardManager(), new FakeLogger());

        AssertRetried(device, channel: -1, writes, new IOException(), RequestedPercent);
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public void HydroAsetekPro_Should_RetrySpeeds_When_WriteFails(int failingWrite)
    {
        var writes = new WriteMonitor(x => x[0] == HydroAsetekProDevice.Commands.SetPumpPower || x[0] == HydroAsetekProDevice.Commands.SetFanPower);
        var proxy = new FakeAsetekDeviceProxy(writes, commandIndex: 0);
        var options = new HydroAsetekProDeviceOptions { FanChannelCount = 2 };
        var device = new HydroAsetekProDevice(proxy, new TestGuardManager(), options, new FakeLogger());

        AssertRetried(device, channel: 0, writes, new IOException(), RequestedPercent, failingWrite);
    }

    private static void AssertRetried(IDevice device, int channel, WriteMonitor writes, Exception exception, byte expectedValue, int failingWrite = 1)
    {
        // Arrange
        Assert.IsTrue(device.Connect());
        device.SetChannelPower(channel, RequestedPercent);
        writes.FailOnWrite(failingWrite, exception);

        try
        {
            device.Refresh();
        }
        catch (Exception ex) when (ReferenceEquals(ex, exception))
        {
            // some devices handle a timeout themselves
        }

        Assert.IsTrue(writes.HasFailed);
        writes.Successful.Clear();

        // Act
        device.Refresh();

        // Assert
        Assert.IsTrue(writes.Successful.Any(x => x.Contains(expectedValue)), "The failed write was not retried.");

        writes.Successful.Clear();
        device.Refresh();
        Assert.IsEmpty(writes.Successful, "The write was repeated after it succeeded.");
    }

    private static Exception CreateException(bool isTimeout) => isTimeout ? new TimeoutException() : new IOException();

    private static HidPsuDevice CreateHidPsu(WriteMonitor writes)
    {
        var proxy = new FakeHidDeviceProxy(writes, (request, response) =>
        {
            response[1] = request[1];
            response[2] = request[2];
        });
        return new HidPsuDevice(proxy, new TestGuardManager(), new HidPsuDeviceOptions(), new FakeLogger());
    }

    private static FlexUsbPsuDevice CreateFlexUsbPsu(WriteMonitor writes)
    {
        return new FlexUsbPsuDevice(new FakeFlexUsbDeviceProxy(writes), new TestGuardManager(), new FlexUsbPsuDeviceOptions(), new FakeLogger());
    }

    private static Action<byte[], byte[]> CreateCommanderCoreResponder()
    {
        byte endpoint = 0;

        return (request, response) =>
        {
            if (request[2] == 0x0d)
            {
                endpoint = request[4];
            }

            // [4,5] = data type, [6] = sensor count
            switch (endpoint)
            {
                case 0x1a: // connected speeds
                    response[4] = 0x09;
                    response[6] = 1;
                    break;
                case 0x17: // speeds
                    response[4] = 0x06;
                    break;
                case 0x21: // temperatures
                    response[4] = 0x10;
                    break;
            }
        };
    }

    private static Action<byte[], byte[]> CreateLinkHubResponder()
    {
        byte endpoint = 0;

        return (request, response) =>
        {
            if (request[3] == 0x0d)
            {
                endpoint = request[5];
            }

            // [5,6] = data type, [7,] = data
            switch (endpoint)
            {
                case 0x36: // sub devices
                    response[5] = 0x21;
                    response[7] = 1; // last channel
                    response[10] = (byte)LinkDeviceModel.FanRxSeries;
                    response[15] = 1; // device id length
                    response[16] = (byte)'A';
                    break;
                case 0x17: // speeds
                    response[5] = 0x25;
                    break;
                case 0x21: // temperatures
                    response[5] = 0x10;
                    break;
            }
        };
    }

    private sealed class WriteMonitor
    {
        private readonly Func<byte[], bool> _isMonitored;
        private int _writesUntilFailure;
        private Exception? _exception;

        public WriteMonitor(Func<byte[], bool> isMonitored)
        {
            _isMonitored = isMonitored;
        }

        public bool HasFailed { get; private set; }
        public List<byte[]> Successful { get; } = [];

        public void FailOnWrite(int writeNumber, Exception exception)
        {
            _writesUntilFailure = writeNumber;
            _exception = exception;
        }

        public void OnWrite(byte[] buffer)
        {
            if (!_isMonitored(buffer))
            {
                return;
            }

            if (_exception is not null && --_writesUntilFailure == 0)
            {
                var exception = _exception;
                _exception = null;
                HasFailed = true;
                throw exception;
            }

            Successful.Add([.. buffer]);
        }
    }

    private sealed class FakeHidDeviceProxy : IHidDeviceProxy
    {
        private readonly WriteMonitor _writes;
        private readonly Action<byte[], byte[]> _respond;
        private byte[] _lastRequest = [];

        public FakeHidDeviceProxy(WriteMonitor writes, Action<byte[], byte[]> respond)
        {
            _writes = writes;
            _respond = respond;
        }

        public void Write(byte[] buffer)
        {
            _writes.OnWrite(buffer);
            _lastRequest = [.. buffer];
        }

        public void Read(byte[] buffer)
        {
            Array.Clear(buffer, 0, buffer.Length);
            _respond(_lastRequest, buffer);
        }

        public (bool Opened, Exception? Exception) Open() => (true, default);

        public HidDeviceInfo GetDeviceInfo() => new("test", 0, 0, "Test", "1234567890");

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

    private sealed class FakeAsetekDeviceProxy : IAsetekDeviceProxy
    {
        private readonly WriteMonitor _writes;
        private readonly int _commandIndex;

        public FakeAsetekDeviceProxy(WriteMonitor writes, int commandIndex)
        {
            _writes = writes;
            _commandIndex = commandIndex;
        }

        public byte[] WriteAndRead(byte[] buffer)
        {
            _writes.OnWrite(buffer);

            var response = new byte[32];
            response[_commandIndex] = buffer[0];
            return response;
        }

        public (bool Opened, Exception? Exception) Open() => (true, default);

        public AsetekDeviceInfo GetDeviceInfo() => new("test", 0, 0x0c02, "Test", "1234567890");

        public void Close()
        {
        }
    }

    private sealed class FakeFlexUsbDeviceProxy : IFlexUsbDeviceProxy
    {
        private readonly WriteMonitor _writes;
        private readonly Dictionary<CommandCode, byte[]> _registers = [];

        public FakeFlexUsbDeviceProxy(WriteMonitor writes)
        {
            _writes = writes;
        }

        public void Write(CommandCode command, byte[] buffer)
        {
            _writes.OnWrite([(byte)command, .. buffer]);
            _registers[command] = [.. buffer];
        }

        public byte[] Read(CommandCode command, int length)
            => _registers.TryGetValue(command, out var value) ? value : new byte[length];

        public (bool Opened, Exception? Exception) Open() => (true, default);

        public FlexUsbDeviceInfo GetDeviceInfo() => new("test", 0, 0, "Test", "1234567890");

        public void Close()
        {
        }
    }
}
