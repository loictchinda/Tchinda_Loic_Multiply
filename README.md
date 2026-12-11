# Multiply — Tchinda Loïc

TP Unity **Multiply** (année 2026-2027) : construction d'une croix de cubes, coloration des bouts de branches et explosion.

**Unity :** 6.6 (6000.6.12f1) — modèle Universal 3D (URP)

## Rendu

Le package à importer est à la racine du dépôt : **`Tchinda_Loic_Multiply.unitypackage`**.

## Tester le projet

1. Importer le package : **Assets → Import Package → Custom Package…**
2. Ouvrir la scène **Assets/Multiply/Scenes/Multiply**.
3. Lancer le **Play**, cliquer dans la vue Game, puis appuyer sur **S**.

La croix se construit cube par cube, les 4 bouts de branches prennent une couleur aléatoire, puis ils sont projetés depuis le centre de la croix.

## Paramètres (objet `Croix`, dans l'Inspector)

| Paramètre | Valeur par défaut | Rôle |
|---|---|---|
| Brique Prefab | Brique | Cube utilisé pour la construction |
| Longueur | 6 | Nombre de cubes sur une diagonale |
| Delai Entre Cubes | 0.25 | Temps entre la création de deux cubes (s) |
| Delai Avant Explosion | 5 | Temps entre la fin de la construction et l'explosion (s) |
| Force Explosion | 10 | Puissance de l'explosion |

## Questions traitées

1. Prefab de cube servant de brique de base
2. Croix dessinée par script, longueur des branches paramétrable
3. Construction déclenchée par la touche S
4. Délai paramétrable entre la création de chaque cube
5. Bouts de branches colorés aléatoirement
6. Explosion des cubes colorés uniquement, depuis le centre de la croix, sans gravité ; les cubes non colorés ne subissent aucune force

## Organisation

```
Assets/Multiply
├── Prefabs/Brique.prefab
├── Scenes/Multiply.unity
└── Scripts/Croix.cs
```
