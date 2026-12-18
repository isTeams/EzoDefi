# Plan détaillé — Ajouter un nouvel opérateur ou une nouvelle fonction

## 1. Objectif

Ce document décrit les étapes nécessaires pour étendre le moteur de calcul avec :

- un opérateur binaire, par exemple `%`, `mod` ou `//` ;
- une fonction à un argument, par exemple `sin(x)`, `cos(x)` ou `tan(x)` ;
- une fonction à plusieurs arguments, par exemple `pow(x, y)` ou `min(x, y)`.

## 2. Architecture concernée

Le traitement d'une expression suit ce parcours :

```text
Chaîne saisie par l'utilisateur
		↓
AnalyseurLexicalExpression
		↓
Liste de jetons
		↓
AnalyseurExpression
		↓
Résultat numérique
		↓
ExecutantCalculatriceConsole
```

Les principaux fichiers concernés sont :

| Fichier | Rôle |
|---|---|
| `Calculator.Core/Domain/TokenType.cs` | Types de jetons reconnus |
| `Calculator.Core/Domain/Token.cs` | Représentation d'un jeton |
| `Calculator.Core/Infrastructure/Lexing/ExpressionTokenizer.cs` | Analyse lexicale |
| `Calculator.Core/Application/ExpressionParser.cs` | Grammaire, priorité et évaluation |
| `Calculator.Core/Application/ExpressionEvaluator.cs` | Orchestration du calcul |
| `Calculator.Core/Resources/MessagesErreur*.cs` | Accès aux messages localisés |
| `Calculator.Core/Resources/MessagesErreur*.resx` | Traductions des erreurs |
| `Calculator.Core.Tests/EvaluateurExpressionTests.cs` | Tests du moteur |
| `README.md` | Documentation utilisateur |

## 3. Définir la spécification avant l'implémentation

Pour chaque nouvel élément, définir explicitement :

1. la syntaxe acceptée ;
2. le nombre d'arguments ou d'opérandes ;
3. la priorité par rapport aux opérateurs existants ;
4. l'associativité, soit à gauche, soit à droite ;
5. le type de résultat ;
6. les valeurs ou combinaisons interdites ;
7. les erreurs qui devront être affichées ;
8. les exemples normaux et les cas limites.

### Exemple de spécification pour `%`

```text
Syntaxe         : 10 % 3
Nombre d'opérandes : 2
Priorité        : identique à * et /
Associativité   : gauche
Résultat        : double
Cas interdit    : opérande droite égale à 0
Résultat attendu: 1
```

### Exemple de spécification pour `sin`

```text
Syntaxe         : sin(expression)
Nombre d'arguments : 1
Unité d'angle   : radians
Résultat        : Math.Sin(argument)
Cas interdit    : aucun domaine interdit supplémentaire
```

### Exemple de spécification pour `pow`

```text
Syntaxe         : pow(expression, expression)
Nombre d'arguments : 2
Résultat        : Math.Pow(premier argument, second argument)
Cas limite      : argument manquant ou nombre d'arguments incorrect
```

## 4. Ajouter un opérateur infixe

Cette section utilise `%` comme exemple. La même démarche s'applique à tout opérateur symbolique binaire.

### 4.1. Ajouter le type de jeton

Dans `Calculator.Core/Domain/TokenType.cs`, ajouter une valeur descriptive :

```csharp
Modulo,
```

Conserver des noms qui décrivent l'opération plutôt que son apparence visuelle. Par exemple, préférer `Modulo` à `Pourcentage`.

### 4.2. Reconnaître le symbole dans l'analyseur lexical

Dans `Calculator.Core/Infrastructure/Lexing/ExpressionTokenizer.cs`, ajouter le nouveau caractère dans le `switch` qui crée les jetons simples :

```csharp
'%' => CreerJetonSimple(TypeJeton.Modulo, "%"),
```

L'analyseur lexical doit ensuite produire la structure suivante :

```text
10 % 3
↓
Nombre(10), Modulo, Nombre(3), FinEntree
```

À cette étape, ne pas encore calculer le résultat. Le rôle de l'analyseur lexical est uniquement de reconnaître les symboles et de construire les jetons.

### 4.3. Vérifier la multiplication implicite

Vérifier la méthode `ExigeMultiplicationImplicite` dans `ExpressionTokenizer.cs`.

Le nouveau symbole ne doit pas déclencher de multiplication implicite. Après la lecture de `%`, des expressions invalides comme `10 % % 3` devront être rejetées par l'analyseur syntaxique.

### 4.4. Choisir le niveau de priorité

L'ordre actuel du plus faible au plus fort est :

```text
AnalyserExpression : +, -
		↓
AnalyserTerme      : *, /
		↓
AnalyserPuissance  : ^
		↓
AnalyserUnaire     : + unaire, - unaire
		↓
AnalyserPrimaire   : nombre, fonction, parenthèses
```

Un opérateur doit être ajouté dans le niveau correspondant à sa priorité.

- `%` : généralement dans `AnalyserTerme`, avec `*` et `/` ;
- un opérateur plus faible que `+` : créer une nouvelle méthode de grammaire ;
- un opérateur plus fort que `^` : créer un niveau entre `AnalyserPuissance` et `AnalyserUnaire` ;
- un opérateur associatif à droite : suivre le modèle récursif de `AnalyserPuissance`.

### 4.5. Évaluer l'opérateur

Dans `Calculator.Core/Application/ExpressionParser.cs`, ajouter `TypeJeton.Modulo` à la condition de `AnalyserTerme`, puis traiter l'opération.

Exemple :

```csharp
while (Courant.Type is
	   TypeJeton.Multiplication or
	   TypeJeton.Division or
	   TypeJeton.Modulo)
{
	var operateur = Avancer();
	var droite = AnalyserPuissance();

	if (operateur.Type == TypeJeton.Multiplication)
	{
		value *= droite;
	}
	else if (operateur.Type == TypeJeton.Division)
	{
		if (droite == 0)
		{
			throw new ExceptionCalculatrice(MessagesErreur.DivisionParZero);
		}

		value /= droite;
	}
	else
	{
		if (droite == 0)
		{
			throw new ExceptionCalculatrice(MessagesErreur.ModuloParZero);
		}

		value %= droite;
	}
}
```

Les branches doivent rester cohérentes avec les opérateurs voisins et toujours lever une `ExceptionCalculatrice` pour une erreur prévue par le domaine.

### 4.6. Ajouter l'erreur localisée

Dans `Calculator.Core/Resources/MessagesErreur.cs`, ajouter :

```csharp
public static string ModuloParZero => Lire("ModuloParZero");
```

Ajouter ensuite la clé `ModuloParZero` dans :

- `Calculator.Core/Resources/MessagesErreur.resx` ;
- `Calculator.Core/Resources/MessagesErreur.fr-CA.resx` ;
- `Calculator.Core/Resources/MessagesErreur.en-US.resx`.

Exemples de traduction :

```text
fr-CA : Modulo par zéro.
en-US : Modulo by zero.
```

## 5. Ajouter une fonction à un argument

Cette section utilise `sin` et `cos` comme exemples.

### 5.1. Réutiliser le jeton `Identifiant`

Les noms alphabétiques sont déjà transformés en `TypeJeton.Identifiant`. Aucun nouveau `TypeJeton` n'est donc nécessaire pour `sin` ou `cos`.

### 5.2. Implémenter la fonction dans le parseur

Dans `AnalyserPrimaire()` de `ExpressionParser.cs`, le nom de fonction est déjà lu, suivi de :

1. une parenthèse ouvrante ;
2. une expression représentant l'argument ;
3. une parenthèse fermante.

Ajouter les nouveaux cas dans le `switch` :

```csharp
"sin" => Math.Sin(argument),
"cos" => Math.Cos(argument),
```

Pour éviter les ambiguïtés, documenter l'unité des angles. Les méthodes `Math.Sin`, `Math.Cos` et `Math.Tan` utilisent les radians.

### 5.3. Gérer le domaine

Certaines fonctions doivent refuser certaines valeurs.

Exemples :

- une valeur négative pour `sqrt` ;
- un diviseur nul ;
- une base ou un exposant incompatible avec la fonction ;
- un résultat infini ou indéfini, si le produit choisit de l'interdire.

Ne pas masquer ces erreurs avec une valeur de repli telle que `double.NaN` ou zéro. Lever une `ExceptionCalculatrice` avec un message localisé lorsque le comportement doit être présenté à l'utilisateur.

## 6. Ajouter une fonction à plusieurs arguments

Cette section utilise `pow(base, exposant)` comme exemple. L'opérateur `^` existe déjà, mais `pow` illustre une fonction à deux arguments.

### 6.1. Ajouter le jeton de séparation

Dans `TokenType.cs`, ajouter :

```csharp
Virgule,
```

### 6.2. Reconnaître la virgule

Dans `ExpressionTokenizer.cs`, ajouter :

```csharp
',' => CreerJetonSimple(TypeJeton.Virgule, ","),
```

### 6.3. Ajouter les messages de structure

Ajouter au minimum :

- `VirguleAttendueApresArgument` ;
- `ArgumentAttendu` ;
- éventuellement `NombreArgumentsInvalide`.

Les messages doivent être déclarés dans `MessagesErreur.cs` puis traduits dans les trois fichiers `.resx`.

### 6.4. Adapter `AnalyserPrimaire`

Le traitement des fonctions à plusieurs arguments doit :

1. lire le nom de la fonction ;
2. exiger `(` ;
3. analyser le premier argument ;
4. exiger `,` ;
5. analyser le second argument ;
6. exiger `)` ;
7. appeler la fonction appropriée ;
8. rejeter un nombre d'arguments incorrect.

Structure conceptuelle :

```csharp
var nom = Avancer().Lexeme;

Attendre(TypeJeton.ParentheseGauche, MessagesErreur.ParentheseOuvranteAttendueApresFonction);

var premierArgument = AnalyserExpression();
Attendre(TypeJeton.Virgule, MessagesErreur.VirguleAttendueApresArgument);
var secondArgument = AnalyserExpression();

Attendre(TypeJeton.ParentheseDroite, MessagesErreur.ParentheseFermanteAttendueApresArgument);

return nom switch
{
	"pow" => Math.Pow(premierArgument, secondArgument),
	_ => throw new ExceptionCalculatrice(MessagesErreur.FonctionInconnue(nom))
};
```

Cette structure est illustrative. Dans l'implémentation finale, il est préférable d'éviter de dupliquer le traitement des fonctions à un et à plusieurs arguments. Une fonction utilitaire d'analyse des arguments peut centraliser la validation des parenthèses et des virgules.

### 6.5. Préserver les fonctions existantes

L'extension ne doit pas modifier le comportement actuel de :

```text
sqrt(4)
```

La liste d'arguments doit être compatible avec les fonctions à un ou plusieurs paramètres sans accepter de formes ambiguës.

## 7. Ajouter les tests unitaires

Ajouter les tests dans `Calculator.Core.Tests/EvaluateurExpressionTests.cs` ou dans une classe spécialisée si le nombre de cas augmente.

### 7.1. Tests d'un opérateur infixe

Pour `%` :

```csharp
[Theory]
[InlineData("10 % 3", 1d)]
[InlineData("10%3", 1d)]
[InlineData("10 + 5 % 3", 12d)]
[InlineData("2 * 5 % 3", 1d)]
public void Evaluer_Modulo_DoitAppliquerLaPrioriteEtRetournerLeResultat(
	string expression,
	double attendu)
{
	var evaluateur = CreerEvaluateur();

	var resultat = evaluateur.Evaluer(expression);

	Assert.Equal(attendu, resultat, precision: 10);
}

[Fact]
public void Evaluer_ModuloParZero_DoitLeverUneExceptionCalculatrice()
{
	var evaluateur = CreerEvaluateur();

	Assert.Throws<ExceptionCalculatrice>(() => evaluateur.Evaluer("10 % 0"));
}
```

### 7.2. Tests des fonctions trigonométriques

Tester au minimum :

- `sin(0)` ;
- `cos(0)` ;
- `sin` ou `cos` avec une valeur composée, par exemple `cos(1-1)` ;
- multiplication implicite autour d'une fonction, si elle est prise en charge ;
- fonction imbriquée dans une autre expression ;
- précision des nombres à virgule flottante avec une tolérance.

Exemple :

```csharp
[Fact]
public void Evaluer_SinusPiSurDeux_DoitRetournerUnAvecTolerance()
{
	var evaluateur = CreerEvaluateur();

	var resultat = evaluateur.Evaluer("sin(1.5707963267948966)");

	Assert.Equal(1d, resultat, precision: 10);
}
```

### 7.3. Tests de `pow`

Couvrir :

- `pow(2, 8)` ;
- `pow(2, 3 + 1)` ;
- `pow(-2, 3)` ;
- `pow(2)` ;
- `pow(2,)` ;
- `pow(,2)` ;
- `pow(2,3,4)` ;
- `pow(2 3)` ;
- `pow(2,3` ;
- `pow(2,3)` imbriqué dans une autre expression.

Chaque entrée mal formée doit être rejetée par `ExceptionCalculatrice` plutôt que provoquer une exception interne non contrôlée.

### 7.4. Tests de non-régression

Rejouer la suite complète afin de vérifier que ces comportements restent inchangés :

- opérateurs `+`, `-`, `*`, `/`, `^` ;
- opérateurs unaires ;
- parenthèses ;
- multiplication implicite ;
- fonction `sqrt` ;
- erreurs de nombre ;
- division par zéro ;
- messages localisés.

## 8. Ajouter ou étendre la localisation

Pour chaque nouveau message :

1. choisir une clé stable ;
2. ajouter la propriété dans `MessagesErreur.cs` ;
3. ajouter la valeur par défaut dans `MessagesErreur.resx` ;
4. ajouter la traduction dans `MessagesErreur.fr-CA.resx` ;
5. ajouter la traduction dans `MessagesErreur.en-US.resx` ;
6. vérifier qu'aucune clé n'est absente d'une culture.

Si des arguments dynamiques sont nécessaires, utiliser une méthode `Formater` dans `MessagesErreur.cs` plutôt que concaténer les chaînes dans le parseur.

## 9. Mettre à jour la documentation

Dans `README.md`, ajouter :

- le nouvel opérateur ou la nouvelle fonction dans la liste des fonctionnalités ;
- sa priorité ;
- son associativité, si elle n'est pas évidente ;
- son domaine de validité ;
- l'unité utilisée par les fonctions trigonométriques ;
- plusieurs exemples avec leur résultat attendu ;
- les erreurs importantes, comme la division ou le modulo par zéro.

Exemples :

```text
10 % 3       => 1
sin(0)       => 0
cos(0)       => 1
pow(2, 8)    => 256
```

## 10. Mettre à jour la console si nécessaire

Dans la majorité des cas, `CalculatorConsole` n'a pas besoin d'être modifié. La console appelle déjà `IEvaluateurExpression` et affiche les `ExceptionCalculatrice`.

Une modification supplémentaire est nécessaire seulement si :

- de nouvelles options de ligne de commande sont ajoutées ;
- le format d'affichage du résultat change ;
- un mode spécifique aux angles ou à la précision est proposé ;
- une nouvelle catégorie d'erreur doit être traitée autrement.

## 11. Validation

Exécuter d'abord les tests ciblés, puis la suite complète :

```powershell
dotnet test .\Calculator.Core.Tests\Calculator.Core.Tests.csproj
```

Tester ensuite manuellement les nouvelles expressions dans la console :

```powershell
dotnet run --project .\CalculatorConsole\CalculatorConsole.csproj --culture fr-CA "10 % 3"
dotnet run --project .\CalculatorConsole\CalculatorConsole.csproj --culture en-US "cos(0)"
dotnet run --project .\CalculatorConsole\CalculatorConsole.csproj --culture fr-CA "pow(2, 8)"
```

Compiler également la solution :

```powershell
dotnet build .\EzoDefi.slnx
```

## 12. Checklist finale

- [ ] Le nouvel opérateur ou la nouvelle fonction possède une spécification claire.
- [ ] Tous les nouveaux symboles sont reconnus par l'analyseur lexical.
- [ ] Le type de jeton approprié a été ajouté si nécessaire.
- [ ] La priorité est placée au bon niveau de grammaire.
- [ ] L'associativité produit le résultat attendu.
- [ ] La multiplication implicite n'est pas perturbée.
- [ ] Les parenthèses fonctionnent correctement.
- [ ] Les opérateurs unaires fonctionnent correctement.
- [ ] Les fonctions peuvent être imbriquées si nécessaire.
- [ ] Les entrées invalides lèvent `ExceptionCalculatrice`.
- [ ] Les messages sont disponibles en français et en anglais.
- [ ] Les cas nominaux sont testés.
- [ ] Les cas limites et erreurs sont testés.
- [ ] Les tests existants passent sans régression.
- [ ] Le fichier `README.md` décrit la nouvelle fonctionnalité.
- [ ] Le projet et la solution se compilent sans erreur.

## 13. Ordre d'implémentation recommandé

Pour limiter les risques, implémenter les nouveautés dans cet ordre :

1. fonctions simples à un argument, par exemple `sin` ou `cos` ;
2. opérateur infixe simple, par exemple `%` ;
3. gestion de la virgule ;
4. fonction à plusieurs arguments, par exemple `pow(a, b)` ;
5. opérateurs plus complexes nécessitant un nouveau niveau de priorité ;
6. documentation et validation finale.

À chaque étape, exécuter les tests avant de passer à la suivante. Cela permet d'identifier rapidement une régression dans le lexer, la priorité des opérateurs ou la gestion des erreurs.
