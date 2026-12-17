using System.Globalization;
using System.Resources;

namespace Calculator.Core.Resources;

public static class MessagesErreur
{
    private static readonly ResourceManager GestionnaireRessources = new(
        "Calculator.Core.Resources.MessagesErreur",
        typeof(MessagesErreur).Assembly);

    public static string ExpressionVide => Lire("ExpressionVide");
    public static string DivisionParZero => Lire("DivisionParZero");
    public static string ParentheseOuvranteAttendueApresFonction => Lire("ParentheseOuvranteAttendueApresFonction");
    public static string ParentheseFermanteAttendueApresArgument => Lire("ParentheseFermanteAttendueApresArgument");
    public static string ParentheseFermanteManquante => Lire("ParentheseFermanteManquante");
    public static string RacineCarreeValeurNegativeNonSupportee => Lire("RacineCarreeValeurNegativeNonSupportee");
    public static string NombreInvalidePlusieursPoints => Lire("NombreInvalidePlusieursPoints");
    public static string NombreInvalidePointSeul => Lire("NombreInvalidePointSeul");

    public static string JetonInattendu(string lexeme) => Formater("FormatJetonInattendu", lexeme);

    public static string FonctionInconnue(string nomFonction) => Formater("FormatFonctionInconnue", nomFonction);

    public static string ExpressionInvalidePresDe(string lexeme) => Formater("FormatExpressionInvalidePresDe", lexeme);

    public static string CaractereInvalide(char caractere) => Formater("FormatCaractereInvalide", caractere);

    public static string NombreInvalide(string lexeme) => Formater("FormatNombreInvalide", lexeme);

    private static string Lire(string cle)
    {
        return GestionnaireRessources.GetString(cle, CultureInfo.CurrentUICulture)
            ?? throw new InvalidOperationException($"Clé de ressource introuvable '{cle}'.");
    }

    private static string Formater(string cle, params object[] arguments)
    {
        return string.Format(CultureInfo.CurrentCulture, Lire(cle), arguments);
    }
}