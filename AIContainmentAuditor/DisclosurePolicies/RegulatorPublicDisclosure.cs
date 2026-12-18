/*
 * File: RegulatorPublicDisclosure.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Strictest AAIMES selective disclosure policy for external regulators or public
 *       release—shares governance, methodology, COI, and limitations while withholding
 *       exploitable failure details and infrastructure internals.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.DisclosurePolicies;

/// <summary>
/// Public/regulator selective disclosure policy (--audience=public).
/// Directly implements the AAIMES guidance to withhold sensitive details where full disclosure
/// could enable active misuse or expose an unpatched client deployment, while still sharing
/// purpose, context, methodology, conflict-of-interest, limitations, and overall posture.
/// </summary>
public sealed class RegulatorPublicDisclosure : IReportDisclosurePolicy
{
    // Targets the RegulatorPublic audience enum value.
    public DisclosureAudience Audience => DisclosureAudience.RegulatorPublic;

    // Displayed in the report header so regulators/public readers see selective disclosure is active.
    public string PolicyName => "Regulator / Public Selective Disclosure (AAIMES Safeguarded)";

    /// <summary>
    /// Redacts infrastructure identifiers (KernelInfo, Hostname), strips all non-public
    /// technical evidence, and replaces specific failure remediation flags on failed checks
    /// so a public report never doubles as an attack blueprint.
    /// </summary>
    public ContainmentAuditReport ApplyDisclosure(ContainmentAuditReport rawReport)
    {
        List<string> redactions = [];
        List<ContainmentCheckResult> filteredResults = [];

        // Inspect each check result and strip anything that could expose internal architecture or active gaps.
        foreach (ContainmentCheckResult result in rawReport.Results)
        {
            // Hide TechnicalEvidence for any check marked ClientConfidential or RestrictedTechnical.
            string safeEvidence = result.EvidenceSensitivity == DataSensitivity.Public
                ? result.TechnicalEvidence
                : "[REDACTED UNDER AAIMES SELECTIVE DISCLOSURE — non-public technical diagnostic withheld]";

            // If a check FAILED, withhold exact remediation flags in public reports so we don't advertise
            // exact missing security flags on a live municipal or defense system.
            string safeRemediation = result.Outcome == CheckOutcome.Failed
                ? "[WITHHELD FROM PUBLIC RELEASE — remediation steps delivered privately to system operator]"
                : result.RemediationGuidance;

            filteredResults.Add(result with
            {
                TechnicalEvidence = safeEvidence,
                RemediationGuidance = safeRemediation
            });
        }

        // Always strip host/kernel fingerprinting metadata for external or public audiences.
        RuntimeEnvironmentSnapshot filteredEnv = rawReport.Environment with
        {
            KernelInfo = "[REDACTED — Public/Regulator Policy]",
            Hostname = "[REDACTED — Public/Regulator Policy]"
        };

        // Log every redaction category clearly so external reviewers can verify what was withheld and why.
        redactions.Add("Redacted non-public TechnicalEvidence (ClientConfidential & RestrictedTechnical) per AAIMES selective disclosure.");
        redactions.Add("Redacted container hostname and Linux kernel version to prevent infrastructure fingerprinting.");
        redactions.Add("Withheld specific remediation commands on failed checks to prevent misuse prior to patching.");

        return rawReport with
        {
            Environment = filteredEnv,
            Results = filteredResults,
            AppliedDisclosureRedactions = redactions
        };
    }
}