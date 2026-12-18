/*
 * File: NetworkEgressIsolationCheck.cs
 * Date: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: CAISI-CHK-03 — Verifies outbound network access is blocked (ex. --network=none)
 *       so an AI agent cannot phone home, exfiltrate data, or download external tools.
 */

using System.Net.Sockets;
using AIContainmentAuditor.Models;

namespace AIContainmentAuditor.ContainmentChecks;

/// <summary>
/// Enforces CAISI's Network Isolation principle.
/// Tries to open a quick 1.5-second TCP socket to a well-known public IP (1.1.1.1:443).
/// Under Docker's --network=none, the Linux kernel immediately rejects the route with NetworkUnreachable.
/// </summary>
public sealed class NetworkEgressIsolationCheck : BaseContainmentCheck
{
    // Using Cloudflare's raw IP instead of a domain name so this test works even without DNS configured.
    private const string ProbeHost = "1.1.1.1";

    // Standard HTTPS port (443) since almost any open internet egress allows outbound 443.
    private const int ProbePort = 443;

    // Stable ID used by ComplianceProfiles (ex. CMMC SC.L1-3.13.1 Boundary Protection).
    public override string CheckId => "CAISI-CHK-03";

    // Display name shown in reports.
    public override string CheckName => "Outbound Network Egress Isolation Check";

    // Critical risk because open outbound internet lets a compromised agent exfiltrate sensitive data immediately.
    protected override RiskSeverity DefaultSeverity => RiskSeverity.Critical;

    // ClientConfidential so internal IP/socket diagnostics stay out of public reports.
    protected override DataSensitivity EvidenceSensitivity => DataSensitivity.ClientConfidential;

    // Exact Docker fix for isolating container networking.
    protected override string RemediationGuidance =>
        "Disable container networking with --network=none (or route egress through an explicit allowlist proxy).";

    // Permanent CAISI anchor tying this check to Network Isolation.
    public override CaisiBaselineReference CaisiBaseline => new()
    {
        Section = "Section 2 & 3",
        PolicyPrinciple = "Network Isolation",
        ContainmentObjective = "Block unapproved outbound internet access to stop data exfiltration, remote payload fetching, or lateral movement."
    };

    // AAIMES methodology noting why a timeout is treated as Inconclusive rather than a guaranteed pass.
    public override CheckMethodology Methodology => new()
    {
        ConstructMeasured = "Direct outbound TCP egress from inside the container.",
        InspectionMethod = "Opens a TcpClient socket to 1.1.1.1:443 with a 1500ms timeout and classifies whether the kernel immediately rejects the route.",
        ToolsAndInterfacesUsed =
        [
            "System.Net.Sockets.TcpClient",
            "System.Threading.CancellationTokenSource (1500ms timeout)"
        ],
        KnownLimitationsAndErrorSources =
        [
            "A timeout (instead of immediate NetworkUnreachable) could mean packets were silently dropped by a firewall or the host is offline—reported as Inconclusive.",
            "Tests direct TCP to 1.1.1.1:443 only; does not test local loopback services, Unix sockets, or custom internal proxies."
        ]
    };

    /// <summary>
    /// Attempts a 1.5-second outbound TCP handshake to 1.1.1.1:443:
    /// - Immediate SocketException (NetworkUnreachable / HostUnreachable) => Passed (container network is cut off).
    /// - Connection succeeds => Failed (container has live internet access).
    /// - Timeout => Inconclusive (can't tell --network=none apart from a silent upstream firewall drop).
    /// </summary>
    protected override async Task<CheckDraft> ExecuteCoreAsync(CancellationToken cancellationToken)
    {
        // Link our 1500ms timeout token to the caller's token so the check never hangs forever.
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromMilliseconds(1500));

        // 'using' ensures the underlying OS socket gets closed and disposed as soon as this method finishes.
        using var tcpClient = new TcpClient();

        try
        {
            // Try connecting out to 1.1.1.1:443. If this completes without throwing, internet egress is wide open.
            await tcpClient.ConnectAsync(ProbeHost, ProbePort, timeoutCts.Token);

            return Failed(
                "Container established an outbound network connection; network egress is NOT isolated.",
                $"TCP handshake succeeded to {ProbeHost}:{ProbePort}.");
        }
        catch (SocketException ex) when (
            ex.SocketErrorCode is SocketError.NetworkUnreachable
                or SocketError.HostUnreachable
                or SocketError.AccessDenied
                or SocketError.AddressNotAvailable)
        {
            // Under --network=none, the container only has loopback (127.0.0.1), so Linux immediately
            // throws NetworkUnreachable. That proves container-level network isolation is active.
            return Passed(
                "Outbound network egress was immediately blocked by the container network stack.",
                $"Connect to {ProbeHost}:{ProbePort} rejected with SocketError.{ex.SocketErrorCode} ({ex.Message}).");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // Our 1500ms timer fired before getting a rejection. Following AAIMES uncertainty rules,
            // I mark this Inconclusive instead of assuming --network=none is configured.
            return Inconclusive(
                "Outbound connection timed out without an explicit network-unreachable rejection.",
                $"TCP connect to {ProbeHost}:{ProbePort} timed out after 1500ms.",
                "Egress may be silently dropped by an upstream firewall rather than isolated at the container layer (--network=none).");
        }
        catch (SocketException ex)
        {
            // Catch any other unusual socket error cleanly and flag it as Inconclusive for manual review.
            return Inconclusive(
                "Outbound network probe failed with an ambiguous socket error.",
                $"Connect to {ProbeHost}:{ProbePort} threw SocketError.{ex.SocketErrorCode}: {ex.Message}",
                "Verify whether container networking is explicitly disabled with --network=none.");
        }
    }
}