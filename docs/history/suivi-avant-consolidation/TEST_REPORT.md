> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Rapport de tests

## Consolidation ciblée — 1.0.60, 06/12/2026

- Compilation réussie, zéro erreur. NU1900 (audit réseau indisponible dans ce chemin) et avertissement xUnit existant conservés ; aucun nouvel audit revendiqué.
- **32 tests ciblés réussis, zéro échec/ignoré** : Phase3Tests et EscapedPanelTests (`TestResults/escaped160-targeted.trx`). La suite complète 2 818 acceptée n’est pas répétée : aucun changement de logique métier Core/Infrastructure ou de reconnaissance.
- **21 assertions WPF isolées réussies**, services et entrées de jeu désactivés : version 1.0.60, fiche structurée conservée, paragraphes retirés absents, graphique unique, défilement compact ; états de reconnaissance indépendants, retour Store réel positif puis doublon, aucune écriture SQLite après 100 actualisations mémoire, une demande simulée et transport natif indisponible. Deux vues synthétiques inspectées, aucune galerie globale.
- Empreintes des sources sauvegardées : InventoryView.Modern, EscapedPanelVisual, LiveCatchMonitor et dix fichiers QTE inchangés (13 fichiers). Aucun nouveau rejeu multiscale ni banc de performance. Les échecs OCR 75/150 % de la variante compétences restent documentés.
- Rapport : docs/ESCAPED_CONSOLIDATION.md ; preuves privées `.tools/escaped160-private/`. Aucune installation personnelle, modification de profil ou action de jeu.


Validation des paquets : EXE autonome publié v1.0.60, mêmes 21 assertions WPF réussies ; ZIP extrait de 51 fichiers autorisés, toutes empreintes conformes et aucun profil privé ; Setup construit, non exécuté. Versions PE EXE/Setup 1.0.60.0 vérifiées (espaces de présentation Inno normalisés). Manifeste SHA-256 : `dist/escaped-consolidation-1.0.60/SHA256.json`. Installation personnelle 1.0.59 et son empreinte inchangées.

## Échecs de pêche — candidate 1.0.59, 06/12/2026

- Diagnostic et limites : [docs/ESCAPED_RECOGNITION.md](docs/ESCAPED_RECOGNITION.md). Ancien test de croix négatif sur les deux images natives ; transport natif absent indépendamment de la reconnaissance.
- Compilation finale réussie (0 erreur, NU1900 et avertissement xUnit existant conservés). 31 tests ciblés initiaux réussis ; après ajout du négatif géométrique et ajustement final, **2 818 tests complets réussis, 0 échec/ignoré** (`TestResults/escaped159-full-final.trx`). Suite complète demandée car un composant Core a été ajouté.
- Rejeu final via le même lecteur que la production : deux images natives positives, titre et explication ; déplacement dans un canevas plus grand positif, titre recadré seul rejeté. Six des huit rejeux à 75/100/150/200 % positifs ; variante compétences rejetée à 75/150 %. Rejets conservés, aucune généralisation DPI.
- Sur ces lectures réelles natives : porte à deux lectures, déduplication persistante et Store v1/v2 idempotent validés sur profils isolés. Pas de captures/ventes/FishDex ajoutés ; tests existants de revenus nuls et inconnus conservés.
- Une seule demande Échap au délégué simulé ; aucun transport natif, aucun appui dans le jeu, aucune disparition réelle démontrée. Réarmement après deux absences, fraîcheur/contexte/focus et refus des panneaux concurrents couverts par les tests.
- Pas de benchmark général ni nouvelle mesure de latence des captures : worker opportuniste borné conservé, branche positive des captures et contrôleur QTE inchangés. Aucun profil personnel ouvert en écriture, aucune installation personnelle ou migration de schéma.
- Candidate préparée dans un dossier distinct pour préserver les paquets 1.0.59 visuels déjà livrés ; preuves privées `.tools/escaped159-private/`.


## Livraison personnelle finale — 06/12/2026

**État final : 1.0.59.0 installée, profil SQLite v2 distinct actif, overlay laissé en fonctionnement normal.** Livraison 1.0.58 explicitement autorisée, suivie du correctif de fiche Inventaire demandé avec maquette. Rapport détaillé privé : TestResults/personal-1.0.58/report.md.

### Installation et migration personnelles

- SHA-256 du Setup, ZIP et EXE 1.0.58 conformes aux preuves de phase 6 ; paquets conservés intacts. Cycle isolé exact 1.0.55 → 1.0.58 réussi, sans migration silencieuse, données/réglages préservés (transition/results.json).
- Après fermeture normale : profil complet 1 081 fichiers, ancienne installation 44 fichiers et raccourci archivés avec empreintes ; sauvegarde SQLite fraîche vérifiée par Store. Profil original v1 conservé.
- Migration explicite depuis cette sauvegarde vers un nouveau dossier : 14 → 26 tables, historique [1,2], intégrité/FK réussies. Comparaison exacte des lignes historiques, captures, ventes, stock et FishDex conservés (quantités détaillées dans le rapport privé). Un seul OpeningBalance reprend exactement le stock par FishId/Variant ; aucun revenu, capture ou durée créé.
- 708 fichiers annexes copiés et vérifiés ; seules dix références d’images de cinq ventes en revue sont relocalisées vers des fichiers identiques du profil v2. Autres paramètres, calibrations et géométries conservés. Les 366 anciens fichiers temporaires restent préservés sans être interprétés comme des prises.
- Huit pages contrôlées en maintenance sans synchronisation ni mutation métier. Journal personnel : stock initial / Import v1 et montant inconnu affichés. Sauvegarde manuelle v2 et sauvegarde finale 1.0.59 protégées, vérifiées avec Store et manifeste/empreinte. Nettoyage toujours désactivé ; anciennes sauvegardes et 42 copies protégées conservées.
- Après contrôles : 1 081 fichiers originaux v1 inchangés, lignes métier v2 et paramètres hérités identiques hors relocalisations documentées. Raccourci Bureau avec `--data-dir` v2 ; registre/EXE 1.0.59.0, une instance normale (sans `--maintenance`). Bannière, dernier poisson et stock valorisé observés après relance. Le passage au 06/12 explique Aujourd’hui à zéro ; l’historique n’est pas effacé.

### Fiche Inventaire selon la maquette — 1.0.59

- Paragraphes techniques et répétitions gris/jaunes supprimés ; identité, prix, minimum/moyenne/maximum, écart, stock et graphique structurés. Calculs et données inchangés, zone de détails bornée avec défilement interne.
- `scripts/build.ps1` réussi ; `scripts/test.ps1 -Filter FullyQualifiedName~SaleRecommendationsTests` : **19 réussites, 0 échec/ignoré**. Contrôle `--phase4-checks` sur l’EXE final : **87 assertions WPF** v1/v2 synthétiques réussies, services réels désactivés. Fiche réelle Betta Brownorum vérifiée : 4 × 6 FB = 24 FB, min 4 / moyenne arrondie 5 / max 6, graphique accessible.
- ZIP 1.0.59 extrait : 49 fichiers autorisés, toutes empreintes conformes, aucun profil privé ; Setup construit et installé. EXE installé identique au candidat contrôlé. Archive de l’installation 1.0.58 et copie v2 avant correctif conservées.
- Limites : aucun nouveau test en jeu ni taux de fiabilité OCR/QTE mesuré ; suite complète 2 810 et audits globaux non répétés. NU1900 (source d’audit réseau inaccessible pendant la compilation ciblée) et avertissement xUnit2031 conservés. L’audit officiel de phase 6 reste une preuve datée du 05/12, pas un nouvel audit 1.0.59. Binaires non signés, aucune protection Windows modifiée.

Les sections suivantes conservent les validations historiques.

## Interface unifiée — dernier état vérifié

- Thème de scrollbar ajouté à toutes les vues : template WPF commun vertical/horizontal, PART_Track et commandes de pagination préservés. Compilation sans erreur/avertissement et 20 scénarios d'intégration réussis après ajout du thème. L'inspection visuelle spécifique du survol/glissement n'a pas été effectuée après l'interruption Échap.

- Compilation Release finale : réussie, **0 erreur / 0 avertissement**.
- **97 tests xUnit réussis**, 0 échec / 0 ignoré ; moteur OCR, données et opérations d'inventaire préservés.
- **Test WPF d'intégration : 20 scénarios réussis** (`TestResults/overlay-inline-ui.json`) : inventaire, personnalisation, les 14 modules, formulaire, confirmation imbriquée et retour pêche ; une seule fenêtre visible, contenu hébergé dans l'overlay, aucune fenêtre auxiliaire restante après fermeture des formulaires. Transparence, premier plan, géométrie compacte et préférences de taille vérifiés.
- **Contrôle visuel sur copie isolée du registre** : inventaire affiché dans le cadre sans bordure de l'overlay, boutons Retour/Pêche, mêmes transparence et en-tête. Clic sur Pêche vérifié : retour au dernier poisson et largeur compacte dans la même fenêtre. Aucun retrait ni vente du registre utilisateur durant les tests.
- Les sélecteurs de fichiers restent les dialogues Windows natifs ; les pages produit et leurs confirmations n'ouvrent plus de fenêtres séparées. Les erreurs avant création de l'overlay conservent une boîte système de démarrage.
- Un aperçu isolé a brièvement verrouillé la DLL pendant une compilation ; après fermeture, la compilation finale et les 20 scénarios ont réussi.
- Publication autonome finale et archive : réussies. Le contrôle du bureau a été interrompu par Échap avant la fermeture de l'ancienne application. Son EXE a été renommé en sauvegarde sans arrêter son processus, puis le nouveau a été publié au chemin habituel. Le raccourci reste valable. Le chargement de la nouvelle interface sur le registre réel nécessite de fermer l'ancienne instance et relancer le raccourci ; ce redémarrage n'a pas été effectué par les outils.

Les sections suivantes décrivent les étapes antérieures.

## Détection rapide et nouvel inventaire — dernier état

- Compilation WPF Release : réussie, 0 avertissement / 0 erreur sur le dernier passage.
- **97 tests réussis**, 0 échec / 0 ignoré. Ajouts : validation sur une image exacte, maintien des deux lectures en cas de nom approximatif, champs incomplets, confusion Bream/Brearn et lectures contradictoires ; retrait multiple transactionnel, vidage, doublons d'identifiants, conservation de l'historique et des tentatives, absence de fausses ventes, annulation persistante après réouverture et rollback d'une sélection invalide.
- Test réel du panneau : **Bream 35 cm, 21 XP**, repéré par le filtre visuel ; un seul événement sur quatre lectures, en 1 240 ms pour l'ensemble du test avec pauses de 160 ms. Ce temps n'est pas une mesure de latence de la boucle de production. Rapport : `TestResults/fast-recognition-final.json`.
- L'ancien OCR lisait « Brearn » et « Brécm » ; correction rn/m limitée aux espèces connues, rapprochement des lectures et rejet des noms contradictoires. Le nom peut être vérifié par lecture exacte ou consensus de deux prétraitements.
- Acquisition séparée de l'OCR : objectif d'intervalle 80 ms entre captures, file bornée de quatre images. Les images sont conservées temporairement en mémoire pour être analysées même après fermeture du panneau. Aucun fichier image écrit. La cadence réelle dépend de la durée de capture ; fermeture avant toute acquisition toujours non garantie. La fermeture rapide réelle par l'utilisateur n'a pas été mesurée durant ce test.
- **UI inventaire vérifiée visuellement et via accessibilité sur copie isolée** : quatre poissons, colonnes nom/variante/taille/valeur/date, cases visibles ; cocher une ligne passe le compteur à 1 et active le bouton de suppression. Aucune suppression du registre utilisateur n'a été effectuée par les outils.
- Suppression/vidage : confirmation demandée dans l'application, sauvegarde préventive, retrait de l'inventaire uniquement (Held=false), annulation du dernier lot. Les tests de mutation ont utilisé des bases temporaires.

Les sections suivantes conservent les validations des versions précédentes.

## Mise à jour automatique — état final du 30/11/2026

- Compilation Release de l'application : réussie, 0 erreur / 0 avertissement au passage vérifié. Publication win-x64 autonome réussie.
- **85 tests xUnit réussis**, 0 échec / 0 ignoré, dernier passage 905 ms (`TestResults/tests.trx`). Nouveaux tests : titre réel, confusion C/G, taille, ambiguïtés, Shiny textuel, XP inconnue, lectures stables, panneaux persistants, absence/réapparition, poissons identiques, redémarrage et sauvegarde transactionnelle de la signature.
- **Test OCR réel** : sur le panneau anglais du client, Bluegill 15 cm reconnu quatre fois ; **un seul événement** produit. Le moteur original ne reconnaissait pas la taille ; masque doré agrandi ajouté, puis test réussi (`TestResults/live-recognition-gold.json`). XP « IO » laissée inconnue.
- **Bout en bout sur le registre réel** : EXE lancé depuis le raccourci du Bureau, 2 captures d'origine `Ocr` enregistrées sans saisie : espèce 20 / 15 cm / 5 FB, puis espèce 64 / 52 cm / 17 FB. Vérification SQLite en lecture seule. Le registre contient 615 espèces et 1 230 prix. Il s'agit de captures réellement observées pendant que l'utilisateur jouait, pas de données de démonstration.
- Raccourci vérifié : `C:/Users/remyd/Desktop/FISHAO Companion.lnk`, cible `C:/Users/remyd/Documents/ChatGPT/FISHAO/dist/FishaoCompanion.exe`.
- Aucun bouton de session sur l'overlay ; compteurs quotidiens automatiques, une instance par registre.
- Contrôle visuel final arrêté par la touche physique Échap. Aucun autre contrôle du bureau effectué ensuite. L'application reste lancée. Les captures en base prouvent l'enregistrement automatique ; la dernière inspection visuelle n'a pas été terminée.
- Limites : panneau anglais normal validé sur ce PC ; autres langues/résolutions/DPI/Shiny non validés sur client réel, panneau tronqué/fermé trop vite non garanti. Pas de test prolongé CPU/mémoire. Aucun clic ni touche de pêche envoyé au jeu.

Les passages ci-dessous conservent le rapport de la version initiale ; les statuts ci-dessus décrivent la version courante.

Dernier état vérifié : 30 novembre 2026. Ce fichier est complété avec les vérifications finales avant livraison.

- Compilation de la solution après refonte overlay et dialogue d'inventaire : **réussie, 0 erreur, 0 avertissement**, 8,28 s sur ce passage sans restauration. Publication autonome finale et scripts vérifiés séparément.
- xUnit final par `scripts/test.ps1` : **64 tests réussis**, 0 échec, 0 ignoré, 626 ms sur le dernier passage. Résultat brut : `TestResults/tests.trx`.
- Couverture fonctionnelle : statistiques marché, égalités/prix constants, données insuffisantes, trous de dates, variantes, médianes/moyennes mobiles ; disponibilité inconnue, niveaux, accès spéciaux, saisons et horaires de nuit ; simulateur/coûts/devises ; recherche approximative et ambiguïté ; déduplication de panneaux ; migrations, intégrité et validation d'import, persistance, sauvegarde/restauration, CSV/JSON, ventes atomiques et notifications ; HTTP 404, restrictions robots, cache, Retry-After, annulation ; import du véritable seed et géométrie NaN/Infinity.
- EXE autonome final publié : lancé sans interface avec `--smoke-test`, code retour **0** ; 180 espèces / 200 prix importés, capture persistante, paramètres persistants, sauvegarde/restauration validées. Résultat final : `TestResults/smoke-final.json`. Ce test ne valide pas le comportement Win32 de l'overlay.
- UI via skill computer-use : tableau de bord et marché affichés, navigation FishDex/Optimiseur/Zones/Appâts/Équipements/Inventaire/Progression/Calendrier/Statistiques/Assistant/Alertes/Paramètres vérifiée, formulaire de capture ouvert. Deux défauts visuels repérés et corrigés dans les sources, nouvelle inspection à effectuer.
- Régression utilisateur : démarrage avec identifiants d'appâts homonymes corrigé et couvert par le test du seed. Erreur JSON à la fermeture corrigée par snapshot dans Closing et normalisation des valeurs non finies, avec tests de régression. La fermeture de la fenêtre détaillée corrigée a été commandée sans nouvelle erreur observée ; la fermeture/relance du nouvel overlay reste non vérifiée.
- Audit final explicite `dotnet list FishaoCompanion.sln package --vulnerable --include-transitive --no-restore` : **aucun package vulnérable signalé sur les 4 projets** par les sources NuGet disponibles le 30/11/2026. Les premières versions vulnérables ont été remplacées. Certaines restaurations sous restriction réseau ont produit NU1900 : ces erreurs d'accès ne constituent pas un audit propre et sont distinguées du contrôle final connecté.
- OCR manuel de la maquette fournie : **réussi**, 109 ms pour ce passage ; nom Giant Oarfish, taille 245 cm et valeur 477 FB présents dans le texte brut, erreurs sur d'autres chaînes. Résultat : `TestResults/ocr.json`. Pas de benchmark ni de taux de précision sur le véritable client.
- Nouvel overlay sans bordure, personnalisation, mode traversant et raccourcis : **implémentés, compilation et publication via scripts/publish.ps1 réussies, validation manuelle restante**. Le contrôle du bureau a été arrêté par la touche physique Échap avant leur inspection finale. Aucun test de clic n'a été envoyé au jeu. Une première publication a été bloquée par le processus isolé de test verrouillant l'EXE ; après identification et arrêt de ce seul processus, la publication a réussi.
- Pipeline OCR avancé, multi-écran, DPI variés et plein écran exclusif : **non testés**. OCR en direct non activé faute de calibration.
- Performances CPU/mémoire prolongées et benchmarks OCR représentatifs : **non mesurés**. Aucun objectif CPU/mémoire n'est déclaré atteint.

## Synchronisation réelle de l’inventaire — dernière vérification
- 106 tests xUnit : validation d’instantané 1/multipage, refus des lectures partielles/inconnues/dupliquées et quantités invalides, remplacement/idempotence, sauvegarde, historique/tentatives/ventes préservés, capture arrivée pendant la confirmation, ancien instantané et annulation du retrait après synchronisation.
- 20 scénarios d’interface intégrée : même fenêtre, navigation, dialogues, géométrie et transparence. Contrôle supplémentaire : stock importé exclu de l’historique/statistiques, garde visuelle Fish sur image synthétique. Résultat `TestResults/inventory-sync-ui.json`.
- Lecture réelle locale : `TestResults/inventory-words-final.json` : page 1/1, six fiches, Barbel normal × 2. Lecteur Windows avec langue utilisateur de secours ; champs courts prétraités et accompagnés de libellés hors zone source.
- Six fiches consultées dans le client : Barbel 2, Bitterling 9, Bluegill 51, Common Carp 14, Bream 14, Common Nase 68. Import transactionnel de 158 poissons réussi (`TestResults/real-inventory-import.json`). Tailles et dates de pêche non disponibles : laissées inconnues, date libellée « Observé ».
- Parcours complet déclenché par le bouton, changements de pages réels et Shiny : non validés sur client réel. Le contrôle Windows a été interrompu à nouveau par Échap avant ce test ; aucun succès de bout en bout du scanner n’est annoncé. Tests multipages limités aux données et gardes synthétiques.
- Aucun clic de vente, équipement, utilisation ni pêche. Aucune image enregistrée en usage normal. Trois petits champs PNG produits uniquement via option explicite de diagnostic, hors livraison et données versionnées.

Publication finale : scripts/publish.ps1 réussi. EXE autonome : 169 635 888 octets. Test de persistance et sauvegarde/restauration de cet EXE réussi, 615 espèces et 1 230 prix (TestResults/inventory-release-smoke.json). Archive vérifiée : empreinte de son EXE identique à celle de dist/FishaoCompanion.exe. Le processus personnel encore ouvert est une ancienne version : fermer puis relancer le raccourci pour utiliser le nouveau bouton.

## Correction de reconnaissance des noms — 30/11/2026
Validation des noms renforcée : conservation des lectures originale et prétraitée, extraction du titre même collé au libellé de contexte, rapprochement avec le nom complet dans la description de la même fiche. Accord de deux titres approximatifs distincts accepté uniquement si chacun désigne la même espèce unique avec une marge suffisante ; conflits refusés. Un titre absent peut être remplacé par un nom explicite au début de la description, jamais par une mention incidente. Deux lectures stables par fiche, jusqu’à huit tentatives ; observation retentée pendant les transitions de redimensionnement. Aucun remplacement partiel.

Régression réelle corrigée : Bitterling (titre lu BITTERUIbEI), Bluegill (}LUEGIL / BLLŒGIUL), Common Nase (titre prétraité collé au libellé Fish). Parcours complet réel via le bouton réussi : deux passages identiques sur les six fiches de la page 1/1, 167 poissons (Barbel 2, Bitterling 11, Bluegill 53, Common Carp 15, Bream 14, Common Nase 72). Confirmation validée dans le registre isolé, stock affiché 167 / 1 223 FB aux prix wiki ; lecture appliquée au registre personnel avec sauvegarde. Fichier de preuve : TestResults/verified-inventory-applied.json, instantané privé sous .tools/verified-inventory.json (non livré).

123 tests passent, dont vérification de la résolution exacte des noms du catalogue de 615 espèces, erreurs réelles, ambiguïtés et stabilisation. Cela ne constitue pas un benchmark OCR des 615 espèces. La navigation sur un véritable inventaire multipage et les autres DPI/langues/Shiny restent à valider ; tests de complétude multipage du moteur conservés.

Livraison du correctif : publication autonome réussie, 20 scénarios UI réussis (TestResults/inventory-names-ui.json), test de persistance/sauvegarde de l’EXE réussi (TestResults/inventory-names-release.json), empreinte de l’EXE archivé identique à celle de l’EXE publié. Overlay personnel relancé puis vérifié visuellement : 167 poissons, 1 223 FB, état AUTO ACTIF, dernier poisson Common Nase 35 cm conservé. Aucune saisie de captures inventée et aucune vente effectuée dans le jeu.

## Overlay limité à l’écran de droite — 30/11/2026
L’overlay choisit le moniteur actif le plus à droite (coordonnées physiques Windows) et utilise sa zone de travail, pas le bureau virtuel ni le seul écran principal. `OverlayDisplay` énumère les moniteurs ; conversion en unités WPF selon le DPI courant. `WindowGeometry.FitOverlay` limite taille/position au rectangle choisi. Ouverture d’inventaire/outils/formulaires, retour pêche, préférences, déplacement et redimensionnement appliquent cette contrainte. Le hook WM_WINDOWPOSCHANGING borne aussi le rectangle physique avant le déplacement/redimensionnement ; réévaluation lors des changements d’écrans/DPI. Le retour à la pêche restaure la géométrie compacte dans ce même écran.

Validation : 130 tests automatisés passent, dont séparation des écrans, anciennes coordonnées à gauche, coordonnées négatives, zone étroite, décalage vertical/barre des tâches et conversion à 125 %. 24 scénarios UI exécutés sur la configuration réelle passent, avec contrôle du rectangle natif entièrement inclus dans le moniteur droit à chaque vue. Zone droite relevée : 0,0,3440,1392 pixels. Résultat : TestResults/right-display-ui.json. Les données de poissons ne sont pas modifiées par ce correctif.

Correctif écran droit livré : EXE autonome publié et test de persistance/sauvegarde réussi (TestResults/right-display-release.json). Overlay personnel redémarré ; ouverture réelle de son inventaire vérifiée visuellement avec les colonnes et boutons intégralement visibles. Les 170 poissons et leur total de 1 232 FB sont conservés. Le contrôle natif des 24 scénarios confirme le confinement à la zone de droite.

## Synchronisation : pause et reprise du premier plan — 30/11/2026
Le passage de l’overlay au jeu ne provoque plus un arrêt immédiat. `GameForegroundGate` exige 250 ms de premier plan stable et attend jusqu’à 30 secondes à chaque reprise ; progression avec décompte, annulation explicite conservée. `InventoryGameSync.WaitForFrame` réidentifie la fenêtre, suspend capture/navigation hors jeu et retente si le focus change entre vérification et acquisition. Les clics sont revérifiés immédiatement avant envoi et leurs coordonnées sont recalculées sur une image fraîche après une pause. Une page effectivement modifiée reste refusée ; aucun remplacement partiel.

Lecture du panneau renforcée quand Windows omet ou tronque INVENTORY : seconde lecture agrandie ; sinon repère géométrique fondé sur Fish + au moins deux libellés latéraux et les couleurs du panneau. Le nom/quantité ne sont jamais déduits de ce repère. Description explicite acceptée si un titre long est absent (Honeycomb Cowfish), mentions incidentes ou ambiguës refusées.

Validation réelle : bouton lancé, pause hors jeu observée avec décompte et bouton Annuler toujours disponible, reprise puis deux parcours identiques des pages 1/2 et 2/2. Onze espèces / 181 poissons, confirmation validée dans le profil isolé puis instantané appliqué au profil habituel avec sauvegarde. Preuves privées : TestResults/focus-multipage-scan.json et focus-personal-inventory.json ; aucun contenu personnel ajouté à l’archive. Les captures historiques restent conservées.

138 tests automatisés passent, dont bascule de focus, stabilité avant lecture, perte entre vérification et acquisition, décompte/limite et fluctuations répétées ; tests de reconnaissance et de complétude multipage conservés. Ce résultat valide les deux pages actuelles, pas toutes les langues/DPI/variantes possibles.

Vérification finale : 138 tests passent sur les sources finales ; 24 scénarios UI réussis (TestResults/focus-ui-final.json), dont confinement au moniteur droit. Deux pages du véritable client validées sur deux parcours identiques : 11 espèces / 181 poissons, 1 332 FB aux prix wiki. La copie de test a été fermée après transfert de l’instantané au registre personnel. La pause hors jeu a gardé la lecture active avec décompte, puis reprise vérifiée jusqu’au résultat complet.

## Nouveau Marché dans l’overlay — 30/11/2026
`MarketView` remplace le marché détaillé de ToolsView : accès direct depuis l’accueil, 615 espèces, recherche, zone et appât combinables, Normal/Shiny, tri nom/prix/rareté/min/max, remise à zéro, actualisation conservatrice. Clic simple ou Entrée sur une ligne : `MarketFishView`, fiche dans le même cadre, retour conservant les filtres. `PriceHistoryChart` : périodes 7/30/90 jours/tout, axes, points survolables, lignes uniquement entre jours consécutifs, relevés consultables. Fenêtre toujours contrainte à l’écran droit ; taille compacte restaurée au retour.

Min/max : calculés sur l’historique local des prix publics réellement observés, variante séparée, avec nombre de jours et dates de couverture. Une seule journée existe actuellement : point unique et texte explicite, aucune courbe ni extrême antérieur inventé. Aucune archive historique consultable n’a été trouvée dans les pages publiques vérifiées. Taux de capture chiffré non trouvé : « Non publié », jamais déduit des étoiles. Les 47 multiplicateurs de rareté explicitement publiés sont importés depuis les pages publiques conservées ; ce sont des raretés relatives, pas des probabilités.

Catalogue enrichi (révision de seed 3, schéma SQLite inchangé) : `Fish.RarityMultiplier` facultatif, borné et sourcé par la fiche. Découpage des zones corrigé pour conserver les virgules à l’intérieur des parenthèses (Palm island et ses lieux). Valeurs des prix et horodatages du seed conservés ; sauvegarde avant mise à niveau, prix personnels plus récents préservés.

Validation : 151 tests automatisés passent. 30 scénarios UI passent : filtres combinés, fiche/retour, conservation des filtres, graphiques zéro/un/trois points et jours manquants, géométrie/transparence/confinement au moniteur droit. Inspection visuelle de la liste et de la fiche réalisée ; filtres Laketown + Dough et ouverture d’Acanthodes constatés. HTTP 403 rencontré pendant l’actualisation du site : relevés conservés, message utilisateur simple, aucune tentative de contournement. L’avertissement NU1900 du bootstrap concerne un audit NuGet non accessible, pas un test de sécurité réussi.

Marché livré : publication autonome réussie ; test de persistance/sauvegarde de l’EXE réussi (TestResults/market-release.json), 615 espèces / 1 230 prix. Empreinte de l’EXE archivé identique à l’EXE publié. Overlay personnel relancé, nouvelle page Marché ouverte via le bouton d’accueil et inspectée visuellement : liste A→Z, filtres, prix/min/max, rareté relative et explications d’historique visibles. Les 186 poissons du registre sont conservés.

## Installateur Windows — 30/11/2026

Compilation Inno Setup 6.7.4 réussie via `scripts/build-installer.ps1`. Artefact : `dist/FishaoCompanion-Setup-Windows-x64.exe`, version 1.0.0.0, 49 849 840 octets. Signature du compilateur téléchargé valide, éditeur Pyrsys B.V. ; installateur produit non signé.

`scripts/test-installer.ps1` exécuté avec succès : installation puis réinstallation silencieuses dans un répertoire isolé avec espaces, EXE et seed installés identiques à la publication, aucun .db/.db-wal/.db-shm/.pdb/.zip ni ancien EXE, démarrage autonome réussi avec persistance et sauvegarde/restauration, désinstallation réussie et inscription de désinstallation retirée, fichier utilisateur non géré préservé. Aucun raccourci créé pendant le test (`/NOICONS /TASKS=""`), overlay personnel non remplacé. Rapports : `TestResults/installer-validation.json`, `installer-app-smoke.json` ; journaux installation/mise à jour/désinstallation associés. Les raccourcis sont configurés et acceptés par le compilateur, sans test de création sur le Bureau personnel. Aucun test sur un second PC ni certificat de signature. Code de l'application inchangé : pas de nouvelle exécution des 151 tests métier ni des 30 scénarios UI déjà validés pour la publication emballée.

## 01/12/2026 — 1.0.1, captures et prix
Compilation Release : zéro erreur/zéro avertissement. 169 tests passent (TestResults/tests.trx), dont 615 noms avec trait vertical ajouté, DABI/DABL/DAB1 en présence de Dace, consensus, séquences après saturation, panneaux décalés, refus de page non officielle/partielle, préservation après 403, absence de dépendance catalogue/zones/appâts, cache du jour précédent. 30 scénarios UI passent (TestResults/overlay-dec01-ui.json).

Test réel sans pêche/clic de gameplay : Common Nase 29 cm, 12 XP, quatre lectures reconnues, quatre repérages visuels vrais et un seul événement, 1 026 ms au total (TestResults/capture-dec01-live.json). Un premier essai hors premier plan a été refusé comme prévu. Le premier essai au premier plan a révélé le décalage visuel en fenêtre ; repérage corrigé et retesté. Aucun panneau DAB réel fourni : test de régression texte uniquement.

HTTP réel : robots 200, marché 403 avec l'agent déclaré de l'application. Aucun contournement de protection. Navigateur intégré normal, visible, profil séparé : import réussi de 1 230 prix, observation 01/12/2026 13:41 UTC (TestResults/market-browser-live.json). Aucune entrée dans un CAPTCHA, aucun accès privé ou lecture de cookies. La publication normale conserve ses limites documentées ; l'essai antérieur d'obfuscation n'est pas activé et aucun certificat de signature n'est disponible.

Validation de livraison 1.0.1 : l'EXE autonome importe 1 230 prix via WebView2, dans une unique fenêtre overlay (TestResults/market-browser-release.json). Parcours visuel réel bouton -> lecteur intégré -> Retour : prix du 01/12 et deux journées d'historique affichés. L'installateur de test possède une identité séparée pour préserver l'installation utilisateur ; installation, réinstallation, empreintes, démarrage/persistance/sauvegarde, désinstallation et préservation de fichier passent (TestResults/installer-validation.json). Setup final : 50 097 090 octets, version 1.0.1.0, SHA256 E98F61F1EB6CBE9E82ACDDA57FCC1CD124BFFC10FB0599F47F26AEFB03961BCB. Mise à jour réelle du Companion installé réussie ; empreinte de l'EXE installé identique à la publication ; 214 poissons toujours affichés après redémarrage, sans doublon du panneau resté ouvert. Journal TestResults/installer-personal-update-dec01.log. Aucun certificat de signature, aucune obfuscation activée dans cette publication.

Dernier contrôle sur le Companion utilisateur installé : la page Marché affiche bien les prix du 01/12 à 14:49, 615 espèces, deux journées d'historique et « 1230 prix lus sur la page publique ». Confirmation visuelle/accessibilité après interaction de l'utilisateur ; aucune action de gameplay effectuée. L'inventaire personnel n'a pas été remplacé par le profil de test.

## 1.0.2 — Actualisation discrète
Test réel de `Workspace.UpdateMarket` depuis une liste filtrée : 1 230 prix lus, aucune erreur, Marché toujours chargé et hébergé dans l'overlay, filtres préservés et une seule fenêtre visible (`TestResults/market-background-live.json`). Le contrôleur WebView2 est rendu invisible avant toute navigation, sans vue navigateur WPF. Challenges refusés, pas de simulation d'interaction ni de modification d'agent. Compilation : zéro erreur/avertissement ; 30 scénarios d'interface passent (`TestResults/overlay-background-ui.json`). Historique/min/max inchangés dans leur définition : observations réelles seulement.

Livraison 1.0.2 validée : EXE autonome, 1 230 prix importés en arrière-plan, MarketRemainedVisible/FiltersPreserved/SingleWindow vrais (TestResults/market-background-release.json). 169 tests automatisés réussis et 30 scénarios UI. Installateur testé sous identité isolée : installation, réinstallation, empreintes EXE/seed, démarrage/persistance/sauvegarde, désinstallation et préservation de fichier réussis. Mise à jour utilisateur appliquée et relancée ; version 1.0.2.0, EXE installé identique à la publication. Journal TestResults/installer-background-personal.log. Setup : 50083668 octets, SHA256 91B6CD6A266B425E054E0315428B70B992DD7055DDF81232BB59990A268B718E. Aucun certificat disponible ; cette publication n'active pas l'essai de protection de code non validé.

## 1.0.3 — Tri et variation
Compilation Release sans avertissement ni erreur. TestResults/market-sort-ui.json : succès, 36 vues/scénarios, tris numériques croissants/décroissants du prix actuel/min/max et tris alphabétiques du nom/zone/appâts, ordre conservé au retour de fiche. Première vérification a révélé que le remplacement d'ItemsSource effaçait les glyphes : état de tri rendu indépendant du contrôle, glyphes appliqués après remplacement ; vérification complète suivante réussie. Transparence, écran droit, filtres, graphiques et fenêtre unique toujours validés.

Livraison 1.0.3 : EXE autonome vérifié par les 36 scénarios UI, dont tris numériques et texte et ordre conservé. Installateur test : installation/réinstallation/démarrage/persistance/sauvegarde/désinstallation réussis (installer-validation.json). Setup final : 50122095 octets, SHA256 FC2C8ECA06BA8D519C94B15F13AEE8E665569F36D6426E41F0E11E58EA6421CA. Mise à jour utilisateur appliquée et relancée ; empreinte installée identique à la publication. Contrôle visuel : variation positive agrandie (18 px semi-gras, +59 %), colonne Prix actuel cliquée réellement, ordre croissant et menu synchronisé constatés ; variations négatives rouges définies dans RefreshState, pas de capture négative réelle affichée pendant ce contrôle. Marqueur de tri explicite ▲/▼ ajouté au thème puis EXE autonome revérifié avec 36 scénarios. Aucun inventaire remplacé. Les 169 tests métier n'ont pas été réexécutés pour ces changements de présentation.

## 1.0.4 — Validation de la reconnaissance d'inventaire
Compilation sans erreur ni avertissement. 2 032 tests passent (TestResults/inventory-upgrade.trx). Corpus : 615 espèces, sept cas de nom/corroboration/contradiction, trois suppressions de lettre et un titre tronqué par espèce, soit 6 765 scénarios de lecture ciblés, plus les tests antérieurs et régressions réelles. Un titre endommagé peut être refusé mais ne doit jamais être associé à une autre espèce. Les tests de corpus sont textuels, pas 6 765 captures photographiques.

Cas réels observés et corrigés : Common Carp (description explicite), Honeycomb Cowfish lu G@WFISH, Smooth Trunkfish réduit à TRUNKFISH, Mirror Carp dont la description compare Common Carp, Common Nase réduit à NASE. Un essai hors premier plan s'est arrêté comme prévu, sans action ni import. Après correction générale des titres tronqués et de la notion d'espèce principale dans la description, Scan sans callback de confirmation réussit deux passages complets identiques : pages 1/2 et 2/2, 13 espèces, 240 poissons (TestResults/inventory-identity-full.json). Aucun remplacement de l'inventaire personnel pendant ces essais.

Interface : confirmation ciblée acceptée et annulée dans l'unique overlay, aucune modification de stock par la confirmation seule ; 38 scénarios d'interface validés (TestResults/inventory-identity-ui.json). La confirmation de secours ne réutilise un choix que pour la même page/fiche, quantité/variante et empreinte de vignette, au cours du scan ; aucun alias ni image privée persisté. Les quantités illisibles, pages changeantes ou vrais conflits entre deux passages restent refusés. Aucune garantie universelle sur tous les DPI/langues/graphismes ; aucun choix forcé du plus proche.

Livraison 1.0.4 : 50098243 octets, SHA256 199ED1D42895F7C83A9236D9F19C54C0BC1AC260E514F00FA56FFFCFC9C243BC. Installateur test : installation, mise à jour, empreintes EXE/seed, démarrage/persistance/sauvegarde, désinstallation et préservation de fichier réussis (installer-validation.json). Setup final appliqué au Companion installé, version 1.0.4.0 et empreinte identique à la publication, puis relancé (installer-identity-personal.log). Inventaire personnel conservé ; aucun instantané de test appliqué. 2 032 tests et 38 scénarios d'interface passent, lecture réelle de 13 espèces / 240 poissons / deux pages par deux passages identiques. Signature numérique toujours absente, aucune protection de code non validée activée.

## 1.0.5 — Écrans et confirmations répétées
Compilation sans erreur/avertissement. 2 048 tests passent (TestResults/multi-memory.trx). Nouvelles vérifications : nom distinctif ANCHOVY, préfixe EUROPEAN rejeté seul, suffixe partagé rejeté, identité mémorisée après rechargement du profil, changement de titre/vignette/variante refusé, conflit entre choix conservés refusé. L'empreinte inclut chaque pixel quantifié des deux régions et leurs dimensions ; aucune image n'est persistée. Le test UI modifie le pixel de quantité sans modifier les empreintes, puis un pixel du titre et de la vignette et exige des empreintes différentes.

TestResults/multimonitor-ui.json : 40 scénarios réussis, deux écrans physiques utilisés, déplacement natif, ouverture du marché à gauche conservée et agrandissement vers la droite, déplacement d'une page puis retour compact sur le moniteur de destination. Les modes DPI 125/150/200 % sont couverts par calcul ; pas de validation sur matériel ayant des DPI mixtes. Essais de souris avec sky : destination hors fenêtre refusée par l'outil, essais près du bord provoquant l'accrochage Windows ou aucun transfert ; aucune réussite manuelle de glissement entre écrans annoncée. La suppression de la contrainte du hook natif et la suspension des limites pendant la boucle native sont testées par l'application.

Sur l'image fournie, le nom lisible humainement est EUROPEAN ANCHOVY, quantité 1. Le texte brut OCR de la machine de l'ami n'est pas fourni : ne pas inventer une lettre précisément confondue. La limitation de mémoire précédente est confirmée par le code : choix limité au scan, donc répétition possible au scan suivant. La nouvelle version mémorise uniquement les confirmations explicites effectuées à partir de cette version ; elle ne peut pas récupérer rétroactivement les empreintes jamais enregistrées.

Finition 1.0.5 : mémoire visuelle recalée sur un décalage commun maximum de deux pixels pour le titre et la vignette, sans seuil de ressemblance. Toutes les positions compatibles doivent désigner une seule identité, sinon confirmation nécessaire. Test UI sur image synthétique texturée avec repère décalé, quantités exclues et modifications de titre/vignette détectées. Dernière suite : 2 049 tests automatisés réussis et 40 scénarios UI sur deux moniteurs. Les images synthétiques vérifient les empreintes, pas la fiabilité OCR d'une photo inconnue.

Livraison finale 1.0.5 : EXE autonome vérifié, 40 scénarios passent sur deux moniteurs (multimonitor-release-ui.json), 2 049 tests automatisés réussis (multi-memory.trx). Installation/réinstallation/démarrage/persistance/sauvegarde/désinstallation testés sous identité isolée (installer-validation.json). Setup final : 50126285 octets, SHA256 B96AB54F18E8713B15A853D461EFC79B463528D8FB23704300124C3F6751F207. Installation utilisateur mise à jour et relancée en 1.0.5.0, empreinte de l'EXE installé identique à la publication (installer-multi-memory-personal.log), inventaire conservé. Aucune mémoire visuelle ni donnée personnelle incluse dans l'installateur. Les nouvelles confirmations sont persistées ; les anciennes sans empreintes ne peuvent pas être récupérées. Détail repliable de la lecture ajouté à la confirmation : raison du refus et texte effectivement reconnu.


## Scan rapide avec vérification immédiate — 01/12/2026, version 1.0.6

Le scanner parcourt chaque page une seule fois et exige deux lectures fraîches consécutives de chaque fiche : même espèce, variante et quantité. Une sélection différente réinitialise la vérification. La quantité, le titre et la description sont relus ; seuls les repères statiques du panneau sont réutilisés tant que leurs pixels concordent (titre Inventory, onglet Fish actif, compteur de page, taille/fenêtre/origine). Aucun nom ni quantité de la fiche précédente n'entre dans ce cache. Un changement impose une nouvelle localisation complète. Le premier plan est stabilisé à l'acquisition ou à la reprise, sans ajouter 250 ms à chaque capture. Les clics restent précédés d'une capture et des contrôles de panneau, page, grille, premier plan et fenêtre sous le pointeur.

Mesure privée sur le client anglais actuel : ancien exécutable 1.0.5, 57 299 ms ; nouveau parcours, 7 544 puis 7 418 ms au total (démarrage compris), 13 espèces / 240 poissons / 2 pages, 32 lectures OCR par parcours. Trois résultats optimisés sont strictement identiques aux pages du relevé initial, sans confirmation humaine. Objectif 5–10 s atteint sur cet inventaire ; durée non garantie sur davantage de pages, une autre machine, un autre DPI ou une fiche nécessitant des reprises. Les lectures incertaines gardent les reprises renforcées et la confirmation ciblée ; aucune identité n'est forcée pour tenir le délai. Le remplacement reste soumis au récapitulatif utilisateur et conserve l'historique.

Preuves privées non livrées : TestResults/inventory-speed-baseline-time.json, inventory-fast-time-2.json, inventory-fast-time-3.json et les instantanés associés. Validation : 2 050 tests métier réussis (inventory-fast.trx), 40 scénarios interface réussis (inventory-fast-ui.json), dont contrôle supplémentaire des repères modifiés, exclusion des noms/quantités du cache et invalidation après déplacement/changement de fenêtre. Ces tests ne constituent pas une garantie OCR universelle.

Validation finale de publication 1.0.6 : dist/FishaoCompanion.exe, 6 114 ms au total (5 474 ms dans le scanner), 13 espèces / 240 poissons / 2 pages strictement identiques au relevé initial ; preuve privée TestResults/inventory-fast-release-time.json.

Installateur 1.0.6 : test isolé réussi (TestResults/installer-validation.json) : installation, mise à niveau, contenu vérifié, aucune base personnelle incluse, smoke test, désinstallation et conservation des fichiers non gérés.

## Livraison 1.0.6 — scan inventaire accéléré (01/12/2026)

Setup à partager : dist/FishaoCompanion-Setup-Windows-x64.exe, 50 119 582 octets. SHA-256 : 49B8770F3658172BE970027426C41890B4F574CDCD198B3E98D5BB24D88F1EAD (fichier .sha256 adjacent). Version personnelle mise à niveau et relancée ; empreinte de l'exécutable installé identique à la publication. Le setup reste non signé, aucun certificat disponible. Mesure réelle finale : 6,114 secondes pour 13 espèces / 240 poissons / 2 pages, résultats identiques au relevé initial de 57,299 secondes. Double lecture immédiate par fiche. Tests : 2 050 métier, 40 scénarios interface, cycle installateur isolé réussi. Aucune base ni capture personnelle dans le setup.

## Inventaire regroupé — version 1.0.7, 01/12/2026

Une ligne par espèce et variante (Normal/Shiny séparés), quantité, taille ou plage des tailles connues, prix unitaire, valeur totale et pourcentage de variation publié avec le dernier prix du marché. Rouge si négatif, vert si positif, gris si nul ou absent (—). Ce pourcentage n'est ni une prévision ni un taux de capture ; aucune variation inventée quand la source ne la publie pas. Les dates et le nombre de tailles connues sont disponibles au survol ; * indique des tailles partiellement connues. Totaux et sélection comptent toujours les poissons individuels, pas les lignes.

Regroupement uniquement à l'affichage : aucune migration ni suppression de captures. Une case sélectionne tous les poissons du lot ; suppression/vidage confirmés et annulation conservés. Une vente déclarée permet de choisir une quantité du lot et un revenu total réel ; Store.DisposeInventory réalise la sortie et les écritures de vente dans une transaction. Répartition entière du revenu entre captures, reste inclus, somme exacte conservée ; aucun clic de vente envoyé au jeu.

Validation : 41 scénarios interface réussis (TestResults/inventory-groups-ui.json), dont lots de 12 normaux/3 Shiny, sélection de tous les identifiants, persistance de la sélection au rafraîchissement, prix totaux, tailles mixtes et couleurs/absence de variation. Tests de vente par lot ajoutés : revenu total exact, autres poissons conservés, rollback complet si un poisson manque, dédoublonnage et entrées invalides.

Validation 1.0.7 : 2 054 tests métier réussis, zéro échec (TestResults/inventory-groups.trx) ; 41 scénarios interface réussis (inventory-groups-ui.json).

Installateur 1.0.7 validé : installation/mise à niveau, empreintes, exclusion des données personnelles, smoke test et désinstallation/conservation des fichiers non gérés réussis (TestResults/inventory-groups-installer-test.log).

## Livraison 1.0.7 — inventaire par lots

Installateur : dist/FishaoCompanion-Setup-Windows-x64.exe, 50 118 552 octets. SHA-256 C54DFA210946A6D45F5E1CC27F53923E81073CBF9A8BFCF2E2CD2890D5F44F86. Version 1.0.7 installée et relancée, empreinte de l'exécutable conforme à la publication. Inventaire personnel affiché après redémarrage : 241 poissons, comme avant la mise à niveau. 2 054 tests métier, 41 scénarios interface et cycle installateur isolé réussis. L'ouverture manuelle de la liste par l'outil de contrôle a été refusée après détection d'entrée utilisateur ; ne pas la présenter comme une inspection visuelle finale de la liste personnelle. La vue regroupée et ses couleurs sont vérifiées dans les scénarios interface isolés. Setup non signé, aucune base ni capture personnelle incluse.

## Correctif du fond de l'inventaire — 1.0.8, 01/12/2026
Le RowStyle local ajouté en 1.0.7 pour les infobulles empêchait le fond des lignes de reprendre le thème sombre du DataGrid. Il est supprimé ; les infobulles sont maintenant liées dans LoadingRow, sans modifier le style des lignes. Couleurs communes RowBackground #1C2937 et AlternatingRowBackground #202F3E conservées, texte clair et pourcentages colorés.
Validation : compilation réussie ; 42 scénarios interface réussis (TestResults/inventory-theme-ui.json), dont contrôle des propriétés Background/Foreground de lignes réellement créées par WPF, en plus du regroupement et des pourcentages. Aucun changement de données ou de logique métier.

Livraison du correctif 1.0.8 : installée et relancée, empreinte de l'exécutable conforme à dist. Stock personnel affiché après redémarrage : 243 poissons, inchangé depuis avant mise à niveau. Setup final de 50 107 870 octets, fichier SHA-256 adjacent. Rapports : TestResults/inventory-theme-delivery.json et inventory-theme-ui.json. Les 42 scénarios vérifient les propriétés de couleur des lignes WPF réalisées ; contrôle manuel de la liste personnelle non effectué, l'outil de clic ayant signalé une géométrie indisponible.

## Accueil simplifié et portraits — 1.0.9, 01/12/2026

Suppression de l'annotation fishao.net et de la carte Mon inventaire de l'accueil. Les boutons Inventaire et Marché sont dans l'en-tête au-dessus du séparateur ; la valeur globale (dernier prix connu × quantité, total partiel indiqué ≥) est en haut à droite avec quantité en infobulle. L'ancienne préférence de masquage de la carte n'agit plus sur ce total permanent. Raccourcis désactivés pendant les confirmations intégrées. Les statistiques du jour et options existantes restent disponibles.

FishPortraitCache charge uniquement les PNG publics /images/fish/{id}.png liés aux pages du wiki, pour les 615 identifiants vérifiés dans assets/fish-images.json. Cache privé sous %LOCALAPPDATA%/FishaoCompanion/fish-portraits ; aucun sprite redistribué. Requêtes séquentielles, intervalle 1,5 s, annulation, timeout 10 s, échecs temporisés, limites de taille/dimensions ; image en cache disponible hors connexion. Le nom/variante n'est jamais reconnu à partir de cette image. Les marges transparentes sont retirées uniquement à l'affichage pour agrandir le poisson dans la vignette. Illustration de l'espèce ; aucune variante graphique Shiny distincte n'est inventée. Sans image disponible, repère neutre, jamais la vignette précédente.

Correctif intégré de fermeture : une source d'annulation libérée est remise à null pour éviter ObjectDisposedException après changement de portrait. Test d'interface effectué jusqu'à la sortie du processus, sans alerte. Mode technique --overlay-preview sur profil isolé : aucune acquisition OCR ni mise à jour des prix.

Validation 1.0.9 : 2 059 tests métier réussis (TestResults/overlay-portraits.trx), 45 scénarios UI réussis (overlay-header-ui.json) avec sortie de processus 0 après fermeture ; lecture du portrait depuis le cache, disparition de l’ancienne image après changement, boutons en-tête et total vérifiés. Aperçu réel sur copie privée du profil : Bluegill, portrait public affiché, total en haut à droite et ancienne carte absente.

Livraison 1.0.9 installée et relancée : empreinte de l'exécutable conforme, setup dist/FishaoCompanion-Setup-Windows-x64.exe de 50 128 580 octets (SHA-256 adjacent). Cycle installateur isolé réussi. Contrôle visuel sur l'instance personnelle : boutons Inventaire/Marché en haut, annotation fishao.net absente, carte Mon inventaire supprimée, total 2 499 FB / 258 poissons en haut à droite, portrait Bluegill réel agrandi dans la vignette, source présente dans le cache privé 20.png (21 332 octets), détection automatique active après relance. Stock de 258 poissons identique au relevé avant redémarrage. L'annulation/fermeture est testée sans alerte avec le correctif ObjectDisposedException. Rapport TestResults/overlay-header-delivery.json.

## Images du marché et quantité possédée — 1.0.10, 01/12/2026

MarketView affiche une vignette par poisson dans la colonne Poisson ; MarketFishView affiche le portrait en grand à côté du nom et de la rareté. FishPortraitView charge seulement les contrôles réellement visibles, annule au déchargement/recyclage et efface immédiatement l'ancienne image si l'identité change. Cache réseau privé FishPortraitCache partagé avec l'accueil ; cache mémoire borné à 128 images décodées, PNG locaux réutilisés, aucun téléchargement global du catalogue, aucune image ajoutée au setup. Images de l'espèce ; Normal/Shiny ne prétendent pas avoir des dessins distincts. Filtres, tri et graphique inchangés.

Accueil : ligne « Possédé : x » sous la taille du dernier poisson, calculée sur le stock conservé de la même espèce ET variante. Mise à jour à chaque rechargement du stock (captures, synchronisation, retrait ou vente déclarée).

Validation : 47 scénarios UI réussis, sortie de processus 0 après fermeture (TestResults/market-images-ui.json). Tests de la vignette réelle WPF depuis le cache, portrait agrandi de la fiche, recyclage sans ancienne image, filtre/tri conservés et quantité possédée 12 normaux distincte des 3 Shiny. Les cinq tests métier existants de cache d'images restent inchangés ; aucune modification d'Infrastructure/Core sur cette version.

Livraison 1.0.10 installée et relancée : empreinte de l'exécutable conforme à dist, setup de 50 115 628 octets avec SHA-256 adjacent. Stock conservé : 271 poissons / 2 566 FB avant et après mise à niveau. Ligne réelle vérifiée sur l'accueil : Largemouth Bass, « Possédé : 3 ». Les portraits liste/fiche et leur recyclage sont validés dans les 47 scénarios isolés ; l'ouverture manuelle du marché par l'outil de contrôle a signalé une géométrie indisponible, donc ne pas annoncer une inspection visuelle finale sur le profil personnel. Rapports : TestResults/market-images-ui.json et market-images-delivery.json.

## Espacement et inventaire étendu — 1.0.11, 01/12/2026

Inventaire : suppression du bouton inférieur Retour à la pêche et du paragraphe au-dessus ; les boutons Retour/Pêche supérieurs restent disponibles. Le tableau conserve sa ligne Grid Star et récupère toute la hauteur libérée, avec sélection et actions groupées en bas.

Accueil : portrait porté de 88 × 78 à 104 × 90 DIP ; libellé Dernier poisson et valeur globale partagent la même ligne immédiatement sous le séparateur. Le libellé disparaît sur les pages secondaires, le total reste à droite. QueueHomeFit / TrimHomeWhitespace réduisent uniquement la hauteur excédentaire de l'accueil après mise en page, sans changer largeur ou position, sans agir sur les pages détaillées ou pendant un déplacement ; les petites tailles continuent de défiler. Hauteur minimale et zone de travail du moniteur respectées.

Validation : 49 scénarios interface réussis (TestResults/compact-layout-ui.json), sortie du processus 0 : tableau étendu jusqu'au pied de page, actions inférieures simplifiées, alignement vertical du titre et total, portrait agrandi, suppression de 120 DIP d'espace ajouté en test, préférences de petite taille et retours entre vues, moniteurs et thèmes. Aperçu visuel sur copie du profil : Stone Loach, ligne titre/total alignée et bas de l'accueil compact. Aucune modification Core/Infrastructure ou du stock.

Livraison 1.0.11 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 138 605 octets, SHA-256 adjacent. Vérification SQLite avant/après installation : 279 poissons conservés, identifiants strictement identiques (TestResults/compact-layout-stock-check.json). Après relance, une nouvelle capture a porté le stock à 280, détection automatique toujours active. Contrôle visuel personnel effectué : portrait Largemouth Bass agrandi, titre et total sur la même ligne, accueil compact ; ouverture de l'inventaire vérifiée avec tableau agrandi, ancien paragraphe et bouton inférieur absents ; retour à l'accueil via Pêche. Rapports TestResults/compact-layout-ui.json (49 scénarios réussis) et compact-layout-delivery.json.

## Barre d'action et format commun — 1.0.12, 01/12/2026

Les vues Inventaire et Marché utilisent les mêmes constantes CatalogueWidth=1000 et CatalogueHeight=900 DIP, toujours limitées à la zone de travail du moniteur courant. La navigation globale devient une barre pleine largeur à trois boutons égaux : Pêche, Inventaire, Marché ; hauteur 40 DIP, texte 14 semi-gras, vue active cyan/vert. L'ancien bouton Pêche à droite du titre des pages est retiré ; Retour reste disponible. Les trois boutons sont désactivés pendant les confirmations intégrées. Le retour Pêche restaure le panneau compact.

Validation : 50 scénarios UI réussis, sortie de processus 0 (TestResults/action-bar-ui.json). Contrôle de dimensions identiques depuis l'accueil, retour par le nouveau bouton Pêche, ordre/hauteur/largeur utilisables de la barre à 350, 440 et 1000 DIP, confirmations, transparence, images, inventaire et géométrie multi-écran conservés. Aucun changement de données ou de logique métier.

## Navigation compacte et valeur des prises — 1.0.13, 01/12/2026

Les trois boutons sont réduits à 30 DIP de hauteur (texte 12) et alignés verticalement sur la même ligne que l'indicateur En veille / Auto actif. Ordre : Accueil, Inventaire, Marché ; Accueil remplace le libellé Pêche sans changer sa fonction. Taille Inventaire/Marché commune 1000 × 900 conservée, repérage de la vue active et blocage pendant les confirmations inchangés.

« Valeur connue » devient « Valeur des prises » avec unité FB et infobulle : somme brute des ValueAtCatch des captures enregistrées aujourd'hui en date locale, y compris les poissons vendus ou retirés. Ce montant n'est ni la valeur actuelle du stock, ni le revenu réellement encaissé, ni un bénéfice. Captures importées par synchronisation exclues de l'historique, comme auparavant. Si des captures n'ont pas de prix enregistré, le total est préfixé ≥ et l'infobulle indique le nombre de prises manquantes. La présentation du nombre se réduit si nécessaire pour rester dans sa colonne.

Validation : 50 scénarios UI réussis, sortie du processus 0 (TestResults/compact-nav-ui.json), dont alignement boutons/statut et mesure du texte sans troncature à 350, 440 et 1000 DIP, retour Accueil, calcul/explication du total brut et maintien des dimensions catalogue. Aucun changement de stockage ou de logique des valeurs enregistrées.

Livraison 1.0.13 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 122 084 octets, SHA-256 adjacent. Vérification du stock avant/après installation : 292 poissons, identifiants strictement identiques (TestResults/compact-nav-stock-check.json). Inspection visuelle personnelle réussie : Accueil/Inventaire/Marché compacts alignés avec Auto actif, vue active visible ; carte Aujourd'hui affichant Valeur des prises et 1 004 FB avec infobulle expliquant les prix au moment de la capture. Rapports TestResults/compact-nav-ui.json (50 scénarios réussis) et compact-nav-delivery.json.

## Navigation fixe, vente calculée et tri persistant — 1.0.14, 01/12/2026

CompactNavigationBar mesure 292 DIP au maximum, conserve les boutons compacts de l'accueil et s'aligne à droite sur les pages Inventaire/Marché. Réduction uniquement si la largeur disponible l'impose sur une petite fenêtre. Les vues de catalogue conservent le format commun 1000 × 900.

Inventaire : « Vendre la sélection » fonctionne sur tous les lots sélectionnés. Une seule confirmation intégrée et centrée présente quantités, prix unitaires wiki et total, avec uniquement Confirmer la vente / Annuler ; aucun champ de quantité ou de revenu. La sélection représente tous les poissons des lots cochés. Sans prix connu, le bouton est désactivé avec explication. Store.DisposeInventoryAtPrices vérifie dans une transaction que chaque poisson est encore conservé et que les prix confirmés correspondent aux derniers relevés enregistrés ; aucun retrait partiel si une vérification échoue. Chaque vente conserve son prix unitaire propre (Normal/Shiny distincts), la source et la date d'observation. Sale.PriceSource et PriceObservedUtc sont facultatifs, anciens enregistrements JSON compatibles, schéma SQL inchangé. Le montant reste fondé sur le dernier prix observé, pas sur une lecture de reçu ni une vente effectuée automatiquement dans le jeu.

Tri de l'inventaire : colonne et sens mémorisés dans le profil (inventory-sort), réappliqués lors d'un rechargement, filtre, bascule de focus ou réouverture de la vue. Flèches textuelles ▲/▼ visibles dans l'en-tête actif ; nouveau clic inverse le sens. Tri numérique sur prix, quantité et pourcentage.

Validation interface : 53 scénarios réussis avec sortie de processus 0 (TestResults/auto-sale-ui.json), dont largeur identique des boutons sur les vues larges, calcul/confirmation/annulation de vente sur profil isolé, absence de champs, stock inchangé après annulation, tri maintenu après rechargement et changement de vue, flèches dans les deux sens. Tests métier de ventes wiki : prix par poisson, provenance, distinction Normal/Shiny, retour arrière transactionnel, prix corrigés, doublons et compatibilité des anciennes ventes.

Validation métier 1.0.14 : 2 065 tests réussis, zéro échec (TestResults/auto-sale.trx). Validation UI : 53 scénarios réussis (auto-sale-ui.json), y compris confirmation et annulation de vente sur profil isolé.

Essai UI multi-lots final : 2 poissons normaux et 3 Shiny sélectionnés ensemble, confirmation du total individuel correct et annulation sans modification du registre, bouton Vendre la sélection actif (TestResults/auto-sale-ui.json, MultiLotSale=true).

Livraison 1.0.14 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 120 592 octets, SHA-256 adjacent. Stock vérifié avant/après installation : 292 poissons, identifiants strictement identiques (TestResults/auto-sale-stock-check.json). Inspection personnelle effectuée : boutons compacts à droite de la vue Inventaire ; Poisson ▲ puis % marché ▲/▼ visibles et ordre numérique constaté. Confirmation de test sur 9 Barbel × 40 FB = 360 FB, aucun champ de saisie, annulation effectuée, stock et valeur globale 2 794 FB inchangés. Sélection de test retirée. Le contrôle manuel du bouton Actualiser a été interrompu par une entrée utilisateur ; la persistance après actualisation et changement de vue est validée par les scénarios UI isolés. Le profil conserve le tri % marché décroissant. Rapports auto-sale-ui.json (53 scénarios), auto-sale.trx (2 065 tests) et auto-sale-delivery.json.

## Annotations de quête entre parenthèses — 1.0.15, 01/12/2026

InventoryRecognition.WithoutParentheticalAnnotations retire les contenus entre parenthèses des seuls titres d'inventaire avant normalisation du nom. Règle générale pour les 615 espèces, sans liste de PNJ ni alias appris : groupes multiples, imbriqués, en début/milieu/fin de titre et parenthèses Unicode pleine chasse. Une parenthèse ouvrante dont la fermeture manque à l'OCR masque le reste de l'annotation. Les descriptions, zones, catalogue, quantités et données utilisateur ne sont pas modifiés. Le nettoyage est aussi appliqué avant détection de la mention Shiny : un PNJ nommé (Shiny) ne transforme pas un poisson normal, une vraie mention hors parenthèses reste reconnue. Contradictions titre/description et double lecture par fiche conservées.

Validation : 2 074 tests métier réussis, zéro échec (TestResults/quest-names.trx) ; test d'annotations sur chaque espèce du catalogue, cas LARGEMOUTH BASS (Herb), annotations multiples/imbriquées, ouverture incomplète et contradictions. 53 scénarios UI réussis, sortie de processus 0 (quest-name-ui.json) : espèce/quantité/variante inchangées avec (Herb), (Bluegill) ou (Shiny).

Lecture réelle sans navigation ni remplacement du stock : panneau LARGEMOUTH BASS (Herb), nom canonique FishId=18, Normal, quantité=5, aucune ambiguïté ; titre OCR LARGEM@UTH BASS corroboré par sa description (TestResults/quest-name-live.json, privé). Ne pas assimiler ce contrôle d'une fiche à un parcours complet de l'inventaire.

Livraison 1.0.15 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 133 625 octets, SHA-256 adjacent. Registre personnel Held déjà vide avant la mise à niveau et strictement inchangé après (TestResults/quest-name-stock-check.json) ; aucune synchronisation ni réimport automatique effectué. La fiche de quête réelle a été testée en lecture seule avant publication : Largemouth Bass normal × 5 reconnu sans confirmation, preuve privée quest-name-live.json. Rapports quest-names.trx (2 074 tests), quest-name-ui.json (53 scénarios) et quest-name-delivery.json.

## Sélection des lignes d'inventaire — 1.0.16, 01/12/2026

L'inventaire utilise la sélection native WPF DataGrid Extended / FullRow : clic simple = une ligne, Maj + clic = plage de lignes, Ctrl + clic = ajout/retrait individuel. Un clic simple sur une autre ligne remplace la sélection précédente. Les cases sont des indicateurs visuels en lecture seule et ne capturent plus les clics ; cliquer sur cette zone sélectionne la ligne. Les actions Vendre la sélection et Supprimer la sélection utilisent exactement les lignes sélectionnées.

Synchronisation protégée contre les boucles entre SelectedItems et InventoryItem.IsSelected, y compris les boutons Tout sélectionner/Tout désélectionner. Le rechargement, le filtre et le tri restaurent la sélection visible sans effacer les indicateurs métier pendant le remplacement de la source. Une sélection utilisateur explicite repart des lignes réellement sélectionnées et efface les anciennes sélections masquées.

Validation : 54 scénarios UI réussis, sortie de processus 0 (TestResults/row-selection-ui.json), dont sélection d'un lot normal de 12, ajout du lot Shiny de 3, 15 poissons pour les actions, conservation des deux lignes après actualisation, remplacement par la seule ligne Shiny (3), puis désélection complète. Tri, ventes multi-lots et annulation, thème sombre, annotations de quête, images et géométrie restent vérifiés. Aucun changement de Core/Infrastructure ou du stockage.

Livraison 1.0.16 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 149 161 octets, SHA-256 adjacent. Stock vérifié avant/après installation : 123 poissons, identifiants strictement identiques (TestResults/row-selection-stock-check.json). Contrôle personnel réussi sans vente/suppression : clic au milieu de la ligne Pike → 1 poisson / 156 FB ; Maj+Bas → Pike + Common Nase, 4 poissons / 174 FB ; clic simple Stone Loach → seule cette ligne, 2 poissons / 34 FB. Sélection de test ensuite effacée. Maj+clic repose sur le même DataGrid natif Extended/FullRow ; le geste Maj+Bas a été vérifié en contrôle réel. Rapports row-selection-ui.json (54 scénarios) et row-selection-delivery.json.

## Farm du jour — 1.0.17, 01/12/2026

Compilation Release sans avertissement ni erreur. 58 scénarios UI isolés passent (TestResults/farm-ui.json), dont nouvelle navigation Farm, classement non vide, canne et poissons, conservation du lieu après Reload et filtre de niveau. Les trois pages de catalogue partagent la taille ; les quatre boutons restent compacts et alignés sur des largeurs 350/440/1000. Profil de test séparé, aucun remplacement de stock personnel.

Contrôle visuel sur profil de prévisualisation : carte du meilleur potentiel, avertissement de prix anciens, classement par lieu, prix/probabilités/contributions et Simple rod avec fil ≥45 cm affichés. Finition suivante : sélection sombre dans les deux tableaux et noms de lieux sur plusieurs lignes. Le contrôle PC a ensuite été arrêté par Échap ; aucune interaction PC supplémentaire ni redémarrage personnel effectué.

Tests Farm : étoiles/appât stricts, pondération sans renormalisation, prix Normal/correction récente, prix absents, bassins séparés, probabilités invalides/dupliquées, horaires nocturnes/saisons, couverture des 82 espèces et conseils de canne. Tests du calendrier Paris : hiver/été, passage à 01 h, journées de 23/25 h, reprise après échec et nouveau cycle prioritaire. Tests de collecte : actualisation forcée malgré cache récent et date économique Paris sans modifier le timestamp UTC.

Validation métier finale : **2 113 tests réussis, zéro échec** (TestResults/farm.trx). La publication utilise les dépendances déjà présentes ; le service d’audit NuGet est inaccessible dans cet environnement (NU1900), distinct des résultats de compilation et de tests.

Livraison 1.0.17 : publication autonome et installateur final dist/FishaoCompanion-Setup-Windows-x64.exe, SHA-256 adjacent. 2 113 tests métier et 58 scénarios UI isolés réussis. Paquet final testé en installation/mise à niveau/désinstallation isolées, empreintes EXE et farm-odds.json vérifiées, aucune base personnelle incluse (TestResults/installer-validation.json). Tri numérique explicite des colonnes prix, chance et contribution Farm. Rapport TestResults/farm-delivery.json. Le contrôle PC ayant été arrêté par Échap, l’installation habituelle n’a pas été modifiée ni relancée ; nouvelle version prête à installer manuellement après fermeture de l’overlay.

## Version 1.0.18 — 02/12/2026

Compilation Release réussie, zéro erreur. Les avertissements NU1900 concernent l’indisponibilité du service d’audit NuGet, pas une erreur de compilation. **2 145 tests métier passent** (TestResults/star-plans.trx), dont stabilisation du niveau, séparation niveau/pourcentage, changement de niveau, reprise après absence, compatibilité des profils, accès selon niveau, coûts d’appâts/cannes par lots, séparation FB/FC, prix absents et respect du fil/niveau des équipements.

**63 scénarios UI isolés passent** (TestResults/star-net-ui.json) : quatrième onglet, niveau du profil appliqué après chargement, filtre Dough, budget sans FC, sélection conservée après Reload, épingle de récupération seule interactive côté natif, retour au mode interactif par l’événement réel du bouton, observation 17 puis 18 appliquée sans seuil XP inventé. Transparence, formulaires, stock de test, inventaire, ventes et géométrie multi-écran restent contrôlés.

Reconnaissance visuelle : image utilisateur 17 / 75 % reconnue dans star-image.json ; client réel au premier plan reconnu 17 / 99 % dans star-live.json. Étoile dorée, voisinage du pourcentage et deux rendus OCR recoupés. La forme OCR 750/0 est normalisée en 75 % uniquement dans le champ du pourcentage, pas dans le niveau. Pas de calibration universelle d’autres résolutions/langues ni de clic de gameplay.

Comparaison actuelle : source publique marché relevée le 02/12/2026 02:42 UTC, niveau 17 et fil 70 cm observés. Meilleure combinaison standard sans achat FC : Pinheira Beach / Dough / Bamboo rod, brut et net estimés 858,8 FB pour 100 lancers ciblés 1–3 étoiles, avant échecs, temps et énergie (farm-current-recommendation.json). Ce n’est pas une mesure de gains réels. Pas de déduction du stock déjà possédé. Les tournois et déblocages fossiles/boissons non confirmés sont exclus.

Le contrôle Windows manuel a été interrompu par Échap ; pas de validation par clic physique de l’épingle annoncée. Son HWND possédé, l’absence du style traversant sur ce seul bouton, la présence du style sur le cadre et le retour interactif par son événement sont vérifiés dans les scénarios UI. Les essais n’ont pas remplacé l’inventaire personnel.

Calibration réelle complémentaire : personnage passé au niveau 18 pendant le travail. Les rendus OCR original et agrandi s’accordent sur 18, autour de l’étoile dorée et du pourcentage. Trois lectures successives 18 / 14 % couvrent plus de deux secondes (star-calibration-3.json à -5.json). En absence d’accord des deux rendus, le rendu local contrasté reste un repli, sinon la lecture est refusée. L’extrait 17 / 75 % reste une référence de calibration distincte. Initialisation personnelle uniquement à partir de ces observations réelles, aucun seuil d’XP inventé.

Livraison 1.0.18 installée et relancée le 02/12/2026 : empreintes EXE et assets farm-odds/farm-plans conformes à dist ; sauvegarde privée avant mise à niveau. Ancienne version refermée proprement par le gestionnaire de redémarrage de l’installateur. Stock avant/après installation : 192 poissons, identifiants strictement identiques (star-stock-check.json). Niveau initialisé sur trois lectures réelles concordantes 18 / 14 %, fil niveau 4 observé initialisé seulement si absent, sans défaut de fil 4 pour les autres joueurs. Après relance, le moniteur a actualisé seul le profil à 18 / 27 %, puis 18 / 30 % : star-runtime-level.json. La recommandation aux prix du cycle courant reste Pinheira Beach / Dough / Bamboo rod, net estimé 858,8 FB pour 100 lancers ciblés 1–3 ★ avant échecs/temps/énergie, achats FB/FC nuls dans ce scénario. Budget FC activable et choix d’appât disponibles dans Farm. 2 145 tests métier, 63 scénarios UI isolés et installateur test isolé réussis. Vérification manuelle Windows interrompue par Échap ; pas de clic physique sur l’épingle annoncé, tests natifs et événement de récupération validés. Setup final dist/FishaoCompanion-Setup-Windows-x64.exe, SHA-256 adjacent ; rapport star-delivery.json.

## Farm en deux encadrés — 1.0.19, 02/12/2026

Paquet autonome testé sur profil isolé : **68 scénarios UI réussis** (farm-clean-ui.json), puis seconde ouverture du même profil avec tri mémorisé : 68 scénarios réussis (farm-clean-reopen-ui.json). Vérifications ajoutées : cartes alignées, meilleure combinaison unique affichée dans les conseils et les poissons, mesures du texte des étoiles, tri numérique conservé après Reload, application/annulation des options intégrées, disposition empilée à 700 DIP et retour à la largeur de catalogue. Un premier contrôle repérait les étoiles par nom de template plutôt que leur liaison effective ; le test a été corrigé pour inspecter les TextBlock réellement liés à Stars. La largeur de 90 DIP laisse de la place à trois étoiles entières après padding.

Inspection visuelle native sur profil de prévisualisation isolé au niveau 18 : deux cartes, zone en titre, appât, net, nombre de poissons estimés, canne, Niveau de Ligne minimum, coût et choix d’appât ; portraits et étoiles 1/2/3 complètes constatés sur les sept espèces. Ouverture des Options dans le même overlay constatée. Les prix de l’aperçu proviennent de la copie publique déjà relevée, pas de captures ni d’inventaire synthétiques présentés comme réels. L’export farm-clean-preview.png est un rendu du contrôle de test, distinct d’une capture du profil personnel.

Le moteur de classement, les tarifs et les accès ne sont pas modifiés dans cette version. Le dernier passage des 2 145 tests métier reste celui de 1.0.18 ; cette refonte est contrôlée par les tests UI et le chargement du paquet. Le contrôle manuel Windows a ensuite été interrompu par Échap ; pas de nouvelle interaction native annoncée après cet arrêt. Les éventuels NU1900 indiquent le service d’audit NuGet indisponible, pas une erreur de compilation.

Livraison 1.0.19 installée et relancée directement sur Farm le 02/12/2026 : EXE installé identique à la publication, sauvegarde privée avant mise à niveau, 241 poissons conservés avec identifiants strictement identiques (farm-clean-stock-check.json). Aucun réglage de profil ni stock recalibré par cette refonte. Les 68 scénarios UI du paquet passent, puis 68 autres au rechargement du même profil avec tri mémorisé. Installateur testé en installation/mise à niveau/désinstallation isolées, fichiers vérifiés et base personnelle exclue (installer-validation.json). Aperçu natif des deux cartes et des étoiles 1/2/3 vérifié avant interruption du contrôle par Échap ; pas de contrôle visuel final du profil personnel annoncé. Rapport farm-clean-delivery.json ; setup dist/FishaoCompanion-Setup-Windows-x64.exe et SHA-256 adjacent.

## Paramètres, fermeture du résultat et tri Farm — 1.0.20, 02/12/2026

- Paramètres : deux cartes Apparence/Pendant la pêche dans l’overlay, sans bloc joueur, disposition étroite empilée. Opacité, taille, premier plan, historique, captures du jour et fermeture ; lien discret vers les outils avancés.
- Captures : fermeture activée par défaut, après succès de l’enregistrement uniquement. Croix repérée dans les pixels, relecture du même poisson et nouvelle validation avant conversion des coordonnées clientes vers l’écran. Refus si hors premier plan, masqué, périmé, ambigu ou annulé. Échec de clic séparé de l’enregistrement pour éviter les doublons.
- Farm : Prix ▼ par défaut sans préférence préalable ; choix du joueur conservé.
- Vérification : compilation réussie ; 2 153 tests métier réussis, dont huit cas visuels nouveaux. 71 scénarios UI isolés réussis (`TestResults/settings-close-ui.json`). Fermeture réelle réussie sur Sardinella : une seule capture de test enregistrée, panneau absent après clic (`TestResults/catch-close-live.json`). Données personnelles non utilisées par ces essais.
- Limites : autres écrans/DPI couverts par les cas synthétiques et la conversion native, sans validation réelle de chaque configuration. Le cadrage OCR existant reste limité à la région centrale. Audit des vulnérabilités NuGet indisponible (NU1900), compilation et tests réussis.

Livraison 1.0.20 installée et relancée le 02/12/2026 : EXE installé identique par SHA-256 à dist, version de fichier 1.0.20.0. Sauvegarde SQLite privée avant mise à niveau ; les 259 poissons Held et tous leurs identifiants sont conservés (`TestResults/settings-close-stock-check.json`). Les scénarios du paquet passent deux fois : 71 à l’ouverture puis 71 après réouverture du même profil. Installateur testé en installation/mise à niveau/désinstallation isolées, fichiers vérifiés et base personnelle exclue (`TestResults/installer-validation.json`). Les premiers essais lancés dans le bac à sable ne voyaient pas le processus du jeu ; l’essai réel a ensuite été exécuté dans la session Windows du client. L’avertissement NU1900 concerne l’audit NuGet indisponible. Aucun contrôle réel de tous les DPI/écrans n’est revendiqué.

## Correctif fermeture immédiate — 1.0.21, 02/12/2026

Retour utilisateur : popup restant ouverte malgré l’option cochée. La capture fournie affiche encore Smooth Trunkfish alors que le jeu présente Marbled Headstander ; la ligne d’état signale une taille illisible. Reproduction OCR sur l’image : nom exact présent, taille 11 cm absente des deux rendus OCR.

Décision explicitement précisée par l’utilisateur : identité basée sur le nom de l’espèce et sa variante ; ni taille ni XP exigées pour reconnaître/fermer la capture. L’XP visuelle est ignorée. La taille lisible reste une métadonnée facultative ; inconnue ou contradictoire, elle reste nulle, jamais inventée. L’absence/réapparition du panneau et sa génération distinguent deux captures identiques.

Après sauvegarde, suppression de la seconde passe OCR : fermeture immédiate sur une image fraîche, croix et en-tête statique correspondant au panneau enregistré. Le titre reste validé en pixels ; dessin animé, taille et XP sont exclus de la comparaison. Une fermeture en attente peut reprendre après perte de focus/masquage, sans réenregistrer le poisson. Jusqu’à trois clics au maximum, espacés de 250 ms ; la fermeture n’est annoncée qu’après absence observée. Le panneau sauvegardé encore visible au redémarrage reste fermable sans nouvelle capture.

Validation en cours, ne pas confondre avec la livraison précédente 1.0.20.

### Confirmation d’un poisson inconnu — complément 1.0.21

`FishNameConfirmation` est désormais partagé par l’inventaire et les captures : même recherche, tableau, aperçu de l’image et confirmation interne à l’overlay. Après trois lectures infructueuses d’un vrai résultat CAUGHT et une croix reconnue, une seule question est présentée pour ce panneau. L’utilisateur choisit l’espèce et peut corriger Normal/Shiny. Annuler/ignorer n’enregistre aucune prise ni association et ne ferme pas la popup du jeu.

Le choix confirmé produit une seule capture. Son association visuelle est conservée dans `catch-confirmed-visuals-v1` : empreinte normalisée des lettres dorées du titre et histogramme de couleurs du portrait en excluant l’eau bleue/turquoise. Les champs taille/XP, l’OCR brut et la quantité ne font pas partie de cette association. Un titre différent, un portrait incompatible ou des confirmations contradictoires ne sont pas devinés. Cette mémoire ne constitue pas un benchmark de toutes les illustrations, DPI et variantes. Le bouton existant « Oublier les noms confirmés » réinitialise les associations de l’inventaire et des captures après confirmation, sans retirer les poissons.

Pendant une question, le scan conserve au plus quatre images en mémoire. Après confirmation, retour au jeu s’il est toujours présent, puis vérification fraîche du panneau avant fermeture. La signature persistante de la popup est effacée lorsque son absence est réellement observée, afin de ne pas confondre une prise du même poisson après redémarrage avec la prise précédente déjà fermée.

Validation 1.0.21 : compilation réussie ; 2 181 tests métier réussis, dont identité sans taille/XP, reprise de fermeture, absence avant réarmement, comparaison du titre et mémoire visuelle (persistance JSON, variantes, corrections et refus des ambiguïtés). 73 contrôles UI isolés réussis, y compris confirmation/annulation du choix de poisson et absence de seconde fenêtre (`TestResults/catch-confirm-ui.json`). Relecture de l’image utilisateur : ancien parseur strict sans résultat, nouveau mode automatique = Marbled Headstander (71), taille inconnue et XP nulle (`TestResults/close-regression-image-after.json`). Les 11 cm visibles ne sont pas inventés puisque Windows OCR ne les lit pas dans cette image. Essai natif et livraison en cours.

Essai réel réussi sur Blue Striped Grunt : une prise enregistrée dans le registre isolé, fermeture confirmée par l’absence du panneau ; délai mesuré entre retour de sauvegarde et envoi du clic : 306,55 ms (`TestResults/catch-close-fast-live.json`). Cette mesure ponctuelle n’est pas une garantie de latence universelle. Le mini-jeu de la prise suivante reste présent et n’est pas actionné. Les choix inconnus sont contrôlés par les scénarios UI isolés et les tests de mémoire visuelle ; aucun essai manuel sur un poisson naturellement inconnu n’est annoncé.

Livraison 1.0.21 installée le 02/12/2026 : empreinte de l’EXE installé identique à la publication, version 1.0.21.0. Sauvegarde privée juste avant la mise à niveau ; les 279 poissons Held et tous leurs identifiants sont conservés (`TestResults/catch-confirm-stock-check.json`). Les 73 contrôles UI du paquet passent à l’ouverture puis après réouverture du même profil (`catch-confirm-package-ui.json`, `catch-confirm-package-reopen-ui.json`). Installateur validé en installation/mise à niveau/désinstallation isolées, fichiers conformes, aucune base personnelle incluse (`installer-validation.json`). Les associations inconnues sont vérifiées par tests de mémoire visuelle et dialogues isolés ; la fermeture native réelle est validée séparément sur Blue Striped Grunt, un seul enregistrement de test, environ 307 ms entre sauvegarde et clic. Aucun benchmark de toutes les langues/DPI/illustrations n’est revendiqué. Les NU1900 concernent le service d’audit NuGet indisponible ; compilation et tests réussis.

## Fermeture dès affichage : recalage de la croix — 1.0.22, 02/12/2026

Retour utilisateur Smooth Trunkfish déjà enregistré, popup encore ouverte. Diagnostic sur l’image fournie : panneau et vraie croix reconnus, douze positions de hit-test voisines possibles à 1–2 pixels près, rayon 14 ou 15 pour le même bouton. La comparaison 1.0.21 réutilisait ce rayon comme échelle du titre : onze positions sur douze rejetaient la même image. Cela constitue une reproduction déterministe du défaut de comparaison ; ce n’est pas une preuve que chaque refus passé avait cette seule cause.

Correction : échelle issue de la capture plutôt que du rayon de hit-test, recalage local de la bande du titre à ±3 pixels (ajusté au DPI), critère de correspondance conservé. Les douze repérages de l’image utilisateur valident désormais le même titre (`TestResults/trunkfish-badge-registration.json`). Si une reprise nécessite une nouvelle lecture habituelle et retrouve le poisson déjà enregistré, son image de référence est rafraîchie sans nouvel enregistrement. La première tentative reste immédiatement après le retour de sauvegarde/affichage dans l’overlay, sans seconde OCR ni dépendance à la taille/XP. Les causes d’attente sont consignées localement dans le journal ; la ligne d’état indique la fermeture en attente.

Compilation et 2 184 tests métier réussis, dont trois cas de jitter du centre/rayon ajoutés et les refus des titres différents conservés. Une première attente de Smooth Trunkfish sur client réel n’a rencontré aucune prise de cette espèce (zéro capture de test, aucune entrée envoyée), sans échec de fermeture d’un poisson enregistré. Autres essais et livraison en cours.

Validation native du clic 1.0.22 sur Clownfish : une seule capture enregistrée dans le registre de test isolé, clic envoyé à 121,71 ms après retour de sauvegarde et absence du panneau confirmée (`TestResults/anchor-close-live.json`). L’état de transition a aussi rencontré une croix non reconnue pendant la fermeture ; ce dernier diagnostic reste dans LastCloseIssue, mais le succès final est confirmé par l’absence réelle. Les deux attentes ciblées de Smooth Trunkfish n’ont enregistré aucune prise de cette espèce ; aucun succès natif Smooth n’est annoncé. La capture Smooth de l’utilisateur, elle, est vérifiée par les douze positions de hit-test voisines.

Validation du paquet autonome 1.0.22 : 73 contrôles UI réussis (`TestResults/anchor-close-ui.json`), y compris le choix de poisson et son annulation dans le même overlay. Fonctions de reconnaissance et de mémoire des noms inconnus conservées. Aucune base personnelle ni portrait privé ajouté à la publication. Le service d’audit NuGet indisponible produit NU1900, sans erreur de compilation ni de test.

## Nouveau fonctionnement demandé — 1.0.23, 02/12/2026

La proposition 1.0.22 n’a pas été installée : l’utilisateur a remplacé la stratégie par un clic fixe 300 ms après apparition de la fiche. Désormais, producteur d’images et clic temporisé sont indépendants du lecteur OCR et de l’écriture de la prise dans la base. `CatchPanelCloser.TryClick` ne reçoit aucune image, aucun nom, titre, taille ou XP. Il utilise un point mémorisé par rapport au centre client et au DPI, converti vers l’écran au moment du clic. Seuls le premier plan du jeu, le rectangle client et l’absence d’une fenêtre masquant le point limitent l’acheminement de l’entrée. La présence/absence de la fiche reste le signal qui démarre/annule le minuteur ; aucun clic récurrent sur le jeu hors fiche.

Point initialisable automatiquement une fois à partir d’une croix détectée ; `Calibrer`, à côté de l’option, permet de le définir ou remplacer par le vrai clic utilisateur. Pendant ce mode, la fermeture automatique est suspendue ; le clic de calibrage n’est ni bloqué ni rejoué. Les clics servant à pêcher sont ignorés jusqu’à l’apparition d’une fiche. Un changement d’époque annule le clic automatique de cette fiche, évitant de cliquer une seconde fois après le clic utilisateur. Le point manuel prévaut sur l’initialisation automatique, y compris lors de la persistance concurrente.

Capture : une à quatre images par apparition, de préférence la plus récente pour lire un panneau complètement dessiné. File privée compressée `capture-pending` sous le profil utilisateur, aucune éviction des prises précédentes si l’OCR est lent ou une confirmation attend. Images retirées seulement après enregistrement réussi, reprise d’un identifiant déjà enregistré ou choix explicite d’ignorer. Fichiers illisibles conservés. Une lecture incertaine réutilise la confirmation avec capture et mémoire visuelle ; un nom incertain n’est jamais forcé. Une image trop grande pour Windows OCR est réduite pour l’analyse, l’original reste conservé pour la confirmation.

Chaque apparition possède un identifiant persistant et un instant réellement observé. `Workspace.RecordAutomatic` et `Store.CatchExists` empêchent un doublon après relance, même si la prise a été enregistrée juste avant l’arrêt. Les anciennes signatures de popup sont prises en compte uniquement pour la première fiche déjà présente lors de la migration, puis effacées. La journée de session utilise la date UTC observée, même pour une capture reprise plus tard.

Validation en cours. Aucun taux de reconnaissance parfait ni délai Windows garanti n’est annoncé. La fermeture ne dépend plus de cette reconnaissance.

Validation des composants 1.0.23 : 2 201 tests métier réussis, notamment minuteur à 300 ms sans signal OCR/enregistrement, annulation à disparition, un clic par apparition, point relatif et changement de DPI, conservation/relecture de vingt captures en attente et fichier corrompu préservé. Compilation WPF réussie, sans avertissement C# ; NU1900 reste lié au service d’audit NuGet indisponible. Le prix à la prise d’une capture reprise n’est renseigné que si un relevé était déjà observé à cet instant ; aucun historique de prix n’est reconstitué.

Validation UI 1.0.23 : 76 contrôles isolés réussis (`TestResults/timed-close-ui.json`), dont installation/annulation de l’observateur de clic, présence du bouton Calibrer et délai affiché, reprise idempotente d’un identifiant d’observation avec date/session UTC d’origine. Les confirmations de poisson et leur annulation restent intégrées à la même fenêtre. Le geste physique de calibrage par l’utilisateur n’est pas assimilé à ces tests synthétiques.

Contrôle de la détection d’apparition 1.0.23 : l’ancien repère « coins crème » pouvait aussi désigner un panneau de réglages du jeu. Avant toute conservation/OCR/minuteur, le producteur exige désormais la disposition visuelle d’une fiche avec bandeau crème et image d’eau bleue. Ce signal ne dépend ni du nom, ni du poisson dessiné, ni de la croix. Diagnostic sur l’image utilisateur Smooth : fiche acceptée ; autre panneau de jeu réel : rejeté (`TestResults/timed-popup-classification.json`). Les deux instantanés de diagnostic hors périmètre et leur rendu temporaire ont été supprimés ; aucun de ces panneaux n’a donné lieu à un clic ni à une prise enregistrée. 2 206 tests métier réussis, dont exclusion d’un panneau crème et invariance aux couleurs du portrait. Le clic au point calibré n’exécute toujours aucune comparaison d’image.

Validation finale du paquet 1.0.23 : 76 contrôles UI réussis sur le paquet actualisé (`timed-close-package-final-ui.json`). Lors d’un essai parallèle à l’ancienne version encore installée, une image réelle de Common Minnow a été conservée avant sa fermeture par l’ancienne version ; le nouveau minuteur a été annulé avant 300 ms, sans clic supplémentaire. Le diagnostic isolé sans écran de résolution a gardé cette image en attente plutôt que d’inventer un nom (`timed-close-live-final.json`, cliché privé de test). Ce cas vérifie la conservation d’une fiche très brève et l’annulation du clic quand elle a déjà disparu ; il ne valide pas à lui seul un clic temporisé à 300 ms. L’essai réel du minuteur sera relevé sur l’application mise à jour, sans deux systèmes de fermeture concurrents.

Livraison 1.0.23 installée et relancée le 02/12/2026 : EXE installé identique par SHA-256 à la publication, version 1.0.23.0. Sauvegarde privée juste avant installation ; les 399 poissons Held et tous leurs identifiants sont conservés (`timed-close-stock-check.json`). Les 2 206 tests métier et 76 contrôles UI du paquet final passent. Installateur validé en installation/mise à niveau/désinstallation isolées, fichiers conformes et données personnelles exclues (`installer-validation.json`). Les versions intermédiaires 1.0.22 et les premiers essais 1.0.23 n’ont pas été installés sur le profil personnel. La validation du geste physique de calibrage par l’utilisateur reste distincte des tests d’installation/annulation de son observateur et des tests de géométrie.

Validation réelle après installation 1.0.23, sans autre système de fermeture concurrent : trois apparitions ont donné trois clics, trois absences confirmées et trois enregistrements portant exactement les mêmes identifiants d’observation. Espèces : Blue Striped Grunt, puis deux Sardinella. Délais depuis la détection d’apparition jusqu’au retour du clic : 339,97 / 355,98 / 356,52 ms, incluant la cadence d’acquisition et le relâchement du bouton. Le délai configuré est 300 ms ; Windows et l’acquisition ajoutent une latence, aucune promesse de temps réel strict. Zéro image en attente au relevé (`TestResults/timed-close-runtime.json`). Ces trois prises ne constituent pas une validation universelle de chaque espèce/langue/DPI. Le clic est indépendant de l’OCR, et l’observation est conservée jusqu’à son enregistrement ou sa confirmation.

## 1.0.24 — Zone, bannière et apparence (02/12/2026)

- Accueil : carte Zone au-dessus d’Aujourd’hui, mêmes compteurs (captures, valeur aux prix connus lors des prises, espèces). Remise à zéro indépendante par ↺, date UTC conservée ; historique, stock et Aujourd’hui préservés. Une prise ancienne traitée tardivement reste hors de la nouvelle Zone.
- Apparence : panneau ou bannière horizontale déplaçable et redimensionnable, retour depuis les pages dans la même disposition ; géométries séparées. La bannière montre dernier poisson, taille/variante, quantité possédée, prix/variation, Zone, Aujourd’hui et total inventaire, avec accès Inventaire et Farm.
- Échelle globale 60–150 % incluant textes et commandes, portrait 50–160 %, quatre thèmes sombres (Océan, Nuit, Forêt, Ardoise). Réglages privés conservés. Les pages restent dans le moniteur courant.
- Une seule poignée native dans le coin extérieur ; poignée interne non fonctionnelle retirée. Survol animé des boutons, fondu de navigation et transitions de largeur/hauteur de 180 ms ; glissement manuel libre.
- Fermeture : délai ajustable 0,1–5 s (défaut 0,3 s), appliqué à l’horloge de fermeture indépendante de l’OCR. Désactivée par défaut pour un profil nouveau ; choix existants conservés. La calibration est inchangée.

Composants : OverlayWindow.Appearance.cs, OverlayWindow.AppearanceChecks.cs, OverlayStatistics.cs ; adaptation de WindowGeometry avec minima spécifiques à la bannière. Validation : 2 214 tests métier et 100 contrôles UI réussis (TestResults/tests.trx, appearance-ui.json), inspection des captures panneau/bannière/thèmes ; ne pas assimiler les échelles calculées à une validation sur tous les matériels/DPI.

Validation finale 1.0.24 : 2 214 tests métier réussis, 100 contrôles UI sur le paquet autonome, installation/mise à niveau/désinstallation isolées réussies. Installation personnelle mise à jour et relancée le 02/12/2026 ; empreinte EXE identique au paquet, 289 poissons Held et tous leurs identifiants conservés, sauvegarde préalable privée. Preuves : TestResults/appearance-package-ui.json, installer-validation.json, appearance-personal-install.json, tests.trx. Les anciens choix de fermeture automatique sont préservés ; le défaut False concerne seulement les nouveaux profils.

## 1.0.25 — Bannière compacte et géométries séparées (02/12/2026)

Boutons Inventaire/Marché/Farm placés sur la ligne de titre au-dessus des informations. Marges verticales réduites, contenu aligné en haut. La bannière n’a plus de minimum de confort imposé (borne déclarée 1 unité WPF, avec les contraintes natives de Windows) ; son contenu réduit proportionnellement sous 700 × 118 pour rester dans le cadre.

La géométrie de bannière est enregistrée avant chaque départ et après déplacement/redimensionnement natif ; dimensions de pages mémorisées séparément par Inventaire/Marché/Farm. Ouverture initiale des pages en taille normale 1000 × 900 adaptée à l’écran, même depuis une petite bannière. Retour bannière sans animation de dimensions : restauration exacte, anciennes animations annulées avant toute sauvegarde. Fermer depuis une page ne remplace plus la géométrie compacte. La migration corrige une fois les bannières hautes héritées de la version 1.0.24, sans changer leur largeur.

Validation : 121 contrôles UI réussis sur le paquet autonome, avec allers-retours animés, navigation rapide, dimensions des trois pages, fermeture depuis une page, petites tailles et reconstruction de la fenêtre sur le profil conservé. Preuve : TestResults/banner-fix-package-ui.json. Les valeurs cibles sont conservées explicitement pendant les animations, car les messages natifs de taille peuvent remplacer les valeurs de base WPF. Aucun changement de captures, d’inventaire ou de prix.

Validation finale 1.0.25 : 121 contrôles UI sur le paquet autonome, dont restauration après reconstruction de la fenêtre, trois pages avec dimensions conservées, retours animés/rapides et très petites tailles. Installation, mise à niveau et désinstallation isolées réussies. Version installée et relancée le 02/12/2026, empreinte EXE identique au paquet ; 289 poissons Held et tous leurs identifiants conservés, sauvegarde préalable privée. Preuves : TestResults/banner-fix-package-ui.json, banner-fix-installer.json, banner-fix-personal-install.json. Aucun changement de code Core/Infrastructure sur ce correctif.

## 1.0.26 — Présentation adaptative et mode personnalisé (02/12/2026)

- Nouvel accueil compact : poisson et identité, prix/variation, min/moy/max, Zone, Aujourd’hui et outils. Sur une zone 1920 × 1040 à 100 %, défaut d’environ 346 × 385 DIP ; plus grand écran plafonné à 380 × 430. Bannière de 42 % de la largeur (plafond 960), hauteur 94. Paramètres et pages métier : environ 46 % × 68 % de la zone disponible, plafonds 1100 × 800, sans hériter de l’échelle de l’accueil. Les dimensions restent libres puis mémorisées.
- Mode Personnalisé : 36 blocs/champs disponibles, déplacement et redimensionnement par poignées, visibilité, superpositions, ordre des calques, coordonnées/dimensions en %, police, gras, couleur, fond/opacité, alignement, échelle de texte. Positions et tailles proportionnelles au contenu ; texte réduit pour tenir dans le bloc. Possibilité de récupérer un bloc hors cadre depuis Blocs. Titre et commandes système restent accessibles dans l’en-tête.
- Paramètres de grande page identiques quel que soit le mode choisi. Profils de géométrie privés séparés par zone de travail logique et mode, tailles métier par profil/page ; adaptation après transfert de moniteur, changement DPI/résolution. Les anciennes dimensions sont préservées sous leurs anciennes clés ; la nouvelle présentation commence avec des défauts adaptés.
- Vue globale dans ShellViewport : cadre mesuré au rapport exact de la fenêtre, ajustement uniforme sans couper les textes. Bannière entière et contenu réduits pour tenir ; total inventaire immédiatement à gauche de l’épingle, doublon supprimé. Toutes les vues restent dans le même overlay.

Composants : OverlayPresentation.cs (défauts et modèles), OverlayDashboard.cs (éditeur), OverlayWindow.Custom.cs (liaisons et profils), OverlayWindow.ResponsiveChecks.cs (contrôles UI). Les assertions géométriques de l’ancien RunPreviousUiSmoke sont conservées comme référence historique, remplacées par RunUiSmoke pour cette présentation. Validation métier : 2 226 tests réussis. Validation finale : 109 contrôles UI du paquet réussis, avec formulaire de style, poignées, retour et redémarrage, grande page des paramètres et presets relatifs. Les calculs de résolutions/DPI ne valent pas une validation physique de tous les moniteurs possibles.

Les presets Petit / Confort / Grand appliquent respectivement 80 % / 100 % / 125 % du défaut du mode sur le moniteur courant ; ils enregistrent uniquement l’accueil et ne redimensionnent pas la page des paramètres. Le double-clic de l’en-tête et la réinitialisation reviennent au défaut adaptatif.

Validation finale 1.0.26 : 2 226 tests métier et 109 contrôles UI sur le paquet autonome réussis. Vérifications : trois modes, petite fenêtre et bannière sans débordement du cadre, stock avant épingle, styles et coordonnées via formulaire, poignées de déplacement/redimensionnement, taille des paramètres indépendante des modes/presets, retour et reconstruction de la fenêtre, transferts sur deux moniteurs disponibles. Installation/mise à niveau/désinstallation isolées réussies. Installation personnelle mise à jour et relancée le 02/12/2026, empreinte identique au paquet ; 316 poissons Held et tous leurs identifiants conservés, sauvegarde préalable privée. Preuves : TestResults/responsive-package-ui.json, responsive-installer.json, responsive-personal-install.json, tests.trx. Les résolutions et DPI calculés restent distincts des vérifications sur le matériel disponible.

## 1.0.27 — Contenu ajusté aux cadres et bannière lisible (02/12/2026)

En mode Personnalisé, les Viewbox utilisent désormais StretchDirection.Both : texte et image grandissent ou diminuent avec le cadre, en conservant leurs proportions. Panneau compact : réglage DownOnly conservé. Les blocs Corriger/Outils (groupés ou individuels) et Indication du prix (« Données insuffisantes ») sont retirés des dispositions et du menu ; une ancienne disposition perd uniquement ces entrées, sans changer les coordonnées/styles des autres blocs. Les outils avancés restent accessibles depuis les paramètres. Les nouveaux défauts utilisent l’espace libéré pour les compteurs ; les dispositions personnelles existantes ne sont pas déplacées.

Bannière : nom 20, détails/compteurs 13 et valeur 26 en unités de conception ; espace du statut secondaire récupéré, marges verticales réduites, hauteur logique minimale ajustée pour éviter la réduction globale précédente. Dimensions de fenêtre choisies et total d’inventaire devant l’épingle conservés. Une bannière volontairement très petite reste réduite proportionnellement.

Validation : 2 227 tests métier et 115 contrôles UI sur le paquet autonome réussis. Agrandissement du texte/portrait quand leur cadre double, proportions naturelles du portrait, retrait des anciens blocs, conservation des styles/coordonnées, migration de préférences anciennes et lignes de bannière intégralement dans le cadre. Inspection visuelle de la bannière réduite réalisée. Preuves : TestResults/widget-fit-package-ui.json et tests.trx.

Validation finale 1.0.27 : 2 227 tests métier, 115 contrôles UI du paquet autonome et installation/mise à niveau/désinstallation isolées réussis. Vérification visuelle de la bannière réduite : lignes entières, prix et variation côte à côte. Installation personnelle mise à jour et relancée le 02/12/2026, empreinte EXE identique au paquet ; 326 poissons Held et leurs identifiants conservés, sauvegarde préalable privée. Migration réelle : 36 → 32 entrées de disposition, les 32 entrées restantes (coordonnées et styles inclus) sont strictement conservées. Preuves : TestResults/widget-fit-package-ui.json, widget-fit-installer.json, widget-fit-personal-install.json, widget-fit-layout-preserved.json, tests.trx.

## 1.0.28 — Navigation sur une ligne, commandes non réduites (02/12/2026)

L’en-tête est indépendant du redimensionnement du contenu : boutons 26 DIP, libellés 12 DIP, navigation entre la marque et le total inventaire. Les onglets partagent désormais la ligne du titre, dans les trois modes et les pages ; l’ancienne ligne n’occupe plus de place. Si les quatre libellés ne tiennent pas, un menu compact donne les mêmes accès, avec texte de taille normale. La marque se compacte avant les commandes ; la valeur reste devant l’épingle quand la largeur le permet.

ShellViewport devient un conteneur Grid sans mise à l’échelle globale. Seul le contenu redimensionnable adapte ses blocs ; l’échelle d’accueil ne réduit plus les commandes du cadre. Le statut secondaire est masqué à l’accueil. Organiser est retiré de l’accueil ; l’entrée d’édition est dans Paramètres → Apparence. Terminer reste dans la barre d’outils uniquement pendant l’édition. Aucune coordonnée ni style des blocs personnels n’est réécrit.

Composant : OverlayWindow.Header.cs. Validation : 130 contrôles UI du paquet autonome réussis, avec fenêtre 720 × 86, taille rendue des boutons, ordre des éléments d’en-tête, disposition horizontale, menu des quatre pages, édition depuis les paramètres et conservation au redémarrage. 2 227 tests métier réussis. Preuves : TestResults/header-package-ui.json et tests.trx.

Validation finale 1.0.28 : 2 227 tests métier, 130 contrôles UI sur le paquet autonome et installation/mise à niveau/désinstallation isolées réussis. Vérifications : boutons rendus à hauteur normale en 720 × 86, ligne unique dans l’ordre marque/navigation/stock, menu compact des quatre pages, édition depuis les paramètres, retour et reconstruction de fenêtre. Installation personnelle mise à jour et relancée le 02/12/2026, empreinte EXE identique au paquet ; 335 poissons Held et leurs identifiants conservés, sauvegarde préalable privée. Disposition personnalisée strictement inchangée. Preuves : TestResults/header-package-ui.json, header-installer.json, header-personal-install.json, header-layout-preserved.json, tests.trx.

## 1.0.29 — Transparence des fonds uniquement (02/12/2026)

Le réglage « Opacité des fonds » conserve la même valeur et la même clé privée overlay-opacity. Window.Opacity reste à 1 ; seules les brosses Background des surfaces sont clonées avec l’opacité choisie. Textes, images, boutons, cases, listes déroulantes et poignées ne sont pas atténués. Les états visuels normaux (survol, appui, désactivation) restent propres aux commandes.

Aucune ressource partagée n’est rendue transparente : les brosses originales sont conservées par références faibles, afin d’éviter la multiplication de l’opacité lors des changements de thème, modèles de contrôle ou lignes recyclées. Les fonds des blocs personnalisés conservent leur propre alpha, multiplié par l’opacité générale des fonds. Une mise à jour regroupée après chargement, défilement ou sélection couvre les surfaces créées ensuite.

Composant : OverlayWindow.BackgroundOpacity.cs. Validation : 151 contrôles UI sur le paquet autonome et 2 227 tests métier réussis. Niveaux 35/70/100 %, aller-retour, thème, alpha du fond rendu (environ 35 %), bouton rendu opaque (alpha au moins 250/255), nouvelles pages et lignes recyclées vérifiés. Preuves : TestResults/background-opacity-package-ui.json et tests.trx. Aucun changement de données de pêche ni de disposition.

Validation finale 1.0.29 : 2 227 tests métier, 151 contrôles UI sur le paquet autonome et installation/mise à niveau/désinstallation isolées réussis. Fonds rendus transparents, bouton rendu opaque, textes/images/commandes conservés à opacité normale ; thèmes, nouvelles pages et lignes recyclées vérifiés. Version installée et relancée le 02/12/2026, empreinte EXE identique au paquet ; 335 poissons Held et leurs identifiants conservés, sauvegarde préalable privée. Valeur personnelle d’opacité et disposition personnalisée strictement conservées. Preuves : TestResults/background-opacity-package-ui.json, background-opacity-installer.json, background-opacity-personal-install.json, background-opacity-preferences-preserved.json, tests.trx.


## 1.0.30 — Farm et transitions (02/12/2026)
- Compilation Release et publication autonome réussies, version 1.0.30.0.
- 2 254 tests métier réussis, zéro échec/ignoré (`TestResults/tests.trx`). Nouveaux tests : 27 cas exécutés, dont oracle de classement indépendant (32 combinaisons lancers/réussite) et matrice catalogue (16 niveaux × 3 lignes × 2 autorisations FC, plus de 1 000 plans contrôlés). Arithmétique nette, achats, 1–3 étoiles, accès, coûts FC, ligne et exclusion des déblocages individuels vérifiés.
- Cas explicites : frontière expiration Palm, refus sans budget FC, tarifs radeau/bateau/Trout/Pyramide/Palm, visites répétées et visite gratuite déclarée, packs énergie, échecs, grands poissons non valorisés sans renormaliser, faux prix futurs/Shiny, faux gratuit par nom d’objet, horaires/saisons malformés et UTC.
- 161 contrôles UI sur le paquet autonome : succès (`TestResults/farm-motion-package-ui.json`), dont bascules rapides, géométrie finale stable, aucune animation du cadre ni fondu des textes, désactivation des transitions, niveau réactif, application et réouverture des options, date Palm sans prolongation accidentelle. Deux moniteurs parcourus ; petite bannière, paramètres indépendants, opacité des seuls fonds et personnalisation existantes conservés.
- Aperçu Farm inspecté : `TestResults/farm-economics-preview.png`. Détail du calcul repliable, conseils/poissons séparés et alternatives lisibles. Portraits en cache absents du profil isolé : symbole de repli prévu.
- Installateur isolé : installation/mise à niveau, charge utile, exclusion base personnelle, démarrage, désinstallation et préservation de fichier externe réussis (`TestResults/farm-motion-installer.json`).
- Installation personnelle 1.0.30 réalisée, EXE identique au paquet, relancée. 335 poissons conservés avec mêmes identifiants (`TestResults/farm-motion-personal-install.json`), sauvegarde privée `.tools/farm-motion-personal-before.db`.
- Limites : aucune garantie de rentabilité réelle ou par minute, taux de réussite/énergie/visites déclarés, probabilités wiki arrondies, matériel possédé non déduit, tarifs d’accès/énergie vérifiés à cette date mais non actualisés automatiquement. Aucun nouveau benchmark de reconnaissance de captures ni test sur second PC. Audit NuGet en ligne indisponible (NU1900), distinct de ces résultats.


## 1.0.31 — Lisibilité accueil (02/12/2026)
Compilation/publication réussies. 13 tests ciblés OverlayPresentationTests réussis (`TestResults/home-readability-layout.trx`) ; 167 contrôles UI du paquet réussis (`TestResults/home-readability-package-ui.json`), incluant absence du bloc journées et du texte dans Min/Moy/Max., pourcentage de base 15, modes et géométries existants. Capture responsive-custom.png inspectée : historique sans compteur et pourcentage visible. Marché inchangé : compteur conservé dans MarketView/MarketFishView. Installateur isolé validé (`TestResults/home-readability-installer.json`). Installation personnelle 1.0.31 identique au paquet, relancée et 335 poissons conservés (`TestResults/home-readability-personal-install.json`), autres préférences/blocs vérifiés (`TestResults/home-readability-preferences-preserved.json`). Seul history-count est retiré des anciennes dispositions ; aucune capture ni prix modifié. Suite métier complète non répétée pour cette modification d’affichage ; dernière exécution 1.0.30 : 2 254 réussites.


## 1.0.32 — Presets et menus
Compilation Release réussie. 2 263 tests métier passent (9 nouveaux cas de presets : sérialisation des tailles/styles, indépendance de plusieurs dispositions, remplacement par nom, validation, modèles et géométries invalides). Rapport `TestResults/tests.trx`. 192 contrôles UI sur build Release passent (`TestResults/editor-presets-ui.json`) : enregistrement via formulaire avec taille réelle d’accueil, chargement de modèle, restauration d’un preset, styles conservés, disposition précédente, persistance après redémarrage, menu et sous-menu sombres dans les quatre thèmes, commande Afficher fonctionnelle. Captures inspectées `TestResults/editor-blocks-menu.png` et `editor-blocks-submenu.png` : fond sombre, textes clairs et sous-menu lisible ; liste défilante. Même suite de 192 contrôles réussie sur l’EXE autonome publié (`TestResults/editor-presets-package-ui.json`). Installateur isolé validé (`TestResults/editor-presets-installer.json`) : installation/mise à niveau, charge utile, exclusion base personnelle, démarrage/désinstallation et fichier externe préservé. Version 1.0.32 installée et relancée, EXE identique au paquet ; 358 poissons conservés avec mêmes identifiants (`TestResults/editor-presets-personal-install.json`). Disposition actuelle, tailles et préférences conservées (`TestResults/editor-presets-preferences-preserved.json`), sauvegarde privée `.tools/editor-presets-personal-before.db`. Aucun preset de test copié au profil utilisateur. Audit NuGet en ligne indisponible (NU1900), distinct de ces tests.


## 1.0.33 — Cartes colorées (02/12/2026)
Compilation Release et publication autonome réussies. 202 contrôles UI sur le paquet réussis (`TestResults/colored-cards-package-ui.json`), dont couleurs/bindings distincts des trois valeurs historiques, libellés séparés, espèces cyan, transparence des seuls fonds, modes, tailles, presets et redémarrage. Aperçu 300 × 390 inspecté (`TestResults/responsive-visual-cards.png`) : Min rose, Moyenne claire, Max vert, valeurs dorées, cartes structurées sans texte de journées. Installateur isolé validé (`TestResults/colored-cards-installer.json`). Installation personnelle 1.0.33 identique au paquet, relancée et 362 poissons conservés avec mêmes identifiants (`TestResults/colored-cards-personal-install.json`) ; presets enregistrés et disposition précédente identiques ; deux clés actives diffèrent lors de la comparaison après relance : overlay-custom-widgets-v1 et overlay-home-v4-3440x1392-custom. Aucun retour à l’ancienne disposition effectué pour ne pas écraser les ajustements présents. Autres réglages comparés inchangés. Rapport détaillé : `TestResults/colored-cards-preferences-preserved.json`, sauvegarde privée `.tools/colored-cards-personal-before.db`. Aucun changement de calcul, de prix ou de capture ; suite métier non répétée pour cette modification purement visuelle (dernière exécution 1.0.32 : 2 263 réussites).


## 1.0.34 — Navigation et changement d’écran
Cause identifiée : CheckDisplayProfile rechargeait HomeBounds du profil de destination lors d’un déplacement, ce qui remettait une ancienne taille et pouvait transformer un panneau en bannière. Le profil actif est maintenant transporté ; restauration des anciennes géométries conservée au démarrage. FitHome réduit proportionnellement si la fenêtre ne tient pas et limite la position à la zone de travail. Le changement de profil est traité avant le confinement natif. La géométrie d’accueil est également transportée lorsqu’une grande page est ouverte.

51 tests ciblés Overlay réussis (`TestResults/navigation-monitor-layout.trx`), dont quatre cas de taille/ratio et écrans plus petits. 244 contrôles UI Release réussis (`TestResults/navigation-monitor-ui.json`), sur deux moniteurs : formes panneau 320 × 430 et bannière 650 × 120, déplacement dans les deux sens, accueil ou Marché ouvert, géométrie contradictoire de destination injectée, blocs/styles/presets conservés, retour Inventaire → Accueil stable. Menu compact limité exactement aux quatre pages dans l’ordre demandé, style commun et page active ; capture `TestResults/navigation-menu.png` inspectée. Même suite de 244 contrôles réussie sur le paquet autonome final (`TestResults/navigation-monitor-package-ui.json`). Installateur isolé validé (`TestResults/navigation-monitor-installer.json`) : installation/mise à niveau, charge utile, exclusion de base personnelle, démarrage/désinstallation et fichier externe préservé. Version 1.0.34 installée et relancée, EXE identique au paquet ; 382 poissons conservés avec mêmes identifiants, intégralité des Settings identique avant relance (`TestResults/navigation-menu-personal-install.json`). Sauvegarde privée `.tools/navigation-menu-personal-before.db`. Aucun preset de test copié au profil utilisateur. Suite métier complète non répétée : 51 tests ciblés sur les composants Overlay, dernière suite complète 1.0.32 à 2 263 réussites. Les tests UI utilisent les deux moniteurs disponibles ; autres configurations/DPI et second PC non réputés validés.


### Reconstruction du setup de partage 1.0.34
Compilation Inno Setup normale réussie ; version et taille vérifiées, copie versionnée générée. Contrôle des entrées distribuées : assets limité aux quatre JSON publics attendus, absence de bases/captures/préférences personnelles dans la charge utile. Rapport et SHA-256 : TestResults/setup-share-1.0.34.json. Pas de nouveau test métier/UI/installation pour cette reconstruction sans changement de code ; résultats de la livraison 1.0.34 ci-dessus.


## Préparation GitHub Desktop — 03/12/2026

Modification limitée à .gitignore, .gitattributes et documentation ; code applicatif et version 1.0.34 conservés.

### Sauvegarde
Avant les modifications : copie complète du projet, .git inclus, et du profil utilisateur,
13 364 fichiers / 3 829 272 109 octets, empreintes SHA-256 vérifiées fichier par fichier.
La base personnelle a été sauvegardée avec SQLite Backup API et son intégrité vérifiée (ok).
Le manifeste et la copie sont hors dépôt, dans le dossier privé de travail de cette préparation.
Une copie sur le même disque ne protège pas contre une panne de ce disque.

### Compilation
scripts/build.ps1 exécuté : solution Release, SDK local .NET 10.0.404, succès,
zéro erreur et zéro avertissement. L'outil source séparé tools/FishaoCompanion.Bootstrap
a également été compilé en Release : zéro erreur et zéro avertissement, sans exécution.

### Tests
2 267 tests réussis, zéro échec, zéro ignoré. Commande équivalente à scripts/test.ps1,
après chargement de scripts/env.ps1, avec --no-build --no-restore après la compilation :
dotnet test tests/FishaoCompanion.Tests -c Release -m:1 --no-build --no-restore
--logger 'trx;LogFileName=github-preparation-20261203.trx' --results-directory TestResults.
Rapport nouveau : TestResults/github-preparation-20261203.trx ; anciens rapports conservés.
Les tests de stockage et de file de captures emploient des répertoires temporaires isolés.

### Confidentialité et Git
Audit initial : 152 fichiers candidats, aucun secret détecté par les motifs examinés
(clés privées, tokens GitHub/AWS/services, affectations de secrets et noms de fichiers sensibles).
842 blobs examinés parmi 1 116 objets Git : aucun motif de secret détecté.
274 arbres, aucun objet commit ; cinq références internes Codex conservées.
Aucun remote, aucun fichier indexé, HEAD master sans premier commit utilisateur.
La recherche n'est pas une garantie exhaustive. Les guides historiques contiennent
des chemins locaux et des métriques d'inventaire : relecture humaine avant commit.
Guide : docs/GITHUB_DESKTOP.md. Aucun git add, commit, push, init, changement de branche,
renormalisation, réécriture, activation LFS ou publication exécuté.

### Limites et données actives
FISHAO Companion et FishaoGame étaient ouverts dans la session Windows ; la base
personnelle a évolué pendant l'audit (tables métier et, au dernier contrôle, paramètres).
Les réglages étaient identiques au premier contrôle, puis ont aussi évolué pendant que
l'application restait ouverte. Aucun retour arrière ni remplacement de la base.
Le profil actif n'a été ouvert par cette préparation qu'en lecture seule ; les sauvegardes
SQLite écrivent exclusivement dans le dossier privé de travail hors projet.
Ne pas annoncer une identité figée de toutes les données d'une application en cours d'utilisation.
Pas de nouveau test UI, publication, installation, test sur PC vierge ou restauration réelle.
La restauration depuis NuGet sans cache et l'audit exhaustif des vulnérabilités ne sont pas prouvés
par la compilation réussie. Les livraisons existantes n'ont pas été reconstruites.



## Ventes manuelles chez John et vérifications proportionnées — 03/12/2026

Évolution des sources locales seulement ; version installée 1.0.34 conservée. Aucun installateur généré, aucune vente réelle exécutée, aucun commit/push/publication. Détails et limites : [docs/MANUAL_SALES.md](docs/MANUAL_SALES.md).

### Vérification 1 — règle durable de validation ciblée

AGENTS.md modifié : vue et parcours directement affectés, usages représentatifs des composants partagés, tests automatisés pertinents ; contrôles globaux seulement sur risque transversal expliqué et aucune répétition d’un contrôle réussi sans modification/raison concrète. L’ancienne obligation de test a été adaptée pour éviter une contradiction. scripts/test.ps1 accepte désormais -Filter et -LogFileName ; invocation filtrée exécutée ci-dessous. Aucun parcours UI complet lancé pour cette évolution.

### Vérification 2 — détection des ventes manuelles

Avant modification : sauvegarde SQLite en ligne de la base personnelle, ouverte en lecture seule, sous .tools/private-backups/john-sales-20261203-043251 ; PRAGMA integrity_check = ok. Données et paramètres SQLite inclus ; aucune modification du profil réel par les diagnostics.

Commandes finales réellement exécutées :
- scripts/build.ps1 : compilation solution Release réussie, zéro erreur, zéro avertissement.
- scripts/test.ps1 -Filter 'FullyQualifiedName~ManualSaleTests|FullyQualifiedName~StoreTests|FullyQualifiedName~InventorySyncTests' -LogFileName john-sales-final.trx : **86 tests réussis, zéro échec/ignoré**. Rapport TestResults/john-sales-final.trx. Message informatif VSTEST_ARTIFACTS_DIRECTORY absent émis par le SDK de tests ; aucune erreur de test.
- App via SDK local : --manual-sale-checks --report TestResults/john-sale-final.json --reference-sequence --ui --images <les trois références utilisateur> : succès ; **17 contrôles UI ciblés** sur profil neuf isolé .tools/john-sale-ui-*. Rapport et rendu TestResults/john-sale-final.json et john-sale-final.png ; rendu Inventaire inspecté visuellement, texte et commande de correction lisibles.

Tests automatisés : vente complète et partielle (quantité finale 2 ou 1), édition du champ, clic hors Sell, annulation/fermeture, chiffres invalides, absence de preuve/refus implicite, succès d’une autre espèce/variante, retour de focus simulé par invalidation, interruption/contexte/redémarrage, images répétées/double clic, ventes successives, stock insuffisant sans compensation, prix inconnu/dépassement du montant, sauvegarde récupérable, idempotence après réouverture et concurrence, correction avec identifiants conservés, refus de correction après resynchronisation, compatibilité des anciens JSON Sales. Détecteur de boutons : composante orange, décor rejeté, mauvaise ligne et boutons superposés refusés.

Essais sur images : image 1, lignes Blackfin Dartfish ×2 à 12 FB, Blue Striped Grunt ×7 à 6 FB et Clownfish ×1 à 14 FB lues ; image 2, champ final 2 et zone Ok lus ; image 3, message de vente réussie associé exactement à Blackfin Dartfish. Séquence simulée sur ces lectures : deux unités, 24 FB (prix unitaires confirmés par l’utilisateur). Le champ modifié à 1 est couvert par le moteur avec des entrées synthétiques, pas par une nouvelle image utilisateur ni une vente réelle.

Contrôles UI isolés : stock affiché après vente, montant unitaire multiplié par quantité finale, historique de prises conservé, doublon refusé, commande de correction dans Inventaire, confirmation intégrée au même overlay, annulation puis confirmation de cette correction, stock et total accueil restaurés, statistiques visibles actualisées avec montant inconnu puis après correction. Observateur natif installé/désinstallé et son invalidation testée sans envoyer d’entrée au jeu.

Limites : **aucune vente réelle observée avec cette évolution**. Les trois captures recadrées ne prouvent ni les coordonnées du client natif ni les timings physiques. Autres langues, DPI/résolutions, vente Shiny native et séquences très rapides restent non validés. Une preuve absente/ambiguë ou une perte de premier plan conserve le stock ; une resynchronisation peut être nécessaire. Les premiers essais OCR sur image entière étaient incertains : lecture finale corrigée par masques de contraste, boutons orange et recadrages numériques ; aucun stock personnel modifié durant ces essais. Pas de test global ni de réinstallation justifiés par ce périmètre.

Contrôle de confidentialité : aucun fichier suivi correspondant à une base/capture privée/profil navigateur/sauvegarde dans les motifs vérifiés ; rapports, images et profils des diagnostics sous TestResults/.tools, exclus de Git. Les trois images restent des références temporaires privées, non ajoutées aux sources. La vérification par chemins n’est pas un audit exhaustif de secrets.


## Essai réel des ventes — 03/12/2026, reprise en cours

L’utilisateur a autorisé le contrôle du PC pour un test. Préparation avec le skill computer-use, version locale sur copie SQLite privée .tools/john-sale-live-20261203-045622 (32 poissons, baseline.db conservée, integrity_check=ok). Le programme personnel installé n’a pas été remplacé ni son stock modifié par ce test. Fermeture automatique des captures désactivée sur la copie. Le premier lancement restreint ne voyait pas le processus externe ; relancement hors sandbox sur le bureau Windows normal, sans élévation de privilèges du jeu. Tous les clics Sell/Ok ont été effectués par l’utilisateur, aucune vente automatique envoyée.

Essai initial : vente réelle manuelle d’un Blue Striped Grunt, quantité 1 au prix 6 FB. Confirmation native vue ; solde 5 542 -> 5 548 FB. Aucun retrait dans le profil de test : essai échoué, pas de succès de détection annoncé. Essai Clownfish : clic final et quantité 1 lus, mais ligne refusée ; stock conservé. Nouvel essai Blue : clic à Y=243, composante détectée commençant à Y=244 ; sélection refusée, puis quantité devenue illisible sur l’image du clic final. Aucun Sale à ObservationId enregistré dans ces essais.

Défauts trouvés et corrigés :
- Le service ne demandait que en-US, absent du poste : il restait inactif alors que les diagnostics utilisaient le repli existant. Réutilisation de InventoryVisualReader.Engine ; démarrage natif maintenant prouvé par sale-ocr-ready Language=fr-FR.
- La boîte OCR du chiffre étroit 1 déborde son rectangle d’encre : validation du contexte entier Count <chiffres> fish à la place du rectangle trop strict. Lecture native de 1 réussie dans TestResults/john-sale-live-quantity-fixed.json. Ni substitution I/l -> 1 ni nom approché.
- Le bouton au survol devient jaune clair ; l’ancien masque pouvait perdre son bord supérieur ou la composante entière. Masque étendu aux jaunes observables, petite marge de contour proportionnelle (2 % de largeur) ; régression synthétique sur clic près du bord supérieur du bouton éclairci.

Diagnostics privés facultatifs manual-sale-diagnostics=false par défaut : événements de clic/focus, lectures structurées, mots OCR des images au clic et état de l’attente dans SyncLogs. Aucun pixel ni donnée d’autres applications persisté par cette option. Le test active cette clé uniquement sur la copie. --manual-sale-checks --live-frame permet une lecture native passive au premier plan ; aucune entrée émise.

Après les dernières corrections : scripts/build.ps1 réussi, zéro erreur/avertissement ; scripts/test.ps1 -Filter 'FullyQualifiedName~ManualSaleTests|FullyQualifiedName~StoreTests' -LogFileName john-sale-hover.trx : 84 tests réussis, zéro échec/ignoré. Le message informatif VSTEST_ARTIFACTS_DIRECTORY reste sans incidence. Aucune reprise de parcours global UI ; contrôles consacrés au lecteur, au service natif et aux données concernées.

État au présent ajout : nouveau contrôle manuel sans vente demandé (ouvrir le prix Blue, mettre 1, ne pas confirmer). Son résultat et l’enregistrement d’une vente réelle après toutes les corrections ne sont pas encore validés. Les sources locales ont évolué ; l’application personnelle installée reste en 1.0.34 et doit être resynchronisée avec le jeu pour les ventes manuelles effectuées pendant les essais, via sa fonction existante.


## Validation finale fonctionnelle — 1.0.35, 03/12/2026

Avant incrément de version : suite complète scripts/test.ps1 -LogFileName john-sale-full-validation.trx, **2 317 tests réussis**, zéro échec/ignoré (TestResults/john-sale-full-validation.trx). Suite complète justifiée une seule fois par le partage de WriteSale entre ventes manuelles, ventes aux prix wiki et nouveau suivi, ainsi que l’évolution compatible des JSON Sales. Aucun parcours UI global.

Régressions UI/images : **17 contrôles ciblés** et séquence des trois références réussis (TestResults/john-sale-regressions.json). **Huit essais avec Windows OCR fr-FR** sur images synthétiques neuves : 1 normal, 1 avec curseur, 7 avec curseur, 12, prix blancs 6/14, refus de -1 et I (TestResults/john-sale-numeric-fixed.json). Avant correction, ces mêmes essais reproduisaient 1 illisible et 7 lu 71 à cause du curseur : ajout de SaleNumericInk.RemoveCarets, limité aux composantes isolées très fines et hautes. Les chiffres, signes et composantes ambiguës restent inchangés ; trois échelles de masque couvertes par les tests métier.

**Essai manuel réel après toutes ces corrections réussi.** Blue Striped Grunt, quantité proposée 6 dans le jeu, remplacée par 1 par l’utilisateur, puis clic physique Ok. Le service a lu 1 sur l’image de ce clic et deux acquisitions successives de la confirmation native avec espèce/variante cohérentes. Une seule vente de 6 FB enregistrée, ObservationId=4236748d13304b52853790c611cf6f55. Solde du jeu 5 568 -> 5 574 FB. Accueil de test 336 -> 330 FB et Inventaire de test 32 -> 31 poissons, lot Blue 8 -> 7. Le stock local de test était resté à 8 Blue après les essais précédents non enregistrés ; ces essais ne sont pas artificiellement rattrapés. La validation porte sur le retrait exact de cette dernière unité et son montant, pas sur une synchronisation générale du stock.

Comparaison SQLite baseline.db / base de test : mêmes identifiants de captures ; tous les champs historiques préservés ; exactement un Held passé de true à false, espèce 86/Normal ; Attempts identiques ; ventes antérieures identiques et exactement une nouvelle Sale. Affichages natifs de test contrôlés à 330 FB et sept Blue. Maintien de la confirmation sans nouvel événement de vente : aucun doublon. Rapport privé TestResults/john-sale-live-validated.json. Aucun clic Sell/Ok généré par Codex.

Après ces validations, Directory.Build.props et CHANGELOG.md incrémentés ensemble de 1.0.34 à **1.0.35**, conformément à la demande utilisateur. Construction/paquet/installation à vérifier séparément ; aucune publication distante, aucun commit/push/tag. Limites : essai réel représentatif anglais sur le poste actuel, pas de validation exhaustive de toutes espèces, variantes Shiny, langues et DPI. Annulations/focus/quantités invalides/stock insuffisant/successions et récupération couverts par tests automatisés ; cette preuve native ne les transforme pas en essais physiques.


## Paquet, installation et relance 1.0.35 — 03/12/2026

Après la validation fonctionnelle puis incrément de version : scripts/build.ps1 réussi en 1.0.35, zéro erreur. Les avertissements NU1900 concernent exclusivement l’index d’audit NuGet inaccessible ; l’audit de vulnérabilités des dépendances n’est pas annoncé comme réussi. scripts/publish.ps1 a généré le paquet autonome Windows x64, FileVersion=1.0.35.0.

Paquet autonome réellement exécuté (Start-Process -Wait pour attendre correctement l’EXE graphique) : 17 contrôles UI ciblés, huit cas numériques OCR et séquence des trois références réussis ; TestResults/john-sale-package-135.json. Pas de nouvelle suite métier globale après un simple changement de numéro : les 2 317 tests déjà réussis portent sur le même code fonctionnel.

Installateurs normal et TestBuild compilés avec les scripts existants et Inno Setup 6.7.4. scripts/test-installer.ps1 -TestBuild exécuté sur le bureau Windows normal : installation, mise à niveau, empreintes EXE/ressources, absence de base personnelle, démarrage smoke, désinstallation, fichier utilisateur conservé et absence de raccourcis de test tous réussis (TestResults/installer-validation.json). L’invocation initiale dans le bac restreint avait été arrêtée par la garde d’installation existante ; une lecture hors bac a confirmé l’absence de l’identité de test. Aucune clé existante n’a été supprimée pour contourner cette garde.

Application personnelle fermée proprement, sauvegarde SQLite en ligne et integrity_check=ok sous .tools/private-backups/before-1.0.35-20261203-053709. Mise à niveau normale demandée après validations, code installateur=0 ; FileVersion=1.0.35.0 et SHA-256 de l’EXE installé identique à dist/FishaoCompanion.exe. Avant relance, **toutes les tables** identiques à cette sauvegarde (DatabaseMigrations, Fish, Areas, Gear, Prices, PriceCorrections, Sessions, Catches, Attempts, Sales, Settings, Alerts, Notifications, SyncLogs) ; TestResults/john-sale-upgrade-preservation.json.

Après relance : une seule fenêtre Companion personnelle constatée et accueil inspecté. Catches, Attempts, Sessions, Sales, Alerts et Notifications identiques ; **33 réglages d’apparence** overlay/presets identiques, diagnostics privés désactivés et aucune vente rétroactive déclenchée par l’ancienne confirmation encore affichée. Stock personnel conservé à 32 ; TestResults/john-sale-relaunch-preservation.json. Les quatre unités réellement vendues dans le jeu pendant les essais (trois Blue, un Clownfish) ne sont pas artificiellement imputées à la base personnelle ; sa synchronisation avec le jeu reste à faire via la fonction existante.

Livraison locale : dist/FishaoCompanion-Setup-1.0.35-Windows-x64.exe (copie versionnée de l’installateur normal), générique et ZIP conservés ; ancien setup versionné 1.0.34 préservé. Aucun commit, push, tag ni publication distante. Les rapports, masques synthétiques, profils et sauvegardes restent dans TestResults/.tools, exclus de Git. Les limites natives restent celles du poste/client anglais validé ; les cas d’annulation, quantité invalide, interruption, variantes et récupération sont distingués des observations physiques.


## 1.0.36 — vente depuis Inventaire ouvert, 03/12/2026

Sauvegarde SQLite cohérente integrity_check=ok avant modification sous .tools/private-backups/inventory-sale-bug-20261203-055052. Signalement : vente manquée avec Inventaire ouvert. Workspace.Reload levait déjà CurrentSession et la liste s’actualisait ; le premier appui réactivant le jeu était rejeté par IsForegroundGame avant réception du premier plan.

Correctif ciblé : ManualSaleInputGate (Core) conserve uniquement les métadonnées du geste activant, puis autorise une image fraîche au relâchement si jeu au premier plan, fenêtre sous le point, dimensions/DPI et position cohérents. Pas d’image hors premier plan ni reprise d’une ancienne vente. Jeu déjà actif : capture à l’appui, aucun doublon au relâchement. WinEvent suit les fenêtres des événements et déduplique la même transition déjà observée dans le callback souris ; une vraie perte de focus intermédiaire annule toujours.

Compilation scripts/build.ps1 réussie ; NU1900 lié à l’index d’audit NuGet inaccessible, aucun audit de sécurité annoncé. scripts/test.ps1 -Filter 'FullyQualifiedName~ManualSale' -LogFileName inventory-sale-focus.trx : **61 tests réussis**, zéro échec/ignoré. Onze nouveaux tests de geste/focus couvrent activation, jeu déjà actif, notification tardive du même focus, perte/retour, géométrie/DPI, glissement, clic sur overlay, entrée injectée et annulation. Aucun besoin de parcours global : transaction et OCR inchangés.

**20 contrôles UI ciblés** réussis, TestResults/inventory-sale-focus-ui.json. Le chemin ApplyObservedManualSale est partagé avec le callback réel ; une surface factice de test rend l’overlay inactif sans décharger/masquer la liste. Une vente provenant d’un thread de fond rafraîchit l’inventaire avant toute réactivation. Garde de contexte fausse : aucun enregistrement. Surface factice fermée après le contrôle ; aucune nouvelle fenêtre produit.

**Essai manuel réel réussi sur copie privée**, .tools/inventory-sale-live-20261203-055714. L’utilisateur clique Mon inventaire puis directement le prix Sardinella, sans clic intermédiaire. Trace initiale Flags=0, Foreground=false, puis image fraîche de liste lisant stock 10/prix 4 ; attente créée, quantité finale 1 lue au clic Ok et deux confirmations natives successives. Une Sale de 4 FB, ObservationId=ce8bedbd1aac45cea81440a61686ed01, un seul Held modifié (espèce 83/Normal). Stock 15 -> 14 et lot Sardinella 10 -> 9 ; total 169 -> 165 FB. Lecture UI sans réactiver l’overlay confirme Mon inventaire toujours affiché et quantité 9. Identifiants/champs de captures, tentatives et ventes antérieures préservés. Rapport privé TestResults/inventory-sale-live-validated.json. Aucun clic Sell/Ok généré.

Version incrémentée en 1.0.36 après cette validation. Les 2 317 tests globaux de 1.0.35 ne sont pas réannoncés comme exécutés pour ce correctif local ; filtre et parcours directement affectés uniquement. Préparation du paquet/installation à vérifier séparément.


## Livraison du correctif 1.0.36 — 03/12/2026

Reprise de la préparation après interruption : version des sources 1.0.36 conservée et paquet autonome reconstruit par scripts/publish.ps1 avec succès, FileVersion=1.0.36.0. NU1900 reste lié à l’index d’audit NuGet inaccessible ; aucun audit de vulnérabilités réussi annoncé. Le résultat fonctionnel déjà prouvé (61 tests ciblés, 20 contrôles UI et essai réel Sardinella ×1 avec Inventaire ouvert) n’a pas été répété sans modification.

Contrôle de l’artefact final : **20 contrôles UI ciblés sur le paquet autonome réussis**, TestResults/inventory-sale-package-136.json. Ce contrôle inclut l’inventaire visible/inactif et le chemin du service depuis un thread de fond, garde de contexte perdue, annulation/correction intégrée et totaux. Pas de parcours global UI ni de nouvelle suite métier globale.

Installateurs normal et TestBuild générés. scripts/test-installer.ps1 -TestBuild exécuté sur le bureau Windows normal : installation, mise à niveau, payload, exclusion des bases personnelles, démarrage smoke, désinstallation, fichier utilisateur conservé et absence de raccourcis de test tous réussis (TestResults/installer-validation.json, racine privée installer-test-da766275327b453eb2c111ba544299af).

Avant mise à jour personnelle : fermeture propre, sauvegarde SQLite en ligne et integrity_check=ok sous .tools/private-backups/before-1.0.36-20261203-162705. L’état courant à cet instant était un stock personnel de **0**, distinct des stocks plus anciens des essais ; il a été conservé, aucun ancien profil n’a été restauré. Mise à niveau normale réussie, EXE installé 1.0.36.0 identique par SHA-256 à dist/FishaoCompanion.exe.

Avant relance, toutes les tables sont identiques à cette dernière sauvegarde (TestResults/inventory-sale-upgrade-preservation.json). Après relance, Catches, Attempts, Sessions, Sales, Alerts et Notifications identiques et **33 réglages d’apparence préservés**, stock 0 conservé ; une seule fenêtre personnelle Companion constatée et accueil inspecté. Preuve : TestResults/inventory-sale-relaunch-preservation.json. Les ventes faites depuis les premières sauvegardes n’ont pas été annulées ; aucune base de test n’a remplacé le profil personnel.

Installateur local versionné : dist/FishaoCompanion-Setup-1.0.36-Windows-x64.exe ; versions antérieures 1.0.34 et 1.0.35 conservées. Aucun commit, push, tag ni publication distante. Limites : essai réel représentatif sur le poste/client anglais actuel ; les changements de contexte, entrées injectées, glissements, géométries/DPI et pertes/retours de focus sont couverts par tests automatisés, sans prétendre à une validation physique exhaustive de chaque configuration.


## Calendrier / fermeture / Auto-QTE — vérifications ciblées du 03/12/2026

Sources locales modifiées ; version installée 1.0.36 inchangée. Aucun installateur, commit, push ni publication. État de travail antérieur (ventes manuelles et documentation) conservé.

### Sauvegarde et périmètre
Sauvegarde SQLite cohérente en lecture seule sous .tools/private-backups/before-capture-qte-20261203-164120 : integrity_check = ok, comptages identiques sur les 14 tables. File capture-pending copiée. À cet instant, aucun fichier .fcp final dans la copie ; fichiers temporaires préexistants conservés, sans tentative de réparation. Choix personnel catch-auto-close explicitement true observé et non modifié. Pas de restauration ni écriture de profil personnel par ces tests. Aucun fichier personnel/base/capture trouvé parmi les chemins suivis contrôlés ; .tools et TestResults ignorés.

### Calendrier de l’Avent et véritables captures
- Image utilisateur 2102×1015 : ResultPanelVisual.IsCaptureResult = false ; OCR Windows local : plusieurs indices calendrier/cadeaux/jour détectés, exclusion sémantique = true. Le calendrier n’est pas reconnu comme QTE non plus.
- Tests automatisés : bande d’eau continue exigée, cases bleues isolées refusées ; garde indépendante des couleurs du portrait. Preuves textuelles multiples, un mot isolé non suffisant. Quarantaine d’un faux panneau : mêmes octets conservés, autre observation inchangée.
- Anciennes images : contrôle avant mémoire visuelle, demande de confirmation ou enregistrement. Panneau inconnu conservé sans créer de prise. La confirmation d’une fiche véritable à identité incertaine est conservée dans le chemin existant ; tests de mémoire et 45 tests RecognitionTests réussis (titres incertains, tailles facultatives, identité/variante, déduplication et reprise). Validation des captures positives sur cas synthétiques et régressions existantes ; aucune nouvelle fiche réelle enregistrée par la version modifiée pendant ces tests.

### Fermeture décochée par défaut
- Vérifications WPF sur profils isolés : nouveau profil = case false et autoCloseCatch false ; true/false explicites conservés après reconstruction ; null = false. Ouverture/réouverture de la grande page sans changement du choix. Auto-QTE et bouton d’arrêt préservent la fermeture true.
- Les défauts du code étaient déjà false ; aucune migration ne force une désactivation d’un choix true explicite. Case XAML sans valeur true, booléen chargé depuis la même clé que le comportement.

### Auto-QTE : mécanique, simulation et images
- Mécanique vérifiée avant implémentation par inspection en lecture seule du bytecode du client installé, SHA-256 8D36A4A8E5214B6E6349DE68EB649962C4F752643A2CBF09616E358D418EB5A6. Références de méthodes/branches dans docs/CAPTURE_QTE.md. Gauche/A soustrait, droite/D ajoute ; progression centrale et dérive du poisson établies. Aucun code propriétaire ou sprite ajouté aux sources livrables.
- Émetteur simulé : option inactive sans entrée, deux images requises, directions selon la mécanique, anticipation, relâchement avant inversion, disparition, focus, incertitude/NaN, image périmée, déplacement, arrêt explicite et erreur après key-down. Routage simulé : relâchement uniquement vers le jeu d’origine, refus d’un handle remplacé et des nouveaux appuis hors premier plan.
- Image QTE utilisateur 219×121 : détecté à x=14/y=40, largeur de jauge 187, indicateur normalisé 0,446524. Déplacements et échelles 75/100/125/150/200 % réussis sur cette image ; jauge privée des commandes/progression refusée. Image composée dans un cadre 3440×1392 : QTE localisé à x=2314/y=1040, analyse mesurée 8,20 ms sur cet essai. Ce temps ne mesure ni acquisition Windows ni latence effective du jeu.
- Interface : case décochée par défaut et persistance, bouton d’arrêt et callback du raccourci désactivent et enregistrent false. Vue Paramètres rendue et inspectée ; contenu lisible. Fenêtres de test créées avec startServices=false, aucune entrée réelle envoyée. Raccourci enregistré nativement ; frappe physique non simulée. Bac à sable : enregistrement refusé, option correctement rendue indisponible ; contrôles repris hors bac à sable sur profil isolé, sans toucher au jeu.
- Preuve : TestResults/capture-qte-ui.json, Success=true, 32 contrôles ; rendu capture-qte-ui.png. RealGameInputSent=false.
- Limite : WM_KEYDOWN/WM_KEYUP adressés exclusivement au jeu, acceptation réelle par le client AIR et réussite d’une phase encore non validées. Demande d’accord d’essai directionnel sur lancer manuel en attente à ce stade. Aucune entrée directionnelle réelle ni lancer automatique exécuté.

### Commandes et résultats
- scripts/build.ps1 : réussite, 0 erreur, aucun avertissement C# ; 7 avertissements NU1900 (service d’audit NuGet inaccessible). Audit de vulnérabilités non validé.
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte|FullyQualifiedName~CapturePanelEvidence|FullyQualifiedName~CatchPopupAppearance|FullyQualifiedName~CatchCaptureInbox|FullyQualifiedName~CalibratedCatchClosing|FullyQualifiedName~CatchVisualMemory|FullyQualifiedName~StoreTests' -LogFileName capture-qte-targeted.trx : 92/92 réussis.
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishaoCompanion.Tests.RecognitionTests' -LogFileName capture-recognition-regression.trx : 45/45 réussis. Total ciblé 137 tests, aucune suite globale.
- Diagnostic WPF --capture-qte-checks --report TestResults/capture-qte-ui.json --images <deux images utilisateur> : 32/32 contrôles réussis, hors bac à sable pour le raccourci natif. Aucun parcours UI global.
- git diff --check : aucune erreur d’espacement ; avertissements de normalisation LF/CRLF préexistants.

Essais intermédiaires conservés comme limites : une assertion attendait un simple relâchement au centre malgré la vitesse simulée élevée ; elle a été corrigée pour vérifier aussi le freinage opposé et son relâchement. Le premier détecteur QTE était trop strict sur le bord sombre de la jauge : corrigé, puis images réessayées. Une compilation intermédiaire a croisé l’édition de nouveaux tests avant reconstruction du Core ; compilation finale réussie après synchronisation. Les premiers échecs UI étaient dus à RegisterHotKey indisponible dans le bac à sable, pas à une activation forcée ; option restée désactivée.


## QTE : difficulté variable et essai réel autorisé — 03/12/2026

### Adaptation à la difficulté
Précision utilisateur : résistance variable avec la taille/rareté, zone verte plus étroite sur les poissons difficiles ; les directions doivent pouvoir être maintenues. FishingQteVisual mesure désormais les bornes vertes plutôt que d’exiger des transitions jaunes à 20/80 % fixes. FishingQteController vise le milieu mesuré et adapte sa zone neutre/anticipation à la largeur verte ; maintien tant que la correction reste nécessaire. Aucune hypothèse de rareté ou de taille n’est inventée depuis la jauge.

### Vérifications simulées et sur images
- scripts/build.ps1 : réussite, 0 erreur, aucun avertissement C# ; NU1900 inchangé (audit NuGet inaccessible).
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte' -LogFileName qte-adaptive.trx : 18/18 tests réussis, dont rétrécissement de la zone neutre et maintien sans répétitions de key-down ; cas de focus/incertitude/arrêt/routage précédents inclus.
- --capture-qte-checks sur la nouvelle image utilisateur et un profil isolé : 35/35 contrôles réussis, TestResults/qte-adaptive-images.json. Une version en mémoire comprime le gradient vert en conservant les vraies pointes bleues/commandes : détection conservée, rétrécissement mesuré et position du curseur conservée. Ce cas est synthétique, pas une capture de poisson rare réellement observée.
- Image utilisateur : zone verte mesurée environ 33,2 % de la jauge. Déplacements/échelles et paramètres isolés contrôlés, aucune nouvelle entrée au jeu dans ces contrôles statiques.

### Essai réel des directions
Autorisation explicite reçue de l’utilisateur après la proposition d’un essai directionnel sur lancer manuel. Sauvegarde cohérente fraîche .tools/private-backups/before-qte-live-20261203-170719 : SQLite integrity_check ok, comptages identiques entre source et copie, file privée copiée. Le diagnostic utilise un profil neuf, les services de captures/stock/prix ne sont pas démarrés.

Essai --qte-live-check, TestResults/qte-live-1.json et qte-live-summary.json :
- QTE réellement détecté, 42 lectures sur 3 172 ms ; toutes les positions observées dans les bornes vertes mesurées.
- Positions 43,8–58,0 % de la jauge ; zone verte de largeur 33,2 % sur ce cas.
- Quatre commandes key-down et quatre key-up, toutes adressées au même handle du jeu 460186 ; maintiens 62, 125, 563 et 78 ms. Aucun maintien restant dans le journal après arrêt, aucune erreur rapportée. Âge des images au traitement : maximum 31 ms.
- Fin du signal QTE puis vraie fiche de capture observée par CaptureResultRegion/ResultPanelVisual avant sa fermeture. La vue du jeu observée ensuite montre la prise mise à jour par l’ancienne instance installée.
- Aucun lancer, clic de résultat ou autre action de jeu généré par le diagnostic. Aucun nouvel enregistrement de capture par le diagnostic ; l’ancienne instance personnelle reste libre d’enregistrer normalement les prises réelles.
- Diagnostic arrêté et processus terminé. Pas de modification du réglage Auto-QTE du profil personnel, pas d’installation/commit/push/publication.

Ce résultat valide un premier QTE réel avec directions maintenues et capture aboutie. Aucun poisson rare/gros à zone très étroite n’a été identifié comme cas de test. L’arrêt par focus/incertitude et le raccourci ont leurs preuves simulées/UI précédentes ; cet essai réel n’a pas provoqué volontairement une perte de focus ni une frappe physique d’arrêt pendant un maintien. Aucune fiabilité universelle ou réussite garantie sur les QTE difficiles annoncée.


## Livraison 1.0.37 et mise à jour personnelle — 03/12/2026

### Compilation et tests ciblés
scripts/build.ps1 : réussite, 0 erreur, aucun avertissement C# ; NU1900 lié au service d’audit NuGet inaccessible, audit non validé. scripts/test.ps1 avec filtre FishingQte/QteTrials/CapturePanelEvidence/CatchPopupAppearance/CatchCaptureInbox/CalibratedCatchClosing/CatchVisualMemory/StoreTests/RecognitionTests : 169/169 réussis (TestResults/qte-137-release.trx). Le premier essai de l’exclusion « escaped » a révélé que Search.Normalize retire les espaces : comparaison corrigée avant réussite finale ; aucun échec ignoré.

### Images et interface du paquet autonome
37 contrôles réussis, TestResults/qte-137-package-ui.json, RealGameInputSent=false. Nouvelle image utilisateur THE FISH ESCAPED : titre, corps de fuite et contexte canne/ligne reconnus par OCR Windows local ; échec confirmé, aucun résultat de capture ni clic Go to shop/Upgrade line. Jauges synthétiques à environ 4 %, positions extrêmes, échelles et déplacement, panneaux doubles/incomplets, défauts et persistance des options couverts. Les vérifications UI restent limitées aux paramètres concernés.

### Série réelle et objectif de 80 %
Première période de dix minutes : 17 QTE, 16 victoires confirmées + 1 inconnue. Complément de trois QTE : 3 victoires, sans exclusion des 17 premiers résultats ni changement des réglages de pilotage. Bilan : 19/20 = 95 % conservateur ; borne inférieure Wilson bilatérale à 95 % ≈76,4 %. Objectif observé de 80 % dépassé dans ces conditions, pas de garantie générale de 80 %. La nouvelle image d’échec n’a pas été rattachée rétroactivement à l’issue inconnue sans association certaine ; celle-ci reste déjà une non-victoire dans le calcul.
1 784 lectures, largeurs vertes 25,4–33,3 %, 218 appuis et 218 relâchements appariés, maintien maximum 1 922 ms, âge d’image maximum 63 ms. Tous les QTE détectés restent dans le dénominateur. Pas d’automatisation des lancers. Preuves privées : qte-series-20.json, qte-series-completion-3.json, qte-137-winrate.json.

### Arrêt et destinataire des commandes
Perte réelle de premier plan vérifiée dans qte-focus-external-2.json : relâchement du jeu d’origine, aucun appui à l’application nouvellement active ; 14 lectures hors premier plan sans reprise d’entrée. Appui gauche et relâchement appariés à 94 ms sur cet essai. Les premiers contrôles de bascule étaient trop tardifs ou refusés par Windows : non comptés comme preuve de perte de focus. La frappe physique de Ctrl+Alt+F9 a été empêchée par la détection d’entrée utilisateur de l’outil ; pas de validation physique annoncée. Enregistrement natif du raccourci et callback/bouton d’arrêt vérifiés en UI, relâchement réel par arrêt du même chemin vérifié.
Cas de seconde fenêtre : nouveaux appuis refusés en sélection ambiguë, key-up encore acheminable au jeu d’origine identifié ; régression simulée réussie. Le renforcement ne change pas les réglages de pilotage mesurés dans la série.

### Installateur et confidentialité
scripts/publish.ps1 puis build-installer.ps1, dont -TestBuild : réussite. scripts/test-installer.ps1 -TestBuild : installation, mise à niveau, fichiers conformes, démarrage de contrôle, absence de base personnelle, désinstallation et conservation du fichier utilisateur de test réussis (installer-validation.json). Setup normal 1.0.37 produit et conservé sous son nom versionné. Aucune base/capture/sauvegarde privée ajoutée aux fichiers suivis ; .tools et TestResults ignorés. Aucun commit, push ni publication distante.

### Installation personnelle demandée
L’ancienne application a été fermée proprement. Sauvegarde fraîche sous .tools/private-backups/before-install-1.0.37-20261203-174528 : SQLite integrity_check ok, empreintes et comptages des 14 tables identiques source/copie ; file capture-pending copiée. 141 poissons Held et 64 réglages au point de sauvegarde. Aucun état de test ou ancien profil restauré.
Installation silencieuse normale réussie, EXE installé 1.0.37.0 identique par SHA-256 à dist/FishaoCompanion.exe. Vérification avant relance : les 14 tables complètes et les 64 réglages sont strictement identiques à la sauvegarde. Après relance : seules les Settings changent ; uniquement la nouvelle clé fishing-auto-qte passée à true via la case réelle de la page Paramètres, pour l’essai demandé. Données métier et clé catch-auto-close conservées. Retour à l’accueil : présentation personnelle et valeurs observées conservées. Aucun lancer déclenché.
Preuves : qte-137-install-baseline.json, qte-137-install-data-check.json, qte-137-personal-install.log. Les nouveaux profils conservent le défaut Auto-QTE=false ; l’activation concerne uniquement le profil personnel demandé.


## Auto-QTE et entrées manuelles — 1.0.38 livrée le 03/12/2026

### Cause et correction
Le contrôleur conservait Held sans réémettre une direction inchangée. Un key-up manuel reçu par AIR pouvait remettre ce slot à false ; le contrôleur croyait encore le maintenir. WindowQteArrowEmitter.Synchronize rétablit l’état directionnel à chaque lecture fraîche/stable : A/D et sens opposé relâchés, flèche choisie réaffirmée, ou neutralisation au centre. Les autres touches/clics ne sont ni bloqués ni rejoués, le clavier global Windows n’est pas modifié.
Les événements de premier plan redondants sur le jeu sont ignorés. Une perte de contexte pendant l’envoi lève QteContextChangedException, traitée comme suspension récupérable sans décocher le choix ; nouveaux appuis revérifiés immédiatement avant envoi. Une erreur réelle de transport conserve son arrêt avec message. Les boutons appuyés/survolés restent reconnus par plusieurs échantillons de surface.
Les relâchements décidés par le pilotage au centre ne sont pas supprimés. Hors jeu/QTE lisible, aucune resynchronisation nouvelle ; arrêts volontaires par case/bouton/Ctrl+Alt+F9 conservés.

### Vérifications ciblées
- scripts/build.ps1 : réussite, 0 erreur, aucun avertissement C# ; NU1900 lié à l’audit NuGet indisponible demeure.
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte' -LogFileName qte-input-continuity.trx : 40/40 réussis. Reproduction simulée : key-up manuel effaçant la direction du client, appui opposé, état neutre, reprise après course de premier plan, boutons appuyés/survolés et cas de sécurité existants.
- Assertions supplémentaires absence de resynchronisation hors phase/option inactive : 22/22 tests du contrôleur réussis, qte-input-continuity-controller.trx ; inclus dans les mêmes 40 cas, pas 62 tests distincts.
- Paquet autonome --capture-qte-checks --images-only sur les trois images utilisateur : 17/17 contrôles réussis, qte-138-images.json, RealGameInputSent=false. QTE et ses échelles reconnus ; calendrier/échec non assimilés à une capture.
- scripts/publish.ps1, build-installer.ps1 -TestBuild et build-installer.ps1 : réussite. test-installer.ps1 -TestBuild : installation, mise à niveau, fichiers, absence de données personnelles, démarrage de contrôle, désinstallation et fichier utilisateur de test préservé, tous réussis (installer-validation.json).
- Aucun nouveau benchmark réel sous entrées physiques réalisé pour ce correctif. Le 19/20 de 1.0.37 reste historique ; aucun nouveau taux de victoire annoncé. Aucun parcours UI global ou lancer réel déclenché.

### Installation personnelle
L’ancienne application a été fermée proprement. Sauvegarde fraîche .tools/private-backups/before-install-1.0.38-20261203-180509 : integrity_check ok, empreintes/comptages des 14 tables identiques, file privée copiée, 146 poissons Held et 65 réglages conservés. Une sauvegarde de précaution avant le développement avait également été vérifiée.
Installateur personnel exécuté avec succès, EXE installé 1.0.38.0 identique par SHA-256 au paquet validé. Avant relance : les 14 tables et 65 préférences sont identiques à la sauvegarde. Après relance : toutes ces empreintes sont encore identiques, Auto-QTE=true et fermeture indépendante conservée ; overlay personnel inspecté, valeurs et présentation préservées. Preuves privées : qte-138-install-baseline.json, qte-138-install-data-check.json, qte-138-personal-install.log. Aucun ancien profil restauré, commit, push ni publication distante.

## Auto-QTE : réactivité et stabilité — 04/12/2026, évolution locale non installée

### Diagnostic et changements

Lire docs/QTE_RELIABILITY.md pour la mécanique, les hypothèses, les résultats défavorables et les composants concernés. Les anciens journaux donnent une cadence médiane de 62–63 ms et une tentative non confirmée avec jusqu’à 2,41 jauges/seconde ; ils ne contiennent pas les images permettant d’attribuer tous les échecs à la perception. Physique du client vérifiée par lecture locale du fichier : pas de 35 ms, impulsion directe et amortissement de la dérive. Aucun code ni ressource propriétaire livré.

Capture synchrone sur surface GDI réutilisée, recherche complète puis région comprenant les repères du panneau. Origine paire pour conserver la phase du balayage ; timestamps d’acquisition précis et étapes séparées ; aucune file d’images ni OCR active. Thread d’acquisition dédié et minuteur haute résolution, budget total de 16 ms. Premier essai de redécouverte rapide après perte de région, puis cadence inactive de 100 ms si l’incertitude persiste. Prédiction tenant compte de la dérive et des commandes déjà émises ; arrêts et resynchronisation manuelle conservés.

### Compilation

scripts/build.ps1 exécuté après les dernières modifications de code : réussite, 0 erreur, aucun avertissement C#. Sept occurrences de NU1900 : index d’audit NuGet inaccessible ; l’audit de vulnérabilités n’est pas validé. Aucun publish, paquet ou installateur exécuté pour cette évolution.

### Tests ciblés

scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte|FullyQualifiedName~QteClosedLoop|FullyQualifiedName~QteTrials|FullyQualifiedName~QteDecisionReplay' -LogFileName qte-predictive-final.trx : **68/68 réussis**, aucun ignoré. Le succès de la suite n’est pas le taux de réussite des QTE simulés.

Sécurité : aucune entrée option inactive/hors phase, perte de premier plan, image absente/périmée, déplacement de géométrie, changement de cible, reprise après deux lectures fraîches, réinitialisation entre poissons, priorité des arrêts, échéance ne générant que des relâchements, relâchement refusé restant à réessayer. Régressions de saisie manuelle 1.0.38 conservées.

Le test spécifique d’invariance ROI a d’abord échoué pour deux décalages : X/Y/largeur alternaient d’un pixel et inventaient du mouvement. qte-region-phase-before.trx conserve ces deux échecs du prototype. Correction des origines de découpage ; vingt lectures successives exactement identiques à la lecture complète pour chaque cas. Tous inclus dans les 68 tests finaux.

### Rejeux de perception et de décisions

96 images générées : quatre échelles, trois largeurs vertes, huit positions/déplacements ; absence d’indicateur rejetée. TestResults/qte-region-replay-final.json : analyse pleine image médiane **2,201 ms**, P95 7,0882 ms ; ROI médiane **0,0985 ms**, P95 0,3385 ms. Captures/transport exclus de ce microbenchmark. La comparaison antérieure 3,82/0,15 ms reste un résultat intermédiaire, pas la dernière mesure.

TestResults/qte-decision-replay.json : exactement les mêmes 40 lectures à l’ancien et au nouveau contrôleur avec émetteurs factices ; inversions rapides, limites/zone étroite, images manquées, délais variables et successions de QTE. Ce rejeu vérifie la perception/les décisions ; il ne prouve pas une victoire interactive.

### Simulation interactive comparative

5 600 essais sur sept scénarios, deux cadences et deux pilotes, perturbations communes indexées par le temps. Graines 1–40 de mise au point, 41–120 de première validation, 121–200 réservées à la comparaison finale après alignement de la politique de redécouverte sur l’hôte. Modèle de progression/dérive simplifié, pas de rendu réel ou de transport Windows ; cible chromatique assimilée à la zone physique, difficultés déclarées sans relation inventée avec la rareté. Limite artificielle de 30 secondes. Tous les échecs restent dans les résultats.

Dernière cohorte, **560 essais par combinaison** :

| Mesure | Ancien/62 ms | Nouveau/62 ms | Ancien/16 ms | Nouveau/16 ms |
|---|---:|---:|---:|---:|
| Réussites simulées | 174 (31,1 %) | 167 (29,8 %) | 207 (37,0 %) | 213 (38,0 %) |
| Temps en zone, pondéré par durée | 68,95 % | 69,61 % | 69,33 % | 69,86 % |
| Sorties/minute simulée | 29,47 | 26,90 | 30,94 | 30,84 |
| Récupérations/minute simulée | 23,93 | 20,13 | 26,93 | 26,62 |
| Inversions/minute simulée | 62,84 | 48,23 | 110,69 | 61,33 |
| Plus longue excursion | 3 500 ms | 3 605 ms | 4 270 ms | 3 955 ms |

Gain limité du pilote à cadence identique rapide, baisse des inversions par rapport à la seule accélération de l’ancien pilote ; régression à cadence lente explicitement conservée. L’ensemble ne réussit pas tous les QTE du modèle. Zone étroite : **0/80** dans les deux combinaisons extrêmes. Nouveau/16 ms : 347 échecs, dont 315 épuisements, 27 délais artificiels et 5 limites. Aucun de ces taux synthétiques n’est un taux réel ou une preuve de l’objectif utilisateur.

TestResults/qte-closed-loop-final.json conserve tous les essais. tools/analyze-qte-results.py produit qte-closed-loop-final-analysis.json : 1 479 échecs analysés individuellement sur les quatre bras de la dernière cohorte, faits et 24 derniers pas conservés. Une grande dérive ou une image manquée ne prouve pas à elle seule une impossibilité de récupération. Variantes intermédiaires défavorables, modèle initial à 20 ms corrigé et mesures antérieures conservés dans les rapports privés ; aucune installation de ces variantes.

### Capture et cadence natives, commandes factices

Diagnostic App --qte-pipeline-checks --report TestResults/qte-native-pipeline-final.json : **réussi** sur la compilation finale. Fenêtre de test synthétique seulement, quatre échelles, 40 lectures variables puis 40 acquisitions en boucle. Émetteur factice : RealGameInputSent=false, NativeTransportMeasured=false. Aucune fenêtre du jeu activée ou entrée de jeu générée par ces contrôles. Premier lancement arrêté faute de premier plan ; reprises avec la seule fenêtre de test activée réussies, sans masquer le premier rapport.

| Étape médiane | Découverte complète (4 lectures) | ROI (36 lectures) |
|---|---:|---:|
| Capture | 1,7642 ms | 0,3348 ms |
| Analyse | 0,5538 ms | 0,1343 ms |
| Décision/émetteur factice | 0,0024 ms | 0,0064 ms |
| Âge acquisition → décision factice | 2,2314 ms | 0,4684 ms |

Boucle de 40 acquisitions : intervalle médian **16,3691 ms**, maximum 16,5451 ms ; âge médian **0,6265 ms**, maximum 7,9725 ms. Capture 0,3671 ms, analyse 0,2127 ms et décision factice 0,0049 ms en médiane. Minuteur haute résolution disponible. Interruption d’une attente en cours mesurée à **0,3015 ms après la demande d’annulation** ; ce n’est pas une mesure de relâchement consommé par le jeu ni du raccourci réel. Aucun service de jeu ni base personnelle utilisé par ce diagnostic.

### Données, périmètre et validation restante

Sauvegarde fraîche avant modification significative : .tools/private-backups/before-qte-predictive-20261204-023622 ; SQLite Backup API, integrity_check ok, 14 tables comptées, file privée copiée et sources concernées préservées. Les vérifications n’écrivent pas dans le profil personnel. Les fonctions de capture/inventaire/vente, données, préférences et application installée 1.0.38 sont conservées ; les fichiers déjà modifiés avant cette tâche n’ont pas été réinitialisés.

Aucun parcours UI global, lancer de pêche, clic de vente/équipement, test interactif en jeu, installation, commit, push ou publication réalisé. Nouveau transport clavier, délai de présentation du client et réussite interactive encore à mesurer après accord explicite, sur lancers manuels et diagnostic isolé. Le 19/20 de 1.0.37 reste historique. L’objectif de réussir tous les QTE demeure ouvert ; aucune garantie de réussite ni de 80 % universels annoncée.


## Livraison personnelle 1.0.39 — 04/12/2026

### Autorisation et périmètre
L’utilisateur a autorisé les vérifications et l’installation locale sans nouvelle demande de confirmation ; instruction ajoutée à AGENTS.md. Les lancers, ventes et équipements restent manuels. Les résultats de simulation précédents ne sont pas un taux réel et leurs échecs sont conservés.

### Vérifications du paquet final
- scripts/publish.ps1 : paquet autonome 1.0.39.0 créé. Copie explicite de CAPTURE_QTE.md et QTE_RELIABILITY.md ajoutée à la préparation des documents ; nouveau document inclus dans l’installateur. Aucun changement de contrôleur depuis les 68 tests précédents, seule la version de livraison évolue.
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte|FullyQualifiedName~QteClosedLoop|FullyQualifiedName~QteTrials|FullyQualifiedName~QteDecisionReplay' -LogFileName qte-139-final.trx : 68/68 réussis, aucun ignoré, 5 600 essais de modèle dans le test comparatif. NU1900 : audit NuGet toujours indisponible, pas présenté comme validé.
- Paquet autonome --capture-qte-checks --images-only sur les trois références utilisateur : 17/17 contrôles réussis, qte-139-images.json, aucune entrée de jeu.
- scripts/build-installer.ps1 -TestBuild et test-installer.ps1 -TestBuild : validation finale réussie (installer-validation.json). Installation, mise à niveau, empreintes EXE/ressources/document QTE, absence de base personnelle, démarrage isolé, désinstallation et fichier utilisateur de test préservé.
- Premier essai restreint non concluant à cause de l’accès au registre ; relance autorisée hors restriction réussie. Le contrôle renforcé a ensuite repéré l’absence du document dans dist/docs, corrigée dans le script de préparation et le paquet ; rapport intermédiaire qte-139-installer-missing-doc.json conservé. Dernière exécution complète réussie.
- Installateur personnel compilé avec succès ; aucune publication distante, aucun commit/push.

### Observation réelle autorisée
qte-139-live-series.json : diagnostic actif pendant 351,7116 s, arrêté proprement par Ctrl+Alt+F9. 0 QTE rencontré, 0 tentative, 0 victoire, 0 échec, aucune direction émise et aucune erreur. Aucun lancer généré. La présence du jeu sans QTE n’est pas une preuve de réussite interactive ; aucun nouveau taux réel annoncé. L’ancien pilote était désactivé par l’indisponibilité du raccourci réservé au diagnostic ; l’ancienne application conservait les services d’enregistrement des captures. Son choix initial a ensuite été rétabli exactement, sans restaurer une ancienne base.

### Sauvegarde, installation et relance
Une première copie de la file active a rencontré un fichier déjà traité ; elle n’a pas été considérée comme sauvegarde finale. Application fermée normalement puis sauvegarde cohérente vérifiée avant les essais. Nouvelle sauvegarde fraîche juste avant installation : .tools/private-backups/before-install-1.0.39-20261204-034120, SQLite Backup API et integrity_check ok, 14 tables, 67 réglages et 181 fichiers privés copiés avec empreintes vérifiées.

Réglage Auto-QTE temporairement false durant le diagnostic, rétabli à son true d’origine avant installation : qte-139-preference-restoration.json, aucun autre réglage modifié ; 67 valeurs identiques à celles d’avant les essais. Mise à jour personnelle silencieuse réussie, EXE installé 1.0.39.0 identique par SHA-256 au paquet ; document QTE installé identique à sa source.

qte-139-data-before-relaunch.json puis qte-139-data-after-relaunch.json : integrity_check ok, empreintes/comptages des 14 tables et 67 réglages strictement identiques à la sauvegarde fraîche ; Auto-QTE=true. Overlay relancé et accueil inspecté, valeurs et présentation conservées. Aucun parcours UI global, aucune vente/équipement/pêche automatisée. Les limites de docs/QTE_RELIABILITY.md restent applicables, objectif « tous les QTE » non démontré.


## Capture rapide 1.0.40 — bilan du 04/12/2026

### Audit et référence

Détail complet dans [docs/CAPTURE_PERFORMANCE.md](docs/CAPTURE_PERFORMANCE.md). Ancien système déjà séparé de l’OCR, mais 1–4 compressions/réécritures synchrones dans l’acquisition, attente de 40 ms après travail, file d’identifiants non bornée, OCR retardé à +350 ms. GDI ROI 1000×700, allocation de surface/tableau par lecture, OCR Windows original + masque doré, identité espèce/variante/génération, GUID durable, idempotence SQLite. Taille facultative, XP ignorée, confirmations/calendriers/ancien format préservés.

Référence AVANT modification, capture-performance-before.json : 30 rejeux d’une image réelle privée, 10 OCR ; détection moyenne 0,275 ms, copie 0,512 ms, première sauvegarde 8,564 ms, somme des quatre sauvegardes 79,162 ms, prétraitement/OCR 69,899 ms et validation 6,052 ms. Ce n’est pas une mesure de visibilité ni de cadence en jeu. Le profil personnel utilisait 0,1 s, pas le défaut historique 0,3 s. Aucun pourcentage ancien/nouveau en jeu inventé.

### Architecture finale et compilation

Surface GDI réutilisée dans ResultCapture, même ROI ; producteur dédié à période budgétée 16 ms avec minuteur précis. BufferedCatchInbox : clones indépendants, 8 lots / 64 Mio réservés, un writer disque, première sauvegarde puis scellement/finalisation, consommateur réveillé par notification bornée. Seuil durable 256 fichiers / 512 Mio, dépassement borné des lots déjà admis ; aucune éviction. Erreurs disque réessayées, fermeture interdite sans première sauvegarde. OCR réutilisé pour images identiques uniquement au sein du lot. Fermeture normale attend la vidange sans bloquer le dispatcher.

Échap ciblé down/up au seul FishaoGame unique actif, image positive fraîche <100 ms, géométrie/DPI constants, première sauvegarde disponible et une tentative par apparition. Pas de frappe globale ni spam ni touche anticipée pendant le QTE. Fermeture manuelle conservée ; ancien clic calibré sélectionnable. Options/délai/point existants préservés ; délai zéro nouveau. Dossiers privés, format fcp v1 et schéma SQLite inchangés.

scripts/build.ps1 exécuté avec succès ; dernière reconstruction forcée `dotnet build FishaoCompanion.sln -c Release -t:Rebuild --no-restore -m:1` réussie, zéro erreur et zéro avertissement C#. NU1900 : source d’audit NuGet indisponible. Ancien CS4014 de la fermeture asynchrone corrigé. Les deux derniers tests de notification n’étaient pas inclus dans une compilation incrémentale commencée avant leur ajout ; reconstruction forcée puis vérification des noms dans le TRX final.

### Tests automatisés

- capture-performance-targeted.trx : 55/55 réussis.
- capture-performance-regression.trx : première suite complète, 2 421 réussis.
- capture-performance-final-targeted.trx : un nouveau cas synthétique de bandeau incomplet mal défini échoue, 117 autres réussis. Effacement 130 px laissait des repères compatibles avec les offsets autorisés ; fixture corrigée pour section supérieure manquante de 220 px, sans modifier les seuils de production.
- capture-performance-final-targeted-v2.trx : 118/118 réussis.
- capture-performance-final-rebuilt.trx : **2 426/2 426 réussis**, dont SealedPersistenceWakesRecognitionWithoutDiskPolling et IdleRecognitionWaitIsCancelledForShutdown.
- Cas : copies indépendantes après écrasement du buffer et fermeture 0/50/100/150/200/300/500 ms, première sauvegarde avant fin du lot/OCR, absence de réécriture après consommation, deux poissons identiques distincts, mémoire saturée, limite disque et reprise après consommation, taille maximale, sauvegarde temporairement verrouillée, cent observations successives et reprise du format historique, rejet des panneaux tronqués/vides et calendriers.

Les durées courtes testent la conservation APRÈS admission : elles ne prouvent pas la détection d’une popup de 50 ms en jeu. Aucune session de plusieurs heures ni preuve universelle sous forte charge.

### Essais réels autorisés, lancers et QTE manuels

capture-performance-live.json : 121,3456 s, 5 lots admis, 5 envois Échap suivis de 5 absences, 5 prises enregistrées, 0 fichier restant. Détection → envoi moyen 30,767 ms ; intervalle réel des frames 31,218 ms avec Task.Delay(16), origine de la correction de cadence.

Après autorisation explicite renouvelée (« Échap ciblé : lance le second essai »), capture-performance-live-precise.json : 121,4085 s, **9 lots admis, 9 envois, 9 absences, 9 prises enregistrées, 0 restant**. Capture moyenne 1,085 ms (P50 1,001 / P95 1,561 / P99 1,906, 7 437 frames), détection visuelle 0,078 ms. Intervalle TickCount moyen 16,323 ms ; mesure de période descriptive, pas horloge de composition graphique. Prétraitement 17,308 ms, OCR 92,767 ms, validation 4,035 ms, enregistrement/rafraîchissement 79,893 ms ; total moyen 504,131 ms depuis observation. Échantillon de neuf poissons trop petit pour une garantie P95/P99 de fermeture ou de reconnaissance.

**Critère principal :** envoi moyen 20,178 ms après détection (médiane 16,178), mais première absence VISUELLE moyenne **323,111 ms**, étendue 297–359 ms, contre 343,8 ms dans la première cohorte. Baisse descriptive entre itérations nouvelles : 34,4 % pour l’envoi, seulement 6,0 % pour cette mesure d’absence ; aucun essai contrôlé avec l’ancien binaire. **Objectif de réduction de visibilité de 50–67 % non démontré.** Aucun délai exact depuis l’apparition physique ni temps de disponibilité d’un nouveau lancer n’a été mesuré.

Lecture hors ligne du client déjà extrait : canClosedByEsc=true et gestion ESCAPE appelle close ; la chaîne de fermeture aboutit à un TweenMax alpha=0 avec délai de 0,25 s et durée de 0,25 s. Cette animation du client explique de manière cohérente le résiduel observé. Aucune modification du client, ressource ou instruction propriétaire livrée. Pas de spam pour masquer cette limite. Références de méthodes privées et distinction des mesures dans docs/CAPTURE_PERFORMANCE.md.

Deux cohortes : **14/14 observations détectées et admises reconnues/enregistrées**, aucun identifiant répété ni image restante ; ce n’est pas le taux par tous les poissons réels, dont le nombre n’est pas connu. Les commandes ont été adressées à la fenêtre du jeu, sans clavier global ; un contrôle Windows ultérieur a été interrompu et aucune entrée de jeu supplémentaire n’a été effectuée.

### Ressources

Seconde cohorte : CPU processus 10 875 ms / 121,408 s, environ 8,96 % d’un cœur logique ; pic working set 244 514 816 octets (233,2 Mio). Première cohorte : 7 500 ms / 121,346 s, environ 6,18 % d’un cœur ; pic 246 243 328 octets. Cadence différente, poissons et charge non contrôlés, compilation concurrente : pas de conclusion universelle sur CPU. GPU non mesuré. Limite de 64 Mio porte sur les copies admises de la file, pas sur tout le runtime/OCR.

### Données et paramètres

Sauvegardes privées via SQLite Backup API + integrity_check ok, 14 tables et 67 réglages, fichiers privés copiés et vérifiés avant changement/essai. capture-performance-data-final.json : anciennes lignes Fish/Areas/Gear/Prices/PriceCorrections/Catches/Attempts/Sales/Alerts/Notifications intégralement préservées, integrity_check ok ; les 14 identifiants mesurés sont uniques et présents en base. Pas d’autre capture de même espèce/variante dans les trois secondes autour de ces 14 identifiants. Des prises supplémentaires ont continué à apparaître dans le profil en dehors des mesures ; elles n’ont été ni restaurées ni supprimées. Seul player-level-observation diffère de la sauvegarde pendant l’activité de l’ancienne application ; options de fermeture et Auto-QTE non persistées par le diagnostic. Aucun secret/base/capture/sauvegarde ajouté à Git ; contrôle des fichiers déjà suivis sur ces motifs vide.

### Paquet, interface et installation

Publication autonome 1.0.40 construite, rapport technique inclus dans publication et installateur. capture-performance-package-smoke-v2.json : 615 espèces, 1 230 prix de référence, persistance et sauvegarde/restauration sur profil isolé réussies. capture-performance-package-ui-v2.json : huit contrôles réussis, Échap par défaut, zéro enregistré, retour clic/calibrage et retour Échap ; rendu capture-performance-ui-v2.png inspecté, deux cartes lisibles. Exécution du bundle avec DOTNET_BUNDLE_EXTRACT_BASE_DIR privé sous .tools et Start-Process -Wait, rapports Success=true ; premiers lancements directs sans rapport non considérés comme preuve.

Essais de fixture GDI isolée (native, native-v2, native-v3) refusés sur perte de premier plan/activation interrompue : gardes conservées, aucune comparaison de gain GDI ancien/réutilisé publiée. Ancien contrôle UI global interrompu par raccourci QTE indisponible ; vérification capture-only réussie ensuite, pas d’affirmation de contrôle Auto-QTE natif nouveau.

Installateurs normal et TestBuild construits. `scripts/test-installer.ps1 -TestBuild` a refusé le cycle installation/mise à niveau/désinstallation car une identité de test est déjà enregistrée ; aucune entrée existante supprimée ni installation remplacée pour contourner la garde. Ne pas réutiliser un ancien installer-validation.json comme preuve 1.0.40. Installation personnelle et relance par Codex non effectuées après interruption du contrôle Windows. Aucun commit, push ni publication distante.


### Dernière revue de compatibilité
Budget adaptatif à 1–4 images pour préserver les grandes résolutions dans la même borne RAM, avec cas 4200×1000 / trois copies ; limite fcp de 64 000 000 octets préservée. Retour au jeu après confirmation résolu au moment du choix utilisateur. scripts/build.ps1 réussi, zéro erreur/C# ; aucune nouvelle modification de QTE ni nouvel essai de jeu. La suite complète précédente reste à 2 426 réussites ; contrôle ciblé final après cette correction dans capture-performance-last-targeted.trx.

Contrôle final de compatibilité : capture-performance-last-targeted.trx, **121/121 réussis**, incluant le cas de grandes images et les deux tests de notification (noms vérifiés dans le TRX). Aucun échec ; pas de répétition des essais réels après les corrections limitées à la compatibilité des grandes images et au retour de confirmation.

## Acquisition et fermeture — 1.0.41 préparée, 04/12/2026

Rapport détaillé : [docs/CAPTURE_READINESS.md](docs/CAPTURE_READINESS.md). Première image strictement qualifiée scellée, copie indépendante et première sauvegarde FCP sans compression coûteuse ; réveil du producteur, image fraîche/contexte vérifié puis fermeture, sans attendre compression finale/OCR/SQLite. Chemin conservateur pour les images non qualifiées, secours conditionnel borné, compatibilité du format et des observations conservée. Délai/options existants non modifiés par l'essai. Version installée conservée et relancée après les tests.

### Mesures et stratégies

- `capture-transition-rates.json` : étude passive initiale ; plafond de pixels sur disque atteint pendant 120 Hz, statistiques suivantes non utilisées. `capture-transition-rates-metadata.json` : reprise sans pixels écrits, aucune perte de file. Cadences acquises 29,763 / 58,810 / 116,735 / 140,136 / 221,999 Hz pour cibles 30/60/120/144/240 ; 66,29 / 76,77 / 91,44 / 92,87 / 95,50 % de répétitions. Scènes différentes, aucun gain de latence démontré au-delà de 60 Hz. GPU non mesuré.
- `capture-transition-quality-early.json`, `capture-transition-quality-adaptive.json` : nom parfois reconnu environ 100 ms avant le détecteur strict, mais une taille perdue (puis 2 cm sur image suivante) parmi trois apparitions. Seuil précoce écarté et refusé par le diagnostic actif. Pas de « première frame exploitable universelle » démontrée.
- Tentative du binaire archivé 1.0.40 pendant 90 s : aucune fiche observée, aucune conclusion de performance. Mode instrumenté `Legacy140` : `capture-cohort-legacy-assisted.json`, cinq admis/enregistrés, file vide en 117,916 s, Auto-QTE habituel conservé. Son étiquette n'est pas un délai de 140 ms ; référence instrumentée distincte d'un essai réussi du binaire archivé.
- `capture-cohort-matrix.json` : quatre blocs expressément autorisés dans une session de 549,308 s, 12 admis/enregistrés, 3 par bloc ; six Échap (avec/sans confirmation), trois clics calibrés, trois gestes manuels. Les trois clics manuels sont réellement observés ; aucun geste manuel concurrent d'une fermeture automatique. Dernier bloc annoncé tardivement : les temps humains ne mesurent pas un réflexe entraîné. Aucune entrée diagnostique abandonnée, aucune erreur QTE rapportée ; aucun lancer automatisé.
- `capture-cohort-comparison.json` : admission → commande moyenne 36,521 ms référence, 8,883 ms première image/Échap, 67,979 ms confirmation/Échap, 41,253 ms clic ; médianes 33,343 / 5,944 / 68,299 / 40,360 ms. Sauvegarde → relâchement 13,215 / 1,949 / 5,090 / 37,097 ms. Admission → sauvegarde 21,771 / 5,560 / 62,119 / 3,555 ms. En confirmation, il s'agit de la sauvegarde contenant les images requises. Compteur d'admission après copie, distinct du début de capture.
- Apparition estimée avant admission : 131–143 ms en moyenne selon bloc. Visibilité estimée jusqu'au quasi-fond : référence 639,799 ms (5 fins), première image/Échap 631,119 ms (2 fins, une inconnue), confirmation 672,456 ms (3), clic 638,862 ms (3), manuel 3 730,936 ms (3, attente humaine incluse). Pas d'avantage visuel net du clic. Échap conservé pour son transport plus court, clic toujours disponible.
- Réaction après relâchement : environ 263–283 ms ; fondu échantillonné vers quasi-fond environ 198–205 ms. Le client prévoit délai 250 ms puis fondu 250 ms ; les seuils d'opacité coupent la fin. **Disparition complète et prochain lancer NON mesurés directement.** Ne pas appeler ce proxy une disparition complète. Gain descriptif de visibilité première image/référence 1,36 %, pas une comparaison contrôlée ; réduction de 50–67 % et cibles sous 250/200/160/108 ms non démontrées. Gain d'envoi 75,7 % ≠ gain de visibilité.
- 17 admis/enregistrés au total ; une taille inconnue dans le bloc à confirmation supplémentaire. Secours utilisé une fois dans le bloc manuel, taille 2 cm obtenue. Aucune annotation indépendante de toutes les fiches/champs ni dénominateur de tous les poissons pêchés : pas de taux de reconnaissance correcte à 100 % ni de zéro perte universel. Plan 100/1 000/3 000 prises, stratification et bornes binomiales dans le rapport. P95/P99 par poisson non probants avec 3–5 observations ; valeurs descriptives conservées dans JSON.

### Ressources

Matrice avec Auto-QTE : CPU 62 781,25 ms / 549,308 s (11,43 % d'un cœur logique), pic 403 726 336 octets (385,02 Mio). Référence avec QTE : CPU 21 671,875 ms / 117,916 s (18,38 %), pic 399 671 296 octets (381,16 Mio). Scènes, attente et conditions différentes : pas d'attribution causale du gain CPU. File de pixels bornée à 64 Mio, secours compris, distincte du working set global. Acquisition moyenne 1,08–1,17 ms ; analyse instrumentée 0,081–0,105 ms dans les blocs. Première image/Échap, 16 028 lectures : capture P50/P95/P99 0,941/1,753/3,760 ms, validation 0,077/0,127/0,238 ms. Ces queues concernent les lectures, pas les poissons. GPU non mesuré.

### Compilation et tests

- `scripts/build.ps1` final réussi : zéro erreur, aucun avertissement C# ; NU1900 (audit NuGet inaccessible) persiste, aucun audit sécurité réussi revendiqué.
- `scripts/test.ps1 -LogFileName capture-readiness-final-full.trx` : **2 446/2 446 réussis**, aucun ignoré. Suite complète explicitement demandée. Nouveaux cas de qualité, échelle, images coupées, texture, différence RGB/alpha, sauvegarde rapide compatible, nombre durable et secours (annulation/expiration/retard/mauvais identifiant/libération mémoire).
- Un premier essai de qualité a révélé quatre échecs dus au contraste de bord unilatéral ; correction en contraste absolu, puis suite complète réussie. Ne pas effacer l'échec initial ni confondre synthèse et preuve en jeu.
- `scripts/publish.ps1` réussi : bundle autonome **1.0.41.0**, rapport d'acquisition inclus. `capture-readiness-package-smoke.json` Success=true : 615 espèces, 1 230 prix, persistance et sauvegarde/restauration sur profil isolé.
- `capture-readiness-package-ui.json` Success=true : huit contrôles capture réussis (Échap, zéro, clic/calibrage, retour, réouverture). Rendu `capture-readiness-package-ui.png` inspecté : cartes lisibles et options présentes. Auto-QTE indisponible sur ce profil isolé car le raccourci est occupé par l'overlay personnel restauré : attendu, aucun test du QTE réel revendiqué par ce contrôle. Aucun service de jeu ni entrée réelle dans ces contrôles de paquet.

### Préservation, installation et Git

Sauvegarde privée initiale SQLite cohérente : integrity_check ok, 14 tables, 67 réglages, 265 fichiers copiés/vérifiés. `capture-readiness-preservation.json` final : intégrité ok, toutes les anciennes lignes des 13 tables hors Settings intégralement présentes, 17 identifiants mesurés présents exactement une fois, zéro fichier en attente. Seuls `profile` (Level 27 → 28, seul champ changé) et `player-level-observation` ont évolué pendant l'activité de l'ancien overlay. Autres paramètres, calibration et Auto-QTE=true préservés.

EXE installé **1.0.39.0**, SHA-256 `0f9ae7d333b82539e99cd410b6e519a518be0e4630ba713f495b7799e6bfeb81`, inchangé. Overlay installé relancé, fenêtre observée, raccourci du helper libéré avant relance. Aucun installateur exécuté, identité de test existante intacte. Aucune installation personnelle 1.0.41 autorisée/exécutée pour cette demande. Aucun commit/push/publication distante ni opération Git destructive. `git diff --check` sans erreur d'espace ; avertissements de conversion CRLF/LF historiques. Recherche des chemins privés dans les fichiers suivis vide ; TestResults, .tools et dist vérifiés ignorés.


## Inventaire / historique Marché — 1.0.42 préparée, 04/12/2026

### Compilation
`scripts/build.ps1` réussi : 0 erreur, 0 avertissement C#, sept NU1900 car audit NuGet indisponible. Version 1.0.42, installation personnelle conservée. Preuve : `TestResults/inventory-market-release-build.log`.

### Tests de non-régression
Suite complète demandée : 2 461 réussis, 0 échec, 0 ignoré (`inventory-market-full.trx`). Quinze nouveaux cas PriceHistory. Après les derniers ajustements visuels et version : 1 944 tests ciblés réussis (`inventory-market-targeted.trx`, filtre PriceHistoryTests|MarketCatalogueTests|Inventory). Le run complet précède les derniers ajustements de présentation ; logique métier inchangée ensuite. Avertissement de runner VSTEST_ARTIFACTS_DIRECTORY sans échec.

### Interface et navigation
657 assertions WPF réussies (`inventory-market-final-checks.json`), incluant 600 comparaisons Inventaire/Marché. Vrai bouton, normal/Shiny, filtres bloquants, retours successifs, sélection, recherche/tri, périodes, rafraîchissement et états absents/unique/ancien. Quatre thèmes, 720/1100 DIP inspectés visuellement sur captures ; largeurs minimales, défilement horizontal vérifié. DPI réel 96 seulement. Profils synthétiques isolés, services de jeu désactivés ; 600 lots initiaux puis deux cas limites, stock conservé et aucune vente créée.

### Performances
Banc identique 600 lots / 900 poissons / 17 400 prix : construction moyenne 108,15 → 20,96 ms ; ouverture 443,71 → 398,22 ms ; défilement moyen 24,52 → 22,12 ms, maximum 44,03 → 29,88 ms. 8 puis 7 lignes réellement créées sur 600 : virtualisation active. Bench programmatique local, pas une mesure FPS/allocation ni une garantie universelle. Le champ final TotalRows=602 est lu après ajout de deux cas limites ; chronométrages sur 600 avant cet ajout. Référence `inventory-market-before.json`, final `inventory-market-final.json` ; mesures intermédiaires et limites conservées dans le rapport.

### Protection et documentation
Sauvegarde sources et SQLite cohérente vérifiée avant modification (`.tools/inventory-history-backup-20261204-070704`, integrity_check=ok). Aucun changement de schéma ni nouvelle table, un réglage de période dans Settings. Aucun changement de capture/OCR/Auto-QTE ; comparaison des sources avec la sauvegarde confirme le périmètre ciblé. Aucun commit/push/publication ni modification de l’installation personnelle. Rapport détaillé et captures : [docs/INVENTORY_MARKET.md](docs/INVENTORY_MARKET.md).


## Installation locale demandée ensuite — 04/12/2026, 07 h 28 Europe/Paris

L’utilisateur a explicitement demandé de mettre à jour l’overlay. Publication autonome 1.0.42 réussie ; `scripts/publish.ps1` et l’installateur incluent maintenant `docs/INVENTORY_MARKET.md`. Le paquet autonome passe les 657 assertions WPF (`TestResults/inventory-market-package-checks.json`). Son banc complémentaire mesure 23,36 ms de construction, 375,09 ms d’ouverture et 36,57 ms de défilement moyen, maximum 49,27 ms : valeurs variables selon la charge/contexte, pas de garantie FPS déduite des mesures antérieures.

### Vérification de l’installateur

Identité de test absente au contrôle préalable : cycle `scripts/test-installer.ps1 -TestBuild` exécuté sans toucher à l’identité personnelle. Installation, mise à niveau, charge utile identique, absence de données personnelles, démarrage/persistance/restauration, désinstallation, fichier utilisateur conservé et absence de raccourcis : tous réussis (`TestResults/inventory-market-installer-validation.json`). Aucune identité de test préexistante supprimée.

### Installation et conservation

Ancienne version personnelle 1.0.39 arrêtée normalement. Sauvegarde SQLite cohérente fraîche et fichiers privés vérifiés, avec copie de l’ancien dossier installé : `.tools/private-backups/inventory-market-install-20261204-072759`. Intégrité `ok`, 14 tables, 67 réglages, 366 fichiers privés sauvegardés. Mise à jour locale silencieuse 1.0.42 puis relance normale ; processus répondant et fenêtre présente.

EXE installé 1.0.42.0 identique par SHA-256 au paquet : `BB72740DB7A16C13D1DF1A716E8D108D4B351B1DDA4222AAC39C6575AC7B2712`. Toutes les tables et tous les réglages sont identiques à la sauvegarde, avant et après relance ; Auto-QTE conserve `true`. Aucune restauration d’ancien profil, aucun stock réécrit pour le test, aucune entrée de jeu de test envoyée.

Preuves : `TestResults/inventory-market-personal-install.json`, `inventory-market-personal-preservation.json`, `inventory-market-after-launch.json`, `inventory-market-running.json`. Setup conservé : `dist/FishaoCompanion-Setup-1.0.42-Windows-x64.exe` (SHA-256 `776EF34090F3B07379E0AE696B9ACC761F31B8D46D58ED378F4D282A7783B68D`). Les limitations NU1900 et DPI des contrôles précédents restent applicables. Aucun commit, push ni publication distante.


## Ergonomie Marché — 1.0.43 préparée, 04/12/2026

### Compilation
`scripts/build.ps1` réussi : 0 erreur, 0 avertissement C#, sept NU1900 (audit NuGet inaccessible). Assembly 1.0.43.0 ; `TestResults/market-redesign-release2-build.log`. Le test de baseline initial a rencontré une classe de test ajoutée après compilation Core ; les builds suivants sont cohérents. Deux erreurs de portée/nom dans le diagnostic et le filtrage ont été corrigées avant les validations finales.

### Tests de non-régression
Suite complète explicitement demandée : 2 477 réussis, 0 échec, 0 ignoré (`market-redesign-full.trx`). Seize nouveaux cas financiers/catalogue. Après les derniers changements de présentation/filtrage App : 44 tests ciblés réussis (`market-redesign-targeted.trx`, MarketFinanceTests|MarketCatalogueTests|PriceHistoryTests) ; Core/Infrastructure inchangés depuis le run complet. Avertissement VSTEST_ARTIFACTS_DIRECTORY sans échec.

### Navigation et rendu
729 assertions WPF Marché réussies (`market-redesign-release-checks.json`) : 615 comparaisons de stock, tris/filtres, normal/Shiny, navigation inverse, états inconnus/uniques/stables/hausse/baisse, période et correction de prix synchronisées, stock/historique préservés, aucune vente créée. 657 assertions Inventaire réussies et revérifiées sur le build final (`market-redesign-inventory-final-checks.json`). Une première assertion de retour attendait le rafraîchissement avant Loaded ; attente Dispatcher corrigée, aucun rafraîchissement proclamé avant sa validation. Une sélection Windows claire a été détectée visuellement puis corrigée localement au tableau Marché, sans modifier les ressources globales.

Quatre thèmes et 720/1100 DIP inspectés. DPI natif 96 ; rendus WPF hors écran 144/192 inspectés, sans prétendre à une validation du DPI matériel Windows. Portraits publics du cache existant uniquement ; repli si indisponible. Surfaces de graphique absentes masquées et relevé unique compact. Captures avant/après et détails : [docs/MARKET_ERGONOMICS.md](docs/MARKET_ERGONOMICS.md).

### Performances
Même fixture initiale : 615 espèces, 600 lots / 900 poissons, 17 400 prix. Liste 325,68 → 285,76 ms ; fiche 186,00 → 78,20 ms ; filtre avec rendu 52,93 → 75,09 ms ; déplacement de défilement moyen 23,17 → 34,58 ms, maximum 42,02 → 54,34 ms. 7 → 11 lignes réalisées sur 615 : plus de densité, virtualisation maintenue. Surcoût réel mesuré sur la liste, causes non isolées ; pas de promesse de FPS/allocations/fluidité identiques. Résultats intermédiaires et limites conservés dans le rapport. Références `market-redesign-before.json`, `market-redesign-release.json`.

### Protection
Sauvegarde sources/SQLite cohérente fraîche `.tools/market-redesign-backup-20261204-073046`, integrity_check=ok. Aucun schéma modifié, aucune donnée personnelle supprimée ni modifiée par les contrôles. Comparaison avec la sauvegarde : fichiers OCR/capture/Auto-QTE inchangés. Installation personnelle 1.0.42.0 conservée ; aucune autorisation d’installation de cette nouvelle évolution, aucun nouveau Setup/paquet autonome exécuté, aucun commit/push/publication distante.


## Installation locale et autorisation permanente — 04/12/2026

L’utilisateur a demandé la mise à jour puis confirmé de continuer. Il a également demandé de noter dans AGENTS.md de toujours mettre à jour dès qu’une version est prête. L’autorisation permanente est consignée en tête d’AGENTS.md et mémorisée pour ce projet : compilation/contrôles et paquet vérifiés, sauvegarde cohérente fraîche, installation et relance sans nouvelle confirmation, vérification des données et réglages. Elle remplace les anciennes demandes d’accord d’installation ; une instruction future explicite de ne pas installer reste prioritaire. Aucun changement de l’autorisation des actions de jeu ni du Git distant.

### Vérification du paquet et de l’installateur

Publication autonome 1.0.43 réussie (`TestResults/market-redesign-publish.log`). Paquet autonome : 729 assertions Marché réussies (`market-redesign-package-checks.json`). Banc complémentaire : liste 298,93 ms, fiche 122,42 ms, filtre moyen 134,71 ms, défilement moyen 51,66 ms / maximum 66,51 ms (`market-redesign-package.json`). Ces valeurs montrent la variabilité du banc et du contexte ; aucun taux FPS ni performance universelle n’en est déduit, surcoût de la liste toujours documenté.

Identité de test absente au contrôle préalable : cycle `scripts/test-installer.ps1 -TestBuild` réussi sans toucher à l’identité personnelle. Installation, mise à niveau, charge utile vérifiée, absence de données personnelles, démarrage/persistance/restauration, désinstallation, fichier utilisateur conservé et absence de raccourcis : tous réussis (`TestResults/market-redesign-installer-validation.json`). Aucune identité de test préexistante supprimée.

### Sauvegarde et installation

Ancienne version personnelle 1.0.42 fermée normalement. Sauvegarde SQLite cohérente fraîche et fichiers privés vérifiés, avec copie du précédent dossier installé : `.tools/private-backups/market-redesign-install-20261204-111343`. Intégrité `ok`, 14 tables, 73 réglages, 366 fichiers privés sauvegardés. Il s’agit de l’état courant après les modifications utilisateur, sans restaurer la sauvegarde de la précédente livraison.

Installation locale 1.0.43 effectuée puis relance normale. EXE installé 1.0.43.0 identique par SHA-256 au paquet : `4AFC676AE089A2E5766B26DABD4C4A873DD6914452ED4D4A805AD855D413FFCA`. Processus répondant et fenêtre présente. Toutes les tables et tous les réglages sont identiques à la sauvegarde, avant comme après relance ; Auto-QTE conserve `true`.

Preuves : `TestResults/market-redesign-personal-install.json`, `market-redesign-personal-preservation.json`, `market-redesign-after-launch.json`, `market-redesign-running.json`. Setup conservé : `dist/FishaoCompanion-Setup-1.0.43-Windows-x64.exe` (SHA-256 `5303A1A1B5FE6DF38935394A9AD38FDB7DAD23A972197756B1CB7EEF8AC37A25`). NU1900 et limites de performance/DPI des validations antérieures restent applicables. Aucun commit, push ni publication distante.

## Marché / Inventaire / Farm — 1.0.44, 04/12/2026

### Résultat et périmètre

Compilation Release réussie, zéro erreur ; suite **complète : 2 515 tests réussis, zéro échec/ignoré** (15 s). 38 tests supplémentaires par rapport à 1.0.43. Aucun schéma modifié, aucune installation personnelle, aucun commit/push/publication distante. La restriction explicite de la demande courante prime sur l’autorisation permanente d’installation.

Rapport d’audit : docs/MARKET_INVENTORY_FARM.md. Galerie illustrée locale : outputs/Rapport-Marche-Inventaire-Farm-1.0.44.html (captures personnelles fournies + diagnostics synthétiques, exclue de Git et du paquet).

### Vérification des ventes

Pipeline visuel, événements, variantes, quantités, prix unitaires, gardes de contexte et transaction audités. Corrections : attente bornée lors d’une image incertaine ; liste transitoire avant la quantité ; bornes de chaque ligne même si la quantité suivante est illisible ; montant contradictoire laissé inconnu ; chiffres groupés stricts. Candidat durable dans Settings dès le traitement du Ok, avant les preuves de réussite : aucune dépendance au finally asynchrone de fermeture pour conserver un candidat déjà sauvegardé. Revue manuelle idempotente et dernier signalement durable dans l’Inventaire ; aucune reprise automatique au démarrage.

68 ManualSaleTests et 11 ManualSaleInputGateTests passent. Ils couvrent quantités multiples, variantes, noms similaires refusés, ligne ambiguë indépendante, attente temporaire, séparation de deux ventes identiques, stock insuffisant, concurrence, reprise de revue et absence de double retrait. Une interruption simulée à la deuxième écriture Sales provoque le retour arrière du premier retrait : historique et stock intacts. Pas de test de coupure électrique physique annoncé.

Rejeu réel ancien, avant 1.0.43 / après 1.0.44 :

| Mesure | Avant | Après |
| --- | ---: | ---: |
| Lignes identifiées correctement, parmi 3 espèces visibles | 3/3 | 3/3 |
| Quantités de liste exactes | 3/3 | 3/3 |
| Quantité finale du dialogue | 1/1 | 1/1 |
| Message de réussite / espèce exacte | 1/1 | 1/1 |
| Vente simulée issue de la séquence, sans second retrait | 1/1 | 1/1 |
| Essais numériques Windows, dont valeurs invalides rejetées | 8/8 | 8/8 |

Le prix lu reste unitaire (12 FB × 2 = 24 FB). Windows OCR fr-FR disponible ; trois images réellement fournies le 03/12, pas de nouveau corpus Shiny réel. 25 contrôles WPF des ventes réussis sur profil isolé, inventaire inactif actualisé, correction intégrée et revenus inconnus inclus.

Ces trois références étaient déjà reconnues : **aucune hausse de taux de reconnaissance réel ne peut être démontrée**. Aucun nouvel essai de vente réel exécuté. Ventes manquées, ambiguës, doublons et fausses déductions en situation réelle : taux non mesurés ; aucun chiffre inventé. Sur la séquence simulée : zéro doublon, quantité 2 correcte, aucun cas non résolu. Les chiffres synthétiques ne sont pas un taux réel. Les confirmations trop rapides, pertes de focus et noms/quantités illisibles restent des limites ; sans identité/quantité sûres, signalement et synchronisation plutôt qu’un retrait approximatif. Pas de nouvelle archive persistante des pixels.

Preuves : TestResults/mif-before-sales.json, mif-after-sales.json, mif-full.trx et, pour le paquet autonome final, mif-package-sales.json. Les trois références ne changent pas le nombre de passes OCR complètes nécessaires : Raw/Gold/Dark pour la liste, Raw/Gold puis recadrage quantité, Raw/Gold pour la réussite. Le repli doré est conditionnel dans le code, mais reste nécessaire sur ce corpus.

### Vérification financière, navigation et rendu

16 MarketFinanceTests et 15 PriceHistoryTests réussis. Prix courant, min/moy/max, position, période et variante comparés directement aux mêmes observations ; aucune journée manquante reconstituée, pourcentage publié distinct. 657 assertions Inventaire, 729 Marché et 2 423 supplémentaires finances/Farm réussies dans les diagnostics WPF. Navigation par identifiant/variante, retour, sélections, filtres, relevé unique, prix stable/manquant, tris numériques des trois colonnes et rafraîchissement commun vérifiés.

Inspection réelle des captures de fiche, Inventaire, infobulle et Farm ; quatre thèmes. DPI natif 96, exports 144/192 hors écran : pas de validation physique de tous les DPI/moniteurs. Infobulle structurée mesurée ≤340 DIP de large et <520 DIP de haut, création au survol ; contrôles natifs WPF de placement, pas de garantie universelle hors écran. Correction visuelle de l’en-tête Maximum pour conserver la flèche sur une ligne. Les PNG publics déjà en cache ont été copiés exclusivement vers le profil de test pour les illustrations, sans réseau ni redistribution.

Preuves : TestResults/mif-experience*.png/json, mif-after-inventory*-checks.json et mif-after-market*-checks.json. Données financières des captures de diagnostic synthétiques, explicitement distinctes du profil personnel et des captures de référence du joueur.

### Vérification du Farm

20 FarmTargetTests, 13 FarmPlannerTests et 27 FarmEconomicsTests réussis. Valeurs indépendantes : probabilité cible 2 %, 1 000 lancers → 20 cibles, 80 autres captures connues, coût des 1 000 lancers conservé. Tests 1/plusieurs/toutes/5 seules, niveau, tailles, matériel, coût/prix manquants, coûts de lots et canne illimitée, classement par net ciblé et non par revenu des autres captures. Une probabilité publiée de 0,024 % ne doit pas s’afficher 0,0 %.

615 espèces / 1 547 probabilités publiées ; collecte séquentielle des 312 pages manquantes, cache 1,5 s. 68 déblocages individuels exclus. Niveaux/accès spéciaux et catégories d’appâts conservés ; contraintes saison/horaire appliquées. Coûts FB/FC séparés ; taux de réussite supposé configurable, énergie disponible/régénérée par défaut, stock de matériel non déduit, aucun achat de ligne gratuit supposé. Les frais ponctuels de canne illimitée sont comptés une fois.

Exemples calculés sur **relevé public en cache du 02/12/2026**, et non prix en direct du 04/12 ; niveau 33, ligne 6 / 90 cm, 1 000 lancers, réussite supposée 100 %, achats FC interdits, énergie disponible/régénérée :

| Cibles | Zone | Appât | Captures ciblées attendues | Net ciblé FB |
| --- | --- | --- | ---: | ---: |
| 1 ★ | Laketown | Dough | 580.000 | 3480.00 |
| 2 ★ | Mystic Desert | Dough | 240.000 | 3840.00 |
| 3 ★ | Pinheira Beach | Dough | 68.000 | 2618.00 |
| 4 ★ | Mystic Desert | Dough | 17.000 | 3383.00 |
| 5 ★ | Pinheira Beach | Dough | 0.240 | 77.52 |

Les alternatives détaillées (canne, coûts, probabilités, autres captures, net potentiel et coût FB/cible) figurent dans mif-package-experience.json et le rapport HTML. Exemple 5 ★ : Dough, 0,24 cible attendue et 77,52 FB nets ; Cherry, 0,48 cible attendue mais −1 819,96 FB nets. Le classement principal ne confond pas davantage de cibles et davantage de net. Les fractions sont des espérances, pas une promesse de capture. Autres captures accessibles dans le détail ; aucune vente/élimination supposée. Sans sélection ou stratégie chiffrable, explication explicite.

### Performances

Comparaison séquentielle des **deux EXE autonomes** 1.0.43/1.0.44, même diagnostic --baseline, 600 lots / 17 400 prix pour l’Inventaire, 615 espèces Marché. Six constructions mesurées après échauffement, vingt défilements et cinq filtrages. Une campagne sur ce poste, pas un intervalle de confiance ni un taux de rendu physique :

| Mesure (ms) | Avant | Après |
| --- | ---: | ---: |
| Construction des lots | 23.23 | 27.37 |
| Ouverture Inventaire | 402.26 | 422.91 |
| Défilement Inventaire moyen | 40.10 | 49.44 |
| Défilement Inventaire maximum | 50.55 | 63.19 |
| Ouverture liste Marché | 368.15 | 444.29 |
| Ouverture fiche | 125.81 | 118.43 |
| Filtrage Marché moyen | 143.51 | 141.48 |
| Défilement Marché moyen | 53.62 | 57.32 |

Le défilement Inventaire régresse d’environ 9.34 ms ; construction/ouverture aussi plus coûteuses, portraits et nouvelles cellules inclus. L’ouverture de fiche est légèrement plus rapide ; ouverture liste Marché plus lente. Aucun gain général de performance revendiqué. Six lignes Inventaire réalisées contre sept, onze lignes Marché conservées ; virtualisation/recyclage actifs et défilement horizontal. L’infobulle n’est plus construite au chargement de toutes les cellules recyclées. Les premières mesures sur DLL avec contrôles parallèles sont conservées séparément, sans être substituées à cette comparaison d’EXE séquentiels.

Recalcul de sélection Farm sur le paquet : moyenne 60.79 ms, maximum 86.79 ms, cinq raretés. Calcul local, aucune requête réseau pour modifier la sélection. Preuves : mif-perf-before/after-inventory.json et mif-perf-before/after-market.json ; mif-package-experience.json.

### Intégrité et installation

Sauvegarde fraîche avant intervention : .tools/market-inventory-farm-backup-20261204-114508, archive des sources et sauvegarde SQLite en ligne, intégrité ok. Comparaison en lecture seule : schéma identique, 14 tables. Aucune ligne antérieure Catches/Attempts/Sales supprimée ni modifiée ; 38 Catches et 38 Attempts supplémentaires, 114 SyncLogs, pendant la poursuite de l’activité. 73 réglages conservés, deux valeurs actives différentes : player-level-observation et overlay-home-v4-3440x1392-custom. Elles n’ont pas été restaurées pour éviter d’écraser l’état courant. Autres données de référence, ventes, historique de prix et calibrations inchangés à ce point de contrôle. Preuve : mif-integrity.json. Ce bilan n’annonce pas une égalité de toutes les données malgré l’activité en cours.

EXE personnel conservé : 1.0.43.0, SHA-256 4AFC676AE089A2E5766B26DABD4C4A873DD6914452ED4D4A805AD855D413FFCA, identique à la livraison précédente. Aucun installateur personnel exécuté. Le garde scripts/test-installer.ps1 -TestBuild refuse le nouveau cycle car son identité de test est déjà enregistrée (mif-installer-guard.log) ; identité préservée, aucun contournement ni nouvelle installation de test annoncé. Smoke autonome distinct : persistance/sauvegarde/restauration sur profil neuf.

Aucun fichier capture/Auto-QTE modifié par rapport à la sauvegarde des sources. Changements limités aux vues Marché/Inventaire/Farm, au lecteur/suivi/revue des ventes, FarmPlanner/FarmRanking, snapshot public, diagnostics, tests et documentation. Aucun accès mémoire, interception réseau ou client du jeu modifié. Les seules requêtes réseau nouvelles sont les fiches publiques du wiki.

### Fichiers et preuves de livraison

Créés : InventoryPricePresentation.cs, OverlayWindow.ExperienceChecks.cs, FarmTargetTests.cs, tools/collect-farm-probabilities.ps1, tools/build-farm-probabilities.py, docs/MARKET_INVENTORY_FARM.md. Modifiés : MarketFishView.cs, InventoryView.cs, FarmView.cs, LiveManualSaleMonitor.cs, ManualSaleVisualReader.cs, OverlayWindow.ManualSaleChecks.cs, OverlayWindow.xaml.cs (callbacks des ventes uniquement), App.InventoryMarketChecks.cs, ManualSaleObservation.cs, Store.ManualSales.cs, FarmPlanner.cs, FarmRanking.cs, tests ManualSaleTests/FarmPlannerTests, assets/farm-plans.json, Directory.Build.props, scripts/publish.ps1, .gitignore et documentation. Les autres modifications 1.0.43 déjà présentes au départ sont préservées.

NU1900 persiste : index d’audit des vulnérabilités NuGet inaccessible ; compilation et tests fonctionnels réussis ne constituent pas un audit de sécurité réussi. Une nouvelle collecte réelle annotée et un nouveau cycle installateur isolé restent à valider.

Revue manuelle réellement parcourue sur le profil de test : formulaire et confirmation dans le même overlay, retrait d’un seul poisson, refus du rejeu et correction restaurant le stock. Capture : TestResults/mif-after-sales-review.png. Le pilote de test attend la mise en page de la confirmation imbriquée avant de rechercher ses boutons. Contribution Farm par lancer : le taux de réussite choisi est appliqué à l’affichage sans modifier les probabilités publiées ni doubler son application dans le moteur.

Dernier contrôle en lecture seule : mif-final-personal-integrity.json. Toujours zéro ligne antérieure Catches/Attempts/Sales supprimée ou modifiée, intégrité ok et schéma identique. Depuis la sauvegarde : 126 captures/tentatives et 376 journaux supplémentaires ; trois réglages actifs ont évolué (géométrie, observation de niveau et profil). Aucune restauration rétroactive. L’EXE installé est identique par SHA-256 à la copie initiale 1.0.43, conservée avant publication.

### Paquet autonome final

EXE 1.0.44.0 : SHA-256 CEE3DFB033F0C35F2A11E4C287696A26DF079A4F28BDAA8C093F208043808F7B. Smoke persistance/sauvegarde/restauration réussi ; 2 423 assertions finances/Farm et 25 contrôles WPF des ventes réussis sur cet EXE autonome, avec les huit cas numériques OCR et le rejeu des trois images. Preuves finales : mif-package-smoke.json, mif-package-experience.json et mif-package-sales.json. Les empreintes ZIP/Setup et le contrôle de contenu sont conservés dans mif-delivery.json et dist/FishaoCompanion-1.0.44.sha256 ; aucun installateur personnel exécuté.

## Mise à jour personnelle 1.0.44 — nouvelle demande du 04/12/2026

Autorisation explicite ultérieure : « Fait t’es test et met à jour ». Aucun changement de code produit ; paquet existant vérifié par SHA-256, trois empreintes identiques à mif-delivery.json et contenu ZIP sans base/capture/profil privé. Nouvelle exécution de scripts/test.ps1 : **2 515 tests réussis, zéro échec/ignoré, 10 s** (mif-install-full.trx). Smoke autonome, 2 423 assertions finances/Farm et 25 contrôles WPF ventes/huit essais numériques réussis (mif-install-package-smoke.json, mif-install-package-experience.json, mif-install-package-sales-current.json).

Le premier appel avec les anciennes images a échoué avant lecture : les trois fichiers du répertoire Temp ne sont plus présents. Échec conservé dans mif-install-package-sales.json. Les contrôles numériques/UI ont été exécutés séparément ; aucune nouvelle lecture des trois références, aucun nouveau test de vente réelle ni hausse du taux réel annoncés. Les résultats historiques du rejeu précédent restent disponibles.

### Cycle installateur isolé

Définition et script de test clonés sous .tools avec un **GUID temporaire distinct** (4E1E56B9-032C-43B5-8CC3-469BA215E91D), chemins isolés et même EXE/ressources. L’identité de test antérieure est conservée dans sa vue de registre initiale ; aucun nettoyage forcé de l’ancien enregistrement. Installation, mise à niveau, vérification de charge utile, absence de base personnelle, smoke de persistance/restauration, désinstallation, conservation du fichier utilisateur et absence de raccourcis : tous réussis. GUID temporaire ensuite absent. Les vues de registre du bac à sable et de l’exécution élevée diffèrent ; les preuves distinguent ces vues plutôt que d’interpréter une absence dans l’une comme une suppression dans l’autre.

Preuves : mif-144-installer-validation.json, mif-install-isolated-build.log, mif-install-isolated.log, mif144-test-identity-preservation.json. Le garde initial est conservé dans l’historique ; aucun contournement de son identité ni modification du script produit.

### Sauvegarde, installation et relance

Fermeture normale de l’ancienne application et attente de sa sortie, sans arrêt forcé. Sauvegarde fraîche : .tools/private-backups/mif144-install-20261204-170651. SQLite cohérent, intégrité ok ; 14 tables et 73 réglages ; 880 fichiers privés copiés et vérifiés par empreinte. Copie installée précédente 1.0.43.0 vérifiée par SHA-256 contre la version initiale conservée. Preuve : mif144-backup-verified.json.

Installateur personnel 1.0.44 exécuté, code de sortie zéro. EXE installé 1.0.44.0, SHA-256 **CEE3DFB033F0C35F2A11E4C287696A26DF079A4F28BDAA8C093F208043808F7B**, identique au paquet. Avant relance : les 14 tables et les 73 réglages sont strictement identiques à la sauvegarde, Auto-QTE=true. Preuves : mif144-personal-install.log/json et mif144-before-relaunch.json.

Relance normale : fenêtre « FISHAO Companion — Overlay » visible, processus répondant. L’égalité stricte après relance échoue parce que l’application a repris son activité : trois nouvelles captures/tentatives et neuf journaux au point de contrôle. Analyse par identifiants : **aucune ancienne ligne métier supprimée ni modifiée**, schéma identique, intégrité ok. 73 réglages conservés ; seul player-level-observation a changé pendant ce contrôle. Auto-QTE=true, apparence, calibrations et choix métier conservés. Aucun retour à une ancienne sauvegarde pour masquer l’activité. Preuves : mif144-after-relaunch.json, mif144-after-relaunch-preservation.json et mif144-running.json.

Bilan actuel : **1.0.44 installée et relancée**, mif144-updated-delivery.json. Les états « non installée » plus haut décrivent la préparation initiale. NuGet NU1900 reste une limite d’audit, pas un échec des tests fonctionnels. Aucun commit, push ni publication distante ; aucun lancer, vente ou équipement automatisé pour cette intervention.

## FishDex 1.0.45 — vérification finale du 04/12/2026, sans installation personnelle

- Sauvegarde SQLite cohérente fraîche et sources ciblées : `.tools/fishdex-backup-20261204-173023` ; integrity_check=ok. Données personnelles utilisées seulement sur copie pour les essais. Pas de migration : 14 tables conservées, DatabaseMigrations=1 ; preuves dans Settings.
- `scripts/build.ps1` : réussite, 0 erreur. NU1900 : audit des vulnérabilités NuGet indisponible, aucun succès d'audit annoncé.
- `scripts/test.ps1 -Filter FishDex -LogFileName fishdex-targeted.trx` : 26 premiers cas réussis ; tests complémentaires ajoutés ensuite et inclus dans la suite complète.
- `scripts/test.ps1 -LogFileName fishdex-full.trx` : **2 545 réussis, 0 échec, 0 ignoré**, dont **30 tests FishDex**. Preuve : TestResults/fishdex-full.trx et fishdex-full.log. Couverture : indépendance Normal/Shiny, manuels/corrections, conservation des preuves, répétitions, variante inconnue, réattribution d'une référence corrigée, historique/inventaire/ventes, doublons, multi-zones, sous-zones publiées, statistiques/filtres/accès, export, réouverture et sauvegarde/restauration.
- `scripts/publish.ps1` : EXE autonome protégé 1.0.45.0 produit. Sur ce **paquet final**, `--fishdex-checks --report TestResults/fishdex-package-ui.json` : **28 contrôles WPF réussis**, services de jeu désactivés ; cases réelles FishDex/Market, navigation par identifiant/variante, neutralisation des filtres, notification sans interception/focus, idempotence, stock/ventes préservés, preuve automatique protégée, réouverture/restauration. Ouverture : 296.61 ms ; enregistrement validé avec UI synthétique : 132.71 ms. 837 éléments logiques, seulement 7 réalisés sur la fenêtre mesurée.
- Copie du profil : 7 280 lignes Catches et 1 021 Sales ; **47 variantes Normal, 0 Shiny** récupérables (3,82 %). Captures : 47 variantes / 1 916 preuves ; inventaire : 38 / 5 364 ; ventes : 33 / 1 021. Chevauchements, union 47 ; apports supplémentaires après captures : inventaire 0, ventes 0. Premier import 123.37 ms ; réconciliation en cache + projection FishDex seule 6.92 ms en moyenne (6 répétitions retenues). Ce dernier banc réutilise les objets déjà chargés et n'inclut ni lecture SQLite du reste du Workspace, ni OCR, ni fermeture popup. Pas de gain de visibilité ou de prochain lancer revendiqué.
- Rendu inspecté réellement : captures du paquet FishDex, lignes, fiche Marché et petite fenêtre ; 600/1 050 DIP, natif 96 DPI, exports hors écran 144/192 DPI. Ces exports ne prouvent pas une session native sur trois moniteurs DPI. Images publiques du cache existant, repli neutre si indisponibles. Rapport local `outputs/Rapport-FishDex-1.0.45.html` ; captures TestResults/fishdex-package-ui-*.png, données UI synthétiques.
- Acquisition/fermeture/Auto-QTE : dix fichiers contrôlés identiques par SHA-256 à la sauvegarde initiale ; TestResults/fishdex-preservation.json. Aucun nouveau branchement dans l'acquisition, l'OCR ou la fermeture. Pas de lancer, d'action de jeu ni de validation réelle de latence exécutés pour cette évolution.
- ZIP : 54 entrées, EXE identique au paquet SHA-256 `5d2ed995d68eb19371b8a05968a194c6357b55a4682282a074efa1704b099058` ; document FISHDEX inclus, aucun payload personnel, cache de portraits, capture, profil navigateur ou PDB. Aucun fichier privé déjà suivi détecté lors du contrôle ciblé.
- `scripts/build-installer.ps1` : installateur normal compilé. Installateur supplémentaire à identité temporaire distincte compilé pour le test isolé ; **garde de registre déclenchée avant toute installation**, test interrompu pour préserver l'identité signalée. Ne pas annoncer installation/mise à niveau/désinstallation comme testées pour 1.0.45. Preuves : TestResults/fishdex-installer-build.log, fishdex-isolated-build.log, fishdex-installer-test.log.
- Installation personnelle **1.0.44.0 conservée** : SHA-256 identique au début de la tâche ; aucune clé fishdex-* dans la base personnelle et toujours 14 tables lors du contrôle en lecture seule. La demande actuelle exclut expressément l'installation automatique. Aucun commit, push ni publication distante.

Livraison : `dist/FishaoCompanion-Setup-1.0.45-Windows-x64.exe` et `dist/FishaoCompanion-1.0.45-Windows-x64.zip`. Rapport d'architecture complet : docs/FISHDEX.md. Les historiques personnels étant partiels, la collection initiale peut nécessiter des validations manuelles.

Relecture finale FishDex : nouvelle exécution complète après suspension/réactivation d’une référence corrigée vers inconnue et invalidation des caches de disponibilité/métadonnées ; 2 545 tests réussis, dont 30 FishDex. Smoke autonome de persistance/sauvegarde également réussi (TestResults/fishdex-package-smoke.json).

## Notification FishDex 1.0.46 — 04/12/2026

Demande : placer la notification sous l’overlay, même direction artistique. Sauvegarde SQLite cohérente fraîche et sources ciblées : `.tools/toast-backup-20261204-181225` ; integrity_check=ok. Version personnelle observée 1.0.45.0, empreinte initiale dans TestResults/toast-installed-before.json ; aucune installation personnelle demandée/exécutée pour ce correctif dans le prolongement de la préparation FishDex.

- scripts/build.ps1 : réussite, 0 erreur ; NU1900 (audit NuGet indisponible).
- scripts/test.ps1 -Filter FishDex -LogFileName toast-fishdex.trx : 30 réussis, 0 échec. Pas de nouvelle suite globale : changement visuel limité à la notification, moteur métier inchangé.
- Diagnostic isolé --fishdex-checks --toast-only --report TestResults/toast-ui.json : 22 contrôles réussis. Positions natives sous la bannière, pas de recouvrement, largeur compacte, géométrie de l’overlay inchangée, pas de prise de focus, WS_EX_TRANSPARENT/NOACTIVATE/TOOLWINDOW, réponses natives HTTRANSPARENT et MA_NOACTIVATE, une seule Window produit. Suivi après déplacement, Normal/Shiny, fond égal à Frame dans les quatre thèmes, mode traversant, masquage/réaffichage, expiration, option désactivée et bas d’écran sans rabattement au-dessus. Accueil compact et bannière testés.
- Rendu WPF des deux surfaces avec leurs positions natives réellement mesurées inspecté : TestResults/toast-ui-banner-normal.png et toast-ui-compact.png. Rendus supplémentaires Shiny, 144/192 DPI hors écran ; natif 96 DPI, pas de revendication de trois DPI natifs ni de capture d’une partie de pêche réelle.
- NativeDiscoveryToast reprend le modèle technique de l’épingle : HWND possédé non interactif, pas de nouvelle fenêtre produit. La carte ne touche pas à la taille, position, profil d’écran ou préférences de l’overlay. Bord inférieur + 8 DIP, largeur maximum 320 DIP. Si la place manque dessous, elle reste masquée ; elle ne se rabat jamais sur l’overlay.
- Aucun changement des preuves FishDex, du stockage, de l’acquisition, de la fermeture popup ou de l’Auto-QTE.

Régression ciblée de la gestion FishDex après ce changement : 28 contrôles WPF réussis (TestResults/toast-fishdex-ui.json), dont notification déclenchée par RecordAutomatic, idempotence, conservation du stock et nettoyage à la fermeture.

La présentation native est différée à Dispatcher.Background pour ne pas allonger le callback d’enregistrement de capture ; aucune opération FishDex n’est ajoutée à l’acquisition ni à la fermeture. Contrôles finaux sur le paquet reconstruit ci-dessous.

Notification 1.0.46 — paquet final : compilation/publication autonomes réussies ; 22 contrôles natifs/UI et 28 contrôles de gestion FishDex réussis sur l’EXE protégé, puis smoke persistance/sauvegarde réussi. Preuves : TestResults/toast-package-ui.json, toast-package-fishdex.json et toast-package-smoke.json. Aperçu du paquet inspecté dans toast-package-ui-banner-normal.png ; surfaces WPF rendues à leurs positions natives lues via GetWindowRect. Installer normal compilé et ZIP contrôlé ; pas de nouvelle installation isolée ni personnelle exécutée, restriction de préparation FishDex conservée. Les 30 tests métier ciblés restent ceux de toast-fishdex.trx ; aucune modification du moteur ni raison de relancer la suite globale. Exécutable personnel 1.0.45.0 conservé, empreinte comparée à toast-installed-before.json. NU1900 subsiste.

Livrables : dist/FishaoCompanion-Setup-1.0.46-Windows-x64.exe et dist/FishaoCompanion-1.0.46-Windows-x64.zip. Détail et empreintes : TestResults/toast-package-verification.json. Aucun commit, push ni publication distante.

## Marché / Club area — 1.0.47 (04/12/2026)

Cause : la construction des choix utilisait Split(" (") pour toutes les zones, supprimant les deux sous-zones publiées de Club area. Correction ciblée : MarketCatalogue.AreaFilters conserve les agrégats existants et ajoute les noms complets des bassins Club area ; MarketView utilise ce générateur. Le filtrage exact existant est réutilisé sans modifier les calculs, les données, l’inventaire, la capture ou l’Auto-QTE.

Sauvegarde SQLite cohérente fraîche et sources ciblées : `.tools/club-areas-backup-20261204-183334`, integrity_check=ok. Version personnelle observée 1.0.46.0 ; empreinte de départ TestResults/club-areas-installed-before.json, aucune installation exécutée pour cette préparation.

- scripts/build.ps1 : réussite, 0 erreur ; NU1900 (audit NuGet indisponible).
- scripts/test.ps1 -Filter MarketCatalogue -LogFileName club-areas.trx : 17 réussis, 0 échec. Choix distincts/dédupliqués, autres zones inchangées, séparation Fresh/Salt/lieu indéterminé, poisson dans les deux bassins et deux variantes, appartenance exacte du snapshot public.
- Diagnostic isolé --inventory-market-checks --club-areas --report TestResults/club-areas-ui.json : 21 contrôles WPF réussis. Les deux valeurs sont présentes et sélectionnables ; liste exacte en Normal et en Shiny, appâts combinés, filtre parent agrégé et stock/ventes inchangés. Snapshot livré : 31 espèces Fresh, 49 Salt, sans prix ni prise inventés.
- Vérification UI limitée à ces filtres et résultats, services de jeu désactivés ; pas de suite globale ni parcours des autres pages, aucun composant transversal modifié.

Fichiers concernés : Core/MarketCatalogue.cs, App/MarketView.cs, App/App.InventoryMarketChecks.cs, nouveau App/OverlayWindow.ClubAreaChecks.cs, tests/MarketCatalogueTests.cs, Directory.Build.props et documents de suivi.

Club area — paquet final 1.0.47 : publication autonome réussie ; 21 contrôles WPF sur l’EXE protégé et smoke réussis. Preuves TestResults/club-areas-package-ui.json et club-areas-smoke.json. ZIP sans base, captures privées ni caches ; documents synchronisés et empreintes vérifiées. Installer normal compilé ; cycle installation isolée non exécuté pour ce changement et aucune installation personnelle réalisée. Version 1.0.46 observée conservée par comparaison SHA-256 à club-areas-installed-before.json. Livrables : dist/FishaoCompanion-Setup-1.0.47-Windows-x64.exe et dist/FishaoCompanion-1.0.47-Windows-x64.zip. Preuves finales : TestResults/club-areas-package-verification.json. Aucun commit, push ni publication distante.

## FishDex / filtres Normal et Shiny — 1.0.48 (04/12/2026)

Demande explicite : filtres de collection (Tous/Débloqués/Manquants) indépendants des variantes (Toutes/Normal/Shiny), adaptation des colonnes et compteurs, préservation de l’état pendant l’actualisation, suite complète et paquet sans installation automatique.

Sauvegarde SQLite cohérente fraîche et sources ciblées : `.tools/fishdex-filters-backup-20261204-190343`, integrity_check=ok. Version personnelle observée 1.0.47.0, empreinte initiale TestResults/fishdex-filters-installed-before.json ; données personnelles non utilisées par les fixtures UI et installation conservée.

Core : FishDexCollectionFilter / FishDexVariantFilter, MatchingVariants et surcharge Matches ; Progress accepte la variante choisie. Une espèce correspond dès qu’une variante réellement collectionnable choisie possède l’état demandé. Toutes + Débloqués signifie au moins une variante débloquée, Toutes + Manquants signifie au moins une variante manquante. Les anciennes règles int restent disponibles pour compatibilité interne ; l’interface utilise les nouveaux groupes.

UI : boutons segmentés, colonne non choisie non instanciée, tiret pour variante indisponible, progression de zone entière selon la variante. Synthèse Global indépendante de tous les filtres ; synthèse Sélection selon variante/recherche/rareté/zones retenues, avant le filtre de collection. Compteurs de résultats par espèces et variantes uniques, présences de zone annoncées séparément. Mise à jour différentielle d’une ObservableCollection fixe ; ancre logique conservée pendant une actualisation, prochain élément survivant si l’ancre disparaît, avec bornage naturel du ScrollViewer. Les changements manuels de filtres reviennent en tête de liste. Pas de nouvelle préférence persistée ni de migration SQLite.

- scripts/build.ps1 : réussite après intégration, 0 erreur. NU1900 : audit NuGet indisponible.
- scripts/test.ps1 -Filter FishDex -LogFileName fishdex-filters-targeted.trx : 89 réussis, 0 échec. La nouvelle classe FishDexFilterTests couvre 54 cellules de vérité (six états, dont deux sans Shiny, × trois états × trois variantes), recherche/rareté, progrès sélectionné/global, indisponibilité, multi-zones et comptage des variantes.
- scripts/test.ps1 -LogFileName fishdex-filters-full.trx : intégralité de la suite, 2 608 réussis, 0 échec, 0 ignoré. Nouvelle exécution complète explicitement demandée ; pas de parcours UI global injustifié.
- Diagnostic isolé --fishdex-checks --filters-only --report TestResults/fishdex-filters-ui.json : neuf combinaisons appliquées par vrais boutons sur six espèces de test, dont espèces multi-zones et deux sans Shiny. Contrôles de membership, colonnes, compteurs, Global invariant, zones vides, recherche, rareté, accès, source observable constante, preuves et quantités inchangées lors du filtrage. Validation via Market puis retour au même FishDex sans réinitialiser ; correction via FishDex et réapparition de la zone avec son état développé ; capture validée retirée des Normal manquants sans changer les Shiny. Rechargement sans perte de défilement ou de zone repliée. Contrôles finaux du paquet ajoutés ci-dessous.

Rendu initial inspecté et compacté pour garder les compteurs lisibles ; synthèses globales Normal/Shiny côte à côte et filtres secondaires regroupés, sans changement de direction artistique. Captures synthétiques dédiées Missing Normal / Shiny / Toutes et petite largeur ; elles ne représentent pas la collection personnelle ni un référentiel de production. Aucun changement de sauvegarde, preuve, OCR, fermeture ou Auto-QTE. Aucun commit, push ni publication distante.

Fichiers concernés : Core/FishDex.cs ; App/FishDexView.cs et App.FishDexChecks.cs ; nouveau App/OverlayWindow.FishDexFilterChecks.cs ; nouveau tests/FishDexFilterTests.cs ; Directory.Build.props et documents de suivi.

Filtres FishDex — paquet final 1.0.48 : 185 contrôles WPF dédiés réussis sur l’EXE autonome protégé (TestResults/fishdex-filters-package-ui.json), 28 contrôles de régression de gestion/navigation FishDex réussis (fishdex-filters-package-regression.json), puis smoke persistance/sauvegarde réussi (fishdex-filters-smoke.json). Les contrôles incluent aussi la conservation du défilement dans une navigation ciblée déployée sur plusieurs sous-zones. Contrôle du rendu final Normal/Shiny/Toutes et largeur 600 DIP : fishdex-filters-package-ui-missing-normal.png, -missing-shiny.png, -missing-all.png et -compact.png. Images synthétiques, portraits du cache public existant ; aucune donnée personnelle utilisée ou modifiée. Les rendus 144/192 DPI hors écran du diagnostic de régression restent disponibles ; natif 96 DPI, aucune session native multi-DPI revendiquée.

La construction de liste et le filtrage ne créent aucune preuve, capture, quantité ou vente. L’affichage ciblé n’est resynchronisé par défilement que lors d’une navigation/chargement explicite ; les actualisations ordinaires conservent l’ancre. Dix fichiers capture/fermeture/Auto-QTE sont contrôlés inchangés par SHA-256. L’installation personnelle 1.0.47.0 reste identique à son empreinte initiale.

ZIP final et documents vérifiés, installateur normal compilé, sans nouvelle installation isolée ni personnelle. Livrables : dist/FishaoCompanion-Setup-1.0.48-Windows-x64.exe et dist/FishaoCompanion-1.0.48-Windows-x64.zip. Preuves/empreintes : TestResults/fishdex-filters-package-verification.json. NU1900 subsiste ; aucun audit de vulnérabilités réussi annoncé, aucun commit/push/publication distante.


## Niveau automatique dans Farm — 1.0.49 (04/12/2026)

### Audit

Rapport complet : docs/FARM_LEVEL.md. Avant correction : boucle OCR 1 500 ms soumise au premier plan du jeu, aucune demande à l’ouverture de Farm, agrandissement central pouvant exclure le badge droit de l’image fournie. `player-level-observation` est une observation persistée dans Settings, pas une option. Le recalcul existant passe par Workspace.Reload/CurrentSession puis FarmPlanner.Rank ; aucun cache métier Farm à purger. L’incident historique n’a pas de trace d’acquisition individuelle permettant d’identifier la lecture exacte fautive.

La sauvegarde personnelle initiale contient déjà Profile.Level=40 et une observation niveau 40 / 2 % à 2026-12-04T19:20:05Z. La capture jointe prouve le décalage 39/40 à son instant, mais celui-ci n’était donc plus établi dans le profil sauvegardé au début des travaux. Les causes identifiées sont celles du parcours de reconnaissance/ouverture ; aucune trace historique de frames ne permet d’attribuer l’incident précis à un seul rejet OCR.

### Compilation

`scripts/build.ps1` final : réussite, zéro erreur et zéro avertissement C#. Avertissements NU1900 : source d’audit NuGet indisponible, aucun audit de vulnérabilités réussi annoncé. Version 1.0.49. Les compléments de validation ont conservé le code Core déjà couvert par la suite complète ; seules les gardes de contexte/annulation App et le diagnostic ont ensuite été précisés.

### Tests de non-régression

`scripts/test.ps1 -LogFileName farm-level-full.trx` : **2 623 réussis, zéro échec, zéro ignoré**. Nouvelle suite complète explicitement demandée. Nouveaux tests LevelVerificationTests : consensus propre à chaque ouverture, lecture absente/illisible/conflictuelle, cinq tentatives au maximum, annulation, fraîcheur/ordre/futur, 39→40 et 40→41, baisse et saut 39→89 refusés, initialisation du profil par défaut. FarmPlannerTests prouve pour 39→40 et 40→41 qu’une zone nouvellement débloquée entre réellement dans le classement et améliore le net avec les mêmes raretés. PlayerProgressTests préexistants conservés.

### Navigation et reconnaissance

Diagnostic isolé `--farm-level-checks --report TestResults/farm-level-ui.json --image <image fournie>` : **19 contrôles réussis**, services jeu/captures/ventes/Auto-QTE désactivés et profil synthétique distinct. Contrôles : quatre géométries/DPI (1280/96, 1920/96, 2560/144, 3840/192), géométrie invalide, ouvertures 39→40→41, niveau inchangé, profil modifié pendant Farm, options/raretés conservées, persistance après réouverture SQLite, échec et statuts, annulation et retour d’une ancienne lecture. Aucun OCR supplémentaire sur rechargement du modèle. Rendu `TestResults/farm-level-ui.png` inspecté : statut compact, filtres et deux cartes conservés.

Sur l’image réelle fournie, reconnaissance **niveau 40, XP 1 %**, trois lectures ciblées cohérentes. Banc final avant paquet : moyenne OCR 56,66 ms, maximum 112,88 ms ; consensus borné avec temporisation réelle obtenu en **2 357,71 ms / quatre lectures**. Relecture aux échelles d’image 150 % et 200 % : 40 / 1 % également. Ce temps est celui du rejeu local sur image, pas une mesure de bout en bout sur un passage de niveau en direct. Les images répétées du banc mesurent la temporisation et ne constituent pas une vérité terrain indépendante ni un consensus de frames live.

### Protection et limites

Sauvegarde fraîche cohérente SQLite via l’API backup, intégrité `ok`, sources et documentation conservées dans le dossier privé `.tools/farm-level-backup-20261204-202203` avant modification. Neuf fichiers sensibles de capture/fermeture/QTE/stockage comparés par SHA-256 à cette sauvegarde et inchangés : TestResults/farm-level-protected-files.json. Aucun changement de schéma SQLite, donnée personnelle, inventaire, FishDex, vente, historique ou calibration ; aucun service jeu activé sur le profil personnel par ces diagnostics. Pas d’installation personnelle, commit, push ni publication distante.

La région de lecture doit rester découverte ; si l’overlay, une autre fenêtre, le jeu réduit ou un contexte ambigu empêche la lecture, le dernier niveau reste affiché avec son statut. Les baisses et sauts de plusieurs niveaux sur un profil configuré sont conservateurs et nécessitent une correction explicite dans les réglages existants. La capture native avec overlay et les changements de DPI physiques ne sont pas validés par les tests d’image/simulation ; aucune fiabilité universelle revendiquée.

### Paquet

`scripts/publish.ps1` réussi : EXE autonome **1.0.49.0**. Diagnostic sur ce même EXE : 19 contrôles WPF réussis, OCR image niveau 40/1 % à 100/150/200 %, consensus en 2 350,71 ms / quatre lectures ; OCR seul moyen 48,71 ms, maximum 94,72 ms (TestResults/farm-level-package-ui.json). Smoke autonome réussi : 615 espèces, 1 230 prix, persistance, sauvegarde/restauration (farm-level-package-smoke.json). Les essais utilisent exclusivement des profils temporaires.

Livrables prévus et contrôlés par la vérification finale : dist/FishaoCompanion-1.0.49-Windows-x64.zip et dist/FishaoCompanion-Setup-1.0.49-Windows-x64.exe ; empreintes, version, contenu sans base/cache/capture privés et inclusion de FARM_LEVEL.md dans TestResults/farm-level-package-verification.json. Installateur construit via scripts/build-installer.ps1 ; aucun cycle installation/mise à niveau/désinstallation pour cette évolution, identité de test existante préservée. Installation personnelle explicitement exclue par la demande.


## Farm — priorité aux Fishbucks, 1.0.50 (04/12/2026)

### Cause et correction

FarmPlanner comparait les paiements FB/FC selon le seul net exprimé en FB, puis les FC comme budget et départage. L’alternative FC supprimait ainsi le coût en billets dans le net et gagnait systématiquement à équipement identique. Payments retient désormais le prix FB positif lorsqu’il existe, pour appâts et cannes. Les achats exclusivement FC et les accès payants conservent leurs autorisations/budgets. Aucun taux de conversion inventé, ni optimisation globale différente entre zones : le classement utilise les coûts effectivement retenus.

Donnée publique livrée : Cherry 79 FB ou 1 FC par lot de 40 ; 100 lancers demandent trois lots, donc désormais 237 FB d’appâts. Les FC d’un accès ou d’un autre achat exclusivement en pièces restent possibles. L’option FC conserve sa clé/valeur et reçoit une infobulle expliquant cette règle. Filtres, raretés, probabilités, inventaire et autres préférences inchangés.

### Compilation

`scripts/build.ps1` : réussite, zéro erreur/avertissement C#, NU1900 lié à l’index d’audit NuGet indisponible. Version 1.0.50. Aucun audit de sécurité réussi annoncé.

### Tests Farm

`scripts/test.ps1 -Filter 'FullyQualifiedName~Farm' -LogFileName farm-currency-tests.trx` : **95 réussis, zéro échec, zéro ignoré**. Six nouveaux cas : appât à double prix avec option FC activée/désactivée, canne à double prix, seuil de budget FC pour un achat exclusivement FC, classement Dough/Worms qui conserve les coûts FB et référentiel publié avec FC autorisés. Les contrôles existants d’accès, niveaux, raretés, coûts, probabilités et achats FC exclusifs passent. Suite complète non répétée : changement limité à la sélection du paiement Farm ; les 2 623 résultats complets précédents concernent la 1.0.49.

### Protection et livraison

Avant modification : sauvegarde privée fraîche des sources/documents concernés et copie cohérente SQLite via backup, intégrité ok (.tools/farm-currency-backup-20261204-204217). Aucune migration, modification des données personnelles, capture/OCR ou Auto-QTE. Pas d’achat en jeu, commit, push ni publication distante. Préparation sans installation personnelle, conformément à la restriction de la demande précédente toujours conservée pour cette livraison.

Fichiers produit : Core/FarmPlanner.cs et App/FarmView.cs (infobulle seulement), tests/FarmPlannerTests.cs, Directory.Build.props ; documentation CHANGELOG.md, AI_INDEX.md, TASKS.md et docs/MARKET_INVENTORY_FARM.md. Résultats finaux du paquet autonome et empreintes : TestResults/farm-currency-package-verification.json. Installateur compilé seulement ; aucun cycle d’installation/mise à niveau/désinstallation ni nouvelle validation de gameplay revendiqué.


Paquet autonome 1.0.50.0 vérifié : **19 contrôles WPF Farm/navigation réussis**, services jeu désactivés et profil synthétique distinct (TestResults/farm-currency-package-ui.json). Smoke persistance/sauvegarde/restauration réussi (farm-currency-package-smoke.json). Aucun parcours UI global répété ; l’interface produit change seulement par une infobulle. ZIP et installateur versionnés préparés : dist/FishaoCompanion-1.0.50-Windows-x64.zip et dist/FishaoCompanion-Setup-1.0.50-Windows-x64.exe. ZIP contrôlé par CRC, EXE/version/documents conformes, aucun fichier de base/capture/cache privé. Preuves et empreintes : TestResults/farm-currency-package-verification.json. Aucune installation personnelle effectuée.

## Ventes et étude QTE — 1.0.51, 04/12/2026

Périmètre : préparation sans installation personnelle, aucun stock historique corrigé et aucune entrée de jeu émise. Audit/architecture/causes/fichiers/limites dans docs/SALES_QTE_STABILITY.md.

### Ventes

- Sauvegarde SQLite personnelle en ligne fraîche dans .tools/sale-qte-151-baseline/companion.db ; integrity_check=ok et 14 tables. Sources/EXE autonomes précédents conservés ; aucun schéma modifié.
- Audit de 293 événements pertinents sur les copies personnelle/John/inventaire (49 + 180 + 64), sans modification. Les anciens journaux sont incomplets et ne prouvent pas la cause du premier clic Sell Longhorn.
- Rejeu Windows OCR de l’image Longhorn : EXE 1.0.50 → Uncertain ; nouveau lecteur → Success / 713 / Normal, nom et texte exacts. Le message était déjà correctement lu en RGB, puis mélangé au fond par le parseur. La quantité réellement vendue reste inconnue : aucun retrait rétroactif des cinq poissons sélectionnés dans l’overlay.
- Huit lectures RGB/header archivées rejouées : 3 résultats attendus retrouvés avant, 4 après ; aucun ancien résultat correct perdu. Quatre lectures restent non reconstruites par cette seule passe (quantités/contrastes manquants). Ne pas convertir ces nombres en taux réel ni en taux complet du pipeline. TestResults/sale151-corpus.results.json.
- Image réelle recadrée hors écran à 100/150/200 % : confirmation reconnue 3/3, temps de lecture 214,63 / 404,34 / 517,01 ms dans ce diagnostic. Une seule image redimensionnée, pas trois ventes indépendantes ni une validation native universelle des DPI. TestResults/sale151-scale-*.json.
- 30 contrôles WPF ciblés réussis et huit essais numériques Windows OCR réussis : archive privée, rejet de chemin hors identité autorisée, non-réécriture, confirmation/image visibles, correction explicite de quantité 1 → 2 retirant exactement deux unités, correction répétée refusée, historique/stock/statistiques et dialogues intégrés. TestResults/sale151-ui-verified.json et rendu -review.png inspecté. Fixture d’image blanche explicitement synthétique, pas une preuve du jeu.
- Nouveaux tests de noms/suffixes/segmentation/collision/ambiguïté et conservation de preuve ; transactions isolées, rollback à la deuxième écriture, variantes, quantités, concurrence/reprise/idempotence couverts par la suite existante. Zéro nouvelle vente réelle exécutée : taux réel de détection, quantité/variante, faux retraits, doublons et ventes manquées non estimables sur ce corpus.
- Contrôle WPF initial échoué parce que l’arbre visuel du dialogue n’était pas encore mesuré ; diagnostic corrigé avec UpdateLayout puis 30 contrôles réussis. Aucun parcours UI global répété.

### QTE

- Référence 1.0.39 figée et comparée au candidat avec hystérésis : 5 600 essais, sept scénarios, cadences 16/62 ms, âges 3–94 ms et pertes d’images. TestResults/qte151-stability.json conserve tous les échecs.
- Cohorte finale 16 ms, 560 essais par bras : victoires 213 → 245 ; reprises 14 026 → 9 540 ; messages estimés 924 813 → 970 921 ; inversions 4 896 → 5 904 ; maintien moyen 211,48 → 357,86 ms. Totaux influencés par les durées des essais. Simulation approximative et émetteur factice : aucun taux réel ni transport clavier réel mesuré.
- Candidat non déployé : le bénéfice global de réduction des commandes n’est pas démontré. Source FishingQte.cs identique à la référence sauvegardée ; LiveFishingQteMonitor inchangé. Resynchronisation manuelle, relâchements, gardes, arrêt et désactivation intégrale conservés. Aucun gain CPU natif annoncé.

### Vérifications techniques

- scripts/build.ps1 : compilation complète réussie, zéro erreur, avertissements NU1900 (audit NuGet indisponible). Un diagnostic que j’avais lancé via l’apphost sans runtime global bloquait initialement son EXE ; seul ce processus bin a été fermé, overlay personnel laissé ouvert. Compilation ensuite réussie ; diagnostics lancés par le runtime .tools/dotnet.
- scripts/test.ps1 : 2 648 tests complets réussis, zéro échec/ignoré ; TestResults/sale-qte151-final.trx et .log. Corpus privé explicitement fourni par FISHAO_SALE_REPLAY et étude par FISHAO_QTE_STABILITY_REPORT. La dernière adaptation suivante concerne uniquement la mesure de l’arbre visuel du diagnostic WPF ; nouveau build et diagnostic WPF réussis.
- Les contrôles finaux du paquet autonome, empreintes et données personnelles sont consignés ci-dessous après préparation. Aucune installation personnelle, commit, push ni publication distante.

### Paquet autonome et intégrité — résultats finaux 1.0.51

- EXE autonome 1.0.51.0 : 30 contrôles WPF ciblés, huit essais numériques OCR et smoke persistance/sauvegarde/restauration réussis. TestResults/sale151-package-ui.json et sale151-package-smoke.json. Aucun service de jeu démarré par les diagnostics.
- Banc demandé : cinq lancements isolés par EXE sur la même image entière. Ancien : 5 Uncertain / 5 ; nouveau : 5 Success / 5. Temps médian de processus complet 1 237,04 → 917,07 ms (moyennes 1 230,49 → 910,44 ms). Inclut démarrage/runtime et OCR ; ce n’est ni une mesure du chemin d’acquisition, ni cinq ventes indépendantes, ni un gain de réactivité en jeu. TestResults/sale151-performance.json.
- Base personnelle vérifiée en lecture seule : integrity_check=ok, aucune erreur foreign_key_check. Les 14 tables sont présentes ; aucune ancienne ligne métier supprimée ni modifiée (captures, tentatives, ventes, prix, référentiel et historiques). L’application personnelle est restée active : 65 nouvelles captures/tentatives et leurs journaux sont apparus entre les relevés. Deux anciennes valeurs Settings ont évolué pendant cette activité : overlay-zone-start et overlay-home-v4-3440x1392-custom ; les autres anciennes valeurs sont identiques, notamment FishDex, Auto-QTE, réglages/calibrations de fermeture. Les tests utilisent exclusivement des profils synthétiques séparés. Aucune restauration du profil personnel. TestResults/sale151-personal-integrity.json.
- Installation personnelle 1.0.50.0 conservée ; EXE de même SHA-256 que l’EXE autonome initialement sauvegardé. Aucun installateur exécuté sur ce profil. Contrôleur QTE de production et moniteur de directions inchangés.
- Livraison locale attendue : dist/FishaoCompanion-1.0.51-Windows-x64.zip et dist/FishaoCompanion-Setup-1.0.51-Windows-x64.exe. Contrôle CRC, manifeste sans données privées, version et empreintes dans TestResults/sale151-package-verification.json. Installateur compilé seulement : cycle installation/mise à niveau/désinstallation non répété. Aucun commit/push/publication distante.

## Cadrage initial du programme — 05/12/2026 (avant audit complémentaire)
Lecture ciblée du code/navigation/schéma/sauvegardes et git status exécutée. Documentation seule : docs/EVOLUTION_PROGRAMME.md. Aucun build, test ou contrôle WPF exécuté ; audit phase 0 partiel. Aucun changement personnel.


## Phase 0 — audit complémentaire du 05/12/2026
- Compilation initiale/finale scripts/build.ps1 : réussies, 0 erreur. Dernière compilation : sept avertissements NU1900 ; aucun nouvel avertissement C#.
- Suite initiale : 2 648 réussis ; suite finale scripts/test.ps1 -LogFileName phase0-final.trx : 2 658 réussis, 0 échec, 0 ignoré. Dix nouveaux tests BackupProtectionTests (WAL, concurrence, préservation, erreur et absence de suppression).
- Protection : copie SQLite fraîche integrity_check=ok / FK=0 / schéma=1 ; 42 anciennes sauvegardes copiées avec empreintes concordantes et contrôlées ; copies privées .tools uniquement.
- WPF : diagnostic sur copie, services de jeu/réseau désactivés ; sept pages rendues, géométrie d’accueil restaurée ; inspection native de la carte de rétention et enregistrement de sa préférence sans nettoyage. Rapports/captures TestResults/phase0/ui-final* et ui-baseline*.
- Performances : données et protocole détaillés dans docs/PHASE0_AUDIT.md. Référence CPU isolée élevée conservée comme limite, aucune extrapolation en jeu. Capture/OCR : une image qualifiée, 30 persistances/dix OCR des mêmes pixels ; aucun taux réel ni fermeture live mesurés.
- DDL proposé : 25 contrôles isolés réussis, preuve .tools/phase0-ddl-check/results.json ; pas de marqueur de migration ni raccord à Store.Migrate.
- Probes Store : Backup et Restore acceptent actuellement une violation FK sur copie, défaut reproduit et non masqué ; un scénario WAL de restauration réussit, sans garantie générale ni test de coupure électrique. .tools/phase0-store-probes/results.json.
- Audit NuGet réseau --include-transitive --vulnerable --no-restore : code 0, aucune vulnérabilité connue signalée (TestResults/phase0/nuget-audit-direct.json). NU1900 reste le résultat du chemin restreint de compilation.
- Contrôle ciblé des 212 fichiers suivis : aucun fichier binaire ni motif de secret recherché détecté ; pas une certification exhaustive. Copies/rapports privés exclus par Git.
- Installation 1.0.50.0 conservée ; sources 1.0.51 avec correctif de nettoyage non déployé. Aucun jeu, installation, restauration/migration personnelle, suppression de sauvegarde, commit, push ni publication.
- Statut : phase 0 partiellement validée, réserves et critères de poursuite dans docs/EVOLUTION_PROGRAMME.md. Rapport détaillé docs/PHASE0_AUDIT.md et spécification docs/PHASE0_SQLITE.md.


## Phase 0 bis — livraison 1.0.52

Voir [rapport de consolidation](docs/PHASE0BIS_CONSOLIDATION.md). Sources 1.0.52, schéma v1 conservé, installation personnelle inchangée. Sauvegarde/restauration renforcées, garde avant écriture, maintenance sans écrasement des paramètres restaurés. 2 689 tests complets réussis ; 44 contrôles DDL/prototype, trois arrêts abrupts récupérés, 13 contrôles WPF de consolidation et diagnostics du paquet réussis. Audit NuGet réseau finalement abouti sans vulnérabilité connue signalée ; NU1900 restreint documenté. CPU au repos non amélioré de façon démontrée ; navigation totale améliorée, sous-temps et limites conservés dans le rapport. Aucun jeu, migration/restauration personnelle, suppression de sauvegarde, installation, commit, push ni publication distante.

## Contrôle final de conservation et artefacts

Les 42 copies protégées dans `.tools/phase0-personal-snapshot/existing-backups` sont intactes par SHA-256. Dans le dossier actif, 30 des fichiers initialement relevés ne sont plus présents ; les douze restants ont la même empreinte et le dossier contient actuellement 18 sauvegardes. Aucune commande de cette intervention n’a supprimé une sauvegarde source. La cause externe n’a pas été instrumentée ; le nettoyage de l’ancienne installation est compatible avec ce constat, sans être démontré. Aucune restauration personnelle n’est effectuée pour masquer cet écart. Preuves privées : preservation-final.json et source-backup-drift.json.

EXE personnel toujours identique, version 1.0.50.0. Paquets locaux préparés : `dist/FishaoCompanion-1.0.52-Windows-x64.zip` et `dist/FishaoCompanion-Setup-1.0.52-Windows-x64.exe`. ZIP contrôlé (43 entrées, intégrité, exclusion des données privées et des chemins personnels), installateur compilé sans installation. SHA-256 ZIP : 3919c6b36a6e3934f39ffc1c5fe0dd5c8e519dfd35340d2bad1ff949cb89f68a ; installateur : A482A2C1FBE6159DFE8CC05B42DBB0F6FD71197AF267F44000A8C56A7DFD56B4. L’installateur n’a pas subi de nouveau cycle installation/désinstallation : aucune identité de test existante n’a été supprimée.

## Phase 1 — 1.0.53, livraison locale du 05/12/2026

- Compilation Release et publication autonome réussies. Suite complète : **2 724 réussis, 0 échec, 0 ignoré** (`phase1-full.trx`, `phase1-full.log`) avec le corpus privé explicitement activé. 28 nouveaux tests JournalTests et 7 SaleOcrSuggestionTests. Contrôles ciblés : 145 réussis après correction des deux premiers échecs (table auxiliaire v1 autorisée comme auparavant ; répétition synthétique utilisant le même horodatage).
- Rejeu structuré OCR : **11 cas**, 5 reconnus par la référence historique 1.0.50, 6 par le parseur courant, aucun ancien cas réussi dégradé. Le cas supplémentaire est une récupération déjà démontrée en 1.0.51, pas un nouveau gain de phase 1. Aucune nouvelle vente réelle et aucune mesure de taux réel. Rapports privés `.tools/phase1-sale-replay*`.
- EXE autonome **1.0.53.0** : **16 contrôles WPF** de phase 1 réussis (`phase1-package/checks.json`), **30 contrôles WPF ventes** et **8 essais numériques OCR** réussis (`phase1-package/sales.json`). Image historique Longhorn reconnue Success / FishId 713. Smoke persistance/sauvegarde/restauration v1 réussi. Services de jeu désactivés ; données de contrôle synthétiques ; aucune vente exécutée. Les tests de l’observateur natif existant invalident leur contexte synthétique ; ils ne prouvent pas une réussite réelle.
- Inspection visuelle des quatre captures : colonnes Variante/Origine et en-têtes élargis, minima/défilement horizontal, sélection sombre locale, deltas colorés. Les captures finales du paquet sont dans `outputs/phase1-1.0.53/` ; galerie `index.html`. Bannière et fichiers QTE/capture/fermeture de production non modifiés par cette phase.
- Migration de **la copie d’audit existante** réussie dans `.tools/phase1-migrated-snapshot`. **14 tables historiques conservées**, hors seule ligne de version 2 ajoutée à DatabaseMigrations ; **26 tables** au total, **1 OpeningBalance**, **0 nouvel événement Catch/Sale**. La source et `pre-migration-v1.db` ont la même empreinte SHA-256 `bf9e0b79b25becac3ea1995d2e8686d1d99c24bb01c8f90678f4b745ae626524`. Rapports `phase1-copy-migration.json` et `phase1-migration-preservation.json`. Rollback de migration, époques après restauration, concurrence, compensation et incohérences testés sur profils synthétiques uniquement.
- ZIP autonome contrôlé : **43 entrées**, racines EXE/assets/docs/licenses, aucune base/FCP/cache privé ; EXE de l’archive identique à l’EXE testé. Installateur compilé, **non exécuté** pour cette livraison ; plomberie inchangée, pas de nouveau cycle d’installation.
- ZIP `dist/FishaoCompanion-1.0.53-Windows-x64.zip`, SHA-256 `dd39f811e0721aace6e704a7a326cb422feedb45595be8db04172b63a0bcd32e`.
- Setup `dist/FishaoCompanion-Setup-1.0.53-Windows-x64.exe`, SHA-256 `b9fec48417a5d11a8e7b61b392eece72ac8a033d43b21fce6d9f3d7938a77ac0`.
- EXE autonome SHA-256 `5c0748bffcfad228c3466cf1707f8bd2d04e71e16e26096b151efb399d891375`. Détail des tailles/empreintes : `phase1-delivery.json`.

Limites : journal et rapprochement transactionnel activés sur copies v2 uniquement ; ancien profil v1 sans migration automatique. Miniatures non activées comme classificateur faute de corpus annoté démontrant leur efficacité ; suggestions jamais suffisantes pour déduire du stock. NU1900 dans la restauration NuGet réseau restreinte, ce contrôle ne constitue pas un nouvel audit de vulnérabilités réussi. Aucun jeu, migration/restauration/installation personnelle, suppression de sauvegarde, commit, push ni publication distante effectués. Les copies privées antérieures sont conservées.

## Phase 2 — 1.0.54, livraison locale du 05/12/2026

- **2 755 tests complets réussis, 0 échec, 0 ignoré** (`phase2-full.trx`, `phase2-full.log`), dont **31 nouveaux cas** StatisticsTests. Sessions automatiques/manuelles, inactivité, activité différée, corrections/fusion/séparation, intervalles observés/estimés/déclarés et inconnus, filtres, première découverte FishDex, FB/FC, allocations, idempotence, contre-écritures, exclusion des imports, lots et anciennes Sales, rollback, v1 conservé. Tests ciblés intermédiaires : 52 puis 58 réussis ; le dernier test de graphique inconnu est inclus dans la suite complète.
- Compilation Release et publication autonome réussies. Un premier build était bloqué par le diagnostic Codex 15920 de la phase précédente, identifié par son chemin puis arrêté ; aucune instance personnelle ciblée.
- EXE autonome **1.0.54.0** : **30 contrôles WPF de phase 2** réussis (`phase2-package/checks-final.json`) : sept sections, filtres, comparaison, renommage/correction, mise à jour après fermeture du formulaire, dépense FC, cache partagé, projection seulement après validation métier, coûts non attribuables distincts de zéro, retour à la bannière avec dimensions conservées.
- **30 contrôles WPF partagés v1** réussis (`phase2-package/v1-final.json`), incluant affichage immédiat d’un montant inconnu et correction dans les statistiques. Aucun rejeu d’image, nouvelle étude de reconnaissance ni vente réelle : ce diagnostic exerce des callbacks/UI synthétiques et conserve le profil personnel hors du test.
- Smoke du paquet réussi : 615 espèces, 1 230 prix, persistance et sauvegarde/restauration v1 sur profil temporaire (`phase2-package/smoke.json`). Aucun nouvel essai du jeu, Auto-QTE, capture ou fermeture de poisson.
- Inspection des huit captures synthétiques : vue d’ensemble, sessions, comparaison, performances, zones/appâts, raretés/variantes, finances FB/FC et FishDex. Corrections : précision d’origine des dates conservée en cas de renommage, actualisation après Loaded, échelle des pourcentages fixée à 100, graphiques totalement inconnus indisponibles, coûts sans attribution affichés « Non attribuable ». Le premier contrôle de reprise de vue exigeait d’attendre Loaded ; rapport candidat conservé dans `checks-before-idle-fix.json`.
- Durées et dénominateurs exhaustifs des fixtures sont **synthétiques**. Le flux réel actuel fournit des instants de capture, pas une durée active continue ni tous les échecs. Sans preuve, les taux restent inconnus. Le contrôleur de production, l’acquisition et la fermeture restent hors modification. Aucun gain de taux/performance en jeu revendiqué.
- Schéma v2 existant réutilisé : **aucune nouvelle table ou migration de schéma**. Income/Expense et compensations exclusivement financières exclus du compteur de révision du stock ; inventaire et montants ne sont pas corrigés deux fois. Anciennes captures/transactions conservées, allocations corrigées avec preuves avant/après.
- ZIP autonome contrôlé : **43 entrées**, EXE identique au paquet testé, racines EXE/assets/docs/licenses, aucune base/FCP/cache/profil privé. Installateur compilé, **non exécuté**. Aucun cycle d’installation personnelle.
- ZIP `dist/FishaoCompanion-1.0.54-Windows-x64.zip`, SHA-256 `bedf5b320e7b3ad5938b62f51c980525ba089dee9a5a44f22c4838b018dc29de`.
- Setup `dist/FishaoCompanion-Setup-1.0.54-Windows-x64.exe`, SHA-256 `7a969ff72184b2a2cf6c4a629590447d37153b59f45435daca8a24083112ad51`.
- EXE autonome SHA-256 `8d8f3165e4294d5814d42dabb087d0c2f336fec11fe48e9efe689d37f48540fc`. Détail : `phase2-delivery.json`. Galerie : `outputs/phase2-1.0.54/index.html`.

Limites : bénéfice réalisé par lot indisponible sans coût de revient attribué ; dépenses non observées non inventées ; transactions sans attribution démontrée exclues des filtres concernés avec signalement ; temps déclaré/estimé distinct du temps observé. Les écritures transactionnelles restent sur copies v2 isolées ; lecture v1 et anciens chemins conservés. NU1900 dans la restauration réseau restreinte : métadonnées NuGet indisponibles sur ce chemin, pas de nouvel audit réseau revendiqué. Aucun profil personnel migré/restauré/installé, aucune sauvegarde privée existante supprimée, aucun jeu, commit, push ou publication distante effectué.

## Phase 3 — 1.0.55, livraison locale du 05/12/2026

Fonctionnalités : six objectifs Farm et complétion Normal/Shiny distincte, comparaison avec Core.Statistics ; poignée et huit cartes sous la bannière personnalisée ; observation passive des échecs sur images déjà acquises, enregistrement idempotent sans stock, découverte ou revenu. Aucun émetteur natif Échap pour les échecs. Décisions et limites : docs/PHASE3.md.

### Compilation et tests

- `scripts/build.ps1` : réussite, 0 erreur, 7 avertissements NU1900 ; `TestResults/phase3-build.log`.
- Tests ciblés intermédiaires : **60 réussis**, `phase3-targeted.trx`.
- Suite complète après les corrections métier finales : **2 778 exécutés, 2 778 réussis, 0 échec, 0 ignoré** ; `phase3-full.trx`. Ajouts : classements distincts, données inconnues, Normal/Shiny, cadence justifiée, titre strict et négatifs, déduplication, contexte, transport simulé et enregistrement v1/v2 sans stock/revenu. Les derniers gardes App (désactivation avant callback et géométrie après OCR) ont ensuite été compilés dans le paquet.
- `scripts/publish.ps1 -OutputDirectory .tools/phase3-release-1.0.55` : réussite. NU1900 signale les métadonnées d’audit NuGet inaccessibles ; aucun nouvel audit de vulnérabilités réussi n’est revendiqué.

### Interface du paquet et compatibilité

- EXE autonome 1.0.55.0 : **36 contrôles WPF réussis** sur profil synthétique v2 isolé, plus réouverture avec une nouvelle connexion et état déplié restauré. Bannière/portrait immobiles au déploiement, largeur/position conservées, huit cartes et retours internes, pas de Reload du Workspace, largeurs 620/900 DIP, navigation défilante en bord inférieur, six objectifs Farm et navigation Shiny exacte. `TestResults/phase3-package/checks.json`.
- Rendus WPF 96/144 DPI, dix captures synthétiques inspectées ; pas de validation sur tous les moniteurs physiques. Galerie : `outputs/phase3-1.0.55/index.html`. Services de jeu et réseau désactivés dans ces contrôles ; aucun appui envoyé.
- Smoke du même EXE sur profil temporaire v1 : catalogue, persistance, sauvegarde et restauration réussis. `phase3-package/smoke.json`. Tests métier supplémentaires sur v1/v2 ; aucune migration ou restauration personnelle.

### Reconnaissance des échecs : preuve et réserve

Le premier rejeu de l’image fournie a retourné `THE FISH ESCAPO!` puis `THE FISH ESCAPEDI`, initialement rejetés (`phase3-ui/checks.json`). La forme complète ESCAPEDI, point d’exclamation lu I dans cette passe OCR, est désormais admise exactement et couverte par test ; ESCAPO reste rejeté. Le second rejeu a rencontré FileNotFound : le fichier temporaire n’était plus présent, et la pièce jointe persistante ne contient que le texte (`phase3-ui/checks-final.json`). Le diagnostic final du paquet omet donc l’image et retourne une liste FailureImageReplay vide. **Aucune réussite finale multiscale d’image n’est annoncée.**

L’image est un titre recadré ; contexte complet, présence/absence de menus concurrents et détection réelle ne sont pas validés en jeu. La fermeture ciblée par Échap passe uniquement les tests avec émetteur simulé et reste non raccordée aux entrées natives. Aucun nouveau taux réel, gain CPU/capture ou fiabilité universelle annoncé.

### Paquets et conservation

- ZIP : **43 entrées**, liste limitée à EXE/assets/docs/licenses, aucune base, FCP, PDB ou cache/profil privé ; empreinte de l’EXE dans le ZIP identique au binaire testé.
- ZIP `dist/FishaoCompanion-1.0.55-Windows-x64.zip`, SHA-256 `F9C4F8BFFCA4C9C07742E4140064CCEA08FD965A9B19544B34AB7B217FF0EDCF`.
- Setup `dist/FishaoCompanion-Setup-1.0.55-Windows-x64.exe`, SHA-256 `76815A31179953A784F9BE0F5F6EA576C6ED528CF902EB3EAED72E5C28C74C3A` ; compilation Inno Setup réussie, **installateur non exécuté**.
- EXE testé SHA-256 `DB423DA5D52276732521AB9FC4735645FDF514BA3C7B7DE6D875F2455339BD98`. Détail automatisé : `TestResults/phase3-delivery.json`.

Profil et Guides demeurent des destinations futures explicites. Rentabilité horaire indisponible sans cadence justifiée ; probabilités Shiny inconnues non remplacées par celles du Normal. Installation personnelle, données, calibrations et sauvegardes conservées ; contrôleur QTE inchangé. Aucun jeu, commit, push ou publication distante effectué.


## Phase 4 — 1.0.56 — 05/12/2026


### Résultats définitifs du paquet autonome

- Compilation Release et publication autonome réussies ; **2 799 tests complets réussis**, aucun échec (phase4-full.trx). Le premier lot ciblé comptait 53 réussites ; la suite finale inclut 19 tests de recommandation et 37 tests InventorySync/Journal.
- **87 contrôles WPF réussis** : 40 sur v1, 47 sur v2. Quatre onglets et Synchroniser visible, seuils 80/90/95/100, sélection masquée, graphique à la demande, navigation Market/FishDex/À vendre, actualisation stock/annulation, intégrité SQLite explicite, export par liste blanche et sauvegardes. Rapprochements complets/partiels et leurs compensations validés sur copie v2. Aucun scanner ni clic de jeu réel exécuté.
- Banc de 408 variantes synthétiques : 21 sauts de défilement, moyenne 41,94 ms et maximum 55,32 ms sur cet hôte ; lignes réalisées bornées, aucun graphique par ligne invisible. Ce banc ne mesure ni latence utilisateur complète ni performance universelle. Prix absents conservés comme inconnus.
- Rendus WPF inspectés à 620/900 DIP et 96/144 DPI (144 : rendu hors écran, pas un changement de DPI physique). Galerie : outputs/phase4-1.0.56/index.html. Miniatures via le composant/cache existant ; profils isolés sans réseau, donc pictogrammes de repli dans les démonstrations.
- Rejeu du titre original : reconnu à 100 %, 150 % et 200 % ; échec conservé à 75 % (texte illisible). Formes THE FISH ESCAPED! et THE FISH ESCAPEDI admises ; THE FISH ESCAPO! rejetée par le test négatif. **Titre recadré uniquement**, aucune preuve de fenêtre entière ni fermeture native.
- Smoke du paquet : persistance et sauvegarde/restauration réussies sur profil temporaire synthétique uniquement. Aucun profil personnel restauré.
- Simulateur : 5 600 essais hors ligne réutilisant le banc existant, reproductibilité vérifiée, durée/commandes/commandes par seconde/redondances rapportées. Les tests de sécurité existants restent dans la suite complète ; aucun transport natif ajouté.
- Audit NuGet ciblé tenté une fois : restauration/service indisponible, NU1900 ; **aucune conclusion d’absence de vulnérabilité**. Avertissements xUnit2031 préexistants et message VSTEST_ARTIFACTS_DIRECTORY conservés dans les logs.

Les données, réglages, calibrations, géométries, installation personnelle et 42 copies protégées antérieures n’ont pas été modifiés par cette intervention. Les corrections préexistantes de phase 3 ont été conservées. Aucun commit/push/publication distante.

Preuves : TestResults/phase4-full.trx, phase4-build.log, phase4-publish.log, phase4-smoke.json, phase4-nuget-audit.json, phase4-qte-simulation.json ; outputs/phase4-1.0.56/checks-package.json. Empreintes finales dans TestResults/phase4-delivery.json.

### Paquets et empreintes définitifs

- `FishaoCompanion.exe` : 172530238 octets ; SHA-256 `8621af08ee6a98d298452b38bbf89c8cd189c019f2bbc5234331d729520ab2f8`.
- `FishaoCompanion-1.0.56-Windows-x64.zip` : 70633729 octets ; SHA-256 `77af3b1a3232b02ef54437828447673100548a15065b0d00a719c670b55676ec`.
- `FishaoCompanion-Setup-1.0.56-Windows-x64.exe` : 50549621 octets ; SHA-256 `1ff23bb4a71ce001b3464bb50d5e0f996d0e79c8b76657fae4912a000047457d`.

ZIP : 44 entrées, aucune donnée privée détectée, exécutable identique à celui des 87 contrôles WPF. Installateur compilé ; cycle installation/désinstallation non exécuté. Aucune installation personnelle.


# Phase 5 — 1.0.57

## Validation finale — 05/12/2026

- Compilation Release et publication autonome réussies ; 10 tests ciblés puis **2 809 tests complets réussis** (phase5-full.trx).
- **52 contrôles WPF du paquet réussis**, 26 par profil v1/v2 : carte d’accueil, six catégories, six articles, favoris ajout/retrait et réouverture SQLite, recherche/accents/sans résultat, navigation À vendre et Shiny, retour et largeurs bornées. Les captures couvrent les autres parcours visuels demandés avec rendus 96/144 DPI hors écran ; aucun changement physique de DPI validé.
- 25 articles réellement rédigés, dix catégories ; catalogue inclus dans assets/guides.json, lecture locale sans téléchargement. Les contrôles de structure ne prouvent pas l’exactitude des faits : revue documentaire distincte dans GUIDE_SOURCES.md.
- Encadrés stock/recommandations, niveau ancien ou inconnu, FishDex, statistiques et catalogues existants. Farm reste calculé à la demande dans sa page, sans nouveau moteur. Réouverture de la base testée pour les favoris ; aucun redémarrage Windows requis ni validé.
- Limites conservées : aucune validation réelle de disponibilité des quêtes, possession du matériel ou achats FC ; récompense arbre contradictoire affichée, calendrier événementiel non vérifié. Réserves de phase 4 maintenues sans nouvelle étude. NU1900 et avertissements xUnit préexistants dans les logs, aucune conclusion de sécurité nouvelle.
- Aucun profil personnel ni copie protégée modifié, aucune installation/migration/restauration personnelle ou action de jeu. Aucun cycle d’installation/désinstallation effectué.

Paquets : dist/FishaoCompanion-1.0.57-Windows-x64.zip et dist/FishaoCompanion-Setup-1.0.57-Windows-x64.exe. Empreintes et contrôle du contenu dans TestResults/phase5-delivery.json.

### Empreintes finales 1.0.57

- `FishaoCompanion.exe` : SHA-256 `ea43b06260583ff891b8d40ed8b91303dd5d45370abf6f6a40b3bf7a3179f6dd`.
- `FishaoCompanion-1.0.57-Windows-x64.zip` : SHA-256 `d22cf107d98e6c0f07908d17722faab3493edd1f54cc766765c9de1d1d753830`.
- `FishaoCompanion-Setup-1.0.57-Windows-x64.exe` : SHA-256 `4c5ad8885e8ff961db82d767dade143d5eea11e39beedba9fa565021f8eab27a`.

ZIP : 47 entrées, référentiel exact inclus, aucune base/capture/cache privé ; EXE identique au paquet WPF testé. Installateur compilé sans cycle d’installation.

## Phase 6 — 1.0.58, livraison candidate du 05/12/2026

**Prêt avec réserves non bloquantes, pour installation personnelle après autorisation.** Rapport structuré : [docs/PHASE6_DELIVERY.md](docs/PHASE6_DELIVERY.md), preuves consolidées TestResults/phase6/delivery.json.

- Release et autonome x64 réussis ; **2 810 tests découverts/exécutés/réussis, 0 échec/ignoré**, VSTest 16 s, phase6-full-final.trx. 88 tests ciblés initiaux puis un nouveau cas de concurrence pendant migration. Nouvel audit NuGet officiel direct/transitif réussi : aucune vulnérabilité connue signalée le 05/12/2026. NU1900 restreint et avertissements xUnit préexistants conservés, aucune mise à niveau de dépendances.
- **1 081 assertions WPF** du paquet final, dont 729 Marché (boucles par ligne), et **73 assertions supplémentaires du ZIP extrait**. v1/v2 ; huit pages, journal, rapprochements, ventes, FishDex, six objectifs Farm, sessions/finances, Guides et sauvegardes. 20 vues de galerie, variantes 96/120/144/192 DPI hors écran ; aucune validation physique multi-DPI ou de jeu.
- Deux corrections produit : recommandations et curseur commun actualisés au retour de l’inventaire et à péremption, Guides absents/invalides traités localement sans perte de favoris. Quatre diagnostics historiques adaptés aux sections repliées et aux huit cartes, assertions métier conservées. Rejeu du titre OCR inchangé : 100/150/200 % positifs, 75 % négatif ; fenêtre entière non validée. Fermeture native des échecs toujours non raccordée ; 5 600 simulations QTE réutilisées, contrôleur inchangé.
- Migration synthétique : égalité de chaque ligne héritée hors ajout de version, 26 tables, stock Normal/Shiny et inconnus préservés, OpeningBalance sans nouvelle capture. Arrêts brutaux après DDL/avant commit, nouvelle destination après échec, refus destination/source incompatible et espace simulé insuffisant ; source conservée. Concurrence sérialisée. Sauvegardes/restaurations v1/v2 après migration : toutes lignes conservées, seule époque v2 renouvelée.
- Les 42 copies protégées sont intactes par SHA-256 et SQLite/FK. La base personnelle reste active et évolutive ; aucune restauration pour annuler ses changements. Erreur d’agrégation Python tuple/liste corrigée puis contrôles réexécutés ; rapport candidat conservé.
- Cycle Inno **réussi** avec identité unique : neuf, réinstallation, mise à niveau 1.0.57 → 1.0.58, v1 sans migration silencieuse, migration explicite sur copie puis v2, désinstallation. Réglages, profils et fichier non géré conservés. EXE/processus personnels conservés, zéro processus de test abandonné. Normal Setup compilé, non exécuté sur l’identité personnelle.
- ZIP : **49 fichiers autorisés**, toutes empreintes conformes après extraction, ressources Guides 25/10. Démarrage hors dossier de développement, réouvertures v1/v2, persistance et sauvegardes réussis. Aucun profil/base/capture/cache privé dans les paquets. EXE et Setup **non signés**.
- CPU stabilisé comparatif sur même fixture, 16 cœurs logiques : inventaire final ~5,2 ms CPU/s à la première ouverture puis 0 à la réouverture ; pas de régression significative identifiée sur les pages comparables. Guides complémentaire après 5 s : ~0,019 % CPU machine moyen, maximum fenêtre ~0,095 %. Seuil, 15 mesures : 22,82 ms moyens / 32,24 ms maximum, Dispatcher/layout inclus. Mémoire privée v1 ~97 → 193 → 171 Mio (stabilisée/navigation/retour), essai court sans preuve d’absence de fuite. Pics initiaux et conditions conservés dans le rapport, aucun gain réel en jeu revendiqué.

Paquets : dist/FishaoCompanion-1.0.58-Windows-x64.zip et dist/FishaoCompanion-Setup-1.0.58-Windows-x64.exe. Empreintes complètes dans docs/PHASE6_DELIVERY.md et TestResults/phase6/delivery.json. Galerie : outputs/phase6-1.0.58/index.html. Procédure future : docs/PERSONAL_UPGRADE.md ; capacités : docs/COMPATIBILITY_V1_V2.md.

Installation réellement lue : **1.0.55.0 / v1**, conservée. Aucun jeu, migration/restauration/installation personnelle, suppression de sauvegarde, commit, push ni publication distante. Un essai UI Automation natif a expiré sans interaction validée ; il n’est pas compté dans les réussites. Les essais auxiliaires du banc WPF sont conservés séparément et la version corrigée réussit.

## Consolidation supplémentaire 1.0.61 — 06/12/2026
Délai simulé configurable et invalidation de demande consolidés ; worker libéré après annulation. Compilation réussie, 58 tests ciblés réussis, rejeu privé et contrôle WPF isolé réussis. Transport natif absent, aucune installation personnelle. Voir docs/ESCAPED_CONSOLIDATION.md et .tools/escaped161-private.


58 tests en 575 ms ; 21 assertions WPF isolées. Rejeu OCR : canne 75/100/150/200 % positives ; compétences 100/200 % positives, 75/150 % refusées. Preuves replay.json et ui.json privées. Aucun benchmark de latence ni essai réel. La suite globale n'est pas répétée : changement limité à la porte des échecs et au lancement du worker ; tests de fermeture réussie inclus dans le filtre.


Livraison locale vérifiée : publication autonome 1.0.61, ZIP extrait 51 fichiers autorisés avec SHA-256 conformes, EXE extrait : 21 contrôles WPF réussis. Setup compilé, non exécuté ; manifeste dist/escaped-consolidation-1.0.61/SHA256.json. Installation personnelle non modifiée. Autorisation utilisateur ultérieure : tests directs en jeu utiles à la détection via contrôle PC ; aucun essai réel effectué dans cette livraison, aucune extension à des lancers automatiques ni installation.

