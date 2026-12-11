> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Marché et fiches poissons — 1.0.43 installée

> Archive historique : depuis la 1.0.71 le module de vente est retiré. Les anciens parcours et tests de reconnaissance des ventes ne sont plus applicables. Voir [Journal du stock](STOCK_HISTORY.md).

## Audit avant modification

Référence : Inventaire 1.0.42, même fenêtre OverlayWindow, styles WPF sombres partagés dans App.xaml, DataGrid avec sélection, recyclage et défilement. Les prix proviennent de Workspace.Prices / SQLite ; PriceHistory centralise les journées observées, corrections, périodes 7/30/90 jours/tout. Les captures stockées, l’inventaire courant (Held) et les captures suivies (hors InventorySnapshot) sont distincts.

La liste Marché possédait déjà recherche, filtres zone/appât/variante, tri par nom/prix/rareté/zone/appât/min/max, miniatures FishPortraitView, actualisation Workspace.UpdateMarket et navigation vers MarketFishView. Sa ligne de 60 DIP donnait surtout zone/appât/extrêmes et un « taux » identique et non chiffré partout. Aucun stock personnel ni graphique miniature n’était visible. Le grand bloc de couverture historique et des explications permanentes prenaient la place de lignes utiles.

Les fiches utilisaient un portrait de 160 × 116, un nom de 30 DIP et trois grandes cartes, avant un graphique de 250 DIP. Le prix et les extrêmes se répétaient ; les min/max portaient sur tout l’historique, même après changement de période du graphique. Les informations personnelles étaient loin sous les grands panneaux de pêche ; leurs compteurs mélangeaient Normal/Shiny. La variation de prix et le retour ciblé vers l’Inventaire n’étaient pas proposés.

## Décisions de présentation

| Information | Présentation retenue et raison |
| --- | --- |
| Image, nom, rareté, variante | Conservés dans une ligne de 43 DIP, nom tronqué avec infobulle, symbole Shiny et étoiles textuelles. |
| Prix actuel | Conservé, aligné à droite dans la liste et seul montant principal en grand dans la fiche. |
| Évolution | Sparkline PriceSparkline réutilisée depuis l’Inventaire, période globale commune et variation des extrémités observées. |
| Pourcentage publié | Colonne `% marché` distincte des variations de période ; signe et texte complètent la couleur. |
| Stock personnel | Quantité de la seule variante et valeur au dernier prix connu. Zéro stock vaut zéro ; un stock positif sans prix reste inconnu. |
| Zone/appât/min/max total/tri de rareté | Conservés en colonnes secondaires via « Détails de pêche » ; les filtres et tris restent accessibles. |
| Taux de capture constant et longues explications | Retirés des lignes. Rappel factuel et accès Farm dans les détails de fiche ; aucune donnée métier effacée. |
| Grandes cartes et grandes images | Remplacées par un en-tête compact, portrait 80 × 58 et statistiques de période en ligne. |
| Informations de pêche/conditions/XP/record | Dans une section repliable ; données connues conservées, détails inconnus non inventés. |
| Relevés quotidiens | Section repliable conservée, tableau créé seulement à l’ouverture. |

Recherche sans accents, filtres zone/appât, Normal/Shiny et bouton Actualiser conservés. Une liste compacte de filtres rapides propose tous/possédés/non possédés/hausse publiée/baisse publiée. Les tris existants sont complétés par variation publiée, variation de période, quantité et valeur du stock ; les valeurs inconnues passent après les valeurs connues.

## Modèles et calculs partagés

MarketCatalogue enrichit MarketEntry avec quantité, valeur de stock, variante et PriceTrend, sans nouvelle table ni source réseau. Cache de présentation borné aux huit combinaisons variante/période, invalidé sur changement des snapshots Workspace ou du jour UTC. Les filtrages identiques ne reconstruisent pas la liste et les modifications programmatiques de recherche/zone/appât sont regroupées. Les historiques sont groupés par espèce et variante ; PriceHistory choisit la dernière correction quotidienne et les observations de la période. Aucune interpolation ni reconstitution des jours absents. Source de données et rafraîchissement inchangés : Workspace.UpdateMarket/WikiSync, cache existant et repli WebView2 invisible autorisé.

MarketFinance est une projection des mêmes observations et des compteurs existants :
- Dernier écart observé : prix de la dernière journée moins celui de la précédente journée disponible (pas nécessairement la veille).
- Pourcentage observé : cet écart / prix précédent ; indisponible si le prix précédent est nul.
- Variation de période : dernière observation de la période moins la première ; pas de variation avec moins de deux points.
- Valeur du stock : quantité actuellement Held de la variante × dernier prix connu.
- Évolution théorique de valeur : quantité actuelle constante × variation de période. Explicitement distincte d’un bénéfice réalisé ; non applicable dans l’interface si aucun poisson n’est possédé.
- Capture suivie : nombre de lignes Workspace.Catches de cette seule variante. Ne prétend pas couvrir toute l’activité antérieure du joueur.
- Position : `(prix actuel − min) / (max − min)` de la période ; indicateur neutre avec moins de deux relevés, plage constante ou historique absent. La moyenne chiffrée permet la comparaison, sans prévision ni conseil de vente.

Les montants de stock utilisent decimal pour éviter le dépassement de long lors d’une multiplication, les prix unitaires demeurent les entiers d’origine. Normal et Shiny ne sont jamais additionnés pour une fiche de variante. Aucun coût d’achat ni profit réalisé n’est déduit.

## Navigation

Le bouton Inventaire → Marché reste inchangé dans son fonctionnement : identifiant FishId + Variant, filtres bloquants neutralisés, fiche précise. Le nouveau bouton « Voir dans mon inventaire » ouvre une vue Inventaire et appelle FocusFish : filtre exact par identifiant/variante, ligne sélectionnée, défilement jusqu’à elle. « Afficher tout l’inventaire » efface ce filtre ; taper une nouvelle recherche l’efface également. Si la variante n’est pas possédée, le bouton est désactivé avec explication et la fiche affiche « Non possédé ». Aucun achat, vente ou entrée de jeu généré par ces boutons.

## Graphique et thèmes

Graphique principal conservé avec axes FB, dates et infobulles par point (prix exact et date d’observation). Segments croissants #72DEB6, décroissants #FF7F89, constants #A8B9CA, mêmes couleurs sémantiques que l’Inventaire ; les jours absents interrompent les lignes. Un point unique reste un point. Le sélecteur conserve 7/30/90 jours/tout et actualise ensemble graphique, min/moy/max, position et estimation personnelle. Il reste sélectionné après actualisation des données.

Une fenêtre étroite utilise le défilement horizontal du tableau pour préserver les colonnes ; les noms complets restent accessibles dans les infobulles. Pas de nouvelle palette, animation décorative, bibliothèque ou moteur graphique. Les portraits restent les PNG publics autorisés du cache privé, sans apparence Shiny inventée.

## Protection et périmètre

Sauvegarde des sources et copie SQLite cohérente en lecture seule avant modification : `.tools/market-redesign-backup-20261204-073046`, intégrité `ok`. Installation personnelle 1.0.42 conservée pendant la préparation ; mise à jour 1.0.43 effectuée ensuite à la demande (voir bilan final). Aucun changement de schéma, migration, suppression de données ou écriture dans la base personnelle. Aucune modification du code OCR, capture, Auto-QTE ou du client du jeu. Diagnostic isolé, overlay construit avec services désactivés ; seuls des profils synthétiques dans .tools sont utilisés. Aucun commit/push/publication distante.

## Fichiers concernés

- Core : MarketCatalogue.cs, nouveau MarketFinance.cs ; PriceHistory existant réutilisé.
- App : MarketView.cs, MarketFishView.cs, InventoryView.cs (filtre ciblé inverse), nouveau MarketPresentation.cs (liaisons de couleur/infobulle).
- Diagnostics : nouveau OverlayWindow.MarketChecks.cs, routage supplémentaire du banc App.InventoryMarketChecks.cs existant.
- Tests : nouveau MarketFinanceTests.cs ; documentation et version dans les fichiers de suivi habituels.

## Preuves

Les captures avant/après, mesures, résultats de compilation et tests sont ajoutés au bilan final ci-dessous et à TEST_REPORT.md. Elles présentent des données synthétiques, sans copie du stock personnel. Les illustrations prévisualisées proviennent uniquement des PNG wiki déjà présents dans le cache local, copiés dans le cache de test privé, sans requête réseau ni redistribution dans le paquet.


## Validation finale — 04/12/2026

### Compilation

`scripts/build.ps1` réussi, assembly 1.0.43.0 : **0 erreur, aucun avertissement C#**. Sept avertissements NU1900 : service d’audit NuGet inaccessible, donc aucun audit de vulnérabilités validé. Journal final : [market-redesign-release2-build.log](../TestResults/market-redesign-release2-build.log).

### Tests de non-régression

Suite complète explicitement demandée : **2 477 réussis, 0 échec, 0 ignoré** ([TRX](../TestResults/market-redesign-full.trx)). Seize nouveaux cas MarketFinanceTests couvrent valeur/variation du stock, variante, captures suivies distinctes, prix absents/uniques/stables/nuls, périodes, corrections, grandes valeurs et pourcentage publié non fini. Après les derniers ajustements visuels/filtrage : **44 tests ciblés réussis**, filtre MarketFinanceTests|MarketCatalogueTests|PriceHistoryTests ([TRX](../TestResults/market-redesign-targeted.trx)). Le run complet précède ces derniers ajustements d’App ; Core et Infrastructure n’ont pas changé ensuite. Avertissement de runner VSTEST_ARTIFACTS_DIRECTORY également relevé, sans échec.

### Contrôles UI et inspection

**729 assertions WPF réussies** sur le rendu final ([contrôles](../TestResults/market-redesign-release-checks.json), [résumé](../TestResults/market-redesign-release.json)). Elles comprennent 615 comparaisons de stock, catalogue entier, anciens/nouveaux tris, filtres combinés, navigation exacte Normal/Shiny, absence d’action de vente, effacement du filtre ciblé, périodes/statistiques/valeur de stock synchronisées, prix corrigé pendant une fiche et liste rechargée au retour. Vérification des états sans relevé, un seul relevé, stable, hausse, baisse, rare, non possédé et nom très long.

**657 assertions de l’Inventaire réussies** après les changements de navigation et revérifiées sur le build final (`market-redesign-inventory-final-checks.json`). Aucun parcours systématique des autres onglets. Les contrôles sont sur profils synthétiques isolés, services de jeu désactivés ; pas de pêche ni de test réseau.

Captures réellement inspectées : liste, fiche, sélection active/inactive dans les thèmes sombres, fenêtre 720/1100 DIP, données absentes, noms longs. Le contrôle a révélé une sélection Windows claire avec texte pâle : correction limitée aux ressources de sélection du tableau Marché et aux états de cellule, sans ressource globale modifiée. Les tableaux défilent horizontalement en petite largeur. Un historique absent masque la surface du graphique ; un relevé unique réduit sa hauteur avec état neutre. L’historique détaillé demeure disponible dans la section repliable.

DPI natif observé : **96**. Rendus WPF hors écran à **144 et 192 DPI** exportés et inspectés ; cela ne valide pas les événements Windows de changement physique de DPI, les déplacements entre moniteurs ni toutes les configurations matérielles. Les portraits absents du cache de test affichent le repli existant ; aucune illustration n’est fabriquée. Les PNG du cache existant restent privés et hors livraison.

### Performances avant/après

Banc initial identique : catalogue de **615 espèces**, **900 poissons dans 600 lots** Normal/Shiny, **17 400 prix** synthétiques (29 journées avec un jour manquant), sans réseau. Les chronométrages précèdent les modifications de fixtures des cas limites. Cinq filtrages, vingt déplacements de défilement, une ouverture de liste et une fiche par run ; DPI natif 96. Réalisations de lignes mesurées au début, après retour en haut.

| Mesure locale | Avant (1.0.42) | Après final (1.0.43) |
| --- | ---: | ---: |
| Ouverture de liste | 325,68 ms | 285,76 ms |
| Ouverture de fiche | 186,00 ms | 78,20 ms |
| Filtrage avec rendu, moyenne | 52,93 ms | 75,09 ms |
| Déplacement de défilement, moyenne | 23,17 ms | 34,58 ms |
| Déplacement de défilement, maximum | 42,02 ms | 54,34 ms |
| Lignes réalisées / catalogue | 7 / 615 | 11 / 615 |

[Référence avant](../TestResults/market-redesign-before.json), [après final](../TestResults/market-redesign-release.json). **Surcoût mesuré du filtrage et des déplacements de liste**, avec davantage de lignes visibles et des sparklines supplémentaires. Le banc ne permet pas d’isoler leurs contributions ni de conclure à une fluidité physique identique. Les fiches s’ouvrent plus vite dans cet essai. Virtualisation confirmée, sans création d’une ligne pour chaque espèce. Ce ne sont ni des FPS, ni une mesure d’allocations ou une garantie de performance matérielle.

Résultats intermédiaires conservés : premier build enrichi, ouverture liste 441,91 ms / fiche 82,02 ms / filtre 79,07 ms / défilement 34,17 ms (`market-redesign-final.json`, 680 assertions) ; puis correction de sélection et regroupement des filtres dans le résultat final ci-dessus. L’ensemble des valeurs est rapporté, sans présenter la seule mesure favorable comme une garantie.

### Captures avant/après

- Liste : [avant](../TestResults/market-redesign-before-list.png) / [après](../TestResults/market-redesign-release-list.png).
- Fiche : [avant](../TestResults/market-redesign-before-detail.png) / [après](../TestResults/market-redesign-release-detail.png).
- [Fiche 720 DIP](../TestResults/market-redesign-release-detail-theme0-720.png), [sélection Forêt](../TestResults/market-redesign-release-list-theme2-1100.png), [liste Nuit 720 DIP](../TestResults/market-redesign-release-list-theme1-720.png).
- [Sans prix/historique](../TestResults/market-redesign-release-missing.png), [relevé unique](../TestResults/market-redesign-release-single.png), [nom long](../TestResults/market-redesign-release-long-name-detail.png), [Inventaire ciblé](../TestResults/market-redesign-release-inventory-target.png).
- [Rendu WPF 144 DPI](../TestResults/market-redesign-release-render-144dpi.png) / [192 DPI](../TestResults/market-redesign-release-render-192dpi.png), hors écran.

### Protection et limites restantes

Comparaison des sources avec la sauvegarde : aucune modification des fichiers de capture/OCR/Auto-QTE ni du client du jeu. Aucun changement de schéma SQLite. Seuls les snapshots et caches de présentation de la vue sont enrichis ; aucune donnée personnelle écrite par les tests. Les fixtures ajoutent une correction de prix, un nom long et un relevé unique à leur propre base, sans retirer le stock ni les historiques.

Lors de la préparation, l’exécutable personnel **1.0.42.0** a été conservé conformément à la demande initiale. La version 1.0.43 a ensuite été publiée localement, vérifiée et installée à la demande explicite ; voir le bilan final ci-dessous. Aucun commit, push ni publication distante. Les scripts de future livraison incluent le rapport, sans les captures privées ni les caches.

Limites : surcoût mesuré de la liste, petit banc synthétique sans mesure FPS/allocations, DPI matériels autres que 96 non validés, état réseau réel non retesté (chemin d’actualisation conservé), portraits non disponibles dans certains profils de test et captures suivies historiquement partielles.


## Installation locale et autorisation permanente — 04/12/2026

L’utilisateur a demandé la mise à jour puis confirmé de continuer. Il a également demandé de noter dans AGENTS.md de toujours mettre à jour dès qu’une version est prête. L’autorisation permanente est consignée en tête d’AGENTS.md et mémorisée pour ce projet : compilation/contrôles et paquet vérifiés, sauvegarde cohérente fraîche, installation et relance sans nouvelle confirmation, vérification des données et réglages. Elle remplace les anciennes demandes d’accord d’installation ; une instruction future explicite de ne pas installer reste prioritaire. Aucun changement de l’autorisation des actions de jeu ni du Git distant.

### Vérification du paquet et de l’installateur

Publication autonome 1.0.43 réussie (`TestResults/market-redesign-publish.log`). Paquet autonome : 729 assertions Marché réussies (`market-redesign-package-checks.json`). Banc complémentaire : liste 298,93 ms, fiche 122,42 ms, filtre moyen 134,71 ms, défilement moyen 51,66 ms / maximum 66,51 ms (`market-redesign-package.json`). Ces valeurs montrent la variabilité du banc et du contexte ; aucun taux FPS ni performance universelle n’en est déduit, surcoût de la liste toujours documenté.

Identité de test absente au contrôle préalable : cycle `scripts/test-installer.ps1 -TestBuild` réussi sans toucher à l’identité personnelle. Installation, mise à niveau, charge utile vérifiée, absence de données personnelles, démarrage/persistance/restauration, désinstallation, fichier utilisateur conservé et absence de raccourcis : tous réussis (`TestResults/market-redesign-installer-validation.json`). Aucune identité de test préexistante supprimée.

### Sauvegarde et installation

Ancienne version personnelle 1.0.42 fermée normalement. Sauvegarde SQLite cohérente fraîche et fichiers privés vérifiés, avec copie du précédent dossier installé : `.tools/private-backups/market-redesign-install-20261204-111343`. Intégrité `ok`, 14 tables, 73 réglages, 366 fichiers privés sauvegardés. Il s’agit de l’état courant après les modifications utilisateur, sans restaurer la sauvegarde de la précédente livraison.

Installation locale 1.0.43 effectuée puis relance normale. EXE installé 1.0.43.0 identique par SHA-256 au paquet : `4AFC676AE089A2E5766B26DABD4C4A873DD6914452ED4D4A805AD855D413FFCA`. Processus répondant et fenêtre présente. Toutes les tables et tous les réglages sont identiques à la sauvegarde, avant comme après relance ; Auto-QTE conserve `true`.

Preuves : `TestResults/market-redesign-personal-install.json`, `market-redesign-personal-preservation.json`, `market-redesign-after-launch.json`, `market-redesign-running.json`. Setup conservé : `dist/FishaoCompanion-Setup-1.0.43-Windows-x64.exe` (SHA-256 `5303A1A1B5FE6DF38935394A9AD38FDB7DAD23A972197756B1CB7EEF8AC37A25`). NU1900 et limites de performance/DPI des validations antérieures restent applicables. Aucun commit, push ni publication distante.

## Sous-zones Club area — 1.0.47

Le filtre Zone de pêche propose Club area (Fresh water pond) et Club area (Salt water pond) séparément, tout en gardant Club area comme agrégat. Les noms complets viennent de Fish.Areas ; la zone parent est identifiée par Area.Id=club-area. Le générateur MarketCatalogue.AreaFilters préserve les regroupements des autres zones. Le filtre existant compare le bassin complet : aucun poisson d’un bassin non documenté n’est déduit par proximité de nom. Recherche, appât et Normal/Shiny restent combinables.

17 tests métier ciblés et 21 contrôles WPF isolés réussis : listes exactes du snapshot (31 Fresh, 49 Salt), appartenance multiple autorisée, agrégat inchangé, stock et ventes conservés. Diagnostic --inventory-market-checks --club-areas --report. Captures locales TestResults/club-areas-ui-fresh-normal.png / -salt-normal.png et variantes Shiny. Résultats finaux du paquet dans TEST_REPORT.md. Aucun changement de schéma, prix ou capture.
