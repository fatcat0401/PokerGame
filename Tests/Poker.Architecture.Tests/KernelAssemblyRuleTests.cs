using System.Reflection;

using Poker.Kernel.Cards;

namespace Poker.Architecture.Tests;

/// <summary>
/// R1 proved dependency direction from declarations alone because no domain type existed. R2 adds
/// the first ones, so these rules inspect the compiled <c>Poker.Kernel</c> assembly: what it may
/// depend on, and what it may expose.
/// </summary>
public sealed class KernelAssemblyRuleTests
{
    private static readonly Assembly Kernel = typeof(Card).Assembly;

    [Fact]
    public void KernelDependsOnNoOtherPokerAssembly()
    {
        string[] pokerDependencies =
        [
            .. Kernel
                .GetReferencedAssemblies()
                .Select(reference => reference.Name ?? string.Empty)
                .Where(name => name.StartsWith("Poker.", StringComparison.Ordinal))
        ];

        Assert.Empty(pokerDependencies);
    }

    [Fact]
    public void EveryPublicKernelTypeLivesUnderTheKernelNamespace()
    {
        string[] strayTypes =
        [
            .. Kernel
                .GetExportedTypes()
                .Where(type => !(type.Namespace ?? string.Empty).StartsWith("Poker.Kernel", StringComparison.Ordinal))
                .Select(type => type.FullName ?? type.Name)
        ];

        Assert.Empty(strayTypes);
    }

    [Fact]
    public void ThePackedCardEncodingStaysBehindTheCardValueObject()
    {
        // The evaluator's 32-bit card representation is an implementation detail: callers pass
        // Card values, never packed ints (R0 exit-gate requirement for the R2 slice).
        Assert.DoesNotContain(
            Kernel.GetExportedTypes(),
            type => type.Name.Contains("Packed", StringComparison.Ordinal));

        MemberInfo[] intMembers =
        [
            .. typeof(Card)
                .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Where(member => member is PropertyInfo { PropertyType.Name: nameof(Int32) }
                    or FieldInfo { FieldType.Name: nameof(Int32) })
        ];

        Assert.Empty(intMembers);
    }
}
