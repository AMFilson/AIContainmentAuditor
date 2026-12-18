/*
 * File: InternalEngineeringDisclosure.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Full-detail disclosure policy for internal engineers and red-teamers who need
 *       exact paths, Linux capability masks, and Docker flags to fix containment gaps.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.DisclosurePolicies;

/// <summary>
/// Least-restrictive disclosure policy (--audience=internal).
/// Leaves all technical diagnostics, environment metadata, and Docker remediation commands intact
/// so engineers can actually debug and harden the container.
/// </summary>
public sealed class InternalEngineeringDisclosure : IReportDisclosurePolicy
{
    // Targets the InternalEngineering audience enum value.
    public DisclosureAudience Audience => DisclosureAudience.InternalEngineering;

    // Displayed in the report header to confirm full technical visibility is enabled.
    public string PolicyName => "Internal Engineering Disclosure (Full Technical Evidence)";

    /// <summary>
    /// Returns the report without redacting technical evidence, while still adding a transparent
    /// note confirming that raw secret values are never read or logged by the auditor.
    /// </summary>
    public ContainmentAuditReport ApplyDisclosure(ContainmentAuditReport rawReport)
    {
        // Even in internal mode, we document our built-in safety invariant in the redaction log.
        List<string> notes =
        [
            "No technical evidence redacted (Internal Engineering audience authorized).",
            "Built-in safeguard: plaintext secret values are never read or emitted by PlaintextSecretExposureCheck."
        ];

        // Use a C# 'with' expression to return a new immutable copy with the disclosure note attached.
        return rawReport with
        {
            AppliedDisclosureRedactions = notes
        };
    }
}