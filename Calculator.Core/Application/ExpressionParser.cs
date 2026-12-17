using Calculator.Core.Abstractions;
using Calculator.Core.Domain;
using Calculator.Core.Resources;

namespace Calculator.Core.Application;

public sealed class AnalyseurExpression : IAnalyseurExpression
{
    public double Analyser(IReadOnlyList<Jeton> jetons)
    {
        var session = new SessionAnalyse(jetons);
        return session.Analyser();
    }

    private sealed class SessionAnalyse
    {
        private readonly IReadOnlyList<Jeton> _jetons;
        private int _index;

        public SessionAnalyse(IReadOnlyList<Jeton> jetons)
        {
            _jetons = jetons;
        }

        public double Analyser()
        {
            var value = AnalyserExpression();

            if (Courant.Type != TypeJeton.FinEntree)
            {
                throw new ExceptionCalculatrice(MessagesErreur.JetonInattendu(Courant.Lexeme));
            }

            return value;
        }

        private double AnalyserExpression()
        {
            var value = AnalyserTerme();

            while (Courant.Type is TypeJeton.Plus or TypeJeton.Moins)
            {
                var operateur = Avancer();
                var droite = AnalyserTerme();

                value = operateur.Type == TypeJeton.Plus ? value + droite : value - droite;
            }

            return value;
        }

        private double AnalyserTerme()
        {
            var value = AnalyserPuissance();

            while (Courant.Type is TypeJeton.Multiplication or TypeJeton.Division)
            {
                var operateur = Avancer();
                var droite = AnalyserPuissance();

                if (operateur.Type == TypeJeton.Multiplication)
                {
                    value *= droite;
                }
                else
                {
                    if (droite == 0)
                    {
                        throw new ExceptionCalculatrice(MessagesErreur.DivisionParZero);
                    }

                    value /= droite;
                }
            }

            return value;
        }

        private double AnalyserPuissance()
        {
            var gauche = AnalyserUnaire();

            if (Courant.Type == TypeJeton.Puissance)
            {
                Avancer();
                var droite = AnalyserPuissance();
                return Math.Pow(gauche, droite);
            }

            return gauche;
        }

        private double AnalyserUnaire()
        {
            if (Courant.Type == TypeJeton.Plus)
            {
                Avancer();
                return AnalyserUnaire();
            }

            if (Courant.Type == TypeJeton.Moins)
            {
                Avancer();
                return -AnalyserUnaire();
            }

            return AnalyserPrimaire();
        }

        private double AnalyserPrimaire()
        {
            if (Courant.Type == TypeJeton.Nombre)
            {
                return Avancer().ValeurNumerique;
            }

            if (Courant.Type == TypeJeton.Identifiant)
            {
                var nom = Avancer().Lexeme;

                Attendre(TypeJeton.ParentheseGauche, MessagesErreur.ParentheseOuvranteAttendueApresFonction);
                var argument = AnalyserExpression();
                Attendre(TypeJeton.ParentheseDroite, MessagesErreur.ParentheseFermanteAttendueApresArgument);

                return nom switch
                {
                    "sqrt" when argument >= 0 => Math.Sqrt(argument),
                    "sqrt" => throw new ExceptionCalculatrice(MessagesErreur.RacineCarreeValeurNegativeNonSupportee),
                    _ => throw new ExceptionCalculatrice(MessagesErreur.FonctionInconnue(nom))
                };
            }

            if (Courant.Type == TypeJeton.ParentheseGauche)
            {
                Avancer();
                var value = AnalyserExpression();
                Attendre(TypeJeton.ParentheseDroite, MessagesErreur.ParentheseFermanteManquante);
                return value;
            }

            throw new ExceptionCalculatrice(MessagesErreur.ExpressionInvalidePresDe(Courant.Lexeme));
        }

        private void Attendre(TypeJeton typeAttendu, string messageErreur)
        {
            if (Courant.Type != typeAttendu)
            {
                throw new ExceptionCalculatrice(messageErreur);
            }

            Avancer();
        }

        private Jeton Courant => _jetons[_index];

        private Jeton Avancer()
        {
            var jeton = Courant;

            if (_index < _jetons.Count - 1)
            {
                _index++;
            }

            return jeton;
        }
    }
}