using AI.CAS.Core.Ast;
using AI.CAS.Core.Cancellations;
using System.Diagnostics.CodeAnalysis;

namespace AI.CAS.Core.Assumptions;

public static class ScalarAssumptions
{
    [Flags]
    private enum Values : byte
    {
        // 0000000
        None = 0,
        // 0000001
        Zero = 1,
        // 0000010
        PosInt = 2,
        // 0000100
        NegInt = 4,
        // 0001000
        PosOtherReal = 8,
        // 0010000
        NegOtherReal = 16,
        // 0100000
        NonRealComplex = 32,
        // 1000000
        Infinity = 64,

        // 0000010 | 0001000 = 0001010
        Positive = PosInt | PosOtherReal,
        // 0000100 | 0010000 = 0010100
        Negative = NegInt | NegOtherReal,
        Integer = Zero | PosInt | NegInt,
        Real = Zero | Positive | Negative,
        Finite = Real | NonRealComplex,
        All = Finite | Infinity
    }

    private static readonly Dictionary<AssumptionPredicateKind, Values> Meaning = new()
    {
        [AssumptionPredicateKind.Zero] = Values.Zero,
        [AssumptionPredicateKind.NonZero] = Values.All ^ Values.Zero,
        [AssumptionPredicateKind.Positive] = Values.Positive,
        [AssumptionPredicateKind.Negative] = Values.Negative,
        [AssumptionPredicateKind.NonNegative] = Values.Zero | Values.Positive,
        [AssumptionPredicateKind.NonPositive] = Values.Zero | Values.Negative,
        [AssumptionPredicateKind.Integer] = Values.Integer,
        [AssumptionPredicateKind.Real] = Values.Real,
        [AssumptionPredicateKind.Finite] = Values.Finite,
        [AssumptionPredicateKind.NonFinite] = Values.Infinity
    };


    /// <summary>
    /// Проверяет, задана ли для предиката маска допустимых значений.
    /// </summary>
    internal static bool Supports(AssumptionPredicateKind predicate)
    {
        return Meaning.ContainsKey(predicate);
    }


    public static bool TryCreate(
            IEnumerable<AssumptionFact> input,
            [NotNullWhen(true)] out AssumptionSet? result,
            out string? error,
            IM4uCancellationToken? ct = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        ct?.ThrowIfCancellationRequested();
        result = null;
        error = null;
        Dictionary<AstVariableNode, Values> allowed = new Dictionary<AstVariableNode, Values>();
        HashSet<AssumptionAtom> unknown = new HashSet<AssumptionAtom>();

        foreach (AssumptionFact fact in input)
        {
            ct?.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(fact);
            if (fact.Subject is not AstVariableNode x || !Meaning.TryGetValue(fact.Predicate, out Values yes))
            {
                error = $"Условие вне поддерживаемого фрагмента: {fact.Atom}";
                return false;
            }

            if (!allowed.TryGetValue(x, out var current))
            {
                current = Values.All;
            }

            if (fact.TruthValue == AssumptionTruthValue.Unknown)
            {
                unknown.Add(fact.Atom);
            }
            else
            {
                current &= fact.TruthValue == AssumptionTruthValue.True ? yes : (Values.All ^ yes);
            }
            if (current == Values.None)
            {
                error = $"Несовместимые ограничения для {x.Name}.";
                return false;
            }
            allowed[x] = current;
        }

        List<AssumptionFact> normalized = new List<AssumptionFact>();
        foreach ( (AstVariableNode x, Values possible) in allowed)
        {
            ct?.ThrowIfCancellationRequested();
            foreach ((AssumptionPredicateKind predicate, Values yes) in Meaning)
            {
                AssumptionAtom atom = AssumptionAtom.Create(x, predicate);
                Values overlap = possible & yes;
                if (overlap == possible)
                {
                    normalized.Add(new(atom, AssumptionTruthValue.True));
                }
                else if (overlap == Values.None)
                {
                    normalized.Add(new(atom, AssumptionTruthValue.False));
                }
                else if (unknown.Contains(atom))
                {
                    normalized.Add(new(atom, AssumptionTruthValue.Unknown));
                }
            }
        }

        ct?.ThrowIfCancellationRequested();
        result = normalized.Count == 0 ? AssumptionSet.Empty : new AssumptionSet(normalized);
        return true;
    }
}
