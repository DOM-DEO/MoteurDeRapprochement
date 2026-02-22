# Moteur de Rapprochement Bancaire

## Description
Ce projet conçu en C#/.NET Framework 4.8 permet de rapprocher des transactions bancaires et comptables à partir de fichiers CSV.  
Le moteur détecte automatiquement les matchs exacts, les matchs avec tolérance sur dates et montants, ainsi que les cas ambigus.  
Il génère un fichier CSV des transactions matchées et un rapport texte complet pour l’audit.

---

## Prérequis

- Visual Studio 2022 ou version compatible
- .NET Framework 4.8
- Fichiers CSV d’entrée : `bank.csv` et `accounting.csv` (dans `TransactionFiles/`)
- Packages NuGet restaurés automatiquement

---

## Structure du projet

MoteurDeRapprochement/
│
├─ MoteurDeRapprochement.App/
│ ├─ Models/
│ │ ├─ Transaction.cs
│ │ ├─ MatchResult.cs
│ │ └─ MatchRule.cs
│ ├─ Services/
│ │ ├─ CsvFilesParser.cs
│ │ ├─ MoteurDeRapprochement.cs
│ │ ├─ OutputWriter.cs
│ │ └─ SettingsLoader.cs
│ │
│ │─ TransactionFiles/
│ │ ├─ bank.csv
│ │ └─ accounting.csv
│ │
│ └─ Program.cs
│
├─ MoteurDeRapprochement.Tests/
  ├─ CsvFilesParserTests.cs
  └─ MoteurDeRapprochementTests.cs

---

## Exécution

1. Cloner le dépôt et ouvrir la solution `.sln`.
2. Restaurer les packages NuGet si nécessaire.
3. S’assurer que les fichiers CSV sont dans `TransactionFiles/`.
4. Lancer le projet `MoteurDeRapprochement.App`.
5. Les résultats seront générés dans `outputFiles/` :
   - `matches.csv` : liste des transactions matchées avec score et règle appliquée.
   - `report.txt` : rapport complet avec volumes, qualité des matchs, cas ambigus, taux de rapprochement et transactions non matchées.

---

## Exemple de `report.txt`

=== REPORT DE RAPPROCHEMENT ===

--- VOLUMETRIE ---
Nb total transactions banque : 73
Nb total transactions compta : 77
Nb matchés : 70
Nb non matchés banque : 3
Nb non matchés compta : 7
Taux de rapprochement banque : 95.89 %
Taux de rapprochement compta : 90.91 %

--- QUALITE DES MATCHS ---
ExactMatch : 55
AmountExact_DateTolerance1 : 10
DateExact_AmountTolerance5 : 3
DateTolerance2_AmountTolerance5 : 2

Nb matchs faibles (Score < 85) : 5
Nb matchs ambigus : 7

--- CAS AMBIGUS ---
BankId: 7
BankId: 12
BankId: 29
...

--- NON MATCHES BANQUE ---
41
61
67

--- NON MATCHES COMPTA ---
65
66

---

## Hypothèses & choix techniques

- Le matching est déterministe grâce au tri stable par `Id`.
- Une transaction comptable ne peut être utilisée qu’une seule fois (implémenté avec `HashSet` pour O(1) lookup).
- Quatre (4) règles de rapprochement avec score et tolérances paramétrables :
  1. ExactMatch (100)
  2. AmountExact_DateTolerance1 (85)
  3. DateExact_AmountTolerance5 (70)
  4. DateTolerance2_AmountTolerance5 (55)
- Les seuils de tolérance sont configurables via `appsettings.json`. - `BONUS chosi` 
- Separation claire des responsabilités (`Models`, `Services`, `Tests`).

---

## Limites

- Pas de support pour fichiers CSV très volumineux (streaming non implémenté).
- Pas de gestion de formats de date multiples.
- Reporting limité au format CSV et texte (pas de PDF ou Excel).

---

## Améliorations possibles

1. Ajouter logging complet au lieu de `Console.WriteLine`.
2. Support multi-fichiers et formats divers.
3. Export en Excel ou PDF pour reporting.
4. Interface utilisateur légère (WinForms ou Web UI).
5. Optimisation du matching pour grands volumes (algorithmes plus performants).

---

## Tests supplémentaires envisagés

- Tests de performance sur gros fichiers CSV.
- Tests sur montants limites (boundary cases).
- Tests multi-matching pour détecter correctement les ambiguïtés.
- Tests de configuration avec `appsettings.json` pour différents seuils.
- Tests d’intégrité du rapport généré (`report.txt`) et des exports CSV.

---

## Tests Unitaires

- Projet `MoteurDeRapprochement.Tests` utilisant MSTest.
- Vérifie :
  - Parsing CSV
  - Fonctionnement des règles de rapprochement
  - Gestion des cas ambigus et faibles scores
- Pour lancer les tests :
  - Visual Studio → Test Explorer → Run All
  - ou `dotnet test` depuis la ligne de commande

---

## Points professionnels mis en avant

1. Séparation claire des responsabilités (`Models`, `Services`, `Tests`).
2. Algorithme déterministe avec tri stable et `HashSet`.
3. Gestion des cas ambigus et faibles scores.
4. Reporting complet et orienté audit.
5. Tests unitaires couvrant parsing et matching.
6. Paramétrage flexible via `appsettings.json`.
7. Capacité à identifier limites et améliorations possibles.

---

## Commandes Git recommandées

```bash
git init
git add .
git commit -m "Initial commit - moteur de rapprochement"
git remote add origin <URL_REPO>
git push -u origin main
