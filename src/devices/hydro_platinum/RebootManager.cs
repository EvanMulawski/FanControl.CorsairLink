namespace CorsairLink.Devices.HydroPlatinum;

public sealed class RebootManager
{
    private const int DEFAULT_MAX_CONSECUTIVE_REBOOT_FAILURES = 3;
    private const int DEFAULT_REBOOT_BACKOFF_MS = 300_000; // 5 minutes

    private readonly int _maxReadFailuresBeforeReboot;
    private readonly int _maxConsecutiveRebootFailures;
    private readonly int _rebootBackoffMs;

    private int _readFailureCount;
    private int _consecutiveRebootFailures;
    private bool _canFire = true;
    private DateTime _backoffUntilUtc = DateTime.MinValue;

    public event EventHandler? RebootRequired;
    public event EventHandler? RebootSuccessful;

    public RebootManager(
        int maxReadFailuresBeforeReboot,
        int maxConsecutiveRebootFailures = DEFAULT_MAX_CONSECUTIVE_REBOOT_FAILURES,
        int rebootBackoffMs = DEFAULT_REBOOT_BACKOFF_MS)
    {
        _maxReadFailuresBeforeReboot = maxReadFailuresBeforeReboot;
        _maxConsecutiveRebootFailures = maxConsecutiveRebootFailures;
        _rebootBackoffMs = rebootBackoffMs;
    }

    // True once too many reboots have failed in a row and we're waiting out the
    // backoff window before trying again. Prevents hammering an unresponsive
    // device (e.g. one that hasn't come back from sleep yet).
    public bool IsInBackoff =>
        _consecutiveRebootFailures >= _maxConsecutiveRebootFailures && DateTime.UtcNow < _backoffUntilUtc;

    public void NotifyReadFailure()
    {
        ++_readFailureCount;

        if (!_canFire || _readFailureCount < _maxReadFailuresBeforeReboot)
        {
            return;
        }

        if (IsInBackoff)
        {
            // Suppress the reboot and re-batch failures so we only re-evaluate
            // once another full window of read failures has elapsed.
            _readFailureCount = 0;
            return;
        }

        TriggerReboot();
    }

    public void NotifyReadSuccess()
    {
        _readFailureCount = 0;
        _consecutiveRebootFailures = 0;
        _canFire = true;
    }

    public void NotifyRebootFailure()
    {
        // Require a fresh batch of read failures before the next reboot attempt
        // (instead of firing on every single failure), and stop retrying once
        // too many reboots have failed in a row.
        _readFailureCount = 0;
        _canFire = true;

        if (++_consecutiveRebootFailures >= _maxConsecutiveRebootFailures)
        {
            _backoffUntilUtc = DateTime.UtcNow.AddMilliseconds(_rebootBackoffMs);
        }
    }

    public void NotifyRebootSuccess()
    {
        _consecutiveRebootFailures = 0;
        _backoffUntilUtc = DateTime.MinValue;
        RebootSuccessful?.Invoke(this, EventArgs.Empty);
    }

    internal void TriggerReboot()
    {
        _canFire = false;
        RebootRequired?.Invoke(this, EventArgs.Empty);
    }
}
