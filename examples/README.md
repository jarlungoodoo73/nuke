# NUKE Build Examples

This directory contains example usage of NUKE build components.

## Workload Management Example

The `WorkloadManagementExample.cs` demonstrates how to use the `IManageWorkloads` component to manage .NET SDK workloads in your build automation.

### Features

The `IManageWorkloads` interface provides the following targets:

- **RestoreWorkloads**: Analyzes the project/solution and installs any missing workloads
- **InstallWorkloads**: Installs specific workloads by their IDs
- **UpdateWorkloads**: Updates all installed workloads to the newest versions
- **RepairWorkloads**: Repairs/reinstalls all installed workloads

### Usage Examples

```bash
# Restore workloads required by the solution
./build RestoreWorkloads

# Install specific workloads
./build InstallWorkloads --workload-ids maui wasm-tools

# Update all installed workloads
./build UpdateWorkloads

# Repair workloads (reinstall)
./build RepairWorkloads

# Use custom NuGet config
./build RestoreWorkloads --workload-config-file custom-nuget.config

# Include preview workloads
./build InstallWorkloads --workload-ids maui --workload-include-previews

# Skip manifest updates
./build RestoreWorkloads --workload-skip-manifest-update

# Specify custom NuGet source
./build InstallWorkloads --workload-ids maui --workload-source https://custom-feed.com/nuget
```

### Integration with Build Process

You can integrate workload management into your build process by adding dependencies:

```csharp
class Build : NukeBuild, IManageWorkloads, ICompile
{
    Target Compile => _ => _
        .DependsOn(((IManageWorkloads)this).RestoreWorkloads)
        .Executes(() =>
        {
            // Your build logic
        });
}
```

### Parameters

The component supports the following parameters:

- `--workload-ids`: Workload IDs to install (can specify multiple)
- `--workload-config-file`: NuGet configuration file path
- `--workload-ignore-failed-sources`: Ignore unreachable sources
- `--workload-include-previews`: Include preview versions
- `--workload-skip-manifest-update`: Skip updating manifests
- `--workload-from-previous-sdk`: Install from previous SDK version
- `--workload-source`: Additional NuGet package source

### Customization

You can customize the behavior by overriding the settings:

```csharp
Configure<DotNetWorkloadRestoreSettings> IManageWorkloads.RestoreWorkloadsSettings => _ => _
    .SetVerbosity(DotNetVerbosity.Detailed);
```
