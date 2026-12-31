namespace CorsairLink.Devices.ICueLink;

public sealed class KnownLinkDevice
{
    public KnownLinkDevice(LinkDeviceModel model, byte variant, string name, LinkDeviceFlags flags = LinkDeviceFlags.None, int ledChannels = 0)
    {
        Model = model;
        Variant = variant;
        Name = name;
        Flags = flags;
        LedChannels = ledChannels;
    }

    public LinkDeviceModel Model { get; }
    public byte Variant { get; }
    public string Name { get; }
    public LinkDeviceFlags Flags { get; }
    public int LedChannels { get; }

    public bool IsPump =>
        Model == LinkDeviceModel.LiquidCoolerHSeries ||
        Model == LinkDeviceModel.LiquidCoolerTitanSeries ||
        Model == LinkDeviceModel.PumpXd5Series ||
        Model == LinkDeviceModel.PumpXd6Series ||
        (Model == LinkDeviceModel.LiquidCoolerTitan2Series && Variant == 0x01);
}

public enum LinkDeviceModel : byte
{
    FanQxSeries = 0x01,
    FanLxSeries = 0x02,
    FanRxMaxRgbSeries = 0x03,
    FanRxMaxSeries = 0x04,
    LiquidCoolerHSeries = 0x07,
    WaterBlockXc7Series = 0x09,
    WaterBlockXg3Series = 0x0a,
    PsuHxiShiftSeries = 0x0b,
    PumpXd5Series = 0x0c,
    FanRxRgbSeries = 0x0f,
    CapSwapModuleVrmFan = 0x10,
    LiquidCoolerTitanSeries = 0x11,
    FanRxSeries = 0x13,
    PumpXd6Series = 0x19,
    LiquidCoolerTitan2Series = 0x1a,
    CommanderDuoSeries = 0x1b,
}

[Flags]
public enum LinkDeviceFlags
{
    None = 0,
    ReportsTemperature = 1,
    ReportsSpeed = 2,
    ControlsSpeed = 4,
    All = ReportsTemperature | ReportsSpeed | ControlsSpeed,
}
