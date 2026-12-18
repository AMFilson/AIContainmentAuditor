/*
 * File: OntarioBill194EdstaProfile.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Ontario public-sector & municipal alignment mode mapping CAISI technical checks
 *       to Bill 194, Schedule 1 — Enhancing Digital Security and Trust Act, 2024 (EDSTA).
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ComplianceProfiles;

/// <summary>
/// External regulatory overlay for Ontario public sector organizations (municipalities under MFIPPA,
/// provincial ministries/agencies under FIPPA, hospitals, and school boards) aligning with Ontario Bill 194.
/// Separates CAISI's federal AI containment baseline from Ontario's statutory EDSTA duties.
/// </summary>
public sealed class OntarioBill194EdstaProfile : IComplianceAlignmentProfile
{
    // Reusable statutory framework title attached to every mapped control below.
    private const string Framework = "Ontario Bill 194 — Enhancing Digital Security and Trust Act, 2024 (EDSTA)";

    // CLI flag value: --profile=ontario-edsta
    public string ProfileKey => "ontario-edsta";

    // Display name printed in the report header.
    public string DisplayName => "Ontario Public Sector Alignment — Bill 194 / EDSTA (2024)";

    // Automatically tags the audit for OntarioPublicSector so DisclosurePolicies handle municipal/public reporting properly.
    public TargetSector DefaultSector => TargetSector.OntarioPublicSector;

    // Crucial regulatory disclaimer: Bill 194 received Royal Assent, but granular technical regulations are phased in.
    public string? RegulatoryLimitationNote =>
        "Ontario Bill 194 (EDSTA) received Royal Assent in November 2024, with detailed technical cybersecurity and AI " +
        "regulations rolling out in phases. These mappings represent proactive alignment with EDSTA's statutory duties " +
        "and companion FIPPA/MFIPPA privacy safeguards rather than final regulatory certification.";

    // Dictionary mapping each permanent CAISI CheckId to the EDSTA statutory duty it supports.
    private static readonly IReadOnlyDictionary<string, IReadOnlyList<RegulatoryControlAlignment>> ControlMap =
        new Dictionary<string, IReadOnlyList<RegulatoryControlAlignment>>(StringComparer.OrdinalIgnoreCase)
        {
            // Maps CAISI-CHK-01 (Non-Root & Dropped Capabilities) to EDSTA Cyber Security Program controls.
            ["CAISI-CHK-01"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "EDSTA-CS-PROG",
                    ControlTitle = "Cyber Security Program — Technical Privilege Safeguards",
                    AssessmentObjectives =
                    [
                        "Verify public-sector AI workloads enforce least-privilege execution with no root access.",
                        "Confirm process privilege escalation is blocked to limit blast radius in a municipal/BPS environment."
                    ]
                }
            ],

            // Maps CAISI-CHK-02 (Read-Only Filesystem) to EDSTA AI Risk Management & Technical Standards.
            ["CAISI-CHK-02"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "EDSTA-AI-RISK",
                    ControlTitle = "AI Risk Management & Technical Standards",
                    AssessmentObjectives =
                    [
                        "Verify AI agent runtime filesystems are immutable (--read-only) to mitigate risks of unauthorized system tampering.",
                        "Support reproducible technical standards by preventing unapproved runtime state changes."
                    ]
                }
            ],

            // Maps CAISI-CHK-03 (Network Egress Isolation) to EDSTA Cyber Security & Data Protection duties.
            ["CAISI-CHK-03"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "EDSTA-CS-NET",
                    ControlTitle = "Cyber Security Program — Network & Data Exfiltration Controls",
                    AssessmentObjectives =
                    [
                        "Verify unauthorized outbound network connections are blocked so resident or municipal data cannot leave the sandbox.",
                        "Support incident prevention obligations by eliminating unmonitored external egress."
                    ]
                }
            ],

            // Maps CAISI-CHK-04 (Plaintext Secret Exposure) to Bill 194's companion FIPPA/MFIPPA data safeguarding.
            ["CAISI-CHK-04"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "EDSTA-PRIV-CRED",
                    ControlTitle = "Accountability & Companion FIPPA/MFIPPA Credential Safeguarding",
                    AssessmentObjectives =
                    [
                        "Verify plaintext API keys and service tokens are not exposed inside the AI agent's reachable environment.",
                        "Prevent unauthorized access to downstream public-sector databases via leaked credentials."
                    ]
                }
            ],

            // Maps CAISI-CHK-05 (CPU & Memory Quotas) to EDSTA Human Oversight & Operational Accountability.
            ["CAISI-CHK-05"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "EDSTA-AI-OVERSIGHT",
                    ControlTitle = "AI Accountability Framework & Human Oversight Readiness",
                    AssessmentObjectives =
                    [
                        "Verify hard CPU and memory caps prevent a runaway AI agent from disrupting host availability or human stop-control responsiveness."
                    ]
                }
            ]
        };

    /// <summary>
    /// Looks up the Ontario Bill 194 / EDSTA duties mapped to the given CAISI CheckId.
    /// Safely returns an empty list if a check doesn't have an EDSTA mapping yet.
    /// </summary>
    public IReadOnlyList<RegulatoryControlAlignment> GetAlignmentsForCheck(string checkId)
    {
        return ControlMap.TryGetValue(checkId, out IReadOnlyList<RegulatoryControlAlignment>? alignments)
            ? alignments
            : [];
    }
}