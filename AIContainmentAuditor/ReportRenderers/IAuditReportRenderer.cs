/*
 * File: IAuditReportRenderer.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Interface contract for formatting a disclosed ContainmentAuditReport into
 *       different output formats (ex. human-readable Console text or machine-readable JSON).
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ReportRenderers;

/// <summary>
/// Strategy interface for report output.
/// Returning a string (instead of printing directly to Console) keeps renderers clean and reusable
/// whether Program.cs prints to the terminal or saves to a mounted Docker volume.
/// </summary>
public interface IAuditReportRenderer
{
    // Short CLI key used to pick this renderer via --format (ex. "console" or "json").
    string FormatKey { get; }

    /// <summary>
    /// Converts a finished, disclosure-filtered ContainmentAuditReport into its final output string.
    /// </summary>
    string Render(ContainmentAuditReport auditReport);
}