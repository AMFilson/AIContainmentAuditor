/*
 * File: CaisiBaselineReference.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Ties every technical check directly to the permanent Canadian AI Safety
 *       Institute (CAISI) Containment Guidelines baseline.
 */

namespace AIContainmentAuditor.Models;

/// <summary>
/// Permanent CAISI reference carried by every check in ContainmentChecks/.
/// I'm keeping this completely separate from RegulatoryControlAlignment so that the foundational
/// CAISI AI containment guidelines never get mixed up with external regulations like CMMC or Bill 194.
/// </summary>
public sealed record CaisiBaselineReference
{
    // Formal title of the CAISI source document so every finding stays traceable.
    public string DocumentTitle { get; init; } = "CAISI Technical Guidelines for AI Agent Containment";

    // Which section(s) of the CAISI Containment Guidelines this check lines up with (ex. "Section 2 & 3").
    public required string Section { get; init; }

    // The core CAISI security principle being verified (ex. "Least Privilege", "Default Deny", "Network Isolation").
    public required string PolicyPrinciple { get; init; }

    // What bad agent behavior or containment failure this baseline rule is meant to prevent.
    public required string ContainmentObjective { get; init; }
}