/*
 * File: CheckMethodology.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Documents how each technical check works, what tools or OS files it reads,
 *       and where its blind spots or error sources are.
 */

namespace AIContainmentAuditor.Models;

/// <summary>
/// Covers the AAIMES requirements for Methodology, Tools Used, and Uncertainty/Limitations.
/// Every check inside ContainmentChecks/ attaches one of these to its result so the final report
/// is transparent about what was actually measured and what the check cannot guarantee.
/// </summary>
public sealed record CheckMethodology
{
    // The specific security property this check is testing (ex. "Non-root process isolation").
    public required string ConstructMeasured { get; init; }

    // Plain-English breakdown of how the check actually tests the container boundary.
    public required string InspectionMethod { get; init; }

    // Exact .NET APIs or Linux kernel interfaces used (ex. /proc/self/status, cgroup v2 files).
    public required IReadOnlyList<string> ToolsAndInterfacesUsed { get; init; }

    // Honest list of blind spots and possible sources of error (ex. container checks don't stop host kernel escapes).
    public required IReadOnlyList<string> KnownLimitationsAndErrorSources { get; init; }
}