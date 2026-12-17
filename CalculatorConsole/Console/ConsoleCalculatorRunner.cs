using System.Globalization;
using Calculator.Core.Abstractions;
using Calculator.Core.Domain;

namespace CalculatorConsole;

internal sealed class ExecutantCalculatriceConsole
{
    private readonly IEvaluateurExpression _evaluateur;

    public ExecutantCalculatriceConsole(IEvaluateurExpression evaluateur)
    {
        _evaluateur = evaluateur;
    }

    public int Executer(string[] args)
    {
        if (args.Length > 0)
        {
            var saisie = string.Join(" ", args);
            return EvaluerEtAfficher(saisie);
        }

        System.Console.WriteLine(MessagesConsole.MessagePret);

        while (true)
        {
            System.Console.Write(MessagesConsole.InviteSaisie);
            var saisie = System.Console.ReadLine();

            if (string.IsNullOrWhiteSpace(saisie))
            {
                return 0;
            }

            EvaluerEtAfficher(saisie);
        }
    }

    private int EvaluerEtAfficher(string saisie)
    {
        try
        {
            var resultat = _evaluateur.Evaluer(saisie);
            System.Console.WriteLine(FormaterNombre(resultat));
            return 0;
        }
        catch (ExceptionCalculatrice exception)
        {
            System.Console.WriteLine($"{MessagesConsole.PrefixeErreur}: {exception.Message}");
            return 1;
        }
    }

    private static string FormaterNombre(double valeur)
    {
        return valeur.ToString("0.###############", CultureInfo.InvariantCulture);
    }
}