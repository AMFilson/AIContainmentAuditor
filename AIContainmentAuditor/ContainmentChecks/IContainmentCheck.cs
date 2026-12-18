/*
 * File: IContainmentCheck.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Interface contract that every technical containment check has to implement so
 *       ContainmentAuditRunner can loop through all of them without caring about their internals.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ContainmentChecks;

/// <summary>
/// Common contract for every technical containment check in the project.
/// By making every check implement this interface, ContainmentAuditRunner can just hold a list
/// of IContainmentCheck objects and call ExecuteAsync() on each one. That way if I want to add
/// a 6th or 7th check later, I don't have to touch the runner at all (Open/Closed Principle).
/// </summary>
public interface IContainmentCheck
{
    // Stable ID for this check (ex. "CAISI-CHK-01"). ComplianceProfiles use this ID as a lookup key
    // to figure out which external regulatory controls (CMMC, Bill 194, etc.) map onto this check.
    string CheckId { get; }

    // Human-readable title for the check that gets printed in the console and JSON reports.
    string CheckName { get; }

    // Permanent CAISI guideline anchor. Every check has to declare which CAISI rule it enforces
    // so the baseline stays completely separate from external regulations.
    CaisiBaselineReference CaisiBaseline { get; }

    // AAIMES methodology block documenting what this check measures, what tools it reads, and its blind spots.
    CheckMethodology Methodology { get; }

    /// <summary>
    /// Runs the technical containment test asynchronously and returns a finished ContainmentCheckResult
    /// with the verdict, timing, safe summary, and raw technical evidence.
    /// </summary>
    Task<ContainmentCheckResult> ExecuteAsync(CancellationToken cancellationToken = default);
}