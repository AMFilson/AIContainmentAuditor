/*
 * File: PlaintextSecretExposureCheck.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: CAISI-CHK-04 — Scans process environment variable NAMES for plaintext API keys,
 *       tokens, or passwords. Intentionally never reads or prints actual secret values.
 */

using System.Collections;
using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ContainmentChecks;

/// <summary>
/// Enforces CAISI Section 3's Credential Hygiene & Brokering guidance.
/// If raw API keys sit inside the container's environment variables, a prompt-injected AI agent
/// can easily read and steal them. This check flags suspicious variable names while practicing
/// selective disclosure itself by never reading or logging any secret values.
/// </summary>
public sealed class PlaintextSecretExposureCheck : BaseContainmentCheck
{
    // Substrings that almost always indicate someone passed a plaintext credential into the container (-e).
    private static readonly string[] SuspiciousKeyPatterns =
    [
        "API_KEY",
        "APIKEY",
        "SECRET",
        "TOKEN",
        "PASSWORD",
        "PASSWD",
        "PRIVATE_KEY",
        "ACCESS_KEY",
        "OPENAI_",
        "ANTHROPIC_",
        "CLAUDE_"
    ];

    // Stable ID used by ComplianceProfiles to map external credential/data-protection controls.
    public override string CheckId => "CAISI-CHK-04";

    // Display name shown in the audit report.
    public override string CheckName => "Plaintext Secret Exposure Check";

    // High risk because exposed credentials let an agent pivot outside the container using valid API keys.
    protected override RiskSeverity DefaultSeverity => RiskSeverity.High;

    // RestrictedTechnical because even listing variable names in TechnicalEvidence should stay internal-only.
    protected override DataSensitivity EvidenceSensitivity => DataSensitivity.RestrictedTechnical;

    // Concrete architectural fix aligned with CAISI Section 3 (external credential brokering).
    protected override string RemediationGuidance =>
        "Remove raw secrets from container environment variables (-e) and route model/tool auth through an external credential broker outside the agent's sandbox.";

    // Permanent CAISI anchor tying this check to Credential Hygiene & Brokering.
    public override CaisiBaselineReference CaisiBaseline => new()
    {
        Section = "Section 3",
        PolicyPrinciple = "Credential Hygiene & Brokering",
        ContainmentObjective = "Keep raw API keys and credentials out of the agent's reachable environment so prompt injection cannot exfiltrate them."
    };

    // AAIMES methodology noting both false negatives (generic names) and false positives (ex. MAX_TOKENS).
    public override CheckMethodology Methodology => new()
    {
        ConstructMeasured = "Presence of environment variables whose names match common plaintext credential patterns.",
        InspectionMethod = "Iterates over Environment.GetEnvironmentVariables() keys only (never reads values) and flags matches against high-risk credential naming patterns.",
        ToolsAndInterfacesUsed =
        [
            "System.Environment.GetEnvironmentVariables() (keys only)"
        ],
        KnownLimitationsAndErrorSources =
        [
            "Pattern-based key scanning can miss secrets stored under generic names (ex. 'MY_VAR') or inside mounted config files.",
            "Can produce false positives if a non-secret configuration variable happens to include words like 'TOKEN' (ex. 'MAX_TOKENS')."
        ]
    };

    /// <summary>
    /// Loops through every environment variable key in the running process and checks whether
    /// its name matches any pattern in SuspiciousKeyPatterns. Secret values are never touched.
    /// </summary>
    protected override Task<CheckDraft> ExecuteCoreAsync(CancellationToken cancellationToken)
    {
        // Collect any suspicious variable names we spot during the scan.
        List<string> flaggedNames = [];

        // Environment.GetEnvironmentVariables() returns an IDictionary of DictionaryEntry pairs (Key + Value).
        // I only ever touch entry.Key so the auditor itself can never accidentally leak a secret value.
        foreach (DictionaryEntry entry in Environment.GetEnvironmentVariables())
        {
            string? key = entry.Key?.ToString();
            if (string.IsNullOrWhiteSpace(key))
            {
                continue;
            }

            // Skip harmless LLM config vars like MAX_TOKENS so we don't trigger obvious false positives.
            if (key.Contains("MAX_TOKENS", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            // Check if the variable name contains any of our high-risk credential substrings (case-insensitive).
            bool looksLikeSecret = SuspiciousKeyPatterns.Any(pattern =>
                key.Contains(pattern, StringComparison.OrdinalIgnoreCase));

            if (looksLikeSecret)
            {
                flaggedNames.Add(key);
            }
        }

        // Zero hits means no obvious plaintext secrets were injected into the environment.
        if (flaggedNames.Count == 0)
        {
            return Task.FromResult(Passed(
                "No environment variables matching plaintext secret patterns were detected.",
                "Scanned process environment keys; 0 suspicious credential variable names found."));
        }

        // Sort alphabetically so the report output stays deterministic across runs.
        flaggedNames.Sort(StringComparer.OrdinalIgnoreCase);

        // SanitizedSummary only shares the count; TechnicalEvidence lists the variable names (never values)
        // and will automatically be redacted by DisclosurePolicies for Executive or Public audiences.
        return Task.FromResult(Failed(
            $"Detected {flaggedNames.Count} environment variable(s) matching plaintext credential patterns.",
            $"Flagged variable names (values intentionally not inspected): [{string.Join(", ", flaggedNames)}]"));
    }
}