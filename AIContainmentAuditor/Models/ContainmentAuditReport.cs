/*
 * File: ContainmentAuditReport.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: The final immutable audit package combining AAIMES governance context,
 *       environment snapshot, check results, limitations, and redaction log.
 */

namespace AIContainmentAuditor.Models;

/// <summary>
/// Top-level deliverable built by ContainmentAuditRunner.
/// After passing through the selected IReportDisclosurePolicy, this gets handed to either
/// ConsoleReportRenderer or JsonReportRenderer to produce the final output.
/// </summary>
public sealed record ContainmentAuditReport
{
    // Unique ID for this run so every generated report can be tracked in an audit trail.
    public required string ReportId { get; init; }

    // AAIMES purpose, context of use, client/sector, and conflict-of-interest disclosure.
    public required EvaluationContext Context { get; init; }

    // Snapshot of the OS, kernel, .NET version, and container environment captured at startup.
    public required RuntimeEnvironmentSnapshot Environment { get; init; }

    // Display name of the compliance profile that was active for this run.
    public required string ActiveComplianceProfileName { get; init; }

    // Optional statutory caveat from the active profile (ex. Ontario EDSTA regulations still being phased in).
    public string? ComplianceProfileLimitationNote { get; init; }

    // All containment check results in order (already filtered if a selective disclosure policy ran).
    public required IReadOnlyList<ContainmentCheckResult> Results { get; init; }

    // System-wide caveats (like CAISI's warning that standard Docker containers still share the host kernel).
    public required IReadOnlyList<string> GlobalContainmentLimitations { get; init; }

    // Transparent AAIMES log of every selective-disclosure redaction applied to this version of the report.
    public IReadOnlyList<string> AppliedDisclosureRedactions { get; init; } = [];

    // Counts how many checks passed.
    public int PassedCount => Results.Count(r => r.Outcome == CheckOutcome.Passed);

    // Counts how many checks failed.
    public int FailedCount => Results.Count(r => r.Outcome == CheckOutcome.Failed);

    // Counts how many checks came back inconclusive.
    public int InconclusiveCount => Results.Count(r => r.Outcome == CheckOutcome.Inconclusive);

    /// <summary>
    /// Enforces CAISI's Default-Deny rule: the container only passes the baseline if at least
    /// one check ran AND zero checks failed or came back inconclusive.
    /// Program.cs reads this at the end to return exit code 0 (contained) or 1 (not contained) for CI/CD.
    /// </summary>
    public bool MeetsContainmentBaseline => FailedCount == 0 && InconclusiveCount == 0 && Results.Count > 0;
}