/*
 * File: IComplianceAlignmentProfile.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Interface contract for switchable external regulatory alignment modes
 *       (ex. CMMC Level 1, Ontario Bill 194 / EDSTA, or CAISI-Only).
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ComplianceProfiles;

/// <summary>
/// Common contract for every external compliance mode in the auditor.
/// Program.cs picks one implementation based on the --profile CLI flag and hands it to
/// ContainmentAuditRunner. That way CAISI stays our permanent foundation, while external
/// regulations can be swapped in and out cleanly depending on the client.
/// </summary>
public interface IComplianceAlignmentProfile
{
    // Short CLI key used to select this mode when running Docker (ex. "cmmc-l1" or "ontario-edsta").
    string ProfileKey { get; }

    // Full display name printed in the report header so readers immediately see which framework is active.
    string DisplayName { get; }

    // Default industry sector tied to this compliance mode (ex. Defense for CMMC, OntarioPublicSector for Bill 194).
    TargetSector DefaultSector { get; }

    // Optional statutory caveat added to the report (ex. noting that automated container checks don't cover
    // physical security, or that Ontario EDSTA's detailed regulations are still being phased in).
    string? RegulatoryLimitationNote { get; }

    /// <summary>
    /// Looks up which external regulatory controls and assessment objectives map onto a given CAISI CheckId
    /// (ex. "CAISI-CHK-01"). Returns an empty list if no external control maps to that check.
    /// </summary>
    IReadOnlyList<RegulatoryControlAlignment> GetAlignmentsForCheck(string checkId);
}