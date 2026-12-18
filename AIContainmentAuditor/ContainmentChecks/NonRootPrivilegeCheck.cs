/*
 * File: NonRootPrivilegeCheck.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: CAISI-CHK-01 — Checks Linux /proc/self/status to confirm the container is NOT
 *       running as root (UID 0), has NoNewPrivs locked on, and dropped all Linux capabilities.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ContainmentChecks;

/// <summary>
/// Enforces CAISI's Least Privilege policy.
/// On Linux, the kernel exposes the current process's user ID and capabilities inside /proc/self/status.
/// This check reads that file to verify that an AI agent running in this container wouldn't have root
/// power or leftover Linux capabilities it could abuse.
/// </summary>
public sealed class NonRootPrivilegeCheck : BaseContainmentCheck
{
    // Stable ID used by ComplianceProfiles (ex. CmmcLevel1DefenseProfile) to map AC.L1-3.1.1 / 3.1.2.
    public override string CheckId => "CAISI-CHK-01";

    // Display name shown in console and JSON audit reports.
    public override string CheckName => "Non-Root & Dropped Capabilities Check";

    // Marked Critical because running as root inside a container makes container escapes far more dangerous.
    protected override RiskSeverity DefaultSeverity => RiskSeverity.Critical;

    // Marked RestrictedTechnical because raw UID and Linux capability bitmasks shouldn't go into public reports.
    protected override DataSensitivity EvidenceSensitivity => DataSensitivity.RestrictedTechnical;

    // Exact Dockerfile and docker run flags engineers need to fix a failure here.
    protected override string RemediationGuidance =>
        "Run as a non-root user (USER $APP_UID in Dockerfile) and pass --cap-drop=ALL --security-opt=no-new-privileges:true to docker run.";

    // Permanent CAISI anchor tying this check to Least Privilege.
    public override CaisiBaselineReference CaisiBaseline => new()
    {
        Section = "Section 2 & 3",
        PolicyPrinciple = "Least Privilege (PoLP)",
        ContainmentObjective = "Prevent an AI agent or compromised process from executing with root privileges or escalating Linux capabilities."
    };

    // AAIMES methodology explaining what we inspect and noting the Linux/kernel limitations honestly.
    public override CheckMethodology Methodology => new()
    {
        ConstructMeasured = "Process execution privilege level, privilege-escalation lock, and effective Linux capabilities.",
        InspectionMethod = "Reads Uid, NoNewPrivs, and CapEff entries directly from /proc/self/status inside the running process.",
        ToolsAndInterfacesUsed =
        [
            "Linux procfs (/proc/self/status)",
            "System.OperatingSystem.IsLinux()",
            "System.IO.File.ReadAllLinesAsync"
        ],
        KnownLimitationsAndErrorSources =
        [
            "Only verifiable on Linux kernels; running directly on macOS or Windows returns Inconclusive.",
            "Dropping container capabilities reduces attack surface, but does not eliminate host kernel vulnerabilities (CAISI Section 3)."
        ]
    };

    /// <summary>
    /// Reads /proc/self/status on Linux and verifies three separate least-privilege conditions:
    /// 1. Effective UID is not 0 (not root)
    /// 2. NoNewPrivs is set to 1 (process cannot gain extra privileges via setuid binaries)
    /// 3. CapEff is all zeros (all Linux kernel capabilities have been dropped)
    /// </summary>
    protected override async Task<CheckDraft> ExecuteCoreAsync(CancellationToken cancellationToken)
    {
        // If I run this directly on my Mac in Rider instead of inside a Linux Docker container,
        // /proc/self/status won't exist. Rather than faking a fail, I return Inconclusive.
        if (!OperatingSystem.IsLinux() || !File.Exists("/proc/self/status"))
        {
            return Inconclusive(
                "Privilege isolation could not be verified outside a Linux container.",
                $"OS={Environment.OSVersion}; /proc/self/status not present.",
                "Run this auditor inside a Linux Docker container to inspect real UID, NoNewPrivs, and Linux capabilities.");
        }

        // Read every line of /proc/self/status so we can pull out the three security fields we care about.
        string[] lines = await File.ReadAllLinesAsync("/proc/self/status", cancellationToken);

        // Grab the effective user ID (0 = root, anything else like 1654 = non-root .NET app user).
        int effectiveUid = ParseEffectiveUid(lines);

        // Grab NoNewPrivs ("1" means the kernel blocks this process from ever escalating privileges).
        bool noNewPrivs = ParseStatusValue(lines, "NoNewPrivs:") == "1";

        // Grab CapEff (a 16-char hex bitmask of active Linux capabilities; "0000000000000000" means zero caps).
        string capEff = ParseStatusValue(lines, "CapEff:") ?? "unknown";

        // If we strip all '0' characters from the hex string and nothing is left, every capability is dropped.
        bool allCapsDropped = capEff.Trim('0').Length == 0 && capEff.Length > 0;

        // Effective UID must be greater than 0 (we also reject -1 in case parsing failed).
        bool isNonRoot = effectiveUid > 0;

        // Build the raw technical string for InternalEngineering (will be redacted for Executive/Public views).
        string evidence = $"EffectiveUID={effectiveUid}; NoNewPrivs={noNewPrivs}; CapEff=0x{capEff}";

        // All three conditions have to hold for Least Privilege to pass.
        if (isNonRoot && noNewPrivs && allCapsDropped)
        {
            return Passed(
                "Process is running as a non-root user with NoNewPrivs enabled and all Linux capabilities dropped.",
                evidence);
        }

        // Track whichever specific privilege rules failed so engineers get an exact checklist to fix.
        List<string> gaps = [];
        if (!isNonRoot) gaps.Add("running as root (UID 0) or unreadable UID");
        if (!noNewPrivs) gaps.Add("NoNewPrivs is disabled");
        if (!allCapsDropped) gaps.Add("residual Linux capabilities are still granted");

        return Failed(
            $"Least-privilege boundary is incomplete ({gaps.Count} hardening gap(s) detected).",
            $"{evidence}; Gaps=[{string.Join(", ", gaps)}]");
    }

    /// <summary>
    /// Searches /proc/self/status lines for a matching prefix (ex. "NoNewPrivs:")
    /// and returns the trimmed value sitting after the colon.
    /// </summary>
    private static string? ParseStatusValue(string[] lines, string prefix)
    {
        foreach (string line in lines)
        {
            if (line.StartsWith(prefix, StringComparison.Ordinal))
            {
                // Slice off the prefix (ex. "NoNewPrivs:") and trim tabs/spaces to get just the value.
                return line[prefix.Length..].Trim();
            }
        }

        return null;
    }

    /// <summary>
    /// Parses the "Uid:" line from /proc/self/status.
    /// Linux prints 4 numbers on that line: Real, Effective, Saved, and Filesystem UID.
    /// Index 1 is the Effective UID, which is the one the kernel actually uses for permission checks.
    /// </summary>
    private static int ParseEffectiveUid(string[] lines)
    {
        string? uidLine = ParseStatusValue(lines, "Uid:");
        if (string.IsNullOrWhiteSpace(uidLine))
        {
            return -1;
        }

        // Split on tabs or spaces and drop empty pieces so index [1] reliably gives us Effective UID.
        string[] parts = uidLine.Split(['\t', ' '], StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2 && int.TryParse(parts[1], out int euid) ? euid : -1;
    }
}