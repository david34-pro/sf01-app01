# Règles du dépôt

Application console .NET 10 qui compte les jours ouvrés français.

## Organisation

- `src/WorkingDays.Core` : jours fériés et calcul, sans entrée ni sortie console.
- `src/WorkingDays.Cli` : lecture des arguments et affichage.
- `tests/WorkingDays.Tests` : tests xUnit.

## Vérifier un changement

```bash
dotnet build -c Release -warnaserror
```

```bash
dotnet test -c Release --no-build
```

Les deux doivent réussir avant d'ouvrir une PR.

## Règles métier

- Comptage entre deux dates : les deux bornes sont incluses.
- Échéance (`--due`) : le jour de départ ne compte pas. S'il n'est pas ouvré, le premier jour ouvré qui suit est le jour 1.
- Les samedis, les dimanches et les jours fériés du territoire ne sont pas ouvrés : 11 jours communs, plus les jours légaux du territoire choisi (`--territory`), métropole par défaut.
- Alsace-Moselle : deux territoires au choix, avec ou sans le Vendredi saint, selon la commune.
- Les jours chômés par usage local (Mardi gras, par exemple) ne sont pas comptés comme fériés.
- Les ponts ne sont déduits qu'avec l'option `--bridges` : lundi avant un mardi férié, vendredi après un jeudi férié.

## À respecter

- Code, noms et commentaires en anglais ; documentation en français.
- Toute correction de bug ajoute un test qui échoue sans elle.
- Ne jamais supprimer ni affaiblir un test pour le faire passer.
- Ne pas modifier `.github/` ni ajouter de paquet NuGet sans que le ticket le demande.
- Une règle métier absente du ticket ou de ce fichier : poser la question, ne pas l'inventer.
- Question, analyse ou choix présenté à une personne : en français simple, avec ce que fait l'application aujourd'hui, un exemple concret et la conséquence de chaque choix.
