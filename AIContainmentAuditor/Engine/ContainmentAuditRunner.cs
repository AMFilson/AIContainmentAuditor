/*
 * File: ContainmentAuditRunner.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Core audit engine that runs all registered CAISI containment checks, overlays
 *       the selected external ComplianceProfile, and applies AAIMES selective disclosure.
 */

using AIContainmentAuditor.ComplianceProfiles;
using AIContainmentAuditor.ContainmentChecks;
using AIContainmentAuditor.DisclosurePolicies;
using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.Engine;

/// <summary>
/// Ties all of our layers together using Constructor Dependency Injection:
/// 1. Captures the live environment snapshot via RuntimeEnvironmentCollector.
/// 2. Loops through every IContainmentCheck polymorphically and executes it.
/// 3. Attaches external regulatory controls from the active IComplianceAlignmentProfile
///    while keeping each check's permanent CAISI baseline completely separate.
/// 4. Filters the completed report through the active IReportDisclosurePolicy before returning it.
/// </summary>
public sealed class ContainmentAuditRunner
{
    // All technical containment checks to run (injected through the constructor so we follow Dependency Inversion).
    private readonly IReadOnlyList<IContainmentCheck> _registeredChecks;

    // Helper service that captures the OS/kernel/container configuration snapshot.
    private readonly RuntimeEnvironmentCollector _environmentCollector;

    // System-wide caveats included on EVERY report to honor both CAISI Section 3 and AAIMES honesty guidelines.
    private static readonly IReadOnlyList<string> StandardGlobalLimitations =
    [
        "CAISI Section 3 Kernel-Sharing Caveat: Standard Docker containers share the host Linux kernel and are NOT a standalone security boundary for high-risk or cyber-capable autonomous AI agents. Pair hardened containers with hardware-isolated VMs or microVMs (ex. Firecracker or gVisor) for defense-in-depth.",
        "Point-in-Time Snapshot: Passing these checks verifies the container configuration at execution time only; runtime drift, host misconfigurations, or post-audit flag changes are outside scope.",
        "Technical Scope Only: Automated container probes do not verify human-in-the-loop (HITL) stop controls, organizational governance, or physical security requirements."
    ];

    /// <summary>
    /// Constructor taking the list of containment checks and the environment collector.
    /// Converting the enumerable to a list up front locks the check sequence for the runner's lifetime.
    /// </summary>
    public ContainmentAuditRunner(
        IEnumerable<IContainmentCheck> containmentChecks,
        RuntimeEnvironmentCollector environmentCollector)
    {
        _registeredChecks = containmentChecks.ToList();
        _environmentCollector = environmentCollector;
    }

    /// <summary>
    /// Executes the full end-to-end containment audit pipeline and returns the final
    /// audience-filtered ContainmentAuditReport ready for Console or JSON rendering.
    /// </summary>
    public async Task<ContainmentAuditReport> RunAuditAsync(
        EvaluationContext evaluationContext,
        IComplianceAlignmentProfile complianceProfile,
        IReportDisclosurePolicy disclosurePolicy,
        CancellationToken cancellationToken = default)
    {
        // Step 1: Capture the exact system/container setup before running any checks.
        RuntimeEnvironmentSnapshot capturedEnvironment = _environmentCollector.Capture();

        // Step 2: Run every registered CAISI containment check and overlay the active compliance profile.
        List<ContainmentCheckResult> enrichedCheckResults = [];

        foreach (IContainmentCheck currentCheck in _registeredChecks)
        {
            // Execute the technical check (BaseContainmentCheck handles timing and crash protection).
            ContainmentCheckResult rawCheckResult = await currentCheck.ExecuteAsync(cancellationToken);

            // Ask the active external ComplianceProfile which statutory controls map to this CheckId.
            // In CAISI-Only mode this returns an empty list; in CMMC or Ontario EDSTA mode it returns real mappings.
            IReadOnlyList<RegulatoryControlAlignment> externalControlMappings =
                complianceProfile.GetAlignmentsForCheck(rawCheckResult.CheckId);

            // Attach the external mappings using a 'with' expression so the raw result stays immutable.
            enrichedCheckResults.Add(rawCheckResult with
            {
                RegulatoryAlignments = externalControlMappings
            });
        }

        // Step 3: Build a short, readable unique ReportId (ex. "CAISI-20261218-A3F91C").
        string uniqueReportId = $"CAISI-{DateTimeOffset.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        // Step 4: Package the raw (unredacted) audit report with all context, results, and limitations.
        var rawAuditReport = new ContainmentAuditReport
        {
            ReportId = uniqueReportId,
            Context = evaluationContext,
            Environment = capturedEnvironment,
            ActiveComplianceProfileName = complianceProfile.DisplayName,
            ComplianceProfileLimitationNote = complianceProfile.RegulatoryLimitationNote,
            Results = enrichedCheckResults,
            GlobalContainmentLimitations = StandardGlobalLimitations
        };

        // Step 5: Pass the raw report through the selected AAIMES selective disclosure policy
        // so sensitive internals are redacted BEFORE anything hits a renderer.
        return disclosurePolicy.ApplyDisclosure(rawAuditReport);
    }
}