using Calculator.Core.Domain;

namespace Calculator.Core.Abstractions;

public interface IAnalyseurExpression
{
    double Analyser(IReadOnlyList<Jeton> jetons);
}