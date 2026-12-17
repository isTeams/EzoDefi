using System.Globalization;
using Calculator.Core.Application;
using Calculator.Core.Domain;
using Calculator.Core.Infrastructure.Lexing;

namespace Calculator.Core.Tests;

public sealed class EvaluateurExpressionTests
{
    [Theory]
    [InlineData("1+1", 2d)]
    [InlineData("1 + 2", 3d)]
    [InlineData("1 + -1", 0d)]
    [InlineData("-1 - -1", 0d)]
    [InlineData("5-4", 1d)]
    [InlineData("5*2", 10d)]
    [InlineData("(2+5)*3", 21d)]
    [InlineData("2(2-5)", -6d)]
    [InlineData("(5+3)7", 56d)]
    [InlineData("10/2", 5d)]
    [InlineData("2+2*5+5", 17d)]
    [InlineData("2.8*3-1", 7.4d)]
    [InlineData("2^8", 256d)]
    [InlineData("2^8*5-1", 1279d)]
    [InlineData("sqrt(4)", 2d)]
    public void Evaluer_CasDuReadme_DoitRetournerLeResultatAttendu(string expression, double attendu)
    {
        ConfigurerCultureFrancaise();
        var evaluateur = CreerEvaluateur();

        var resultat = evaluateur.Evaluer(expression);

        Assert.Equal(attendu, resultat, precision: 10);
    }

    [Fact]
    public void Evaluer_DivisionParZero_DoitLeverUneExceptionCalculatrice()
    {
        ConfigurerCultureFrancaise();
        var evaluateur = CreerEvaluateur();

        Assert.Throws<ExceptionCalculatrice>(() => evaluateur.Evaluer("1/0"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(".")]
    [InlineData("2..3")]
    [InlineData("(1+2")]
    [InlineData("1 + * 2")]
    [InlineData("sqrt(-1)")]
    [InlineData("foo(2)")]
    [InlineData("2a")]
    public void Evaluer_ExpressionInvalide_DoitLeverUneExceptionCalculatrice(string expression)
    {
        ConfigurerCultureFrancaise();
        var evaluateur = CreerEvaluateur();

        Assert.Throws<ExceptionCalculatrice>(() => evaluateur.Evaluer(expression));
    }

    private static EvaluateurExpression CreerEvaluateur()
    {
        return new EvaluateurExpression(new AnalyseurLexicalExpression(), new AnalyseurExpression());
    }

    private static void ConfigurerCultureFrancaise()
    {
        var culture = new CultureInfo("fr-CA");
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }
}