using System.Globalization;
using Calculator.Core.Abstractions;
using Calculator.Core.Domain;
using Calculator.Core.Resources;

namespace Calculator.Core.Infrastructure.Lexing;

public sealed class AnalyseurLexicalExpression : IAnalyseurLexical
{
    public IReadOnlyList<Jeton> DecouperEnJetons(string expression)
    {
        var analyseur = new SessionAnalyseLexicale(expression);
        return analyseur.DecouperEnJetons();
    }

    private sealed class SessionAnalyseLexicale
    {
        private readonly string _input;
        private int _index;

        public SessionAnalyseLexicale(string input)
        {
            _input = input;
        }

        public IReadOnlyList<Jeton> DecouperEnJetons()
        {
            var jetons = new List<Jeton>();

            while (_index < _input.Length)
            {
                var caractere = _input[_index];

                if (char.IsWhiteSpace(caractere))
                {
                    _index++;
                    continue;
                }

                if (char.IsDigit(caractere) || caractere == '.')
                {
                    AjouterJeton(jetons, LireNombre());
                    continue;
                }

                if (char.IsLetter(caractere))
                {
                    AjouterJeton(jetons, LireIdentifiant());
                    continue;
                }

                AjouterJeton(jetons, caractere switch
                {
                    '+' => CreerJetonSimple(TypeJeton.Plus, "+"),
                    '-' => CreerJetonSimple(TypeJeton.Moins, "-"),
                    '*' => CreerJetonSimple(TypeJeton.Multiplication, "*"),
                    '/' => CreerJetonSimple(TypeJeton.Division, "/"),
                    '^' => CreerJetonSimple(TypeJeton.Puissance, "^"),
                    '(' => CreerJetonSimple(TypeJeton.ParentheseGauche, "("),
                    ')' => CreerJetonSimple(TypeJeton.ParentheseDroite, ")"),
                    _ => throw new ExceptionCalculatrice(MessagesErreur.CaractereInvalide(caractere))
                });
            }

            jetons.Add(new Jeton(TypeJeton.FinEntree, string.Empty, 0));
            return jetons;
        }

        private Jeton LireNombre()
        {
            var debut = _index;
            var nombrePoints = 0;

            while (_index < _input.Length)
            {
                var caractere = _input[_index];

                if (char.IsDigit(caractere))
                {
                    _index++;
                    continue;
                }

                if (caractere == '.')
                {
                    nombrePoints++;

                    if (nombrePoints > 1)
                    {
                        throw new ExceptionCalculatrice(MessagesErreur.NombreInvalidePlusieursPoints);
                    }

                    _index++;
                    continue;
                }

                break;
            }

            var lexeme = _input[debut.._index];

            if (lexeme == ".")
            {
                throw new ExceptionCalculatrice(MessagesErreur.NombreInvalidePointSeul);
            }

            if (!double.TryParse(lexeme, NumberStyles.Float, CultureInfo.InvariantCulture, out var valeur))
            {
                throw new ExceptionCalculatrice(MessagesErreur.NombreInvalide(lexeme));
            }

            return new Jeton(TypeJeton.Nombre, lexeme, valeur);
        }

        private Jeton LireIdentifiant()
        {
            var debut = _index;

            while (_index < _input.Length && char.IsLetter(_input[_index]))
            {
                _index++;
            }

            var lexeme = _input[debut.._index].ToLowerInvariant();
            return new Jeton(TypeJeton.Identifiant, lexeme, 0);
        }

        private Jeton CreerJetonSimple(TypeJeton type, string lexeme)
        {
            _index++;
            return new Jeton(type, lexeme, 0);
        }

        private static void AjouterJeton(List<Jeton> jetons, Jeton jetonSuivant)
        {
            if (jetons.Count > 0 && ExigeMultiplicationImplicite(jetons[^1].Type, jetonSuivant.Type))
            {
                jetons.Add(new Jeton(TypeJeton.Multiplication, "*", 0));
            }

            jetons.Add(jetonSuivant);
        }

        private static bool ExigeMultiplicationImplicite(TypeJeton typeGauche, TypeJeton typeDroite)
        {
            var gaucheEstValeur = typeGauche is TypeJeton.Nombre or TypeJeton.ParentheseDroite;
            var droiteCommenceValeur = typeDroite is TypeJeton.Nombre or TypeJeton.ParentheseGauche or TypeJeton.Identifiant;

            return gaucheEstValeur && droiteCommenceValeur;
        }
    }
}