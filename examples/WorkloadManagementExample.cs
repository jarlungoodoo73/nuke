// Copyright 2023 Maintainers of NUKE.
// Distributed under the MIT License.
// https://github.com/nuke-build/nuke/blob/master/LICENSE

using Nuke.Common;
using Nuke.Common.ProjectModel;
using Nuke.Components;

/// <summary>
/// Example build demonstrating the usage of IManageWorkloads component.
/// This component provides targets for managing .NET SDK workloads.
/// </summary>
class WorkloadManagementBuild : NukeBuild, IManageWorkloads
{
    /// <summary>
    /// Support plugins are available for:
    ///   - JetBrains ReSharper        https://nuke.build/resharper
    ///   - JetBrains Rider            https://nuke.build/rider
    ///   - Microsoft VisualStudio     https://nuke.build/visualstudio
    ///   - Microsoft VSCode           https://nuke.build/vscode
    /// </summary>
    public static int Main() => Execute<WorkloadManagementBuild>(x => ((IManageWorkloads)x).RestoreWorkloads);

    [Solution] readonly Solution Solution;
    Solution IHazSolution.Solution => Solution;

    // Example: Override default settings to customize workload restore
    // Configure<DotNetWorkloadRestoreSettings> IManageWorkloads.RestoreWorkloadsSettings => _ => _
    //     .SetVerbosity(DotNetVerbosity.Detailed);

    // Example: Override default settings to customize workload installation
    // Configure<DotNetWorkloadInstallSettings> IManageWorkloads.InstallWorkloadsSettings => _ => _
    //     .SetVerbosity(DotNetVerbosity.Detailed);

    // Example custom target that restores workloads before building
    Target BuildWithWorkloads => _ => _
        .DependsOn(((IManageWorkloads)this).RestoreWorkloads)
        .Executes(() =>
        {
            // Your build logic here
        });
}

// Usage Examples:
// 
// 1. Restore workloads required by the solution:
//    ./build RestoreWorkloads
//
// 2. Install specific workloads:
//    ./build InstallWorkloads --workload-ids maui wasm-tools
//
// 3. Update all installed workloads:
//    ./build UpdateWorkloads
//
// 4. Repair workloads (reinstall):
//    ./build RepairWorkloads
//
// 5. Use custom NuGet config:
//    ./build RestoreWorkloads --workload-config-file custom-nuget.config
//
// 6. Include preview workloads:
//    ./build InstallWorkloads --workload-ids maui --workload-include-previews
//
// 7. Skip manifest updates:
//    ./build RestoreWorkloads --workload-skip-manifest-update
//
// 8. Specify custom NuGet source:
//    ./build InstallWorkloads --workload-ids maui --workload-source https://custom-feed.com/nuget
