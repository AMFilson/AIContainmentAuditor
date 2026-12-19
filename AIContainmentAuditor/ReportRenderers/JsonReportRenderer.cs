/*
  * File: JsonReportRenderer.cs
  * Date: Dec 18th 2026
  * Author: Andrew Filson Jr
  * Desc: Serializes a disclosed ContainmentAuditReport into clean, indented JSON
  *       for CI/CD pipelines, automated gates, or compliance evidence archives.
  */

using System.Text.Json;
using System.Text.Json.Serialization;
using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ReportRenderers;

/// <summary>
/// Machine-readable JSON renderer (--format=json).
/// Uses System.Text.Json with JsonStringEnumConverter so enum values serialize as clear text
/// (ex. "Passed", "Defense", "RegulatorPublic") instead of confusing raw numbers.
/// </summary>
public sealed class JsonReportRenderer : IAuditReportRenderer
{
    // Shared serializer options cached as static readonly (recommended by Microsoft for performance).
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        // Pretty-print with indentation so both humans and scripts can inspect the JSON easily.
        WriteIndented = true,

        // Convert enums to their string names instead of integer values (0, 1, 2).
        Converters = { new JsonStringEnumConverter() }
    };

    // CLI key: --format=json
    public string FormatKey => "json";

    /// <summary>
    /// Converts the disclosed ContainmentAuditReport directly into an indented JSON string.
    /// </summary>
    public string Render(ContainmentAuditReport auditReport)
    {
        return JsonSerializer.Serialize(auditReport, SerializerOptions);
    }
}