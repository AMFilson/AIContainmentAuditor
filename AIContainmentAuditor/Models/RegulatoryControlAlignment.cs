/*
 * File: RegulatoryControlAlignment.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Maps a technical containment check to an external regulatory control and
 *       its assessment objectives (like CMMC Level 1 or Ontario Bill 194 / EDSTA).
 */

namespace AIContainmentAuditor.Models;

/// <summary>
/// External regulatory crosswalk attached at runtime by whichever IComplianceAlignmentProfile is active.
/// Keeping this separate from the checks themselves means we can swap compliance modes (CMMC, EDSTA, etc.)
/// without having to rewrite any of the underlying technical containment checks.
/// </summary>
public sealed record RegulatoryControlAlignment
{
    // Name of the external framework we're aligning with (ex. "CMMC Level 1" or "Ontario Bill 194 / EDSTA").
    public required string FrameworkName { get; init; }

    // Official practice, control, or statutory duty ID (ex. "AC.L1-3.1.1" or "EDSTA-AI-RM").
    public required string ControlId { get; init; }

    // Plain-English title of the mapped regulatory control or duty.
    public required string ControlTitle { get; init; }

    // The specific assessment objectives or verification criteria that this technical check helps cover.
    public required IReadOnlyList<string> AssessmentObjectives { get; init; }
}