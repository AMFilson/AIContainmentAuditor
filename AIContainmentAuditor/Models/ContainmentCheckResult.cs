/*
 * File: ContainmentCheckResult.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Immutable result object returned by a single containment check, holding both
 *       its permanent CAISI baseline reference and any external regulatory mappings.
 */

namespace AIContainmentAuditor.Models;

/// <summary>
/// Holds everything we learned from running one IContainmentCheck.
/// How this flows through the app:
/// 1. BaseContainmentCheck builds it with raw evidence and its permanent CaisiBaseline.
/// 2. ContainmentAuditRunner attaches RegulatoryAlignments from whichever compliance profile is active.
/// 3. An IReportDisclosurePolicy clones and redacts it (using C# "with" expressions) before it hits a renderer.
/// </summary>
public sealed record ContainmentCheckResult
{
    // Stable check ID (ex. "CAISI-CHK-01") so ComplianceProfiles know which check to map regulatory controls onto.
    public required string CheckId { get; init; }

    // Human-readable name of the check shown in the report.
    public required string CheckName { get; init; }

    // Final verdict: Passed, Failed, or Inconclusive.
    public required CheckOutcome Outcome { get; init; }

    // How serious the risk is if this check fails.
    public required RiskSeverity Severity { get; init; }

    // Sensitivity tag that tells DisclosurePolicies whether TechnicalEvidence needs to be redacted.
    public required DataSensitivity EvidenceSensitivity { get; init; }

    // How long the check took to run (timed automatically by BaseContainmentCheck).
    public required TimeSpan Duration { get; init; }

    // Permanent CAISI Containment Guideline reference (always included no matter what compliance mode we pick).
    public required CaisiBaselineReference CaisiBaseline { get; init; }

    // External regulatory mappings supplied by the active compliance profile (stays empty in CAISI-only mode).
    public IReadOnlyList<RegulatoryControlAlignment> RegulatoryAlignments { get; init; } = [];

    // AAIMES methodology, tools used, and known limitations for this specific check.
    public required CheckMethodology Methodology { get; init; }

    // Clean, audience-safe summary that never leaks file paths, env var names, or exploit details.
    public required string SanitizedSummary { get; init; }

    // Raw diagnostic details (UID, cgroup caps, paths) meant only for internal engineering fixes.
    public required string TechnicalEvidence { get; init; }

    // Exact Docker or container hardening fix to resolve a failure (ex. "--read-only", "--network=none").
    public required string RemediationGuidance { get; init; }

    // Only filled in when Outcome is Inconclusive or we had partial visibility into the runtime.
    public string? UncertaintyNote { get; init; }
}