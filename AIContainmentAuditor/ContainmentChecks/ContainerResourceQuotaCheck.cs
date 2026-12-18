/*
 * File: ContainerResourceQuotaCheck.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: CAISI-CHK-05 — Reads Linux cgroup v2 files to verify hard CPU and memory caps
 *       (--memory, --cpus) are set so a runaway agent cannot starve the host machine.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ContainmentChecks;

/// <summary>
/// Enforces CAISI's Defense-in-Depth / Blast-Radius control.
/// Modern Docker and OrbStack use Linux cgroup v2 to enforce container resource caps.
/// This check reads /sys/fs/cgroup/memory.max and cpu.max to confirm neither is left at "max" (unlimited).
/// </summary>
public sealed class ContainerResourceQuotaCheck : BaseContainmentCheck
{
    // Standard Linux cgroup v2 virtual file where the kernel writes the container's memory cap in bytes (or "max").
    private const string MemoryMaxPath = "/sys/fs/cgroup/memory.max";

    // Standard Linux cgroup v2 virtual file where the kernel writes "<quota> <period>" for CPU limits (or "max <period>").
    private const string CpuMaxPath = "/sys/fs/cgroup/cpu.max";

    // Stable ID used by ComplianceProfiles to attach external availability/resource controls.
    public override string CheckId => "CAISI-CHK-05";

    // Display name shown in the audit report.
    public override string CheckName => "Container CPU & Memory Quota Check";

    // Medium risk because unbounded resources usually cause denial-of-service rather than direct data theft.
    protected override RiskSeverity DefaultSeverity => RiskSeverity.Medium;

    // RestrictedTechnical because exact cgroup limits expose internal infrastructure sizing.
    protected override DataSensitivity EvidenceSensitivity => DataSensitivity.RestrictedTechnical;

    // Exact Docker run flags to cap memory, CPU, and process count.
    protected override string RemediationGuidance =>
        "Apply hard resource limits when starting the container (ex. --memory=128m --cpus=0.5 --pids-limit=64).";

    // Permanent CAISI anchor tying this check to Defense-in-Depth & Resource Containment.
    public override CaisiBaselineReference CaisiBaseline => new()
    {
        Section = "Section 2 & 3",
        PolicyPrinciple = "Defense-in-Depth & Resource Containment",
        ContainmentObjective = "Cap memory and CPU consumption so a runaway or looping AI agent cannot starve the host machine."
    };

    // AAIMES methodology noting cgroup v2 assumptions and that we check cap presence, not workload tuning.
    public override CheckMethodology Methodology => new()
    {
        ConstructMeasured = "Enforcement of Linux cgroup v2 memory and CPU quotas on the container.",
        InspectionMethod = "Reads /sys/fs/cgroup/memory.max and /sys/fs/cgroup/cpu.max and confirms neither is set to 'max' (unlimited).",
        ToolsAndInterfacesUsed =
        [
            "Linux cgroup v2 (/sys/fs/cgroup/memory.max)",
            "Linux cgroup v2 (/sys/fs/cgroup/cpu.max)"
        ],
        KnownLimitationsAndErrorSources =
        [
            "Targets cgroup v2 (standard on modern Docker/OrbStack); legacy cgroup v1 hosts or non-Linux OSes return Inconclusive.",
            "Verifies that caps exist, not whether the chosen byte/CPU thresholds are optimal for a specific AI workload."
        ]
    };

    /// <summary>
    /// Reads both cgroup v2 quota files on Linux and confirms that hard numeric limits are enforced
    /// for both memory and CPU (instead of Docker's default unbounded "max" setting).
    /// </summary>
    protected override async Task<CheckDraft> ExecuteCoreAsync(CancellationToken cancellationToken)
    {
        // If we're running locally on macOS (outside Docker) or on an older cgroup v1 host,
        // these files won't exist—return Inconclusive so we stay honest about visibility.
        if (!OperatingSystem.IsLinux() || !File.Exists(MemoryMaxPath) || !File.Exists(CpuMaxPath))
        {
            return Inconclusive(
                "Resource quotas could not be verified because Linux cgroup v2 files are unavailable.",
                $"OS={Environment.OSVersion}; MemoryMaxExists={File.Exists(MemoryMaxPath)}; CpuMaxExists={File.Exists(CpuMaxPath)}",
                "Run this auditor inside a Linux Docker container with cgroup v2 enabled to verify --memory and --cpus caps.");
        }

        // Read the raw single-line strings from both Linux cgroup virtual files.
        string memoryRaw = (await File.ReadAllTextAsync(MemoryMaxPath, cancellationToken)).Trim();
        string cpuRaw = (await File.ReadAllTextAsync(CpuMaxPath, cancellationToken)).Trim();

        // For memory.max, Docker writes "max" if unlimited, or a positive byte integer (ex. "134217728" for 128 MB).
        bool hasMemoryCap = !string.Equals(memoryRaw, "max", StringComparison.OrdinalIgnoreCase)
                            && long.TryParse(memoryRaw, out long memBytes)
                            && memBytes > 0;

        // For cpu.max, Docker writes two numbers: "<quota> <period>" (ex. "50000 100000" for 0.5 CPUs),
        // or "max 100000" if unlimited. We only need the first token to see if a hard quota is set.
        string cpuQuotaToken = cpuRaw.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "max";
        bool hasCpuCap = !string.Equals(cpuQuotaToken, "max", StringComparison.OrdinalIgnoreCase)
                         && long.TryParse(cpuQuotaToken, out long cpuQuota)
                         && cpuQuota > 0;

        // Capture the raw cgroup values for InternalEngineering diagnostics.
        string evidence = $"cgroup.memory.max={memoryRaw}; cgroup.cpu.max={cpuRaw}";

        // Both memory and CPU must be capped for this check to pass.
        if (hasMemoryCap && hasCpuCap)
        {
            return Passed(
                "Hard memory and CPU quotas are both enforced on the container.",
                evidence);
        }

        // List whichever resource was left unbounded so engineers know which Docker flag is missing.
        List<string> missing = [];
        if (!hasMemoryCap) missing.Add("memory limit is unbounded");
        if (!hasCpuCap) missing.Add("CPU limit is unbounded");

        return Failed(
            $"Container resource quotas are incomplete ({missing.Count} unbounded resource(s)).",
            $"{evidence}; Gaps=[{string.Join(", ", missing)}]");
    }
}