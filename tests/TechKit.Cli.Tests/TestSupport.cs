using TechKit.Core.Abstractions;
using TechKit.Core.Updates;

namespace TechKit.Cli.Tests;

internal sealed class FakeUpdateService : IUpdateService
{
    public List<SoftwareUpdate> Updates { get; } = [];

    public Exception? CheckException { get; set; }

    public int CheckCalls { get; private set; }

    public int UpgradeAllCalls { get; private set; }

    public List<string> UpgradedPackages { get; } = [];

    public ProcessResult UpgradeAllResult { get; set; } = new(0, "ok", string.Empty);

    public ProcessResult UpgradePackageResult { get; set; } = new(0, "ok", string.Empty);

    public Task<IReadOnlyList<SoftwareUpdate>> CheckUpdatesAsync(CancellationToken cancellationToken = default)
    {
        CheckCalls++;
        if (CheckException is not null)
        {
            throw CheckException;
        }

        return Task.FromResult<IReadOnlyList<SoftwareUpdate>>([.. Updates]);
    }

    public Task<ProcessResult> UpgradeAllAsync(CancellationToken cancellationToken = default)
    {
        UpgradeAllCalls++;
        return Task.FromResult(UpgradeAllResult);
    }

    public Task<ProcessResult> UpgradePackageAsync(
        string packageId,
        CancellationToken cancellationToken = default)
    {
        UpgradedPackages.Add(packageId);
        return Task.FromResult(UpgradePackageResult);
    }
}
