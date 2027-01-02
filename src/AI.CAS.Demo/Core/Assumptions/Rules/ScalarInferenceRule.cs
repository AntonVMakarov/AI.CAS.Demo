using AI.CAS.Core.Ast;
using AI.CAS.Core.Cancellations;

namespace AI.CAS.Core.Assumptions;


/// <summary>
/// Выводит свойства переменной из совместимых скалярных ограничений.
/// </summary>
internal sealed class ScalarInferenceRule : IAssumptionRule
{
    public string RuleId => "scalar.inference.rule";

    public AssumptionRuleResult Evaluate(AssumptionQuery query, AssumptionSet assumptions, IM4uCancellationToken? ct = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(assumptions);
        ct?.ThrowIfCancellationRequested();

        if (query.Atom.Subject is not AstVariableNode x || !ScalarAssumptions.Supports(query.Atom.Predicate))
        {
            return AssumptionRuleResult.NoAnswer(RuleId);
        }

        List<AssumptionFact> facts = new();
        bool hasExactFact = false;

        foreach (AssumptionFact fact in assumptions.Facts)
        {
            ct?.ThrowIfCancellationRequested();

            if (!Equals(fact.Subject, x) || !ScalarAssumptions.Supports(fact.Predicate) || fact.TruthValue == AssumptionTruthValue.Unknown)
            {
                continue;
            }

            facts.Add(fact);
            hasExactFact |= fact.Atom == query.Atom;
        }

        if (facts.Count == 0)
        {
            return AssumptionRuleResult.NoAnswer(RuleId);
        }

        // Сначала проверяем совместимость всех ограничений для x.
        if (!ScalarAssumptions.TryCreate(facts, out var normalized, out _, ct))
        {
            return AssumptionRuleResult.Conflict(RuleId);
        }

        // За согласованный точный факт отвечает ExplicitFactRule.
        if (hasExactFact)
        {
            return AssumptionRuleResult.NoAnswer(RuleId);
        }

        // Выведенные факты остаются внутри этого правила.
        foreach (AssumptionFact fact in normalized.Facts)
        {
            ct?.ThrowIfCancellationRequested();

            if (fact.Atom == query.Atom && fact.TruthValue != AssumptionTruthValue.Unknown)
            {
                return AssumptionRuleResult.Proved(fact.TruthValue, RuleId);
            }
        }

        return AssumptionRuleResult.Inconclusive(RuleId);
    }
}
