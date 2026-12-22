# sf01-app01

Application de test de l'usine logicielle. Elle compte les jours ouvrés entre deux dates (bornes incluses), hors week-ends et jours fériés de France métropolitaine.

```bash
dotnet run --project src/WorkingDays.Cli -- 2026-01-01 2026-12-31
```

Résultat : `252`.

## Déduire les ponts

L'option `--bridges` déduit aussi les ponts. Un pont est le lundi qui précède un jour férié tombant un mardi, ou le vendredi qui suit un jour férié tombant un jeudi. Un jour férié tombant un mercredi, un samedi ou un dimanche ne crée pas de pont.

L'option s'écrit une seule fois, avant, entre ou après les deux dates. Elle ne se combine pas avec `--holidays`, dont la liste ne contient pas les ponts.

```bash
dotnet run --project src/WorkingDays.Cli -- 2026-01-01 2026-12-31 --bridges
```

Résultat : `249`. Les ponts de 2026 sont le 2 janvier, le 15 mai et le 13 juillet.

## Lister les jours fériés

L'option `--holidays <année>` affiche les jours fériés de l'année, un par ligne, au format `yyyy-MM-dd` et en ordre croissant. L'année va de 1 à 9999.

```bash
dotnet run --project src/WorkingDays.Cli -- --holidays 2026
```

Résultat :

```text
2026-01-01
2026-04-06
2026-05-01
2026-05-08
2026-05-14
2026-05-25
2026-07-14
2026-08-15
2026-11-01
2026-11-11
2026-12-25
```

La liste actuelle des 11 jours fériés s'applique à toutes les années, sans tenir compte de l'histoire de chacun. Quand deux d'entre eux tombent le même jour (1er mai 2008), la date n'apparaît qu'une fois.

L'option `--weekday` ajoute après chaque date le jour de la semaine en français. Elle s'écrit une seule fois, avant, entre ou après `--holidays` et l'année, et ne s'emploie qu'avec `--holidays`.

```bash
dotnet run --project src/WorkingDays.Cli -- --holidays 2026 --weekday
```

Début du résultat :

```text
2026-01-01 jeudi
2026-04-06 lundi
2026-05-01 vendredi
```

## Afficher l'aide

L'option `--help` affiche l'aide sur la sortie normale, avec le code de retour 0. Elle s'emploie seule : avec un autre paramètre, ou répétée, c'est une erreur de saisie.

```bash
dotnet run --project src/WorkingDays.Cli -- --help
```

Les règles de travail pour les agents sont dans [AGENTS.md](AGENTS.md).
