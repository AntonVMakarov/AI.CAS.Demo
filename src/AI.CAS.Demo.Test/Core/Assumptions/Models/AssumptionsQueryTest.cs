using AI.CAS.Core.Assumptions;
using AI.CAS.Core.Ast;

namespace AI.CAS.Demo.Test.Core.Assumptions;

[TestClass]
public class AssumptionsQueryTest
{
    [TestMethod]
    public void Test1()
    {
        // Создаём переменную x:
        AstNode x = AstCreate.VarNode("x");

        // Создаём утверждение, что x > 0:
        AssumptionAtom xGtZero = AssumptionAtom.Positive(x);

        // Создаём факт того, что x > 0:
        AssumptionFact fact = new AssumptionFact(xGtZero, AssumptionTruthValue.True);

        // Создаём запрос на проверку утверждения о том, что x > 0:
        AssumptionQuery query = new AssumptionQuery(xGtZero);

        // Проверяем:
        IAssumptionEngine engine = new AssumptionEngine();

        // Получаем ответ:
        AssumptionTruthValue answer = engine.Evaluate(query, new AssumptionSet([fact]));

        // Проверяем ответ:
        Assert.AreEqual(AssumptionTruthValue.True, answer);
    }


    [TestMethod]
    public void Test2()
    {
        // Создаём числовой узел 19:
        AstNode number = AstCreate.IntegerNode(19);

        // Создаём утверждение, что number > 0:
        AssumptionAtom numberGtZero = AssumptionAtom.Positive(number);

        // Создаём запрос на проверку утверждения о том, что number > 0:
        AssumptionQuery query = new AssumptionQuery(numberGtZero);

        // Проверяем:
        IAssumptionEngine engine = new AssumptionEngine();

        // Получаем ответ:
        AssumptionTruthValue answer = engine.Evaluate(query, AssumptionSet.Empty);

        // Проверяем ответ:
        Assert.AreEqual(AssumptionTruthValue.True, answer);
    }

    [TestMethod]
    public void Test3()
    {
        // Создаём числовой узел 19:
        AstNode number = AstCreate.IntegerNode(19);

        // Создаём утверждение, что number > 0:
        AssumptionAtom numberGtZero = AssumptionAtom.Positive(number);

        // И при этом, создаём факт, что number < 0 (факт естественно неверный):
        AssumptionFact fact = new AssumptionFact(numberGtZero, AssumptionTruthValue.False);

        // Создаём запрос на проверку утверждения о том, что number > 0:
        AssumptionQuery query = new AssumptionQuery(numberGtZero);

        // Проверяем:
        IAssumptionEngine engine = new AssumptionEngine();

        // Получаем ответ:
        AssumptionAnswer answer = engine.Explain(query, new AssumptionSet([fact]));

        // Проверяем ответ:
        Assert.AreEqual(AssumptionTruthValue.True, answer.TruthValue);
        Assert.AreEqual(AssumptionAnswerKind.Conflict, answer.Kind);
    }

    //[TestMethod]
    //public void Test1()
    //{
    //    // Создаём переменную x:
    //    AstNode x = AstCreate.VarNode("x");

    //    // Создаём левую границу интервала:
    //    AstNode minus1 = AstCreate.NumberNode(new AstInteger(-1));

    //    // Создаём правую границу интервала:
    //    AstNode pi = AstCreate.PiNode();

    //    // Создаём интервал [-1;pi):
    //    ScalarInterval interval = new ScalarInterval(
    //        ScalarIntervalBound.Closed(minus1),
    //        ScalarIntervalBound.Open(pi)
    //        );

    //    // Создаём утверждение x принадлежит интервалу [-1;pi]:
    //    AssumptionAtom xInInterval = AssumptionAtom.InInterval(x, interval);

    //    // Создаём объект утверждения, которое нужно будет проверить:
    //    AssumptionQuery query = new AssumptionQuery(xInInterval);

    //    // Проверяем:
    //    IAssumptionEngine engine = new AssumptionEngine();

    //    engine.Evaluate(query, as)
    //}
}
