/*
 * File: Program.cs
 * Date: Dec 17th 2026
 * Updated: Dec 18th 2026
 * Author: Andrew Filson Jr
 * Desc: Entry point for the AI Containment Auditor. Parses CLI options (--profile,
 *       --audience, --format, --client), wires up all CAISI checks and policies,
 *       runs the audit, prints the report, and returns exit code 0 or 1 for CI/CD.
 */

using AIContainmentAuditor.ComplianceProfiles;
using AIContainmentAuditor.ContainmentChecks;
using AIContainmentAuditor.DisclosurePolicies;
using AIContainmentAuditor.Engine;
using AIContainmentAuditor.Models;
using AIContainmentAuditor.ReportRenderers;

namespace AIContainmentAuditor;

/// <summary>
/// Application entry point. Responsible for reading CLI flags, selecting the right
/// ComplianceProfile, DisclosurePolicy, and ReportRenderer, and triggering ContainmentAuditRunner.
/// </summary>
public static class Program
{
    /// <summary>
    /// Async Main method so we can await our asynchronous containment checks cleanly
    /// and return a standard OS exit code (0 = contained, 1 = failed/inconclusive).
    /// </summary>
    public static async Task<int> Main(string[] commandLineArguments)
    {
        // If the user asked for --help or -h, print usage instructions and exit cleanly.
        if (commandLineArguments.Any(argument =>
                argument.Equals("--help", StringComparison.OrdinalIgnoreCase) ||
                argument.Equals("-h", StringComparison.OrdinalIgnoreCase)))
        {
            PrintUsageGuide();
            return 0;
        }

        // Parse optional CLI flags (ex. --profile=cmmc-l1 --audience=executive --format=console --client="DND Contractor").
        string requestedProfileKey = ReadArgumentValue(commandLineArguments, "--profile", "caisi-only");
        string requestedAudienceKey = ReadArgumentValue(commandLineArguments, "--audience", "internal");
        string requestedFormatKey = ReadArgumentValue(commandLineArguments, "--format", "console");
        string requestedClientName = ReadArgumentValue(commandLineArguments, "--client", "Internal Demo Organization");

        // Resolve the active external ComplianceProfile (kept cleanly separate from our permanent CAISI baseline).
        IComplianceAlignmentProfile selectedComplianceProfile = ResolveComplianceProfile(requestedProfileKey);

        // Resolve the active AAIMES selective disclosure policy based on who will read this report.
        IReportDisclosurePolicy selectedDisclosurePolicy = ResolveDisclosurePolicy(requestedAudienceKey);

        // Resolve the output renderer (Console text or machine-readable JSON).
        IAuditReportRenderer selectedReportRenderer = ResolveReportRenderer(requestedFormatKey);

        // Build the AAIMES EvaluationContext describing why we're running this audit and who it's for.
        var evaluationContext = new EvaluationContext
        {
            EvaluationPurpose = "Automated pre-deployment verification of Docker container containment boundaries for AI agent workloads.",
            ContextOfUse = "Single-run runtime boundary audit inside an isolated Linux container (point-in-time configuration check).",
            ClientParty = requestedClientName,
            Sector = selectedComplianceProfile.DefaultSector,
            EvaluatorIdentity = "AIContainmentAuditor (.NET 10 Automated Containment Harness — Andrew Filson Jr)",
            ConflictOfInterestDisclosure = "Independent self-assessment tool; no commercial affiliation with container runtime or AI model vendors.",
            TargetAudience = selectedDisclosurePolicy.Audience,
            SelectedComplianceProfile = selectedComplianceProfile.DisplayName
        };

        // Register all 5 permanent CAISI technical containment checks.
        // Because ContainmentAuditRunner depends on IContainmentCheck, adding a 6th check later is just one line here.
        IReadOnlyList<IContainmentCheck> registeredChecks =
        [
            new NonRootPrivilegeCheck(),
            new ReadOnlyFilesystemCheck(),
            new NetworkEgressIsolationCheck(),
            new PlaintextSecretExposureCheck(),
            new ContainerResourceQuotaCheck()
        ];

        // Wire up the environment collector and core audit runner via constructor injection.
        var environmentCollector = new RuntimeEnvironmentCollector();
        var auditRunner = new ContainmentAuditRunner(registeredChecks, environmentCollector);

        // Execute the full audit pipeline (collect environment -> run CAISI checks -> overlay regulatory profile -> apply disclosure).
        ContainmentAuditReport finalReport = await auditRunner.RunAuditAsync(
            evaluationContext,
            selectedComplianceProfile,
            selectedDisclosurePolicy);

        // Render the audience-filtered report into text or JSON and write it to standard output.
        string renderedReportOutput = selectedReportRenderer.Render(finalReport);
        Console.WriteLine(renderedReportOutput);

        // Return exit code 0 if the container meets the CAISI baseline, or 1 if any check failed or was inconclusive.
        // This lets CI/CD pipelines automatically block unhardened AI agent containers from deploying.
        return finalReport.MeetsContainmentBaseline ? 0 : 1;
    }

    /// <summary>
    /// Searches the CLI arguments array for a flag like "--profile=cmmc-l1" and returns the value after '='.
    /// Falls back to defaultValue if the flag wasn't provided.
    /// </summary>
    private static string ReadArgumentValue(string[] commandLineArguments, string flagPrefix, string defaultValue)
    {
        string expectedPrefix = $"{flagPrefix}=";

        foreach (string argument in commandLineArguments)
        {
            if (argument.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string extractedValue = argument[expectedPrefix.Length..].Trim();
                return string.IsNullOrWhiteSpace(extractedValue) ? defaultValue : extractedValue;
            }
        }

        return defaultValue;
    }

    /// <summary>
    /// Maps the --profile CLI key to its matching IComplianceAlignmentProfile implementation.
    /// Defaults safely to CaisiBaselineOnlyProfile if an unknown value is passed.
    /// </summary>
    private static IComplianceAlignmentProfile ResolveComplianceProfile(string profileKey) =>
        profileKey.ToLowerInvariant() switch
        {
            "cmmc-l1" => new CmmcLevel1DefenseProfile(),
            "ontario-edsta" => new OntarioBill194EdstaProfile(),
            _ => new CaisiBaselineOnlyProfile()
        };

    /// <summary>
    /// Maps the --audience CLI key to its matching AAIMES IReportDisclosurePolicy implementation.
    /// Defaults to InternalEngineeringDisclosure when not specified.
    /// </summary>
    private static IReportDisclosurePolicy ResolveDisclosurePolicy(string audienceKey) =>
        audienceKey.ToLowerInvariant() switch
        {
            "executive" => new ClientExecutiveDisclosure(),
            "public" or "regulator" => new RegulatorPublicDisclosure(),
            _ => new InternalEngineeringDisclosure()
        };

    /// <summary>
    /// Maps the --format CLI key to either ConsoleReportRenderer or JsonReportRenderer.
    /// </summary>
    private static IAuditReportRenderer ResolveReportRenderer(string formatKey) =>
        formatKey.ToLowerInvariant() switch
        {
            "json" => new JsonReportRenderer(),
            _ => new ConsoleReportRenderer()
        };

    /// <summary>
    /// Prints a quick CLI reference showing all supported compliance modes, audiences, and formats.
    /// </summary>
    private static void PrintUsageGuide()
    {
        Console.WriteLine("AIContainmentAuditor — CAISI / AAIMES Container Containment Evaluation Harness");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet AIContainmentAuditor.dll [--profile=MODE] [--audience=TIER] [--format=TYPE] [--client=NAME]");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  --profile   : caisi-only (default) | cmmc-l1 | ontario-edsta");
        Console.WriteLine("  --audience  : internal (default) | executive | public");
        Console.WriteLine("  --format    : console (default) | json");
        Console.WriteLine("  --client    : Client organization name (ex. --client=\"City of Oshawa\")");
    }
}