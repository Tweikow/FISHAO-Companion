> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# FishDex — 1.0.45 (04/12/2026)

## Portée et audit

Nouvel onglet Accueil / Inventaire / Marché / FishDex / Farm, dans la fenêtre overlay existante. L'ancien écran FishDex n'était qu'un catalogue filtré par l'existence de captures ; aucune collection persistante indépendante n'existait. Le catalogue documentaire et ses favoris restent disponibles dans Outils → Catalogue documentaire.

Référentiel unique : Workspace.Fish/Areas/Prices, importé depuis le wiki public. Snapshot livré : **615 espèces, 615 variantes Normal et 615 Shiny documentées par les relevés publics, soit 1 230 variantes**. Ces prix prouvent uniquement la disponibilité d'une variante. Les totaux ne sont pas constants dans le produit ; une variante Shiny sans documentation ni preuve personnelle est exclue. Les illustrations proviennent du manifeste et du cache privé existants, sans image Shiny inventée.

Les 67 libellés de lieux du snapshot sont projetés en **45 zones/sous-zones** : les listes publiées « zone A, B » sont décomposées en A et B, les lieux sans précision restent dans leur groupe général. Aucun niveau n'est inventé ; les niveaux et confirmations d'accès sont ceux de Area/PlayerProgress. L'éligibilité de niveau ne garantit pas les conditions individuelles du jeu.

## Architecture et persistance, sans migration

Core/FishDex : preuves, état agrégé unique par FishId/Variant, catalogue, disponibilité, filtres et progressions. Infrastructure/Store.FishDex : preuves JSON dans la table **Settings existante**, clés `fishdex-proof-v1/<référence>`, initialisation idempotente et transactions. Aucune table, colonne ni migration SQLite ajoutée ; DatabaseMigrations reste à 1. Aucun remplacement de base personnelle.

Une référence de capture est `catch/<CatchId>`, une référence de vente `sale/<SaleId>`, une validation manuelle `manual/<FishId>/<Variant>`. L'état d'une variante est le OU des preuves actives : plusieurs preuves ne créent jamais plusieurs éléments de collection. La base du profil fournit l'isolation personnelle. Les preuves conservent source, date connue facultative, date d'enregistrement et marqueur d'import historique.

Workspace réconcilie les preuves **après** validation/enregistrement métier, avec les Catches et Sales déjà chargés par le chemin habituel. Aucun nouveau système de capture/OCR. La réconciliation conserve son cache en mémoire entre les rechargements ; seules les nouvelles preuves ou celles dont l'identité a changé sont écrites. Une restauration invalide ce cache via Store.RestoreGeneration. Les validations manuelles invalident aussi le cache avant notification commune.

## Déblocages et corrections

- Capture normale et Shiny indépendantes. Les résultats ambigus ne deviennent pas des captures, donc pas des preuves FishDex ; Variant.Unknown est exclue.
- Première capture validée : ajout de preuve, compteurs, zones et interfaces synchronisés. Une capture répétée ajoute au journal habituel, sans nouveau déblocage ni nouvelle notification. Une preuve importée ne devient pas récente à cause d'une répétition.
- Correction d'identité sur le même CatchId : seule sa référence change de paire ; les autres captures, ventes et déclarations indépendantes sont préservées. L'application n'avait pas de commande de réécriture rétroactive d'identité : aucune nouvelle commande destructive de ce type n'est créée.
- Cases manuelles dans FishDex et dans les fiches Marché ; elles ne créent ni capture, ni tentative, ni quantité, ni prix ou vente fictive. Décocher retire uniquement la déclaration manuelle. Une preuve confirmée garde la case cochée et protégée ; si une déclaration manuelle coexistait, le menu contextuel propose de la retirer en gardant la capture.
- Vente, stock à zéro, suppression de stock et nouveau snapshot ne suppriment pas les preuves historiques. Les captures d'inventaire anciennes restent des observations de possession, sans date de première pêche inventée.

## Initialisation historique sur copie privée

Sauvegarde SQLite cohérente fraîche avant modification significative, vérifiée par integrity_check. Le diagnostic utilise une **copie** de cette sauvegarde, jamais l'installation personnelle : 7 280 lignes de captures/stock et 1 021 ventes.

| Source fiable | Variantes attestées | Preuves | Apport supplémentaire après captures |
|---|---:|---:|---:|
| Captures reconnues validées | 47 | 1 916 | 47 |
| Inventaire confirmé, y compris anciennes observations | 38 | 5 364 | 0 |
| Ventes validées reliées à une identité exacte | 33 | 1 021 | 0 |

Union : **47 variantes Normal, 0 Shiny, 3,82 %**, sans addition des chevauchements. Cet état décrit la copie au moment de la sauvegarde, pas une collection complète garantie. L'historique est partiel ; des déclarations manuelles complémentaires peuvent être nécessaires. Les premières dates de capture sont utilisées seulement lorsqu'elles existent ; une date d'importation ou d'inventaire n'est jamais présentée comme une première pêche.

## Interface et navigation

Synthèse globale indépendante des filtres, barres Normal/Shiny, manquants et zones terminées. Zones repliables avec accès, compteurs et progression ; lignes compactes, portraits existants, rareté, cases indépendantes et bouton Marché. Recherche sans accents, filtres de collection, rareté, zones accessibles/non terminées combinables ; tris par zone, nom, rareté, progression, récence et niveau. Les tris restent à l'intérieur des groupes de zones, sauf niveau/progression qui ordonnent aussi les groupes.

Les 615 espèces peuvent avoir plusieurs présences de zone, mais les compteurs globaux dédupliquent toujours les identifiants. Le nombre d'espèces correspondant aux filtres est distingué des présences par zone. La liste est virtualisée avec recyclage ; les instances de lignes sont conservées et les états modifiés sont notifiés. Aucune requête SQL par ligne ou miniature.

FishDex → MarketView.OpenFish et Marché → FishDexView.FocusFish par identifiant et variante. Les filtres bloquants sont neutralisés à l'arrivée, les autres pages gardent leurs propres sélections. Géométrie FishDex dédiée via la même convention overlay-page-v4.

Derniers déblocages repliables, avec miniature, rareté, variante et date factuelle ; imports historiques explicitement étiquetés. Notification discrète pendant cinq secondes : depuis 1.0.46, carte compacte sous l’overlay, portée par NativeDiscoveryToast (HWND possédé traversant et sans activation, sans nouvelle Window produit). IsHitTestVisible=false et Focusable=false, aucun changement de focus ; option de désactivation dans FishDex. Aucun toast pour un import, une validation manuelle ou une répétition.

## Sauvegarde et récupération

Les preuves étant dans Settings, Store.Backup/Restore les incluent avec les autres données et réglages. L'export JSON personnel les inclut aussi dans un champ facultatif FishDex, compatible avec les anciens fichiers dépourvus de ce champ. L'import public de référentiel/prix reste indépendant de la collection. En cas de retour à une ancienne version, les clés Settings inconnues sont conservées ; une ancienne sauvegarde antérieure au FishDex ne peut évidemment contenir ses déclarations manuelles futures.

## Vérification et limites

Voir la section FishDex finale de TEST_REPORT.md et TestResults/fishdex-package-ui.json. Diagnostic WPF isolé `--fishdex-checks --report <json>`, options `--personal-copy <sauvegarde.db>` et `--portrait-cache <cache>` ; services de jeu et réseau portraits désactivés. Captures locales dans TestResults et rapport HTML outputs, exclus des livraisons. Rendu natif 96 DPI, exports hors écran 144/192 DPI : ce ne sont pas des déplacements réels entre trois écrans DPI.

Le code d'acquisition, qualification, sauvegarde d'images, fermeture popup et Auto-QTE reste identique octet pour octet à la sauvegarde de départ. Le travail FishDex se situe dans l'enregistrement métier après reconnaissance validée ; ses mesures ne sont pas une mesure de visibilité de popup ni du prochain lancer. Aucun nouveau test de pêche réelle, OCR ou transport clavier en jeu n'est revendiqué pour cette évolution.

L'audit de vulnérabilités NuGet peut rester indisponible (NU1900), distinct de la compilation et des tests fonctionnels. La préparation exclut expressément **toute installation personnelle**, malgré l'autorisation permanente générale. La 1.0.44 installée est conservée. Aucun commit, push ni publication distante.

## Fichiers de cette évolution

Créés : Core/FishDex.cs ; Infrastructure/Store.FishDex.cs ; App/FishDexView.cs, OverlayWindow.FishDex.cs, App.FishDexChecks.cs ; tests/FishDexTests.cs ; présent document ; rapport HTML local.

Adaptés : Workspace.cs, Models.cs (export personnel facultatif), Store.cs (export/cache de restauration), MarketFishView.cs, OverlayWindow.xaml, OverlayWindow.xaml.cs, OverlayWindow.Navigation.cs, OverlayWindow.Header.cs, CompactNavigationBar.cs, ToolsView.xaml.cs, App.xaml.cs, OverlayWindow.UiSmoke.cs (attentes de navigation), Directory.Build.props, scripts/publish.ps1, installer/FishaoCompanion.iss et documentation de suivi. Les modifications antérieures présentes au démarrage sont conservées.

## Résultats finaux

Compilation réussie ; 2 545 tests complets dont 30 FishDex ; 28 contrôles WPF sur le paquet autonome protégé. Cache sur la copie du profil : 6,92 ms de réconciliation/projection en moyenne ; import initial 123,37 ms. Liste : 7 éléments réalisés sur 837 ; ouverture 296,61 ms sur le banc. Enregistrement validé synthétique avec UI : 132,71 ms, incluant la création d'une journée et les rechargements habituels, sans mesure du rendu de jeu. Aucun taux réel ni garantie de latence n'est déduit de ces bancs.

ZIP contrôlé, 54 entrées et aucune donnée personnelle ; installateur normal compilé. Cycle isolé avec une identité temporaire distincte **non exécuté** : la garde de registre a signalé une identité existante et arrêté le test avant installation. L'installation personnelle 1.0.44 et son empreinte restent inchangées ; aucune clé FishDex écrite dans sa base lors des contrôles. NU1900 subsiste. Voir TEST_REPORT.md pour commandes, preuves et limites détaillées.

Une correction vers une identité ou variante inconnue suspend sa propre preuve sans l’effacer ; sa revalidation la réactive. Les preuves indépendantes restent actives. Les changements de disponibilité Shiny et de métadonnées du référentiel invalident les états/lignes concernés. Ce cas de suspension et réactivation est couvert par le 30e test FishDex.

## Notification 1.0.46 : sous l’overlay

La carte mesure au plus 320 DIP, avec un espacement inférieur de 8 DIP et un alignement gauche légèrement rentré. Fond et bordure clonés depuis Frame au moment de la découverte, typographie Segoe UI 10/13/11, icône de catalogue cyan ou étoile Shiny or. Ni le contenu ni la géométrie de l’overlay ne sont modifiés.

NativeDiscoveryToast s’inspire de NativeRecoveryPin : HwndSource possédé par l’overlay, surface transparente aux entrées (WS_EX_TRANSPARENT, HTTRANSPARENT), sans activation (WS_EX_NOACTIVATE, MA_NOACTIVATE), sans entrée dans la barre des tâches. Une seule Window produit reste enregistrée dans Application.Windows. Suivi du déplacement, redimensionnement, masquage et minimisation. Aucune modification du client de jeu ni entrée envoyée. L’absence de place au bas de l’écran masque temporairement la carte au lieu de la rabattre au-dessus.

22 contrôles WPF/natifs ciblés réussis et 30 tests métier FishDex ; sources : NativeDiscoveryToast.cs, OverlayWindow.FishDex.cs, OverlayWindow.xaml et nettoyage à la fermeture. Diagnostic : OverlayWindow.ToastChecks.cs, routé via --fishdex-checks --toast-only --report. Captures locales TestResults/toast-ui-*.png. La fenêtre normale et l’accueil bannière restent dans le chemin existant de géométrie ; aucun changement des preuves, de la capture ni de l’Auto-QTE. Résultats finaux du paquet dans TEST_REPORT.md.

La création/réutilisation de la surface est planifiée à la priorité Dispatcher.Background : le callback d’enregistrement de capture n’attend pas la construction native ou le rendu de la notification. Les fermetures/désactivations sont recontrôlées avant cet affichage différé.

## Collection et variantes indépendantes — 1.0.48

Les six anciens raccourcis du filtre unique sont remplacés dans l’interface par deux groupes segmentés, collection (Tous/Débloqués/Manquants) et variantes (Toutes/Normal/Shiny). FishDexCollectionFilter et FishDexVariantFilter rendent les deux dimensions explicites. MatchingVariants parcourt uniquement les variantes documentées ou prouvées et sélectionnées ; Matches combine ensuite état, recherche et rareté. Toutes + Débloqués / Manquants retient au moins une variante correspondante, jamais une variante inexistante. Le mode Tous + Shiny exclut aussi les espèces dépourvues de Shiny collectionnable.

Progress(fish, variantes) fournit les compteurs des zones et de la sélection, tandis que Progress() reste global et inchangé. Les compteurs de sélection incluent les espèces respectant la recherche, la rareté et les zones retenues avant le filtre de collection, afin de garder une progression informative même dans la vue Manquants. Le nombre de résultats et variantes correspondants est distinct ; les présences de zone ne sont pas additionnées dans les totaux uniques. Le filtre Zones non complétées et les tris de progression/récence respectent la variante.

FishDexLine ne crée que les cellules Normal/Shiny choisies ; une variante indisponible est représentée par un tiret dans la vue Toutes. FishDexView garde une ObservableCollection comme ItemsSource et applique insertions/retraits/déplacements différentiels ; à l’actualisation, le premier élément logique visible est utilisé comme ancre, ou le prochain survivant. Les filtres et le HashSet de zones développées ne sont pas remplacés lors de Reload. Une navigation ciblée Market conserve sa variante et neutralise les filtres bloquants comme auparavant.

Contrôles : 89 tests FishDex dont 54 cellules de vérité et tests de portée/déduplication ; 2 608 tests complets réussis. Diagnostic UI isolé --fishdex-checks --filters-only --report avec six espèces synthétiques, accès, recherche/rareté, colonnes, compteurs et actualisations Market/FishDex/capture validée. Les données de production, preuves et schéma ne changent pas. Voir TEST_REPORT.md pour les dernières mesures et captures du paquet. Paquet 1.0.48 uniquement préparé, aucune installation personnelle autorisée par cette demande.

Vérification finale 1.0.48 : 185 contrôles UI de filtres et 28 contrôles de gestion/navigation sur paquet autonome, smoke et rendu final Normal/Shiny/Toutes et petite largeur inspectés ; archives et empreintes vérifiées. La navigation ciblée lance le défilement initial au chargement ; les actualisations suivantes conservent aussi son ancre. Aucune installation personnelle.
