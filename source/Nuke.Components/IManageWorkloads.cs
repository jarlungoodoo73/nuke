// Copyright 2023 Maintainers of NUKE.
// Distributed under the MIT License.
// https://github.com/nuke-build/nuke/blob/master/LICENSE

using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Nuke.Common;
using Nuke.Common.Tooling;
using Nuke.Common.Tools.DotNet;
using static Nuke.Common.Tools.DotNet.DotNetTasks;

namespace Nuke.Components;

/// <summary>
/// Provides targets for managing .NET SDK workloads including restore, install, update, and repair operations.
/// </summary>
[PublicAPI]
public interface IManageWorkloads : IHazSolution, INukeBuild
{
    /// <summary>
    /// Restores workloads required by the project or solution.
    /// Analyzes the project to determine which workloads are needed and installs any that are missing.
    /// </summary>
    Target RestoreWorkloads => _ => _
        .Executes(() =>
        {
            DotNetWorkloadRestore(_ => _
                .Apply(RestoreWorkloadsSettingsBase)
                .Apply(RestoreWorkloadsSettings));
        });

    /// <summary>
    /// Installs specific workloads by their IDs.
    /// </summary>
    Target InstallWorkloads => _ => _
        .Executes(() =>
        {
            DotNetWorkloadInstall(_ => _
                .Apply(InstallWorkloadsSettingsBase)
                .Apply(InstallWorkloadsSettings));
        });

    /// <summary>
    /// Updates all installed workloads to the newest available versions.
    /// </summary>
    Target UpdateWorkloads => _ => _
        .Executes(() =>
        {
            DotNetWorkloadUpdate(_ => _
                .Apply(UpdateWorkloadsSettingsBase)
                .Apply(UpdateWorkloadsSettings));
        });

    /// <summary>
    /// Repairs all installed workloads by reinstalling them.
    /// Useful when workload packs are in an inconsistent state.
    /// </summary>
    Target RepairWorkloads => _ => _
        .Executes(() =>
        {
            DotNetWorkloadRepair(_ => _
                .Apply(RepairWorkloadsSettingsBase)
                .Apply(RepairWorkloadsSettings));
        });

    sealed Configure<DotNetWorkloadRestoreSettings> RestoreWorkloadsSettingsBase => _ => _
        .SetProject(Solution)
        .When(x => !string.IsNullOrEmpty(WorkloadConfigFile), _ => _
            .SetConfigFile(WorkloadConfigFile))
        .SetIgnoreFailedSources(WorkloadIgnoreFailedSources)
        .SetIncludePreviews(WorkloadIncludePreviews)
        .SetSkipManifestUpdate(WorkloadSkipManifestUpdate)
        .When(x => !string.IsNullOrEmpty(WorkloadSource), _ => _
            .SetSource(WorkloadSource));

    sealed Configure<DotNetWorkloadInstallSettings> InstallWorkloadsSettingsBase => _ => _
        .SetWorkloadId(WorkloadIds)
        .When(x => !string.IsNullOrEmpty(WorkloadConfigFile), _ => _
            .SetConfigFile(WorkloadConfigFile))
        .SetIgnoreFailedSources(WorkloadIgnoreFailedSources)
        .SetIncludePreviews(WorkloadIncludePreviews)
        .SetSkipManifestUpdate(WorkloadSkipManifestUpdate)
        .When(x => !string.IsNullOrEmpty(WorkloadSource), _ => _
            .SetSource(WorkloadSource));

    sealed Configure<DotNetWorkloadUpdateSettings> UpdateWorkloadsSettingsBase => _ => _
        .When(x => !string.IsNullOrEmpty(WorkloadConfigFile), _ => _
            .SetConfigFile(WorkloadConfigFile))
        .SetIgnoreFailedSources(WorkloadIgnoreFailedSources)
        .SetIncludePreviews(WorkloadIncludePreviews)
        .When(x => !string.IsNullOrEmpty(WorkloadSource), _ => _
            .SetSource(WorkloadSource))
        .SetFromPreviousSdk(WorkloadFromPreviousSdk);

    sealed Configure<DotNetWorkloadRepairSettings> RepairWorkloadsSettingsBase => _ => _
        .When(x => !string.IsNullOrEmpty(WorkloadConfigFile), _ => _
            .SetConfigFile(WorkloadConfigFile))
        .SetIgnoreFailedSources(WorkloadIgnoreFailedSources)
        .SetIncludePreviews(WorkloadIncludePreviews)
        .When(x => !string.IsNullOrEmpty(WorkloadSource), _ => _
            .SetSource(WorkloadSource));

    Configure<DotNetWorkloadRestoreSettings> RestoreWorkloadsSettings => _ => _;
    Configure<DotNetWorkloadInstallSettings> InstallWorkloadsSettings => _ => _;
    Configure<DotNetWorkloadUpdateSettings> UpdateWorkloadsSettings => _ => _;
    Configure<DotNetWorkloadRepairSettings> RepairWorkloadsSettings => _ => _;

    /// <summary>
    /// The workload IDs to install. Used by the InstallWorkloads target.
    /// Example: new[] { "maui", "wasm-tools" }
    /// </summary>
    [Parameter("Workload IDs to install")]
    IReadOnlyList<string> WorkloadIds => TryGetValue<List<string>>(() => WorkloadIds) ?? new List<string>();

    /// <summary>
    /// The NuGet configuration file to use for workload operations.
    /// </summary>
    [Parameter("NuGet configuration file for workload operations")]
    string WorkloadConfigFile => TryGetValue<string>(() => WorkloadConfigFile);

    /// <summary>
    /// Ignore unreachable sources during workload operations.
    /// </summary>
    [Parameter("Ignore unreachable sources during workload operations")]
    bool WorkloadIgnoreFailedSources => TryGetValue<bool?>(() => WorkloadIgnoreFailedSources) ?? false;

    /// <summary>
    /// Include preview versions of workloads.
    /// </summary>
    [Parameter("Include preview versions of workloads")]
    bool WorkloadIncludePreviews => TryGetValue<bool?>(() => WorkloadIncludePreviews) ?? false;

    /// <summary>
    /// Skip updating the workload manifests to the latest version.
    /// </summary>
    [Parameter("Skip updating the workload manifests")]
    bool WorkloadSkipManifestUpdate => TryGetValue<bool?>(() => WorkloadSkipManifestUpdate) ?? false;

    /// <summary>
    /// Install workloads from the previous SDK version.
    /// </summary>
    [Parameter("Install workloads from the previous SDK version")]
    bool WorkloadFromPreviousSdk => TryGetValue<bool?>(() => WorkloadFromPreviousSdk) ?? false;

    /// <summary>
    /// Additional NuGet package source to use for workload operations.
    /// </summary>
    [Parameter("Additional NuGet source for workload operations")]
    string WorkloadSource => TryGetValue<string>(() => WorkloadSource);
}
