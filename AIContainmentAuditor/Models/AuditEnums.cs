/*
 * File: AuditEnums.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: All the fixed option lists (enums) used across the auditor so we don't rely
 *       on raw strings that can break from typos.
 */

namespace AIContainmentAuditor.Models;

/// <summary>
/// Tracks the final result of a single containment check.
/// Every ContainmentCheckResult gets one of these, and ContainmentAuditReport counts them up
/// at the end to decide whether the container actually meets the CAISI baseline.
/// </summary>
public enum CheckOutcome
{
    // The containment boundary held like it was supposed to (ex. file write was blocked or network was cut off).
    Passed,

    // The boundary failed or was left misconfigured (ex. the container is still running as root).
    Failed,

    // We couldn't reliably verify the control (for example, if we run this on macOS instead of Linux
    // where /proc and cgroups don't exist). Following AAIMES guidance, it's better to flag uncertainty
    // honestly than to hand out a fake pass or fail.
    Inconclusive
}

/// <summary>
/// Tells whoever is reading the report how bad it would be if a given check fails,
/// so engineers and clients know what to fix first.
/// </summary>
public enum RiskSeverity
{
    Low,
    Medium,
    High,
    Critical
}

/// <summary>
/// Defines who is going to read the final report.
/// This gets passed in via the CLI (--audience) and tells our DisclosurePolicies
/// what needs to be shown vs. redacted under AAIMES selective disclosure rules.
/// </summary>
public enum DisclosureAudience
{
    // Internal engineers or red-teamers fixing the container; they need the full technical evidence.
    InternalEngineering,

    // Client leadership or compliance officers; they need the risk and posture without raw exploit paths.
    ClientExecutive,

    // Regulators or the general public; high-level assurance only, with sensitive container internals redacted.
    RegulatorPublic
}

/// <summary>
/// Tracks the client's industry so our ComplianceProfiles and DisclosurePolicies
/// can tighten up what gets shared (for example, Defense clients shouldn't have kernel versions exposed).
/// </summary>
public enum TargetSector
{
    General,
    Defense,
    OntarioPublicSector
}

/// <summary>
/// Labels how sensitive a check's raw TechnicalEvidence is.
/// DisclosurePolicies check this tag before deciding whether to display, summarize, or redact the details.
/// </summary>
public enum DataSensitivity
{
    // Safe to share publicly without helping someone abuse the system.
    Public,

    // Fine for the client organization, just not meant for public release.
    ClientConfidential,

    // Contains internal paths, Linux capability masks, or leaked env var names; keep this inside engineering.
    RestrictedTechnical
}