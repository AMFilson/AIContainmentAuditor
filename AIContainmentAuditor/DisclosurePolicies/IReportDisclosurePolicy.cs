/*
 * File: IReportDisclosurePolicy.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Interface contract for AAIMES selective disclosure policies that filter and redact
 *       a ContainmentAuditReport based on who is reading it and what sector the client is in.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.DisclosurePolicies;

/// <summary>
/// Strategy interface for selective disclosure.
/// ContainmentAuditRunner passes the raw, unfiltered ContainmentAuditReport into whichever
/// IReportDisclosurePolicy matches the --audience CLI flag, and gets back a safe, redacted
/// copy before anything ever reaches a renderer (Console or JSON).
/// </summary>
public interface IReportDisclosurePolicy
{
    // Identifies which target audience this disclosure policy handles (InternalEngineering, ClientExecutive, or RegulatorPublic).
    DisclosureAudience Audience { get; }

    // Human-readable name printed in the report so readers know which disclosure rules were applied.
    string PolicyName { get; }

    /// <summary>
    /// Takes the raw ContainmentAuditReport and returns a new immutable copy with sensitive
    /// technical or infrastructure fields redacted according to AAIMES selective disclosure rules.
    /// </summary>
    ContainmentAuditReport ApplyDisclosure(ContainmentAuditReport rawReport);
}