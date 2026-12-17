# EzoDefi

## Calculatrice console C#

Ce dépôt contient maintenant une application console C# qui évalue des expressions mathématiques en chaîne de caractères.

### Architecture (SOLID / OO)

Le code est découpé en couches avec séparation des responsabilités:

- `CalculatorConsole` : couche présentation (I/O console)
- `Calculator.Core` : librairie métier injectable
	- `Abstractions` : contrats (`IEvaluateurExpression`, `IAnalyseurLexical`, `IAnalyseurExpression`)
  - `Application` : orchestration/évaluation (`EvaluateurExpression`, `AnalyseurExpression`)
  - `Domain` : modèles et erreurs (`Jeton`, `TypeJeton`, `ExceptionCalculatrice`)
  - `Infrastructure` : implémentation technique (`AnalyseurLexicalExpression`)

L'injection est faite par constructeur au niveau du point d'entrée de la console (composition root).

### Fonctionnalités

- Nombres entiers et décimaux (point)
- Nombres négatifs et opérateurs unaires (+ et -)
- Opérateurs `+`, `-`, `*`, `/`, `^`
- Multiplication implicite (ex: `2(2-5)` équivaut à `2*(2-5)`)
- Parenthèses
- Fonction `sqrt(...)`
- Gestion des espaces
- Respect des priorités opératoires
- Messages d'erreur explicites (ex: division par zéro, parenthèses invalides)
- Localisation FR/EN des messages via fichiers `.resx`
- Cultures supportées explicitement: `fr-CA` et `en-US` (fallback contrôlé vers `fr-CA`)

### Exemples

- `1 + 2` => `3`
- `1 + -1` => `0`
- `-1 - -1` => `0`
- `(2+5)*3` => `21`
- `2(2-5)` => `-6`
- `(5+3)7` => `56`
- `2+2*5+5` => `17`
- `2.8*3-1` => `7.4`
- `2^8*5-1` => `1279`
- `sqrt(4)` => `2`

### Exécution

Depuis la racine du dépôt:

```powershell
dotnet run --project .\CalculatorConsole\CalculatorConsole.csproj -- --culture fr-CA "2^8*5-1"
```

Mode interactif:

```powershell
dotnet run --project .\CalculatorConsole\CalculatorConsole.csproj
```

Le programme vous demandera d'abord la langue (`fr-CA`/`fr` ou `en-US`/`en`), puis vous pourrez saisir une expression à chaque ligne (ligne vide pour quitter).

Forcer la langue en anglais:

```powershell
dotnet run --project .\CalculatorConsole\CalculatorConsole.csproj -- --culture en-US "1/0"
```

### Tests unitaires (xUnit)

Projet de tests : `Calculator.Core.Tests`

```powershell
dotnet test .\Calculator.Core.Tests\Calculator.Core.Tests.csproj
```
