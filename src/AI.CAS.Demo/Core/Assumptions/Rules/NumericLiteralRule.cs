using AI.CAS.Core.Ast;
using AI.CAS.Core.Cancellations;

namespace AI.CAS.Core.Assumptions;

/// <summary>
/// Правило для ответов на запросы движка предположений по поводу чисел.
/// </summary>
internal sealed class NumericLiteralRule : IAssumptionRule
{
    /// <summary>
    /// Уникальный идентификатор правила.
    /// </summary>
    public string RuleId => "numeric.literal.rule";


    /// <summary>
    /// Выполняет правило.
    /// </summary>
    /// <param name="query">Запрос на проверку предположения.</param>
    /// <param name="assumptions">Набор истин.</param>
    /// <param name="ct">Необязательный токен отмены.</param>
    /// <returns>
    /// Результат работы правила.
    /// </returns>
    public AssumptionRuleResult Evaluate(AssumptionQuery query, AssumptionSet assumptions, IM4uCancellationToken? ct = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(assumptions);

        // Проверяем токен отмены:
        ct?.ThrowIfCancellationRequested();

        // Определяем свойства числового литерала:
        LiteralProperties? properties = Classify(query.Atom.Subject);

        // Данный тип выражения не поддерживается правилом:
        if (properties is null)
        {
            return AssumptionRuleResult.NoAnswer(RuleId);
        }

        // Определяем истинность запрошенного предиката:
        bool? result = EvaluatePredicate(query.Atom.Predicate, properties.Value);

        // Предикат не поддерживается правилом:
        if (result is null) 
        {
            return AssumptionRuleResult.NoAnswer(RuleId);
        }

        // Получено определённое математическое знание:
        return AssumptionRuleResult.Proved(
            result.Value ? AssumptionTruthValue.True : AssumptionTruthValue.False,
            RuleId);
    }


    /// <summary>
    /// Определяет истинность предиката на основании известных свойств числового литерала.
    /// </summary>
    /// <param name="predicate">
    /// Предикат из запроса.
    /// </param>
    /// <param name="properties">
    /// Структура, описывающая свойства числового литерала.
    /// </param>
    /// <returns>
    /// True - предикат из запроса согласуется со свойствами числового литерала (то есть предикат доказан).
    /// False - предикат из запроса не согласуется со свойствами числового литерала (то есть предикат опровергнут).
    /// null - предикат не поддерживается этим правилом.
    /// </returns>
    private static bool? EvaluatePredicate(AssumptionPredicateKind predicate, LiteralProperties properties)
    {
        return predicate switch
        {
            AssumptionPredicateKind.Positive
                => properties.Sign > 0,

            AssumptionPredicateKind.Negative
                => properties.Sign < 0,

            AssumptionPredicateKind.Zero
                => properties.Sign == 0,

            AssumptionPredicateKind.NonZero
                => properties.Sign != 0,

            AssumptionPredicateKind.NonNegative
                => properties.Sign >= 0,

            AssumptionPredicateKind.NonPositive
                => properties.Sign <= 0,

            AssumptionPredicateKind.Integer
                => properties.IsInteger,

            AssumptionPredicateKind.Real
                => true,

            AssumptionPredicateKind.Finite
                => true,

            AssumptionPredicateKind.NonFinite
                => false,

            _ => null
        };
    }


    /// <summary>
    /// Классифицирует узел AstNode и на основании этого определяет свойства числового литерала 
    /// (если AstNode узел является числом).
    /// </summary>
    /// <param name="node">
    /// Входной узел AstNode, свойства которого необходимо классифицировать.
    /// </param>
    /// <returns>
    /// Свойства узла AstNode в виде <see cref="LiteralProperties"/>, либо null, если узел AstNode относится
    /// к неподдерживаемым типам.
    /// </returns>
    private static LiteralProperties? Classify(AstNode node)
    {
        return node switch
        {
            AstNumberNode { Number: AstInteger integer }
                => new LiteralProperties(integer.Integer.Sign, true),

            AstNumberNode { Number: AstRational rational }
                => new LiteralProperties(rational.Numerator.Sign, false),

            AstPiNode => new LiteralProperties(1, false),

            _ => null
        };
    }


    /// <summary>
    /// Небольшая структура record для описания свойств числовых литералов.
    /// </summary>
    /// <param name="Sign">
    /// Знак числового литерала.
    /// </param>
    /// <param name="IsInteger">
    /// Логическая переменная, показывающаяя является ли числовой литерал целым числом.
    /// </param>
    private readonly record struct LiteralProperties(int Sign, bool IsInteger);
}
