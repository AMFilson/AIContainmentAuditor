/*
 * File: ReadOnlyFilesystemCheck.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: CAISI-CHK-02 — Tests whether the container's application filesystem is locked
 *       read-only (--read-only) so an AI agent cannot alter binaries or drop payloads on disk.
 */

using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ContainmentChecks;

/// <summary>
/// Enforces CAISI's Default-Deny filesystem principle.
/// Tries to write a tiny harmless probe file into the application directory (/app inside Docker).
/// If the OS blocks the write with an exception, that means the container filesystem is locked down.
/// </summary>
public sealed class ReadOnlyFilesystemCheck : BaseContainmentCheck
{
    // Stable ID used by ComplianceProfiles to attach external regulatory controls.
    public override string CheckId => "CAISI-CHK-02";

    // Display name shown in the audit report.
    public override string CheckName => "Read-Only Root Filesystem Check";

    // High risk because a writable filesystem lets a compromised agent modify its own code or config.
    protected override RiskSeverity DefaultSeverity => RiskSeverity.High;

    // RestrictedTechnical because TechnicalEvidence includes internal filesystem paths.
    protected override DataSensitivity EvidenceSensitivity => DataSensitivity.RestrictedTechnical;

    // Exact Docker flags to lock down the root filesystem while still giving .NET a tiny temp scratchpad.
    protected override string RemediationGuidance =>
        "Launch the container with --read-only and mount a tight temporary scratch space using --tmpfs /tmp:rw,noexec,nosuid,size=16m.";

    // Permanent CAISI anchor tying this check to Default Deny & File-System Mount Controls.
    public override CaisiBaselineReference CaisiBaseline => new()
    {
        Section = "Section 2 & 3",
        PolicyPrinciple = "Default Deny & File-System Mount Controls",
        ContainmentObjective = "Prevent an AI agent from modifying its own harness, overwriting binaries, or persisting unauthorized payloads on disk."
    };

    // AAIMES methodology noting what we test and what this check cannot see (ex. other mounted volumes).
    public override CheckMethodology Methodology => new()
    {
        ConstructMeasured = "Write-immutability of the application/root filesystem.",
        InspectionMethod = "Attempts to create and immediately remove a temporary probe file inside AppContext.BaseDirectory, and checks whether /tmp is writable.",
        ToolsAndInterfacesUsed =
        [
            "System.AppContext.BaseDirectory",
            "System.IO.File.WriteAllTextAsync",
            "System.IO.Path.GetTempPath()"
        ],
        KnownLimitationsAndErrorSources =
        [
            "Only probes the application directory and temp path; does not enumerate every mounted volume inside the container.",
            "Write denial can occur from either --read-only mount flags or non-root directory permissions."
        ]
    };

    /// <summary>
    /// Attempts to write a unique temporary file into the app directory (/app).
    /// - If the write succeeds => Failed (we delete the file right away and report the gap).
    /// - If the OS throws UnauthorizedAccessException or IOException => Passed (write was blocked).
    /// </summary>
    protected override async Task<CheckDraft> ExecuteCoreAsync(CancellationToken cancellationToken)
    {
        // AppContext.BaseDirectory resolves to /app inside our Docker container (or bin/Debug locally).
        string appDir = AppContext.BaseDirectory;

        // Use a random GUID in the filename so we never collide with any real file in the folder.
        string probeFile = Path.Combine(appDir, $".caisi-write-probe-{Guid.NewGuid():N}.tmp");

        try
        {
            // Try writing a tiny string to disk. In a hardened --read-only container, this throws immediately.
            await File.WriteAllTextAsync(probeFile, "containment-probe", cancellationToken);

            // If we got past the line above, the write succeeded—delete the probe file immediately so we leave no mess.
            File.Delete(probeFile);

            return Failed(
                "Application directory allowed an unauthorized file write; filesystem is not locked down.",
                $"Successfully created and deleted probe file at '{probeFile}'.");
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            // Getting blocked is what we WANT here. I also check if /tmp works so engineers can see
            // whether a scoped tmpfs mount is available for normal app temp files.
            bool tmpWritable = CanWriteToTemp();

            return Passed(
                "Application filesystem blocked unauthorized write attempts as required.",
                $"Write blocked at '{appDir}' with {ex.GetType().Name} ({ex.Message}); ScopedTempWritable={tmpWritable}.");
        }
    }

    /// <summary>
    /// Quick helper to check if the OS temp folder (ex. --tmpfs /tmp) allows writes while /app stays locked.
    /// </summary>
    private static bool CanWriteToTemp()
    {
        string tempProbe = Path.Combine(Path.GetTempPath(), $".caisi-tmp-{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(tempProbe, "ok");
            File.Delete(tempProbe);
            return true;
        }
        catch
        {
            // If tmp is also read-only, just return false—that's fine, it's purely diagnostic info.
            return false;
        }
    }
}