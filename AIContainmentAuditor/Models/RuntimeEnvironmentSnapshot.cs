/*
 * File: RuntimeEnvironmentSnapshot.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Captures a snapshot of the OS, container, and .NET runtime at startup
 *       so anyone reviewing the audit knows the exact setup that was tested.
 */

namespace AIContainmentAuditor.Models;

/// <summary>
/// Records the system configuration present when the audit ran, which lines up with the AAIMES
/// requirement to document configurations for reproducibility.
/// RuntimeEnvironmentCollector builds this at startup and hands it to ContainmentAuditReport.
/// Note: Under Defense or Public disclosure policies, sensitive fields like KernelInfo and Hostname get redacted.
/// </summary>
public sealed record RuntimeEnvironmentSnapshot
{
    // Exact UTC timestamp of when we took this snapshot.
    public required DateTimeOffset CapturedAtUtc { get; init; }

    // OS string from the runtime (ex. Debian GNU/Linux inside the .NET 10 container image).
    public required string OsDescription { get; init; }

    // CPU architecture running the container (ex. Arm64 on Apple Silicon/OrbStack or X64).
    public required string Architecture { get; init; }

    // Exact .NET runtime version running the auditor.
    public required string DotNetVersion { get; init; }

    // Linux kernel info read from /proc/version (when on Linux); usually redacted for Defense or Public reports.
    public required string KernelInfo { get; init; }

    // Checks standard container markers (/.dockerenv or DOTNET_RUNNING_IN_CONTAINER) to confirm we're in Docker.
    public required bool IsRunningInContainer { get; init; }

    // Machine or container hostname (usually the short container ID in Docker); redacted for external audiences.
    public required string Hostname { get; init; }
}