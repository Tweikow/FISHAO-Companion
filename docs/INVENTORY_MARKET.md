> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Inventaire : historique des prix et accès au Marché — 1.0.42

> Archive historique : depuis la 1.0.71 le module de vente est retiré. Les anciens parcours et tests de reconnaissance des ventes ne sont plus applicables. Voir [Journal du stock](STOCK_HISTORY.md).

## Architecture auditée

`InventoryView` présente un DataGrid dans la fenêtre overlay, regroupé par `(FishId, Variant)` ; les captures et actions de sélection, retrait, vente déclarative et synchronisation sont conservées. `InventoryItem` porte les valeurs de présentation. `MarketView` filtre le catalogue par nom, zone, appât et variante et ouvre `MarketFishView`. La navigation utilise `OverlayWindow.OpenPage` et sa pile de vues, sans fenêtre supplémentaire.

`Workspace.Reload` recharge SQLite et notifie `CurrentSession`, signal déjà écouté par les deux vues ; `Prices`, `Latest` et `History` étaient les données communes. Le catalogue `MarketCatalogue.Build` sélectionne le dernier jour et, pour les corrections d’une même journée, le relevé le plus récemment observé. Les identifiants stables du catalogue et `Variant.Normal` / `Variant.Shiny` servent aux associations ; les noms affichés ne servent pas à router la navigation.

La fiche Marché proposait 7 / 30 / 90 jours / tout l’historique, bornés par la date UTC courante, et interrompait ses segments aux jours absents. Ses min/max de synthèse portent sur tout l’historique, indépendamment de la période du graphique. Le `% marché` existant est `Price.PublishedChange`, publié par la source, et n’est pas calculé à partir d’un passé reconstitué. La palette sémantique existante : hausse #72DEB6, baisse #FF7F89, neutre/inconnu #A8B9CA ; Shiny conserve son libellé ✦.

L’actualisation réseau reste `Workspace.UpdateMarket` → `WikiSync.SyncMarket`, avec cache et repli WebView2 invisible existants si 403. La planification existante utilise le cycle Europe/Paris à 01 h et une échéance de six heures. Aucune actualisation réseau n’est ajoutée par ligne. Le bouton Actualiser de l’inventaire conserve sa fonction de rechargement local ; l’actualisation des prix reste dans Marché.

## Implémentation

- `Core/PriceHistory.cs` centralise les périodes, les observations quotidiennes et leur projection : min/max/moyenne, différence absolue, pourcentage entre les première et dernière observations de la période, direction et fluctuation. La fiche Marché et l’inventaire utilisent les mêmes bornes. Le catalogue réutilise la même sélection quotidienne.
- `InventoryItem.Build` indexe les historiques une fois par rafraîchissement, au lieu de parcourir les prix pour chaque lot. Les objets de présentation sont partagés par les cellules de la vue ; aucun abonnement, timer ou accès SQLite par sparkline.
- `PriceSparkline` est un FrameworkElement dessiné avec DrawingContext : segments verts/rouges/neutres, points réels et interruptions aux dates manquantes. Pas de moteur graphique externe ni d’arbre de contrôles par point. La virtualisation des lignes/colonnes et le recyclage WPF sont explicites.
- Une période globale est conservée dans la clé privée `inventory-history-period`. Changement de période et rafraîchissement préservent les sélections et le tri. Le nouvel en-tête Évolution trie par pourcentage calculé sur la période ; le tri `% marché` conserve la valeur publiée.
- L’infobulle contient identité/variante, prix actuel, précédent observé sur l’historique complet, min/max/moyenne sur la période, différence et pourcentage de période, date du dernier relevé et avertissement après six heures. Les jours absents restent signalés. Une donnée absente ne vaut jamais zéro.
- Aucun relevé : libellé explicite ; un relevé : un point et pas de variation ; premier prix nul : différence absolue possible, pourcentage indisponible. Une période récente vide ne supprime pas le dernier prix connu. Fluctuant signifie au moins un mouvement dans chaque sens parmi les observations, sans prévision.
- Le bouton ▥ à droite utilise le style Button commun (normal, survol, appui, désactivation), une infobulle et un nom d’accessibilité. Il transmet FishId + Variant. Il ouvre la liste Marché puis la fiche détaillée ; `MarketView.OpenFish` neutralise recherche/zone/appât bloquants, choisit la variante et sélectionne la ligne. Retour : liste Marché, puis inventaire conservé. Un identifiant absent ou une variante inconnue n’est pas ouvert. Un poisson catalogué sans prix reste consultable.
- Largeurs minimales, nom tronqué avec identité complète dans l’infobulle, hauteur de ligne 43 DIP inchangée. À petite largeur, défilement horizontal plutôt qu’écrasement des données ; le bouton peut nécessiter ce défilement. Les grands tableaux restent verticalement virtualisés.

## Périmètre et protection

Aucun changement de schéma, migration, nouvelle table, duplication des prix ni dépendance externe. Seul un réglage de période utilise le système Settings existant. Aucune modification du code OCR, capture ou Auto-QTE ; une entrée de diagnostic isolé est ajoutée au démarrage avant les services. Le profil de contrôle crée ses données synthétiques dans `.tools` et construit l’overlay avec `startServices=false`. Aucun jeu n’est piloté.

Sauvegarde des sources et copie SQLite par sauvegarde en ligne depuis une connexion personnelle en lecture seule : `.tools/inventory-history-backup-20261204-070704`, intégrité `ok`. La version 1.0.42 a d’abord été préparée sans installation, puis installée à la demande explicite suivante (voir bilan final ci-dessous). Aucun commit, push ni publication distante.

## Fichiers

Créés : `Core/PriceHistory.cs`, `App/PriceSparkline.cs`, `App/App.InventoryMarketChecks.cs`, `tests/PriceHistoryTests.cs`, ce rapport.
Modifiés : `App/InventoryView.cs`, `App/MarketView.cs`, `App/MarketFishView.cs`, `App/App.xaml.cs` (routage du diagnostic), `Core/MarketCatalogue.cs`, `Directory.Build.props` et documents de suivi. Chemins de code relatifs à `src/FishaoCompanion.*`.

## Validation et mesures

Les résultats finaux sont consignés dans TEST_REPORT.md et les JSON/TRX de TestResults. Le banc utilise 300 espèces × deux variantes, 900 poissons dans 600 lots et 17 400 prix synthétiques (29 journées avec un jour manquant), sans réseau. Les mesures d’ouverture/défilement incluent le Dispatcher WPF ; elles ne mesurent pas la cadence physique du moniteur. Deux passages de chauffe puis six constructions sont mesurés ; vingt déplacements de défilement. Les captures des quatre thèmes à 720/1100 DIP sont synthétiques. DPI réel du contrôle : 96 ; aucune validation matérielle universelle à d’autres DPI n’est revendiquée.

Le contrôle des seules vues affectées couvre comparaison des 600 lots avec le catalogue Marché, périodes, sélection, recherche/tri, clic sur bouton, allers-retours/sélections successives, variante Shiny, filtres bloquants, identifiants invalides, rafraîchissement après correction de prix, états sans prix/unique/ancien, intégrité du stock et absence de vente. Suite complète exécutée à la demande explicite de l’utilisateur. Les limites et avertissements de compilation restent documentés.


## Validation finale — 04/12/2026

### Compilation

`scripts/build.ps1` : réussite, 0 erreur, 0 avertissement C# ; sept occurrences NU1900 (audit de vulnérabilités NuGet inaccessible). Ce n’est pas un audit de sécurité réussi. Version des sources et de l’assembly : 1.0.42. Journal : [inventory-market-release-build.log](../TestResults/inventory-market-release-build.log).

### Tests de non-régression

Suite complète explicitement demandée : **2 461 réussis, 0 échec, 0 ignoré** (`scripts/test.ps1 -LogFileName inventory-market-full.trx`). Les 15 nouveaux cas PriceHistory couvrent hausse/baisse/stabilité/fluctuation, aucun/un seul relevé, zéro initial, jours absents, bornes 7/30/90, tout, corrections quotidiennes et différence entre pourcentage publié et calculé. Le run complet précède le dernier ajustement des largeurs et de la couleur des points ; les calculs métier sont identiques. TRX : [suite complète](../TestResults/inventory-market-full.trx).

Après les ajustements finaux d’interface et le passage en 1.0.42 : **1 944 tests ciblés réussis**, filtre `FullyQualifiedName~PriceHistoryTests|FullyQualifiedName~MarketCatalogueTests|FullyQualifiedName~Inventory` (beaucoup de cas paramétrés existants de reconnaissance d’inventaire inclus par ce nom). [TRX ciblé](../TestResults/inventory-market-targeted.trx). Avertissement de runner sur VSTEST_ARTIFACTS_DIRECTORY également relevé, sans échec.

### Vérification visuelle et navigation

**657 assertions WPF ciblées réussies**, dont 600 comparaisons de prix/pourcentage publié par lot avec MarketCatalogue. Rendu réel WPF inspecté sur captures locales, quatre thèmes et 720/1100 DIP ; navigation par vrai bouton, retour, sélections successives, recherche, tri et correction des prix testés. Deux lots supplémentaires servent aux cas sans prix et prix unique ancien : 602 lots/902 poissons en fin de contrôle, sans vente créée. [Assertions](../TestResults/inventory-market-final-checks.json), [résumé](../TestResults/inventory-market-final.json).

### Performances avant/après

Même fixture initiale : 600 lots, 900 poissons et 17 400 prix ; deux chauffes, six mesures de construction, une ouverture, vingt défilements, DPI 96. La synthèse finale contient `TotalRows=602` car ce champ est lu après ajout des deux cas limites ; les chronométrages précèdent cet ajout et portent bien sur 600 lots.

| Mesure locale | Avant | Après final |
| --- | ---: | ---: |
| Construction des lignes, moyenne | 108,15 ms | 20,96 ms |
| Ouverture avec rendu WPF | 443,71 ms | 398,22 ms |
| Déplacement de défilement, moyenne | 24,52 ms | 22,12 ms |
| Déplacement de défilement, maximum | 44,03 ms | 29,88 ms |
| Lignes réalisées après retour au début | 8 / 600 | 7 / 600 |

Le calcul des lignes est environ 81 % plus court sur cet essai. Défilement moyen comparable, sans dégradation observée dans cette série. Il s’agit d’un petit banc programmatique, pas d’une mesure de FPS, de consommation mémoire ou d’une garantie de fluidité sur toute machine. Les modifications de hauteur disponible expliquent la différence de lignes réalisées ; la virtualisation demeure active. [Avant](../TestResults/inventory-market-before.json) / [après final](../TestResults/inventory-market-final.json). Un premier passage intermédiaire donnait 20,50 / 251,57 / 23,00 ms (construction/ouverture/défilement) : l’ouverture varie ; seules les valeurs finales sont retenues ci-dessus, sans choisir le résultat le plus favorable.

### Captures finales (profil synthétique)

- [Vue finale Océan, 1100 DIP](../TestResults/inventory-market-final.png)
- [Nuit, 720 DIP, gauche](../TestResults/inventory-market-final-theme1-720.png) et [colonnes de droite](../TestResults/inventory-market-final-theme1-720-right.png)
- [Forêt, 1100 DIP](../TestResults/inventory-market-final-theme2-1100.png)
- [Ardoise, 1100 DIP](../TestResults/inventory-market-final-theme3-1100.png)

### Limites restantes

Pas de validation matérielle à d’autres DPI, de parcours de toutes les interfaces, ni de mesure des FPS ou allocations. Les fenêtres étroites requièrent un défilement horizontal. Il n’existe pas de chargement asynchrone par ligne : les vues projettent le snapshot mémoire déjà chargé ; une actualisation distante conserve les derniers relevés jusqu’à Reload. Aucune valeur provisoire n’est fabriquée. Les historiques réels peuvent ne contenir qu’une journée : ce cas reste explicitement insuffisant pour une évolution. Installation locale effectuée ensuite à la demande explicite ; aucune publication distante.


## Installation locale demandée ensuite — 04/12/2026, 07 h 28 Europe/Paris

L’utilisateur a explicitement demandé de mettre à jour l’overlay. Publication autonome 1.0.42 réussie ; `scripts/publish.ps1` et l’installateur incluent maintenant `docs/INVENTORY_MARKET.md`. Le paquet autonome passe les 657 assertions WPF (`TestResults/inventory-market-package-checks.json`). Son banc complémentaire mesure 23,36 ms de construction, 375,09 ms d’ouverture et 36,57 ms de défilement moyen, maximum 49,27 ms : valeurs variables selon la charge/contexte, pas de garantie FPS déduite des mesures antérieures.

### Vérification de l’installateur

Identité de test absente au contrôle préalable : cycle `scripts/test-installer.ps1 -TestBuild` exécuté sans toucher à l’identité personnelle. Installation, mise à niveau, charge utile identique, absence de données personnelles, démarrage/persistance/restauration, désinstallation, fichier utilisateur conservé et absence de raccourcis : tous réussis (`TestResults/inventory-market-installer-validation.json`). Aucune identité de test préexistante supprimée.

### Installation et conservation

Ancienne version personnelle 1.0.39 arrêtée normalement. Sauvegarde SQLite cohérente fraîche et fichiers privés vérifiés, avec copie de l’ancien dossier installé : `.tools/private-backups/inventory-market-install-20261204-072759`. Intégrité `ok`, 14 tables, 67 réglages, 366 fichiers privés sauvegardés. Mise à jour locale silencieuse 1.0.42 puis relance normale ; processus répondant et fenêtre présente.

EXE installé 1.0.42.0 identique par SHA-256 au paquet : `BB72740DB7A16C13D1DF1A716E8D108D4B351B1DDA4222AAC39C6575AC7B2712`. Toutes les tables et tous les réglages sont identiques à la sauvegarde, avant et après relance ; Auto-QTE conserve `true`. Aucune restauration d’ancien profil, aucun stock réécrit pour le test, aucune entrée de jeu de test envoyée.

Preuves : `TestResults/inventory-market-personal-install.json`, `inventory-market-personal-preservation.json`, `inventory-market-after-launch.json`, `inventory-market-running.json`. Setup conservé : `dist/FishaoCompanion-Setup-1.0.42-Windows-x64.exe` (SHA-256 `776EF34090F3B07379E0AE696B9ACC761F31B8D46D58ED378F4D282A7783B68D`). Les limitations NU1900 et DPI des contrôles précédents restent applicables. Aucun commit, push ni publication distante.


## Mise à jour active — 1.0.76 (préparée)

Le scan conserve le contrôle de toutes les pages et la validation finale. Si la sélection est confirmée mais la quantité ou l’identité est incertaine, ou si le lot est déjà lu, la confirmation permet de choisir l’espèce, la variante et la quantité. Un doublon reste interdit ; annuler conserve le stock. `InventoryScanRecovery` valide la saisie et le lot ; `InventoryGameSync` conserve le parcours et `FishNameConfirmation` affiche la récupération. Aucun changement Farm dans ce correctif.


## Suivi 1.0.77 — 10 décembre 2026
La 1.0.76 est installée : 10 réussites, 1 échec (scan complet), 8 non testés. Guppy, page 1/2, quantité 1 : « L’onglet Fish ou sa disposition n’est pas reconnu. Aucun changement effectué. » Les contrôles de sélection, de pagination, de quantité et de complétude restent obligatoires. La 1.0.77 prépare une relecture OCR ciblée du libellé Fish, une invalidation du cache après refus, une reprise du contrôle avant navigation et des messages distincts. La cause exacte en jeu n’est pas confirmée ; compilation, tests et validation restent à faire. Politique Farm inchangée, prévue en 1.0.78.
