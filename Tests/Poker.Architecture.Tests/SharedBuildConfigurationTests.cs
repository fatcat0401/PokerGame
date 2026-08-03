namespace Poker.Architecture.Tests;

/// <summary>
/// The shared build contract (target framework, nullable reference types, warnings as errors,
/// central package versions) is asserted once here rather than duplicated per project.
/// </summary>
public sealed class SharedBuildConfigurationTests
{
    [Fact]
    public void SharedPropertiesSetTargetFrameworkNullableAndWarningsAsErrors()
    {
        IReadOnlyDictionary<string, string> properties = ProjectGraph.DirectoryBuildProperties();

        Assert.Equal("net10.0", properties["TargetFramework"]);
        Assert.Equal("enable", properties["Nullable"]);
        Assert.Equal("true", properties["TreatWarningsAsErrors"]);
        Assert.Equal("true", properties["EnforceCodeStyleInBuild"]);
    }

    [Fact]
    public void PackageVersionsAreManagedCentrally()
    {
        IReadOnlyDictionary<string, string> properties = ProjectGraph.DirectoryPackagesProperties();

        Assert.Equal("true", properties["ManagePackageVersionsCentrally"]);
    }

    [Fact]
    public void NoProjectOverridesTheSharedBuildContract()
    {
        string[] sharedProperties =
        [
            "TargetFramework",
            "TargetFrameworks",
            "Nullable",
            "TreatWarningsAsErrors",
            "EnforceCodeStyleInBuild",
        ];

        foreach (DeclaredProject project in ProjectGraph.Projects)
        {
            foreach (string property in sharedProperties)
            {
                Assert.False(
                    project.DeclaredProperties.ContainsKey(property),
                    $"{project.Name} overrides shared build property '{property}'.");
            }
        }
    }

    [Fact]
    public void NoProjectPinsItsOwnPackageVersions()
    {
        foreach (DeclaredProject project in ProjectGraph.Projects)
        {
            string projectFilePath = Path.Combine(ProjectGraph.RepositoryRoot, project.RelativePath);
            string[] pinnedReferences = VersionedPackageReferences(File.ReadAllText(projectFilePath));

            Assert.True(
                pinnedReferences.Length == 0,
                $"{project.Name} pins package versions locally instead of in Directory.Packages.props: "
                + string.Join(" | ", pinnedReferences));
        }
    }

    private static string[] VersionedPackageReferences(string projectFile) =>
        [.. projectFile
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.StartsWith("<PackageReference", StringComparison.Ordinal)
                && line.Contains("Version=", StringComparison.Ordinal))];
}
