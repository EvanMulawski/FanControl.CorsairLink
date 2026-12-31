# CorsairLink plugin for Fan Control

The unofficial CorsairLink plugin for [Fan Control](https://github.com/Rem0o/FanControl.Releases).

[![Support](https://img.shields.io/badge/Support-Venmo-blue?style=for-the-badge&logo=venmo&color=3D95CE)](https://www.venmo.com/u/EvanMulawski)
[![Support](https://img.shields.io/badge/Support-Buy_Me_A_Coffee-yellow?style=for-the-badge&logo=buy%20me%20a%20coffee&color=FFDD00)](https://www.buymeacoffee.com/evanmulawski)

> [!IMPORTANT]
> This project is under active development, with frequent Beta releases that address issues and incorporate user feedback. These releases may include device-specific fixes and enhancements. Review the [release notes for each version](https://github.com/EvanMulawski/FanControl.CorsairLink/releases) before selecting one to use and regularly check back for updates.

## Device Support

| Device                         | PID        | Implementation | Status                            | Read Fan/Pump RPM                 | Set Fan/Pump Power                | Read Temp Sensor                  |
| ------------------------------ | ---------- | -------------- | --------------------------------- | --------------------------------- | --------------------------------- | --------------------------------- |
| iCUE LINK Hub                  | `0c3f`     | ICueLink       | Full Support <sup>1</sup>         | [See devices](#icue-link-support) | [See devices](#icue-link-support) | [See devices](#icue-link-support) |
| Commander PRO                  | `0c10`     | CommanderPro   | Full Support <sup>1</sup>         | ✅                                | ✅                                | ✅                                |
| Commander PRO (Obsidian 1000D) | `1d00`     | CommanderPro   | Full Support <sup>1</sup>         | ✅                                | ✅                                | ✅                                |
| Commander CORE XT              | `0c2a`     | CommanderCore  | Full Support <sup>1,2</sup>       | ✅                                | ✅                                | ✅                                |
| Commander CORE                 | `0c1c`     | CommanderCore  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>10</sup>                  | ✅                                |
| Commander CORE (2022)          | `0c32`     | CommanderCore  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>10</sup>                  | ✅                                |
| Commander DUO (ARGB Mode)      | `0c56`     | CommanderCore  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>10</sup>                  | ✅                                |
| Commander Mini                 | `0c04(3d)` | Coolit         | Full Support <sup>1</sup>         | ✅                                | ✅                                | ✅                                |
| Hydro H60i Elite               | `0c34`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H60i Pro XT              | `0c29`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H60i Pro XT              | `0c30`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H100i Elite (Black)      | `0c35`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H100i Elite (White)      | `0c40`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H100i Platinum           | `0c18`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H100i Platinum SE        | `0c19`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H100i Pro XT             | `0c20`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H100i Pro XT             | `0c2d`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H115i Elite              | `0c36`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H115i Platinum           | `0c17`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H115i Pro XT             | `0c21`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H115i Pro XT             | `0c2e`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H150i Elite (Black)      | `0c37`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H150i Elite (White)      | `0c41`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H150i Pro XT             | `0c22`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| Hydro H150i Pro XT             | `0c2f`     | HydroPlatinum  | Full Support <sup>1,2</sup>       | ✅                                | ✅ <sup>4</sup>                   | ✅ <sup>5</sup>                   |
| One                            | `0c14`     | HydroPlatinum  | Partial Support <sup>1,2,11</sup> | ✅                                | ⚠️ <sup>4,11</sup>                | ✅ <sup>5</sup>                   |
| Hydro H80i                     | `0c04(3b)` | Coolit         | Full Support <sup>1</sup>         | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H100i                    | `0c04(3c)` | Coolit         | Full Support <sup>1</sup>         | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H100i GT                 | `0c04(40)` | Coolit         | Full Support <sup>1</sup>         | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H110i                    | `0c04(42)` | Coolit         | Full Support <sup>1</sup>         | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H110i GT                 | `0c04(41)` | Coolit         | Full Support <sup>1</sup>         | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H80i GT                  | `0c02`     | HydroAsetek    | Full Support <sup>1,8</sup>       | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H80i GT V2               | `0c08`     | HydroAsetek    | Full Support <sup>1,8</sup>       | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H80i Pro                 | `0c16`     | HydroAsetekPro | Full Support <sup>1,8,9</sup>     | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H100i GT V2              | `0c09`     | HydroAsetek    | Full Support <sup>1,8</sup>       | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H100i GTX                | `0c03`     | HydroAsetek    | Full Support <sup>1,8</sup>       | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H100i Pro                | `0c15`     | HydroAsetekPro | Full Support <sup>1,8,9</sup>     | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H110i GT V2              | `0c0a`     | HydroAsetek    | Full Support <sup>1,8</sup>       | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H110i GTX                | `0c07`     | HydroAsetek    | Full Support <sup>1,8</sup>       | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H115i Pro                | `0c13`     | HydroAsetekPro | Full Support <sup>1,8,9</sup>     | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| Hydro H150i Pro                | `0c12`     | HydroAsetekPro | Full Support <sup>1,8,9</sup>     | ✅                                | ✅                                | ✅ <sup>5</sup>                   |
| XC7 LCD Water Block            | `0c42`     | HidCooling     | Full Support                      | n/a                               | n/a                               | ✅ <sup>5</sup>                   |
| HX550i                         | `1c03`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX650i                         | `1c04`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX750i                         | `1c05`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX850i                         | `1c06`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX1000i                        | `1c07`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX1200i                        | `1c08`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX1200i (2023)                 | `1c23`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX1200i (2025)                 | `1c27`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX1000i (2021)                 | `1c1e`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| HX1500i (2021)                 | `1c1f`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| RM550i                         | `1c09`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| RM650i                         | `1c0a`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| RM750i                         | `1c0b`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| RM850i                         | `1c0c`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| RM1000i                        | `1c0d`     | HidPsu         | Full Support <sup>7</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| AX850i                         | `1c0e`     | FlexUsbPsu     | Full Support <sup>8</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| AX1000i                        | `1c0f`     | FlexUsbPsu     | Full Support <sup>8</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| AX1300i                        | `1c10`     | FlexUsbPsu     | Full Support <sup>8</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| AX1500i                        | `1c02`     | FlexUsbPsu     | Full Support <sup>8</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| AX1600i                        | `1c11`     | FlexUsbPsu     | Full Support <sup>8</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| AX760i/AX860i/AX1200i          | `1c00`     | FlexUsbPsu     | Full Support <sup>8</sup>         | ✅                                | ✅ <sup>6</sup>                   | ✅                                |
| Cooling Node                   | `0c04(38)` | -              | Support Upon Request              |                                   |                                   |                                   |
| Hydro H80                      | `0c04(37)` | -              | Support Upon Request              |                                   |                                   |                                   |
| Hydro H100                     | `0c04(3a)` | -              | Support Upon Request              |                                   |                                   |                                   |

1. Software mode only. Device lighting will be software-based.

2. The automatic sensor pairing, start/stop detection, and/or Assisted Setup features in Fan Control may not function for some or all fans/pumps on this device.

3. Support is currently experimental and only available in a pre-release (see [Releases](https://github.com/EvanMulawski/FanControl.CorsairLink/releases)). Please provide your feedback in issues and discussions.

4. Variable pump speed using the device's Quiet, Balanced, and Performance presets based on the control's percent value:

   | Control % | Pump Mode   |
   | --------- | ----------- |
   | 0-33%     | Quiet       |
   | 34-67%    | Balanced    |
   | 68-100%   | Performance |

5. Reads the liquid temperature.

6. For versions prior to v1.8.0, when the fan power is set to 0%, control of the fan will be returned to the PSU allowing zero-RPM operation. When the fan power is set to 1% or higher, control of the fan will be returned to Fan Control. The minimum duty depends on the model:

   | PSU Model | Min. Duty |
   | --------- | --------- |
   | HXi/RMi   | 30%       |
   | AXi       | 15%       |

   For v1.8.0 and above, the minimum duty is replaced with a user-customizable zero-RPM duty threshold. When the fan power drops below the threshold, control of the fan will be returned to the PSU allowing zero-RPM operation. When the fan power is at or above the threshold, control of the fan will be returned to Fan Control. The default threshold duties are unchanged from the minimum duties used in previous versions (see table above). The threshold may instead be customized by setting the `FANCONTROL_CORSAIRLINK_PSU_ZERO_RPM_DUTY` [environment variable](#configuration) to the desired threshold percentage and restarting Fan Control. Additionally, disabling the control in Fan Control will signal the PSU to enter automatic/zero-RPM mode.

7. The LibreHardwareMonitor "PSU (Corsair)" sensor source must be disabled in Fan Control's Sensor Settings.

8. Requires driver installation and Windows 10/11 64-bit OS. See [instructions](#siusbxpress-driver).

9. The default safety profile stored on the device may be overridden by setting the `FANCONTROL_CORSAIRLINK_HYDRO_ASETEK_PRO_SAFETY_PROFILE_OVERRIDE_ENABLED` [environment variable](#configuration) to `1` and restarting Fan Control. This will write a new safety profile to the device:

   |            | Temp | Fan Duty |
   | ---------- | ---- | -------- |
   | Activate   | 58°C | 100%     |
   | Deactivate | 57°C | -        |

10. As of v1.4.3, the minimum pump power is 50% (regardless of the requested power in Fan Control) to prevent a "pump failure" state and noise/resonance that may occur due to low pump RPM. Additionally, the default pump power is 100%. As of v1.6.0, the default minimum pump power is 50% but users may override this by setting the `FANCONTROL_CORSAIRLINK_MIN_PUMP_DUTY` [environment variable](#configuration) to the desired minimum pump power.

11. Corsair One computers using the Hydro Platinum controller are supported. For liquid-cooled GPU models, GPU pump RPM and liquid temperature sensors are available, but GPU pump speed control is not yet supported. All supported models support CPU pump speed control.

### iCUE LINK Support

Support for the iCUE LINK Hub was added in v1.5.0. The following LINK devices are supported:

| Device                   | Model Code | Variant Code | Status       | Read Fan/Pump RPM | Set Fan/Pump Power | Read Temp Sensor |
| ------------------------ | ---------- | ------------ | ------------ | ----------------- | ------------------ | ---------------- |
| QX Fan                   | `01`       | `00`         | Full Support | ✅                | ✅                 | ✅               |
| LX Fan                   | `02`       | `00`         | Full Support | ✅                | ✅                 | n/a              |
| RX MAX RGB Fan           | `03`       | `00`         | Full Support | ✅                | ✅                 | n/a              |
| RX MAX Fan               | `04`       | `00`         | Full Support | ✅                | ✅                 | ✅               |
| H100i (Black)            | `07`       | `00`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| H115i (Black)            | `07`       | `01`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| H150i (Black)            | `07`       | `02`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| H170i (Black)            | `07`       | `03`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| H100i (White)            | `07`       | `04`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| H150i (White)            | `07`       | `05`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| XC7 (Stealth Gray)       | `09`       | `00`         | Full Support | n/a               | n/a                | ✅               |
| XC7 (White)              | `09`       | `01`         | Full Support | n/a               | n/a                | ✅               |
| XG3                      | `0a`       | `00`         | Full Support | ✅                | ✅                 | ✅               |
| HXi SHIFT PSU            | `0b`       | `00`-`02`    | Full Support | ✅                | ✅                 | ✅               |
| XD5 (Stealth Gray)       | `0c`       | `00`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| XD5 (White)              | `0c`       | `01`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| RX RGB Fan               | `0f`       | `00`         | Full Support | ✅                | ✅                 | n/a              |
| CapSwap Module - VRM Fan | `10`       | `00`         | Full Support | ✅                | ✅                 | n/a              |
| TITAN AIO                | `11`       | `00`-`05`    | Full Support | ✅                | ✅                 | ✅               |
| RX Fan                   | `13`       | `00`         | Full Support | ✅                | ✅                 | n/a              |
| XD6 (Stealth Gray)       | `19`       | `00`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| XD6 (White)              | `19`       | `01`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| TITAN II RX Unified Fans | `1a`       | `00`         | Full Support | ✅                | ✅                 | ✅               |
| TITAN II RX AIO          | `1a`       | `01`         | Full Support | ✅                | ✅ <sup>1</sup>    | ✅               |
| COMMANDER DUO            | `1b`       | `00`         | Full Support | ✅                | ✅                 | ✅               |

Don't see your device listed? Open an [issue](https://github.com/EvanMulawski/FanControl.CorsairLink/issues) and provide a USB packet capture.

1. The minimum pump power is 50% (regardless of the requested power in Fan Control). As a result, Fan Control's automatic control-sensor pairing may fail for these devices and the sensor must be paired manually. As of v1.6.0, the default minimum pump power is 50% but users may override this by setting the `FANCONTROL_CORSAIRLINK_MIN_PUMP_DUTY` [environment variable](#configuration) to the desired minimum pump power.

## Installation

> [!WARNING]
> This plugin will not function correctly if Corsair iCUE and the "Corsair Service" service is running. These programs should be stopped before running Fan Control. Running [incompatible programs](#compatibility) that attempt to communicate with these devices while Fan Control is running is not a supported scenario.

### Fan Control Version Compatibility

Fan Control is available as a .NET Framework build (`FanControl_*_net_4_8`) and a .NET build (`FanControl_*_net_10_0`, or `FanControl_*_net_8_0` for older versions). The plugin version must support the build you have installed.

| Plugin Version   | Fan Control .NET Framework 4.8 | Fan Control .NET 8              | Fan Control .NET 10              |
| ---------------- | ------------------------------ | ------------------------------- | -------------------------------- |
| v1.9.0 and above | ✅ V245+                       | ❌                              | ✅ V248+                         |
| v1.8.x           | ✅ V245+                       | ✅ V245 - V248                  | ❌                               |
| v1.7.x           | ✅                             | ✅                              | ❌                               |
| v1.6.x and below | ✅                             | ❌                              | ❌                               |

### Install v1.9.0 and Above

1. Download the ZIP file that matches your Fan Control build from a [release](https://github.com/EvanMulawski/FanControl.CorsairLink/releases):
   - .NET Framework 4.8: `FanControl.CorsairLink-*_net48.zip`
   - .NET 10: `FanControl.CorsairLink-*_net10_0.zip`
2. Unblock the downloaded ZIP file. (Right-click, Properties, check Unblock, OK)
3. In Fan Control, open **Settings** and, under **Plugins**, select **Install plugin...**.
4. Select the downloaded ZIP file.
5. Restart Fan Control.

The plugin may also be installed manually by exiting Fan Control, copying `FanControl.CorsairLink.dll` from the ZIP file to Fan Control's `Plugins` directory, and starting Fan Control.

### Install v1.8.x and Below

1. Download the ZIP file from a [release](https://github.com/EvanMulawski/FanControl.CorsairLink/releases).
2. Unblock the downloaded ZIP file. (Right-click, Properties, check Unblock, OK)
3. Exit Fan Control.
4. Copy `FanControl.CorsairLink.dll` from the ZIP file to Fan Control's `Plugins` directory. If the `Plugins` directory does not exist where the Fan Control program is located, create it. For v1.7.x to v1.8.x, the ZIP file contains two builds of the plugin:
   - .NET Framework 4.8: copy from the `net48` directory
   - .NET 8: copy from the `net8.0` directory
5. Start Fan Control.

### SiUsbXpress Driver

> [!TIP]
> The SiUsbXpress driver is only necessary if:
>
> - the Status of your device in the [Device Support](#device-support) matrix has the **8** footnote superscript, e.g. Full Support <sup>8</sup>
> - AND the driver has not been installed previously (by Corsair iCUE or manually)

> [!NOTE]
> The driver is only supported on:
>
> - Windows 10 64-bit
> - Windows 11 64-bit

To install the driver:

1. Ensure the plugin has been [installed](#installation).
2. Get the driver files:
   - v1.9.0 and above: download `Corsair-SiUsbXpress-Driver.zip` from a [release](https://github.com/EvanMulawski/FanControl.CorsairLink/releases), unblock it (right-click, Properties, check Unblock, OK), and extract it.
   - v1.8.x and below: use the `Corsair-SiUsbXpress-Driver` directory in the plugin ZIP file.
3. Exit Fan Control.
4. Copy `SiUSBXp.dll` from the driver files to Fan Control's `Plugins` directory.
5. Right-click the `CorsairSiUSBXp.inf` file in the driver files and select **Install**. (This is a signed driver shipped with Corsair iCUE.)
6. Start Fan Control.

## Configuration

This plugin reads the following Windows environment variables:

| Name                                                                      | Description                                                    | Values                                      |
| ------------------------------------------------------------------------- | -------------------------------------------------------------- | ------------------------------------------- |
| `FANCONTROL_CORSAIRLINK_DEBUG_LOGGING_ENABLED`                            | Enables debug logging to the `CorsairLink.log` file.           | `1` = enabled, `0` = disabled               |
| `FANCONTROL_CORSAIRLINK_LOG_FILE_DISABLED` <sup>3</sup>                   | Disables all logging to the `CorsairLink.log` file.            | `1` = disabled, `0` = enabled               |
| `FANCONTROL_CORSAIRLINK_DIRECT_LIGHTING_DEFAULT_BRIGHTNESS` <sup>1</sup>  | Sets the LED brightness on supported models.                   | percent, e.g. `50`                          |
| `FANCONTROL_CORSAIRLINK_DIRECT_LIGHTING_DEFAULT_RGB` <sup>1</sup>         | Sets the LED color on supported models.                        | RGB color in `R,G,B` format, e.g. `0,255,0` |
| `FANCONTROL_CORSAIRLINK_ERROR_NOTIFICATIONS_DISABLED`                     | Disables critical error notifications.                         | `1` = disabled, `0` = enabled               |
| `FANCONTROL_CORSAIRLINK_HYDRO_ASETEK_PRO_SAFETY_PROFILE_OVERRIDE_ENABLED` | Overrides the pump safety profile on Hydro Asetek Pro devices. | `1` = override, `0` = do not override       |
| `FANCONTROL_CORSAIRLINK_ICUELINK_LIGHTING` <sup>4</sup>                   | Enables the software "Watercolor" lighting effect on the iCUE LINK Hub so LEDs stay lit after the hub is switched to software-controlled mode. | `1` = enabled, `0` = disabled |
| `FANCONTROL_CORSAIRLINK_ICUELINK_LIGHTING_BRIGHTNESS` <sup>4</sup>        | Sets the LED brightness for the effect. Defaults to `100`.     | percent, e.g. `50`                          |
| `FANCONTROL_CORSAIRLINK_ICUELINK_LIGHTING_CYCLE_SECONDS` <sup>4</sup>     | Seconds for the effect to scroll one full color cycle. Defaults to `4`. | seconds, e.g. `6`                  |
| `FANCONTROL_CORSAIRLINK_MIN_PUMP_DUTY` <sup>2</sup>                       | Sets the minimum pump power on supported models.               | percent, e.g. `50`                          |
| `FANCONTROL_CORSAIRLINK_PSU_ZERO_RPM_DUTY` <sup>3</sup>                   | Sets the zero-RPM duty threshold for the PSU fan.              | percent, e.g. `20`                          |

1. Supported models: Hydro Platinum (v1.6.0+)
2. Supported models: iCUE LINK, Commander CORE (v1.6.0+)
3. Requires v1.8.0+
4. Supported models: iCUE LINK Hub. This recreates an animated effect in software (the hardware effect cannot persist once the hub is under software control); it only runs while Fan Control is running and cannot run alongside iCUE or other software that holds the hub's lighting. LED counts are taken from a per-model catalogue, so devices with a dynamic/variable LED count (e.g. a COMMANDER DUO with attached ARGB strips) are not lit; because color data is written as a single sequential buffer, enabling lighting on such a topology can also misalign colors for subsequent devices, so this effect should be disabled when a dynamic-LED device is present.

> [!TIP]
> To set these values, start Run or Command Prompt and run `rundll32 sysdm.cpl,EditEnvironmentVariables`. Alternatively, use the `setx` command.

> [!TIP]
> Fan Control must be restarted for changes to these environment variables to take effect.

## Interoperability

This plugin implements a standard global mutex (`Global\CorsairLinkReadWriteGuardMutex`) to synchronize device communication.

### Compatibility

| Application      | Compatibility                                                                                                                                            | Notes                                                      |
| ---------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------- |
| HWiNFO           | ✅ 5.34+                                                                                                                                                 |                                                            |
| SIV              | ✅ 5.17+                                                                                                                                                 |                                                            |
| SignalRGB        | ✅ Commander PRO/CORE/CORE XT: 2.2.29+, iCUE LINK: 2.3.13+, Hydro Platinum: 2.3.45+                                                                      | Commander PRO/CORE/CORE XT, Hydro Platinum, iCUE LINK only |
| OpenRGB          | ⚠️ 1.0+ (added in [f6723975](https://gitlab.com/CalcProgrammer1/OpenRGB/-/commit/f672397563cc8e1fd6d6e4c7a44a196ae42c11c7/pipelines?ref=master))         | Commander PRO/CORE/CORE XT, Hydro Platinum only            |
| Corsair iCUE     | ❌ Not compatible ([more info](https://forum.corsair.com/forums/topic/138062-corsair-link-doesnt-work-with-hwinfo64/?do=findComment&comment=824447))     |                                                            |
| Citrix Workspace | ❌ Not compatible ([more info](https://help.corsair.com/hc/en-us/articles/14242499752589-iCUE-Device-recognition-issue-with-Citrix-Workspace-installed)) |                                                            |

Note: Any third-party software that properly implements the standard mutex for your devices will likely be compatible.
