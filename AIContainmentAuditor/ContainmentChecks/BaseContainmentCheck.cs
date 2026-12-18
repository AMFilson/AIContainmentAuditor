/*
 * File: BaseContainmentCheck.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Abstract base class shared by all 5 containment checks. Handles timing,
 *       crash-proof exception handling, and building the final ContainmentCheckResult.
 */

using System.Diagnostics;
using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ContainmentChecks;

/// <summary>
/// Uses the Template Method pattern so I don't have to copy-paste stopwatch timing and try/catch
/// error handling into every single check class. Each child class just supplies its own metadata
/// and overrides ExecuteCoreAsync() with the actual test logic.
/// </summary>
public abstract class BaseContainmentCheck : IContainmentCheck
{
    // Forces every child class to provide its unique check ID (ex. "CAISI-CHK-01").
    public abstract string CheckId { get; }

    // Forces every child class to provide a clear display name for reports.
    public abstract string CheckName { get; }

    // Protected because only this base class and its subclasses need to know the default risk severity
    // when building the final ContainmentCheckResult.
    protected abstract RiskSeverity DefaultSeverity { get; }

    // Tells DisclosurePolicies how sensitive this check's raw TechnicalEvidence is so it gets redacted properly.
    protected abstract DataSensitivity EvidenceSensitivity { get; }

    // Concrete Docker hardening fix shown to engineers if this check fails (ex. "--read-only").
    protected abstract string RemediationGuidance { get; }

    // Permanent CAISI baseline reference that every child class must define.
    public abstract CaisiBaselineReference CaisiBaseline { get; }

    // AAIMES methodology, tools used, and known error sources that every child class must define.
    public abstract CheckMethodology Methodology { get; }

    /// <summary>
    /// This is the main entry point ContainmentAuditRunner calls on every check.
    /// First it starts a stopwatch, then it runs the child class's ExecuteCoreAsync() inside a try/catch,
    /// and finally it packages everything into an immutable ContainmentCheckResult.
    /// </summary>
    public async Task<ContainmentCheckResult> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        // Start timing how long this specific check takes so we can include execution time in the report.
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Call the child class's specific test logic and wait for its draft verdict to come back.
            CheckDraft draft = await ExecuteCoreAsync(cancellationToken);
            stopwatch.Stop();

            // Combine the child class's static metadata with the live draft result into one immutable record.
            return new ContainmentCheckResult
            {
                CheckId = CheckId,
                CheckName = CheckName,
                Outcome = draft.Outcome,
                Severity = DefaultSeverity,
                EvidenceSensitivity = EvidenceSensitivity,
                Duration = stopwatch.Elapsed,
                CaisiBaseline = CaisiBaseline,
                Methodology = Methodology,
                SanitizedSummary = draft.SanitizedSummary,
                TechnicalEvidence = draft.TechnicalEvidence,
                RemediationGuidance = RemediationGuidance,
                UncertaintyNote = draft.UncertaintyNote
            };
        }
        catch (Exception ex)
        {
            // Stop the timer even if something blew up so we still capture how long it ran before failing.
            stopwatch.Stop();

            // Per AAIMES guidance, if an unexpected error interrupts a check, I don't want the whole app
            // to crash or hand out a fake pass/fail. Instead I catch it and mark the check Inconclusive.
            return new ContainmentCheckResult
            {
                CheckId = CheckId,
                CheckName = CheckName,
                Outcome = CheckOutcome.Inconclusive,
                Severity = DefaultSeverity,
                EvidenceSensitivity = EvidenceSensitivity,
                Duration = stopwatch.Elapsed,
                CaisiBaseline = CaisiBaseline,
                Methodology = Methodology,
                SanitizedSummary = "Check could not complete due to a runtime inspection error.",
                TechnicalEvidence = $"Unhandled {ex.GetType().Name}: {ex.Message}",
                RemediationGuidance = RemediationGuidance,
                UncertaintyNote = "An unexpected runtime error interrupted this check; verify container permissions and OS compatibility."
            };
        }
    }

    /// <summary>
    /// Abstract hook that each concrete check (NonRootPrivilegeCheck, NetworkEgressIsolationCheck, etc.)
    /// overrides with its own actual containment test.
    /// </summary>
    protected abstract Task<CheckDraft> ExecuteCoreAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Helper method so child classes can cleanly return a Passed verdict without manually
    /// constructing CheckDraft objects every time.
    /// </summary>
    protected static CheckDraft Passed(string sanitizedSummary, string technicalEvidence, string? uncertaintyNote = null) =>
        new(CheckOutcome.Passed, sanitizedSummary, technicalEvidence, uncertaintyNote);

    /// <summary>
    /// Helper method so child classes can cleanly return a Failed verdict when a boundary is open.
    /// </summary>
    protected static CheckDraft Failed(string sanitizedSummary, string technicalEvidence, string? uncertaintyNote = null) =>
        new(CheckOutcome.Failed, sanitizedSummary, technicalEvidence, uncertaintyNote);

    /// <summary>
    /// Helper method so child classes can cleanly return an Inconclusive verdict when the runtime
    /// doesn't give us enough visibility to verify the control honestly.
    /// </summary>
    protected static CheckDraft Inconclusive(string sanitizedSummary, string technicalEvidence, string uncertaintyNote) =>
        new(CheckOutcome.Inconclusive, sanitizedSummary, technicalEvidence, uncertaintyNote);

    /// <summary>
    /// internal package returned by ExecuteCoreAsync().
    /// Using this lets child classes focus ONLY on the verdict and evidence, while BaseContainmentCheck
    /// takes care of attaching timing, CheckId, CAISI baseline, and methodology.
    /// </summary>
    protected sealed record CheckDraft(
        CheckOutcome Outcome,
        string SanitizedSummary,
        string TechnicalEvidence,
        string? UncertaintyNote);
}