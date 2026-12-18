/*
 * File: CaisiBaselineOnlyProfile.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Default compliance mode that evaluates strictly against the permanent CAISI
 *       Containment Guidelines and AAIMES reporting standards with no external statutory overlay.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ComplianceProfiles;

/// <summary>
/// Null-Object / Baseline implementation of IComplianceAlignmentProfile.
/// When a client doesn't need a CMMC or provincial statutory crosswalk, I still pass this profile
/// into ContainmentAuditRunner so the runner never has to deal with null checks.
/// </summary>
public sealed class CaisiBaselineOnlyProfile : IComplianceAlignmentProfile
{
    // CLI flag value: --profile=caisi-only
    public string ProfileKey => "caisi-only";

    // Shown in the report header so it's crystal clear no external regulation was overlaid.
    public string DisplayName => "CAISI Containment Baseline Only (No External Regulatory Overlay)";

    // General sector since this baseline applies across any industry.
    public TargetSector DefaultSector => TargetSector.General;

    // Explicit AAIMES scope note reminding readers that this run does not assess statutory compliance.
    public string? RegulatoryLimitationNote =>
        "Evaluated strictly against the CAISI Technical Guidelines for AI Agent Containment and AAIMES reporting standards; no external statutory or certification framework was mapped.";

    /// <summary>
    /// Always returns an empty list because this mode intentionally avoids attaching
    /// external regulatory controls onto the permanent CAISI baseline checks.
    /// </summary>
    public IReadOnlyList<RegulatoryControlAlignment> GetAlignmentsForCheck(string checkId)
    {
        return [];
    }
}