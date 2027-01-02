using System.Linq;
using AI.CAS.Core.Assumptions;
using AI.CAS.Core.Ast;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AI.CAS.Demo.Test.Core.Assumptions;

[TestClass]
public class ScalarInferenceRuleTest
{
    private const string Scalar = "scalar.inference.rule";
    private const string Explicit = "explicit.fact.rule";

    private static readonly AstVariableNode X = new("x");
    private static readonly AstVariableNode Y = new("y");

    [TestMethod]
    public void NonNegativeAndNonZero_ProvePositive_WithoutAddingFacts()
    {
        AssumptionSet assumptions = new AssumptionSet(
        [
            new AssumptionFact(AssumptionAtom.NonNegative(X), AssumptionTruthValue.True),
            new AssumptionFact(AssumptionAtom.NonZero(X), AssumptionTruthValue.True)
        ]);

        AssumptionQuery query = new(AssumptionAtom.Positive(X));
        IAssumptionEngine engine = new AssumptionEngine();

        AssumptionAnswer answer = engine.Explain(query, assumptions);

        Assert.AreEqual(AssumptionTruthValue.True, answer.TruthValue);
        Assert.AreEqual(AssumptionAnswerKind.Proved, answer.Kind);
        CollectionAssert.AreEqual(new[] { Scalar }, answer.RuleIds.ToArray());
        Assert.AreEqual(answer.TruthValue, engine.Evaluate(query, assumptions));

        Assert.HasCount(2, assumptions.Facts);
        Assert.IsFalse(assumptions.ContainsExact(new AssumptionFact(query.Atom, AssumptionTruthValue.True)));
    }

    [TestMethod]
    public void ExactFact_UsesOnlyExplicitRule()
    {
        Check(AssumptionAtom.Positive(X), [Yes(AssumptionAtom.Positive(X))], AssumptionTruthValue.True, AssumptionAnswerKind.Proved, Explicit);
    }

    [TestMethod]
    public void Positive_RefutesNegative()
    {
        Check(AssumptionAtom.Negative(X), [Yes(AssumptionAtom.Positive(X))], AssumptionTruthValue.False, AssumptionAnswerKind.Proved, Scalar);
    }

    [TestMethod]
    public void ZeroIsFalse_ProvesNonZero()
    {
        Check(AssumptionAtom.NonZero(X), [new AssumptionFact(AssumptionAtom.Zero(X), AssumptionTruthValue.False)], AssumptionTruthValue.True, AssumptionAnswerKind.Proved, Scalar);
    }

    [TestMethod]
    public void Real_DoesNotDetermineInteger()
    {
        Check(AssumptionAtom.Integer(X), [Yes(AssumptionAtom.Real(X))], AssumptionTruthValue.Unknown, AssumptionAnswerKind.Inconclusive, Scalar);
    }

    [TestMethod]
    public void UnknownAlone_RemainsExplicitInconclusive()
    {
        Check(AssumptionAtom.Real(X), [new AssumptionFact(AssumptionAtom.Real(X), AssumptionTruthValue.Unknown)], AssumptionTruthValue.Unknown, AssumptionAnswerKind.Inconclusive, Explicit);
    }

    [TestMethod]
    public void Integer_ProvesReal_EvenWithExplicitUnknown()
    {
        Check(AssumptionAtom.Real(X),
            [
                new AssumptionFact(AssumptionAtom.Real(X), AssumptionTruthValue.Unknown),
                Yes(AssumptionAtom.Integer(X))
            ],
            AssumptionTruthValue.True, AssumptionAnswerKind.Proved, Scalar);
    }

    [TestMethod]
    public void OppositeSigns_ConflictEvenForExactQuery()
    {
        Check(AssumptionAtom.Positive(X),
            [Yes(AssumptionAtom.Positive(X)), Yes(AssumptionAtom.Negative(X))],
            AssumptionTruthValue.Unknown, AssumptionAnswerKind.Conflict, Explicit, Scalar);
    }

    [TestMethod]
    public void ConflictForOtherVariable_DoesNotAffectX()
    {
        Check(AssumptionAtom.NonZero(X),
            [
                Yes(AssumptionAtom.Positive(Y)),
                Yes(AssumptionAtom.Negative(Y)),
                Yes(AssumptionAtom.Positive(X))
            ],
            AssumptionTruthValue.True, AssumptionAnswerKind.Proved, Scalar);
    }

    [TestMethod]
    public void UnsupportedFact_DoesNotCauseConflict()
    {
        Check(AssumptionAtom.Real(X),
            [Yes(AssumptionAtom.Equal(X, Y)), Yes(AssumptionAtom.Integer(X))],
            AssumptionTruthValue.True, AssumptionAnswerKind.Proved, Scalar);
    }

    [TestMethod]
    public void UnsupportedQuery_WithoutExactFact_HasNoEvidence()
    {
        Check(AssumptionAtom.Equal(X, Y),
            [Yes(AssumptionAtom.Positive(X))],
            AssumptionTruthValue.Unknown, AssumptionAnswerKind.NoEvidence);
    }

    private static AssumptionFact Yes(AssumptionAtom atom)
    {
        return new AssumptionFact(atom, AssumptionTruthValue.True);
    }

    private static void Check(
        AssumptionAtom atom,
        AssumptionFact[] facts,
        AssumptionTruthValue expectedValue,
        AssumptionAnswerKind expectedKind,
        params string[] expectedRuleIds)
    {
        IAssumptionEngine engine = new AssumptionEngine();
        AssumptionSet assumptions = new(facts);
        AssumptionQuery query = new(atom);

        AssumptionAnswer answer = engine.Explain(query, assumptions);

        Assert.AreEqual(expectedValue, answer.TruthValue);
        Assert.AreEqual(expectedKind, answer.Kind);
        CollectionAssert.AreEquivalent(expectedRuleIds, answer.RuleIds.ToArray());
        Assert.AreEqual(answer.TruthValue, engine.Evaluate(query, assumptions));
    }
}
