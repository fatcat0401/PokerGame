namespace Poker.Kernel.Evaluation;

/// <summary>
/// Index-ordered k-subsets, ported from the frozen legacy baseline
/// (<c>Logic/Fundamentals/Combinatorics.cs</c> at tag <c>pokergame-migration-r0-2026-08-03</c>).
/// Used to enumerate the five-card subsets of a six- or seven-card hand and to generate the
/// hand-rank lookup table.
/// </summary>
internal static class Combinatorics
{
    /// <summary>Yields every k-length combination of <paramref name="items"/>, preserving input order.</summary>
    internal static IEnumerable<T[]> Combinations<T>(IReadOnlyList<T> items, int k)
    {
        int n = items.Count;
        if (k < 0 || k > n)
        {
            yield break;
        }

        int[] indices = new int[k];
        for (int i = 0; i < k; i++)
        {
            indices[i] = i;
        }

        while (true)
        {
            T[] combination = new T[k];
            for (int i = 0; i < k; i++)
            {
                combination[i] = items[indices[i]];
            }

            yield return combination;

            int position = k - 1;
            while (position >= 0 && indices[position] == (position + n) - k)
            {
                position--;
            }

            if (position < 0)
            {
                yield break;
            }

            indices[position]++;
            for (int i = position + 1; i < k; i++)
            {
                indices[i] = indices[i - 1] + 1;
            }
        }
    }
}
