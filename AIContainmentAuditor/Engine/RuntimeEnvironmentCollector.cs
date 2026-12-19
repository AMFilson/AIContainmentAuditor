/*
 * File: RuntimeEnvironmentCollector.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Inspects the live OS, .NET runtime, kernel, and container markers at startup
 *       to build an immutable RuntimeEnvironmentSnapshot for AAIMES reproducibility.
 */

using System.Runtime.InteropServices;
using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.Engine;

/// <summary>
/// Keeps all the low-level OS/runtime inspection logic in one place so ContainmentAuditRunner
/// stays clean and easy to test. Called once at the beginning of every audit run.
/// </summary>
public sealed class RuntimeEnvironmentCollector
{
    /// <summary>
    /// Captures the current system and container configuration into an immutable snapshot.
    /// </summary>
    public RuntimeEnvironmentSnapshot Capture()
    {
        return new RuntimeEnvironmentSnapshot
        {
            // Always store UTC time so audit timestamps stay consistent across time zones and CI servers.
            CapturedAtUtc = DateTimeOffset.UtcNow,

            // Reads the OS name and version (ex. "Debian GNU/Linux 12 (bookworm)" inside Docker).
            OsDescription = RuntimeInformation.OSDescription.Trim(),

            // Reads CPU architecture (ex. "Arm64" on Apple Silicon / OrbStack or "X64").
            Architecture = RuntimeInformation.OSArchitecture.ToString(),

            // Reads the exact .NET version running this app (ex. ".NET 10.0.x").
            DotNetVersion = RuntimeInformation.FrameworkDescription.Trim(),

            // Grabs the Linux kernel string from /proc/version when inside Docker, or falls back to OSVersion locally.
            KernelInfo = ReadKernelInfo(),

            // Checks standard Docker/.NET container markers so the report knows if we're actually inside a container.
            IsRunningInContainer = DetectContainerEnvironment(),

            // Inside Docker, MachineName is typically the container's short ID (redacted for Defense/Public audiences).
            Hostname = Environment.MachineName
        };
    }

    /// <summary>
    /// Reads /proc/version on Linux to capture exact kernel details; falls back cleanly on macOS or Windows.
    /// </summary>
    private static string ReadKernelInfo()
    {
        try
        {
            if (OperatingSystem.IsLinux() && File.Exists("/proc/version"))
            {
                // /proc/version is a single long line—trim whitespace so it prints cleanly in reports.
                return File.ReadAllText("/proc/version").Trim();
            }
        }
        catch
        {
            // If /proc/version is blocked by a strict security profile, fall back instead of crashing.
        }

        return Environment.OSVersion.ToString();
    }

    /// <summary>
    /// Checks two standard indicators to confirm whether the process is executing inside a Docker container:
    /// 1. The /.dockerenv marker file created by Docker/OrbStack
    /// 2. The DOTNET_RUNNING_IN_CONTAINER environment variable set by Microsoft's official .NET runtime images
    /// </summary>
    private static bool DetectContainerEnvironment()
    {
        bool hasDockerEnvironmentFile = File.Exists("/.dockerenv");

        string? dotNetContainerFlag = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER");
        bool hasDotNetContainerFlag = string.Equals(dotNetContainerFlag, "true", StringComparison.OrdinalIgnoreCase);

        return hasDockerEnvironmentFile || hasDotNetContainerFlag;
    }
}