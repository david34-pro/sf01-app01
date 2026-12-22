# sf01-app01

Application de test de l'usine logicielle. Elle compte les jours ouvrés entre deux dates (bornes incluses), hors week-ends et jours fériés du territoire choisi (France métropolitaine par défaut). Elle calcule aussi une date d'échéance à partir d'une date et d'un nombre de jours ouvrés.

```bash
dotnet run --project src/WorkingDays.Cli -- 2026-01-01 2026-12-31
```

Résultat : `252`.

## Choisir un territoire

L'option `--territory <nom>` applique les jours fériés d'un territoire au comptage, aux ponts, à l'échéance et à la liste des jours fériés. Sans elle, le calcul est celui de la métropole.

Chaque territoire a les 11 jours fériés de métropole, plus les jours suivants :

| Nom | Territoire | Jours ajoutés |
| --- | --- | --- |
| `metropole` | France métropolitaine hors Alsace-Moselle (choix par défaut) | aucun |
| `alsace-moselle` | Alsace-Moselle, commune où le Vendredi saint n'est pas férié | 26 décembre |
| `alsace-moselle-vendredi-saint` | Alsace-Moselle, commune où le Vendredi saint est férié | Vendredi saint, 26 décembre |
| `guadeloupe` | Guadeloupe | 27 mai |
| `martinique` | Martinique | 22 mai |
| `guyane` | Guyane | 10 juin |
| `la-reunion` | La Réunion | 20 décembre |
| `mayotte` | Mayotte | 27 avril |

En Alsace-Moselle, c'est à vous de choisir entre les deux noms selon votre commune : l'application ne la connaît pas. Seuls les jours fériés légaux sont déduits : les jours chômés par usage local, comme le Mardi gras aux Antilles, restent ouvrés.

```bash
dotnet run --project src/WorkingDays.Cli -- 2026-05-22 2026-05-22 --territory martinique
```

Résultat : `0` (`1` sans l'option).

L'option s'écrit une seule fois, à n'importe quelle place, et son nom la suit immédiatement, en minuscules et exactement comme dans le tableau. Un nom absent ou inconnu, une option répétée ou son emploi avec `--help` sont des erreurs de saisie (aide d'utilisation sur la sortie d'erreur, code de retour 2).

## Déduire les ponts

L'option `--bridges` déduit aussi les ponts. Un pont est le lundi qui précède un jour férié tombant un mardi, ou le vendredi qui suit un jour férié tombant un jeudi. Un jour férié tombant un mercredi, un samedi ou un dimanche ne crée pas de pont.

L'option s'écrit une seule fois, avant, entre ou après les deux dates. Elle ne se combine pas avec `--holidays`, dont la liste ne contient pas les ponts.

```bash
dotnet run --project src/WorkingDays.Cli -- 2026-01-01 2026-12-31 --bridges
```

Résultat : `249`. Les ponts de 2026 sont le 2 janvier, le 15 mai et le 13 juillet.

## Calculer une date d'échéance

La commande `--due <date> <jours>` affiche la date d'échéance au format `yyyy-MM-dd`.

```bash
dotnet run --project src/WorkingDays.Cli -- --due 2026-03-02 10
```

Résultat : `2026-03-16`.

Le jour de départ ne compte pas : on compte à partir du lendemain, et l'échéance est le n-ième jour ouvré. Si le départ tombe un week-end ou un jour férié, le premier jour ouvré qui suit est donc le jour 1 : du samedi 7 mars 2026 avec 10 jours, l'échéance est le vendredi 20 mars 2026.

Le comptage entre deux dates inclut au contraire les deux bornes : du 2 au 16 mars 2026, il affiche `11`, alors que le délai est de 10 jours.

L'option `--bridges` déduit aussi les ponts. Elle s'écrit une seule fois, à n'importe quelle place. En dehors des options `--bridges` et `--territory <nom>`, les paramètres gardent cet ordre : `--due`, la date, puis le nombre de jours.

```bash
dotnet run --project src/WorkingDays.Cli -- --due 2026-07-10 1 --bridges
```

Résultat : `2026-07-15`.

Sont des erreurs de saisie (aide d'utilisation sur la sortie d'erreur, code de retour 2) : un nombre de jours nul, négatif, décimal ou trop grand pour un entier, ainsi que l'emploi de `--due` avec `--weekday`, `--holidays` ou `--help`. Si l'échéance dépasse le 31 décembre 9999, le message `The due date is after 9999-12-31.` s'affiche sur la sortie d'erreur, avec le code de retour 2.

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

La liste actuelle des jours fériés (les 11 communs et ceux du territoire) s'applique à toutes les années, sans tenir compte de l'histoire de chacun. Quand deux d'entre eux tombent le même jour (1er mai 2008), la date n'apparaît qu'une fois.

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
