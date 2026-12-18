/*
 * File: EvaluationContext.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Holds the AAIMES governance context for an audit run (why we're running it,
 *       who it's for, what sector they're in, and any conflict-of-interest disclosure).
 */

namespace AIContainmentAuditor.Models;

/// <summary>
/// Stores all the framing info for a single audit run so the results don't exist in a vacuum.
/// Program.cs builds this from CLI flags, ContainmentAuditRunner attaches it to the report,
/// and our DisclosurePolicies read it to figure out how strict the redaction needs to be.
/// </summary>
public sealed record EvaluationContext
{
    // AAIMES guideline: clearly state why we are running this evaluation (ex. pre-deployment containment gate).
    public required string EvaluationPurpose { get; init; }

    // AAIMES guideline: describe the operational scenario being tested so readers know how far the results apply.
    public required string ContextOfUse { get; init; }

    // The organization, municipality, or defense client receiving this report.
    public required string ClientParty { get; init; }

    // The client's sector; DisclosurePolicies check this to apply stricter industry safeguards when needed.
    public required TargetSector Sector { get; init; }

    // Who is actually running the audit (ex. an internal security team vs. an outside assessor).
    public required string EvaluatorIdentity { get; init; }

    // AAIMES guideline: be upfront about any relationship between the evaluator and the team that built the system.
    public required string ConflictOfInterestDisclosure { get; init; }

    // Who this specific output is meant for; decides which IReportDisclosurePolicy filters the final report.
    public required DisclosureAudience TargetAudience { get; init; }

    // Name of the external compliance profile we are aligning with on this run (CMMC L1, Ontario Bill 194, etc.).
    public required string SelectedComplianceProfile { get; init; }
}