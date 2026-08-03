namespace Poker.Architecture.Tests;

/// <summary>
/// A project that builds locally but is missing from the solution never reaches the gate commands,
/// so solution membership is part of the foundation contract.
/// </summary>
public sealed class SolutionMembershipTests
{
    [Fact]
    public void EveryProjectOnDiskIsListedInTheSolution()
    {
        IReadOnlyList<string> members = ProjectGraph.SolutionMembers();

        foreach (DeclaredProject project in ProjectGraph.Projects)
        {
            Assert.Contains(project.Name, members);
        }
    }

    [Fact]
    public void EverySolutionMemberExistsOnDisk()
    {
        string[] projectsOnDisk = [.. ProjectGraph.Projects.Select(project => project.Name)];

        foreach (string member in ProjectGraph.SolutionMembers())
        {
            Assert.Contains(member, projectsOnDisk);
        }
    }
}
