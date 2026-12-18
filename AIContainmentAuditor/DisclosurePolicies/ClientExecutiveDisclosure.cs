/*
 * File: ClientExecutiveDisclosure.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Executive/compliance-officer disclosure policy that keeps posture, CAISI/regulatory
 *       mappings, methodology, and limitations while hiding raw exploit or host internals.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.DisclosurePolicies;

/// <summary>
/// Middle-tier selective disclosure policy (--audience=executive).
/// Client leadership and compliance officers need to see pass/fail status, regulatory gaps,
/// methodology, and limitations—not raw Linux capability masks, internal file paths, or leaked
/// environment variable names. Also applies stricter metadata redaction for Defense clients.
/// </summary>
public sealed class ClientExecutiveDisclosure : IReportDisclosurePolicy
{
    // Targets the ClientExecutive audience enum value.
    public DisclosureAudience Audience => DisclosureAudience.ClientExecutive;

    // Displayed in the report header so executives know technical internals were intentionally withheld.
    public string PolicyName => "Client Executive Disclosure (Posture & Compliance Summary)";

    /// <summary>
    /// Filters RestrictedTechnical evidence out of individual check results, and if the client
    /// is in the Defense sector, also redacts kernel version and container hostname metadata.
    /// </summary>
    public ContainmentAuditReport ApplyDisclosure(ContainmentAuditReport rawReport)
    {
        // Track every redaction we perform so the report stays transparent under AAIMES rules.
        List<string> redactions = [];
        List<ContainmentCheckResult> filteredResults = [];

        // Loop through every check result and redact RestrictedTechnical evidence while keeping the safe summary.
        foreach (ContainmentCheckResult result in rawReport.Results)
        {
            if (result.EvidenceSensitivity == DataSensitivity.RestrictedTechnical)
            {
                filteredResults.Add(result with
                {
                    TechnicalEvidence = "[REDACTED FOR EXECUTIVE VIEW — available to Internal Engineering]"
                });
            }
            else
            {
                filteredResults.Add(result);
            }
        }

        redactions.Add("Redacted RestrictedTechnical evidence (internal paths, capability bitmasks, cgroup values, and env var names).");

        // Start with the original environment snapshot; tighten it further if this is a Defense client.
        RuntimeEnvironmentSnapshot filteredEnv = rawReport.Environment;

        if (rawReport.Context.Sector == TargetSector.Defense)
        {
            // Defense engagements shouldn't leak exact kernel versions or container IDs outside engineering.
            filteredEnv = filteredEnv with
            {
                KernelInfo = "[REDACTED — Defense Sector Policy]",
                Hostname = "[REDACTED — Defense Sector Policy]"
            };

            redactions.Add("Defense sector rule applied: redacted Linux kernel version and container hostname.");
        }

        // Return a brand-new immutable report copy—the original rawReport is never mutated.
        return rawReport with
        {
            Environment = filteredEnv,
            Results = filteredResults,
            AppliedDisclosureRedactions = redactions
        };
    }
}