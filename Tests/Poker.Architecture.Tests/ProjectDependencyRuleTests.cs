namespace Poker.Architecture.Tests;

/// <summary>
/// Enforces the dependency direction owned by docs/ARCHITECTURE.md. Allow-lists name projects that
/// do not exist yet (Application, Protocol) so the rule is already in force when they arrive.
/// </summary>
public sealed class ProjectDependencyRuleTests
{
    private static readonly string[] ForbiddenPackagePrefixes =
    [
        "Microsoft.AspNetCore.",
        "Microsoft.JSInterop",
        "Microsoft.EntityFrameworkCore",
        "System.Data.",
        "System.Text.Json",
        "Newtonsoft.Json",
        "Dapper",
    ];

    private static readonly string[] ForbiddenPackageFragments =
    [
        "SignalR",
        "EntityFrameworkCore",
        "Blazor",
    ];

    [Fact]
    public void KernelDeclaresNoProjectReference()
    {
        Assert.Empty(ProjectGraph.Project("Poker.Kernel").ProjectReferences);
    }

    [Fact]
    public void TableDeclaresOnlyApprovedProjectReferences()
    {
        AssertReferencesWithin("Poker.Table", ["Poker.Kernel"]);
    }

    [Fact]
    public void WebDeclaresNoDomainProjectReference()
    {
        AssertReferencesWithin("Poker.Web", ["Poker.Application", "Poker.Protocol"]);
    }

    [Fact]
    public void SourceProjectsNeverReferenceAppsTestsOrTools()
    {
        string[] outerFolders = ["Apps/", "Tests/", "Tools/"];

        IEnumerable<DeclaredProject> sourceProjects =
            ProjectGraph.Projects.Where(project => project.TopLevelFolder == "Src");

        foreach (DeclaredProject project in sourceProjects)
        {
            foreach (string include in project.ProjectReferenceIncludes)
            {
                string resolved = ResolveAgainstRepositoryRoot(project, include);

                Assert.False(
                    outerFolders.Any(folder => resolved.StartsWith(folder, StringComparison.Ordinal)),
                    $"{project.Name} references outer project '{resolved}'.");
            }
        }
    }

    [Fact]
    public void DomainProjectsDeclareNoWebOrInfrastructureDependency()
    {
        IEnumerable<DeclaredProject> domainProjects =
            ProjectGraph.Projects.Where(project => project.TopLevelFolder == "Src");

        foreach (DeclaredProject project in domainProjects)
        {
            Assert.Equal("Microsoft.NET.Sdk", project.Sdk);
            Assert.Empty(project.FrameworkReferences);

            foreach (string package in project.PackageReferences)
            {
                Assert.False(
                    ForbiddenPackagePrefixes.Any(prefix =>
                        package.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    || ForbiddenPackageFragments.Any(fragment =>
                        package.Contains(fragment, StringComparison.OrdinalIgnoreCase)),
                    $"{project.Name} declares forbidden framework/infrastructure package '{package}'.");
            }
        }
    }

    [Fact]
    public void TestProjectsReferenceOnlyTheSubjectTheyCover()
    {
        Dictionary<string, string[]> allowedReferences = new(StringComparer.Ordinal)
        {
            ["Poker.Kernel.Tests"] = ["Poker.Kernel"],
            ["Poker.Table.Tests"] = ["Poker.Table", "Poker.Kernel"],

            // Architecture tests inspect compiled domain assemblies, so they reference the domain
            // projects whose exposed surface they police.
            ["Poker.Architecture.Tests"] = ["Poker.Kernel"],
        };

        IEnumerable<DeclaredProject> testProjects =
            ProjectGraph.Projects.Where(project => project.TopLevelFolder == "Tests");

        foreach (DeclaredProject project in testProjects)
        {
            Assert.True(
                allowedReferences.TryGetValue(project.Name, out string[]? allowed),
                $"{project.Name} has no declared reference allow-list.");

            AssertReferencesWithin(project.Name, allowed!);
        }
    }

    [Fact]
    public void DomainSourceWritesNoConsoleOutput()
    {
        // The legacy evaluator printed hand summaries to the console. Domain code reports through
        // return values and events; console output is a delivery concern.
        string sourceRoot = Path.Combine(ProjectGraph.RepositoryRoot, "Src");

        string[] offendingFiles =
        [
            .. Directory
                .EnumerateFiles(sourceRoot, "*.cs", SearchOption.AllDirectories)
                .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
                .Where(file => File.ReadAllText(file).Contains("Console.", StringComparison.Ordinal))
                .Select(file => Path.GetRelativePath(ProjectGraph.RepositoryRoot, file))
        ];

        Assert.Empty(offendingFiles);
    }

    [Fact]
    public void NoProjectDeclaresLegacyPokerProjDependency()
    {
        foreach (DeclaredProject project in ProjectGraph.Projects)
        {
            Assert.DoesNotContain(
                project.ProjectReferenceIncludes,
                include => include.Contains("PokerProj", StringComparison.OrdinalIgnoreCase));
        }
    }

    private static void AssertReferencesWithin(string projectName, string[] allowedReferences)
    {
        DeclaredProject project = ProjectGraph.Project(projectName);

        string[] violations =
        [
            .. project.ProjectReferences.Where(reference => !allowedReferences.Contains(reference, StringComparer.Ordinal))
        ];

        Assert.True(
            violations.Length == 0,
            $"{projectName} declares forbidden project reference(s): {string.Join(", ", violations)}.");
    }

    private static string ResolveAgainstRepositoryRoot(DeclaredProject project, string include)
    {
        string projectDirectory = Path.GetDirectoryName(
            Path.Combine(ProjectGraph.RepositoryRoot, project.RelativePath))!;

        string absolute = Path.GetFullPath(Path.Combine(projectDirectory, include));

        return Path.GetRelativePath(ProjectGraph.RepositoryRoot, absolute).Replace('\\', '/');
    }
}
