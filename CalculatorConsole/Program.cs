using System.Globalization;
using Calculator.Core.Abstractions;
using Calculator.Core.Application;
using Calculator.Core.Infrastructure.Lexing;

namespace CalculatorConsole;

internal static class Program
{
    private const string CultureParDefaut = "fr-CA";

    private static int Main(string[] args)
    {
        args = ConfigurerCulture(args);

        var evaluateur = ConstruireEvaluateur();
        var executant = new ExecutantCalculatriceConsole(evaluateur);
        return executant.Executer(args);
    }

    private static string[] ConfigurerCulture(string[] args)
    {
        if (args.Length >= 2 && string.Equals(args[0], "--culture", StringComparison.OrdinalIgnoreCase))
        {
            var codeCulture = ResoudreCultureSupportee(args[1]);
            AppliquerCulture(codeCulture);

            if (args.Length == 2)
            {
                return Array.Empty<string>();
            }

            var argumentsRestants = new string[args.Length - 2];
            Array.Copy(args, 2, argumentsRestants, 0, argumentsRestants.Length);
            return argumentsRestants;
        }

        var cultureSelectionnee = DemanderCultureUtilisateur();
        AppliquerCulture(cultureSelectionnee);

        return args;
    }

    private static void AppliquerCulture(string codeCulture)
    {
        var culture = new CultureInfo(codeCulture);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    private static string DemanderCultureUtilisateur()
    {
        while (true)
        {
            System.Console.WriteLine("Choisissez la langue / Choose language:");
            System.Console.WriteLine("- fr-CA (ou fr)");
            System.Console.WriteLine("- en-US (or en)");
            System.Console.Write("> ");

            var saisie = System.Console.ReadLine();

            if (string.IsNullOrWhiteSpace(saisie))
            {
                continue;
            }

            var codeCulture = ResoudreCultureSupportee(saisie);

            if (string.Equals(codeCulture, CultureParDefaut, StringComparison.Ordinal) &&
                !EstAliasFrancais(saisie))
            {
                continue;
            }

            return codeCulture;
        }
    }

    private static bool EstAliasFrancais(string saisie)
    {
        var valeur = saisie.Trim().ToLowerInvariant();
        return valeur is "fr" or "fr-ca";
    }

    private static string ResoudreCultureSupportee(string cultureDemandee)
    {
        if (string.IsNullOrWhiteSpace(cultureDemandee))
        {
            return CultureParDefaut;
        }

        return cultureDemandee.Trim().ToLowerInvariant() switch
        {
            "fr" => "fr-CA",
            "fr-ca" => "fr-CA",
            "en" => "en-US",
            "en-us" => "en-US",
            _ => CultureParDefaut
        };
    }

    private static IEvaluateurExpression ConstruireEvaluateur()
    {
        IAnalyseurLexical analyseurLexical = new AnalyseurLexicalExpression();
        IAnalyseurExpression analyseurExpression = new AnalyseurExpression();
        return new EvaluateurExpression(analyseurLexical, analyseurExpression);
    }
}
