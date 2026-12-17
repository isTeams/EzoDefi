using Calculator.Core.Abstractions;
using Calculator.Core.Domain;
using Calculator.Core.Resources;

namespace Calculator.Core.Application;

public sealed class EvaluateurExpression : IEvaluateurExpression
{
    private readonly IAnalyseurLexical _analyseurLexical;
    private readonly IAnalyseurExpression _analyseurExpression;

    public EvaluateurExpression(IAnalyseurLexical analyseurLexical, IAnalyseurExpression analyseurExpression)
    {
        _analyseurLexical = analyseurLexical;
        _analyseurExpression = analyseurExpression;
    }

    public double Evaluer(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            throw new ExceptionCalculatrice(MessagesErreur.ExpressionVide);
        }

        var jetons = _analyseurLexical.DecouperEnJetons(expression);
        return _analyseurExpression.Analyser(jetons);
    }
}