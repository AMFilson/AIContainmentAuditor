/*
 * File: ConsoleReportRenderer.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Formats a ContainmentAuditReport into a clean, structured terminal report
 *       that clearly separates the permanent CAISI baseline from external regulatory overlays.
 */

using System.Text;
using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ReportRenderers;

/// <summary>
/// Human-readable terminal renderer (--format=console).
/// Uses StringBuilder (reportBuilder) so we assemble the entire report cleanly in memory before printing it once.
/// </summary>
public sealed class ConsoleReportRenderer : IAuditReportRenderer
{
    // CLI key: --format=console
    public string FormatKey => "console";

    /// <summary>
    /// Builds a structured, multi-section text report covering AAIMES governance context,
    /// system snapshot, individual check results (CAISI vs. External Regs), limitations, and redactions.
    /// </summary>
    public string Render(ContainmentAuditReport auditReport)
    {
        var reportBuilder = new StringBuilder();
        string majorDivider = new('=', 78);
        string sectionDivider = new('-', 78);

        // --- BANNER & OVERALL VERDICT ---
        reportBuilder.AppendLine(majorDivider);
        reportBuilder.AppendLine("  AI AGENT CONTAINMENT AUDIT REPORT (CAISI / AAIMES ALIGNED)");
        reportBuilder.AppendLine(majorDivider);
        reportBuilder.AppendLine($"  Report ID        : {auditReport.ReportId}");
        reportBuilder.AppendLine($"  Overall Verdict  : {(auditReport.MeetsContainmentBaseline ? "[PASS] CONTAINED — MEETS CAISI BASELINE" : "[FAIL] NOT CONTAINED — HARDENING REQUIRED")}");
        reportBuilder.AppendLine($"  Check Summary    : {auditReport.PassedCount} Passed | {auditReport.FailedCount} Failed | {auditReport.InconclusiveCount} Inconclusive (Total: {auditReport.Results.Count})");
        reportBuilder.AppendLine(majorDivider);
        reportBuilder.AppendLine();

        // --- SECTION 1: AAIMES EVALUATION CONTEXT ---
        reportBuilder.AppendLine("1. EVALUATION CONTEXT & GOVERNANCE (AAIMES)");
        reportBuilder.AppendLine(sectionDivider);
        reportBuilder.AppendLine($"  Purpose          : {auditReport.Context.EvaluationPurpose}");
        reportBuilder.AppendLine($"  Context of Use   : {auditReport.Context.ContextOfUse}");
        reportBuilder.AppendLine($"  Client Party     : {auditReport.Context.ClientParty}");
        reportBuilder.AppendLine($"  Target Sector    : {auditReport.Context.Sector}");
        reportBuilder.AppendLine($"  Compliance Mode  : {auditReport.ActiveComplianceProfileName}");
        reportBuilder.AppendLine($"  Audience Tier    : {auditReport.Context.TargetAudience}");
        reportBuilder.AppendLine($"  Evaluator        : {auditReport.Context.EvaluatorIdentity}");
        reportBuilder.AppendLine($"  COI Disclosure   : {auditReport.Context.ConflictOfInterestDisclosure}");
        reportBuilder.AppendLine();

        // --- SECTION 2: CAPTURED SYSTEM CONFIGURATION ---
        reportBuilder.AppendLine("2. RUNTIME ENVIRONMENT SNAPSHOT (REPRODUCIBILITY)");
        reportBuilder.AppendLine(sectionDivider);
        reportBuilder.AppendLine($"  Captured (UTC)   : {auditReport.Environment.CapturedAtUtc:yyyy-MM-dd HH:mm:ss} UTC");
        reportBuilder.AppendLine($"  In Container     : {(auditReport.Environment.IsRunningInContainer ? "Yes" : "No (Host / Local Run)")}");
        reportBuilder.AppendLine($"  OS / Arch        : {auditReport.Environment.OsDescription} ({auditReport.Environment.Architecture})");
        reportBuilder.AppendLine($"  .NET Runtime     : {auditReport.Environment.DotNetVersion}");
        reportBuilder.AppendLine($"  Hostname         : {auditReport.Environment.Hostname}");
        reportBuilder.AppendLine($"  Kernel Info      : {auditReport.Environment.KernelInfo}");
        reportBuilder.AppendLine();

        // --- SECTION 3: CONTAINMENT CHECK FINDINGS ---
        reportBuilder.AppendLine("3. TECHNICAL CONTAINMENT CHECK RESULTS");
        reportBuilder.AppendLine(sectionDivider);

        foreach (ContainmentCheckResult checkResult in auditReport.Results)
        {
            // Format a clear status badge for quick visual scanning in the terminal.
            string statusBadge = checkResult.Outcome switch
            {
                CheckOutcome.Passed => "[PASS]",
                CheckOutcome.Failed => "[FAIL]",
                _ => "[INCONCLUSIVE]"
            };

            reportBuilder.AppendLine($"{statusBadge} {checkResult.CheckId} — {checkResult.CheckName}");
            reportBuilder.AppendLine($"  Severity / Time  : {checkResult.Severity} | {checkResult.Duration.TotalMilliseconds:F1} ms");

            // Always show the permanent CAISI baseline in its own dedicated block.
            reportBuilder.AppendLine($"  CAISI Baseline   : {checkResult.CaisiBaseline.Section} — {checkResult.CaisiBaseline.PolicyPrinciple}");
            reportBuilder.AppendLine($"    Objective      : {checkResult.CaisiBaseline.ContainmentObjective}");

            // Show external regulatory mappings separately so CAISI and statutory frameworks never blur together.
            if (checkResult.RegulatoryAlignments.Count > 0)
            {
                reportBuilder.AppendLine("  Regulatory Map   :");
                foreach (RegulatoryControlAlignment regulatoryMapping in checkResult.RegulatoryAlignments)
                {
                    reportBuilder.AppendLine($"    - [{regulatoryMapping.ControlId}] {regulatoryMapping.ControlTitle} ({regulatoryMapping.FrameworkName})");
                    foreach (string assessmentObjective in regulatoryMapping.AssessmentObjectives)
                    {
                        reportBuilder.AppendLine($"        * Objective: {assessmentObjective}");
                    }
                }
            }
            else
            {
                reportBuilder.AppendLine("  Regulatory Map   : None (CAISI Baseline Only mode)");
            }

            // Show both the audience-safe summary and the (possibly redacted) technical evidence.
            reportBuilder.AppendLine($"  Summary          : {checkResult.SanitizedSummary}");
            reportBuilder.AppendLine($"  Evidence         : {checkResult.TechnicalEvidence}");

            // Only show remediation guidance if the check did NOT pass.
            if (checkResult.Outcome != CheckOutcome.Passed)
            {
                reportBuilder.AppendLine($"  Remediation      : {checkResult.RemediationGuidance}");
            }

            // Show the AAIMES uncertainty note whenever the check was inconclusive or had partial visibility.
            if (!string.IsNullOrWhiteSpace(checkResult.UncertaintyNote))
            {
                reportBuilder.AppendLine($"  Uncertainty      : {checkResult.UncertaintyNote}");
            }

            // Briefly summarize methodology & tools for AAIMES transparency.
            reportBuilder.AppendLine($"  Methodology      : {checkResult.Methodology.ConstructMeasured}");
            reportBuilder.AppendLine($"    Tools Used     : {string.Join(", ", checkResult.Methodology.ToolsAndInterfacesUsed)}");
            reportBuilder.AppendLine();
        }

        // --- SECTION 4: LIMITATIONS & STATUTORY CAVEATS ---
        reportBuilder.AppendLine("4. LIMITATIONS, UNCERTAINTY & STATUTORY CAVEATS (AAIMES)");
        reportBuilder.AppendLine(sectionDivider);

        if (!string.IsNullOrWhiteSpace(auditReport.ComplianceProfileLimitationNote))
        {
            reportBuilder.AppendLine($"  [Compliance Mode Note] {auditReport.ComplianceProfileLimitationNote}");
            reportBuilder.AppendLine();
        }

        foreach (string globalLimitation in auditReport.GlobalContainmentLimitations)
        {
            reportBuilder.AppendLine($"  - {globalLimitation}");
        }
        reportBuilder.AppendLine();

        // --- SECTION 5: SELECTIVE DISCLOSURE REDACTION LOG ---
        reportBuilder.AppendLine("5. APPLIED SELECTIVE DISCLOSURE RULES (AAIMES)");
        reportBuilder.AppendLine(sectionDivider);
        foreach (string appliedRedaction in auditReport.AppliedDisclosureRedactions)
        {
            reportBuilder.AppendLine($"  - {appliedRedaction}");
        }
        reportBuilder.AppendLine(majorDivider);

        return reportBuilder.ToString();
    }
}