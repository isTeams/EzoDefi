using System.Globalization;
using System.Resources;

namespace CalculatorConsole;

internal static class MessagesConsole
{
    private static readonly ResourceManager GestionnaireRessources = new(
        "CalculatorConsole.MessagesConsole",
        typeof(MessagesConsole).Assembly);

    public static string PrefixeErreur => Lire("PrefixeErreur");
    public static string MessagePret => Lire("MessagePret");
    public static string InviteSaisie => Lire("InviteSaisie");

    private static string Lire(string cle)
    {
        return GestionnaireRessources.GetString(cle, CultureInfo.CurrentUICulture)
            ?? throw new InvalidOperationException($"Clé de ressource introuvable '{cle}'.");
    }
}