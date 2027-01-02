using AI.CAS.Core.Assumptions;
using AI.CAS.Core.Ast;

namespace AI.CAS.Demo.Test.Core.Assumptions;

[TestClass]
public class AssumptionEngineTest
{
    [TestMethod]
    public void PositiveSymbolWithoutFacts_ReturnsNoEvidence()
    {
        AstNode x = new AstVariableNode("x");

        AssumptionQuery query = new AssumptionQuery(AssumptionAtom.Positive(x));

        IAssumptionEngine engine = new AssumptionEngine();

        AssumptionAnswer answer = engine.Explain(query, AssumptionSet.Empty);

        Assert.AreEqual(AssumptionTruthValue.Unknown, answer.TruthValue);

        Assert.AreEqual(AssumptionAnswerKind.NoEvidence, answer.Kind);

        Assert.IsEmpty(answer.RuleIds);
    }


    [TestMethod]
    public void ConflictingRules_PreserveBothRuleIds()
    {
        AstNode number = AstCreate.IntegerNode(5);
        AssumptionAtom atom = AssumptionAtom.Positive(number);

        AssumptionSet assumptions = new AssumptionSet(
        [
            new AssumptionFact(atom, AssumptionTruthValue.False)
        ]);

        AssumptionEngine engine = new AssumptionEngine();

        AssumptionAnswer answer = engine.Explain(new AssumptionQuery(atom), assumptions);

        Assert.AreEqual(AssumptionAnswerKind.Conflict, answer.Kind);

        Assert.AreEqual(AssumptionTruthValue.Unknown, answer.TruthValue);

        CollectionAssert.AreEquivalent(
            new[]
            {
                "explicit.fact.rule",
                "numeric.literal.rule"
            },
            answer.RuleIds.ToArray());
    }
}
