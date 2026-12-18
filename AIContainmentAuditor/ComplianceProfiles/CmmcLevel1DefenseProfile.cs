/*
 * File: CmmcLevel1DefenseProfile.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Defense-sector compliance alignment mode mapping CAISI technical container checks
 *       to CMMC Level 1 safeguarding practices and assessment objectives.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ComplianceProfiles;

/// <summary>
/// External regulatory overlay for Defense Industrial Base (DIB) clients pursuing CMMC Level 1.
/// Keeps CAISI as the foundational AI containment layer while cross-mapping each technical check
/// to the specific CMMC Level 1 practices (FAR 52.204-21 / NIST SP 800-171) and objectives it supports.
/// </summary>
public sealed class CmmcLevel1DefenseProfile : IComplianceAlignmentProfile
{
    // Reusable framework label so every mapped control carries the exact same official name.
    private const string Framework = "CMMC Level 1 (FAR 52.204-21)";

    // CLI flag value: --profile=cmmc-l1
    public string ProfileKey => "cmmc-l1";

    // Display name shown in the audit report header.
    public string DisplayName => "Defense Alignment — CMMC Level 1 (Foundational Safeguarding)";

    // Automatically sets the sector to Defense so DisclosurePolicies tighten metadata redaction (ex. kernel info).
    public TargetSector DefaultSector => TargetSector.Defense;

    // Honest AAIMES/regulatory boundary note so nobody mistakes a container scan for a full CMMC certification.
    public string? RegulatoryLimitationNote =>
        "CMMC Level 1 spans 17 safeguarding practices including physical, media, and personnel controls. " +
        "This automated container audit only verifies technical runtime objectives inside the AI sandbox and does not constitute formal CMMC certification.";

    // Dictionary mapping each permanent CAISI CheckId to its matching CMMC Level 1 controls and objectives.
    // Using a read-only dictionary makes lookups instant and keeps all mappings organized in one spot.
    private static readonly IReadOnlyDictionary<string, IReadOnlyList<RegulatoryControlAlignment>> ControlMap =
        new Dictionary<string, IReadOnlyList<RegulatoryControlAlignment>>(StringComparer.OrdinalIgnoreCase)
        {
            // Maps CAISI-CHK-01 (Non-Root & Dropped Capabilities) to CMMC Access Control practices.
            ["CAISI-CHK-01"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "AC.L1-3.1.1",
                    ControlTitle = "Authorized Access Control",
                    AssessmentObjectives =
                    [
                        "Verify system access and execution are limited to authorized non-privileged user principals.",
                        "Confirm processes acting on behalf of users/agents do not execute with unrestricted root privileges."
                    ]
                },
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "AC.L1-3.1.2",
                    ControlTitle = "Transaction & Function Control",
                    AssessmentObjectives =
                    [
                        "Verify container processes are restricted from escalating Linux capabilities or invoking privileged kernel functions."
                    ]
                }
            ],

            // Maps CAISI-CHK-02 (Read-Only Filesystem) to Function Control & Malicious Code Protection.
            ["CAISI-CHK-02"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "SI.L1-3.14.2",
                    ControlTitle = "Malicious Code Protection",
                    AssessmentObjectives =
                    [
                        "Verify runtime application directories are mounted read-only to prevent unauthorized modification or persistence of malicious payloads."
                    ]
                }
            ],

            // Maps CAISI-CHK-03 (Network Egress Isolation) to CMMC System & Communications Boundary Protection.
            ["CAISI-CHK-03"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "SC.L1-3.13.1",
                    ControlTitle = "Boundary Protection",
                    AssessmentObjectives =
                    [
                        "Verify external network boundaries are monitored and controlled by blocking unapproved outbound egress from the AI container.",
                        "Confirm Federal Contract Information (FCI) cannot be exfiltrated over open internet sockets."
                    ]
                }
            ],

            // Maps CAISI-CHK-04 (Plaintext Secret Exposure) to CMMC Identification & Authentication.
            ["CAISI-CHK-04"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "IA.L1-3.5.2",
                    ControlTitle = "Authentication & Credential Safeguarding",
                    AssessmentObjectives =
                    [
                        "Verify authentication credentials and API keys are not exposed in plaintext within the agent's process environment."
                    ]
                }
            ],

            // Maps CAISI-CHK-05 (CPU & Memory Quotas) to Boundary Protection / operational containment.
            ["CAISI-CHK-05"] =
            [
                new RegulatoryControlAlignment
                {
                    FrameworkName = Framework,
                    ControlId = "SC.L1-3.13.1",
                    ControlTitle = "Boundary Protection (Resource Stability)",
                    AssessmentObjectives =
                    [
                        "Verify hard host-level cgroup limits contain resource exhaustion inside the sandbox boundary."
                    ]
                }
            ]
        };

    /// <summary>
    /// Looks up the CMMC Level 1 controls mapped to the given CAISI CheckId.
    /// If a future check isn't in ControlMap yet, we safely return an empty list instead of crashing.
    /// </summary>
    public IReadOnlyList<RegulatoryControlAlignment> GetAlignmentsForCheck(string checkId)
    {
        return ControlMap.TryGetValue(checkId, out IReadOnlyList<RegulatoryControlAlignment>? alignments)
            ? alignments
            : [];
    }
}