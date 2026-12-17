using Calculator.Core.Domain;

namespace Calculator.Core.Abstractions;

public interface IAnalyseurLexical
{
    IReadOnlyList<Jeton> DecouperEnJetons(string expression);
}