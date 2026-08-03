using System.Xml.Linq;

namespace Poker.Architecture.Tests;

/// <summary>
/// The dependency graph as it is <em>declared</em> in the repository: csproj items, solution
/// membership and shared build configuration. R1 has no domain types yet, so dependency direction
/// is proved from these declarations rather than from compiled assemblies.
/// </summary>
internal sealed record DeclaredProject(
    string Name,
    string RelativePath,
    string Sdk,
    IReadOnlyList<string> ProjectReferences,
    IReadOnlyList<string> PackageReferences,
    IReadOnlyList<string> FrameworkReferences,
    IReadOnlyDictionary<string, string> DeclaredProperties)
{
    public string TopLevelFolder => RelativePath.Split('/')[0];

    /// <summary>Raw Include values, useful when a rule must inspect a path rather than a name.</summary>
    public IReadOnlyList<string> ProjectReferenceIncludes { get; init; } = [];
}

internal static class ProjectGraph
{
    private const string SolutionFileName = "PokerGame.slnx";

    private static readonly Lazy<IReadOnlyList<DeclaredProject>> LazyProjects = new(LoadProjects);

    public static string RepositoryRoot { get; } = FindRepositoryRoot();

    public static string SolutionPath => Path.Combine(RepositoryRoot, SolutionFileName);

    public static IReadOnlyList<DeclaredProject> Projects => LazyProjects.Value;

    public static DeclaredProject Project(string name) =>
        Projects.SingleOrDefault(project => project.Name == name)
        ?? throw new InvalidOperationException($"Project '{name}' is not present in the repository.");

    public static IReadOnlyList<string> SolutionMembers()
    {
        XDocument solution = XDocument.Load(SolutionPath);

        return [.. solution
            .Descendants("Project")
            .Select(element => (string?)element.Attribute("Path"))
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .Select(path => Path.GetFileNameWithoutExtension(path!.Replace('\\', '/')))];
    }

    public static IReadOnlyDictionary<string, string> DirectoryBuildProperties() =>
        PropertiesOf(Path.Combine(RepositoryRoot, "Directory.Build.props"));

    public static IReadOnlyDictionary<string, string> DirectoryPackagesProperties() =>
        PropertiesOf(Path.Combine(RepositoryRoot, "Directory.Packages.props"));

    private static Dictionary<string, string> PropertiesOf(string projectFilePath)
    {
        XDocument document = XDocument.Load(projectFilePath);

        return document
            .Descendants("PropertyGroup")
            .SelectMany(group => group.Elements())
            .GroupBy(property => property.Name.LocalName)
            .ToDictionary(group => group.Key, group => group.Last().Value.Trim());
    }

    private static IReadOnlyList<DeclaredProject> LoadProjects()
    {
        string[] sourceFolders = ["Src", "Apps", "Tests", "Tools"];

        return [.. sourceFolders
            .Select(folder => Path.Combine(RepositoryRoot, folder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.csproj", SearchOption.AllDirectories))
            .OrderBy(path => path, StringComparer.Ordinal)
            .Select(ReadProject)];
    }

    private static DeclaredProject ReadProject(string projectFilePath)
    {
        XDocument document = XDocument.Load(projectFilePath);
        string projectDirectory = Path.GetDirectoryName(projectFilePath)!;

        List<string> projectReferenceIncludes =
        [
            .. ItemIncludes(document, "ProjectReference").Select(include => include.Replace('\\', '/'))
        ];

        return new DeclaredProject(
            Name: Path.GetFileNameWithoutExtension(projectFilePath),
            RelativePath: ToRepositoryRelativePath(projectFilePath),
            Sdk: (string?)document.Root!.Attribute("Sdk") ?? string.Empty,
            ProjectReferences:
            [
                .. projectReferenceIncludes.Select(include =>
                    Path.GetFileNameWithoutExtension(Path.GetFullPath(Path.Combine(projectDirectory, include))))
            ],
            PackageReferences: ItemIncludes(document, "PackageReference"),
            FrameworkReferences: ItemIncludes(document, "FrameworkReference"),
            DeclaredProperties: PropertiesOf(projectFilePath))
        {
            ProjectReferenceIncludes = projectReferenceIncludes,
        };
    }

    private static IReadOnlyList<string> ItemIncludes(XDocument document, string itemName) =>
        [.. document
            .Descendants("ItemGroup")
            .Elements(itemName)
            .Select(element => (string?)element.Attribute("Include") ?? string.Empty)
            .Where(include => include.Length > 0)];

    private static string ToRepositoryRelativePath(string absolutePath) =>
        Path.GetRelativePath(RepositoryRoot, absolutePath).Replace('\\', '/');

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? candidate = new(AppContext.BaseDirectory);

        while (candidate is not null && !File.Exists(Path.Combine(candidate.FullName, SolutionFileName)))
        {
            candidate = candidate.Parent;
        }

        return candidate?.FullName
            ?? throw new InvalidOperationException(
                $"Could not locate {SolutionFileName} above {AppContext.BaseDirectory}.");
    }
}
