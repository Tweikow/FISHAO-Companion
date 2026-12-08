# FISHAO Companion

## Consolidation des échecs — candidate 1.0.60, 06/12/2026
- Lire docs/ESCAPED_CONSOLIDATION.md. Cette candidate remplace la candidate de reconnaissance 1.0.59 ; conserver la fiche visuelle 1.0.59 installée. Diagnostics des étapes en mémoire uniquement, transport natif absent et simulation isolée. Règles publiques consultées, aucune exception applicable établie. Aucune installation personnelle sans nouvelle autorisation explicite.


## Échecs ciblés — candidate 1.0.59, 06/12/2026
- Lire docs/ESCAPED_RECOGNITION.md. Reconnaissance dédiée des dialogues compacts, titre ET explication requis ; transport Échap toujours simulé, aucun déploiement natif. Candidate séparée de la version visuelle déjà installée. Aucun profil personnel modifié.


Application Windows personnelle en français pour **fishao.net uniquement**. Le cahier des charges est conservé dans `docs/SPECIFICATION.md`. Lire `AI_INDEX.md` avant toute modification.

## Installation personnelle finale — 06/12/2026
- L’autorisation explicite ultérieure d’installation et de migration remplace les exclusions personnelles des phases ci-dessous pour cette livraison. Transition 1.0.55 → 1.0.58 vérifiée, migration vers un dossier v2 distinct effectuée, puis correctif visuel demandé installé en 1.0.59. Voir docs/PERSONAL_UPGRADE.md et TestResults/personal-1.0.58/report.md (privé).
- Profil actif : nouveau dossier `%LOCALAPPDATA%/FishaoCompanion-v2-<date>`, chemin exact dans le rapport privé, sélectionné par le raccourci Bureau avec `--data-dir`. Lancement sans cet argument = ancien profil v1 ; ne pas confondre les deux. Original v1, archives, anciennes sauvegardes et copies protégées conservés ; aucune rétrogradation en place.
- Fiche Inventaire structurée selon la maquette : paragraphes techniques gris/jaunes retirés, projections et graphique existants conservés, hauteur bornée avec défilement interne. Aucun changement de contrôleur QTE ni action de jeu pendant la livraison.

## Phase 6 — 1.0.58
- Lire docs/PHASE6.md, docs/COMPATIBILITY_V1_V2.md et docs/PERSONAL_UPGRADE.md. Consolidation et livraison sur profils isolés ; aucune installation/migration/restauration personnelle, suppression de sauvegarde, action de jeu ou modification du contrôleur QTE.
- Identité d'installation de test unique, aucun remplacement des anciennes identités. Recommandations recalculées au retour de vue ; Guides absents/invalides traités localement. Procédure personnelle préparée seulement.

## Phase 5 — 1.0.57
- Lire docs/PHASE5.md et docs/GUIDE_SOURCES.md. Guides locaux inertes, favoris Settings, projections existantes uniquement ; dates documentaires distinctes des prix.
- Aucun jeu, installation/migration/restauration personnelle, suppression de copie protégée ou changement QTE. Sources consultées explicitement, aucun navigateur automatique.

## Phase 4 — 1.0.56
- Lire docs/PHASE4.md. Inventaire compact, recommandation commune Core.SaleRecommendations (3 jours distincts, prix ≤ 6 h), Profil interne et diagnostics sur preuves. Préserver la bannière/poignée/huit cartes et le contrôleur QTE.
- Travail sur profils synthétiques v1/v2 uniquement ; aucune installation/migration/restauration personnelle, suppression de copie privée ni action de jeu. Fermeture des échecs simulée uniquement ; titre OCR privé dans .tools/phase4-private.

## Phase 3 — 1.0.55
- Lire docs/PHASE3.md. Nouvelle référence d’accueil : bannière personnalisée conservée, poignée et huit cartes en dessous ; remplace la barre/menu principal antérieurs. Géométrie compacte, navigation et pages indépendantes. Profil/Guides restent des destinations explicites futures.
- FarmObjectives réutilise FarmPlanner et Core.Statistics ; aucune probabilité Shiny fabriquée, aucune renormalisation, aucun taux horaire sans cadence justifiée.
- Échecs : observateur opportuniste sur images existantes, Attempts idempotents, coûts inconnus et aucun stock/FishDex/revenu ajouté. Échap validé uniquement avec émetteur simulé ; aucun déploiement natif ou essai de jeu autorisé. Aucune installation/migration/restauration personnelle ni suppression des copies privées.

## Phase 2 — 05/12/2026
- Lire docs/PHASE2.md. Sessions/finances sur copies v2 uniquement ; aucune table/migration supplémentaire, profil personnel et installation exclus. Aucun changement de bannière, capture/fermeture, QTE, calibration ou géométrie personnelle.
- Core.Statistics est la projection commune ; ne pas sommer Sales unitaires et lots financiers, confondre estimations et flux confirmés, ni calculer des taux sur une durée/couverture inconnue. StockEventPredicate exclut les écritures uniquement financières de InventoryRevision. Corrections de sessions par associations tracées, sans modifier les captures originales.

## Consolidation 1.0.52 — phase 0 bis
- Lire docs/PHASE0BIS_CONSOLIDATION.md et docs/DATA_SAFETY.md. Schéma v1 uniquement ; DDL v2 proposé/testé, non activé.
- Sauvegardes vérifiées avant publication ; garde avant écriture ; restauration en maintenance, fichiers de récupération conservés et reprise explicite. Ne pas supprimer un marqueur pour forcer le démarrage.
- Après restauration UI, fermer sans réécrire les anciennes géométries ; choix QTE conservé en maintenance sans activation. Aucun changement du contrôleur de production.
- Paquet local seulement, aucune installation/migration/restauration personnelle ni collecte de jeu autorisée par cette demande. Nettoyage toujours suspendu. Rapports privés .tools/phase0bis-* et TestResults/phase0bis exclus des livraisons.

## Phase 1 — 05/12/2026
- Lire docs/PHASE1.md. Migrateur v2 explicite sur copies seulement ; aucun démarrage normal ne migre. Profil personnel, installation, bannière, QTE et capture/fermeture exclus des changements de cette demande.
- Stock v2 : BeginStockTransaction, JournalChanges / ReconcileInventory / CompensateEvent ; ne jamais écrire Held sans journal dans la même transaction. Préserver les événements, les identifiants, les prix inconnus et la séparation Normal/Shiny. Aucune suppression de sauvegarde ; consentement limité aux aperçus.

## Programme d’évolution — phase 0, 05/12/2026
- Lire docs/EVOLUTION_PROGRAMME.md, docs/PHASE0_AUDIT.md et docs/PHASE0_SQLITE.md. Bannière de pêche impérativement conservée ; maquette A réservée à Profil interne. Aucun changement de géométrie personnelle.
- Demande actuelle : aucun jeu, installation, restauration personnelle, suppression de sauvegarde, migration personnelle ou changement du contrôleur QTE. Les règles antérieures d’installation automatique ne s’appliquent pas à cette demande.
- Nettoyage automatique suspendu dans les sources ; RetainBackups est volontairement non destructif. Le nombre de sauvegardes n’est pas un consentement. Ne pas réactiver avant aperçu, protection individuelle/âge et autorisation explicite. Installation 1.0.50 conservée : ce correctif n’y est pas déployé.
- DDL uniquement proposé, testé sur copies, pas raccordé à Store.Migrate. Défaut FK de Backup/Restore reproduit sur copie ; phase 0 partiellement validée et réserves dans l’audit. Données et rapports privés .tools/phase0-* et TestResults/phase0* exclus des livraisons.

## Ventes / étude QTE 1.0.51 — 04/12/2026
- Lire docs/SALES_QTE_STABILITY.md. Préparer le paquet sans installation personnelle pour cette demande. Ne pas corriger rétroactivement Longhorn : quantité et cause exacte du clic Sell historique non prouvées.
- Confirmation locale et nom canonique exact ; deux preuves fraîches, quantité finale au clic Ok et transaction idempotente conservées. Revue corrigée explicitement : même identifiant, prix inconnu si identité/variante changée.
- Images des candidats non résolus : archive privée sale-review, 128 fichiers / 64 Mio, aucune éviction ; ne pas distribuer. Conserver le texte même après une erreur ultérieure. Aucun nouveau balayage permanent sur le chemin d’acquisition des prises.
- QTE : référence 1.0.39 conservée en production ; candidat avec hystérésis limité aux tests (messages et inversions augmentés). Ne pas supprimer la resynchronisation manuelle sans preuve de non-régression.

## Mises à jour locales — autorisation permanente du 04/12/2026
- L’utilisateur demande de toujours mettre à jour son overlay dès qu’une version est prête et vérifiée : compiler, exécuter les contrôles requis et vérifier le paquet, puis installer et relancer localement sans redemander de confirmation.
- Avant installation : fermeture normale, sauvegarde cohérente fraîche des données/réglages/calibrations et de la version précédente. Après installation et relance : vérifier version/empreinte, fonctionnement et conservation des données et réglages ; documenter les preuves et limites.
- Cette autorisation remplace les anciennes demandes d’accord préalable pour l’installation personnelle. Une instruction ultérieure explicite de ne pas installer reste prioritaire. Elle n’autorise aucun commit, push ni publication distante et ne change pas les limites des actions de jeu.

## Architecture et technologies
- C# / .NET 10 LTS, WPF, MVVM ; moteur métier indépendant dans Core, SQLite et sources publiques dans Infrastructure, interface dans App, tests xUnit.
- SDK local : `.tools/dotnet/dotnet.exe`. Ne pas versionner `.tools`, bin, obj ni les données personnelles.
- Données utilisateur : `%LOCALAPPDATA%/FishaoCompanion`, horodatages UTC, prix entiers, provenance obligatoire, aucun historique inventé.

## Contraintes permanentes
- Aucun gameplay automatisé hors exceptions explicites ci-dessous, accès mémoire, injection, interception réseau, identifiant ou télémétrie.
- L'utilisateur a rapporté le 30/11/2026 l'accord complet des responsables pour son projet d'overlay indépendant ; lecture visuelle en direct explicitement demandée et calibrée sur son client anglais. Exception explicitement autorisée le même jour : clics de consultation uniquement sur les fiches Fish et les flèches de pagination, à la demande du bouton de synchronisation. Exception supplémentaire demandée le 02/12/2026 : fermeture du résultat de capture au point mémorisé après le délai configuré (0,3 s par défaut) d’apparition, indépendamment de l’OCR/enregistrement ; point initialisé automatiquement une fois ou calibré par le clic utilisateur. Aucun contrôle du titre/nom/taille/XP avant le clic ; routage limité au jeu au premier plan et au point non masqué. Option désactivée par défaut sur les nouveaux profils. Aucune vente, utilisation, équipement ni pêche automatisée. Arrêter la navigation si le jeu perd le premier plan ou si le panneau n'est plus reconnu. Ne pas annoncer une fiabilité universelle sur d'autres langues/résolutions.
- Fonctionnement demandé : captures/inventaire/dernier poisson automatiques, aucun bouton de démarrage ou d'arrêt de session. Les regroupements quotidiens restent internes à la base.
- Interface principale demandée : overlay simple, sans bordure, dernier poisson et valeur observée, inventaire et total, transparence/taille configurables. Outils détaillés secondaires.
- Toutes les interfaces produit doivent rester dans la même fenêtre overlay : vues internes, retour à la pêche, formulaires et confirmations via `Ui.Dialog` / `Ui.Message`. Ne pas réintroduire de fenêtre d'inventaire ou de tableau de bord séparée. Les sélecteurs de fichiers Windows restent natifs.
- Collecte limitée aux pages wiki publiques de www.fishao.net, séquentielle, temporisée, cache et annulation. Conserver les données si la source est invalide.
- Ne jamais annoncer une fonction ou un test comme terminé sans preuve. La maquette n'est pas une source de données.
- Préserver la documentation et les données ; confirmer les opérations destructrices dans l'application.
- Mettre à jour TASKS.md, TEST_REPORT.md et AI_INDEX.md après changement important.

## Commandes
Les scripts `scripts/build.ps1`, `scripts/test.ps1`, `scripts/publish.ps1` sont les points d'entrée. Leur état de vérification est dans TEST_REPORT.md.

- Overlay déplaçable sur tous les écrans. Agrandissement des pages ancré à gauche, vers la droite, contenu dans l'écran choisi après déplacement ; utiliser OverlayDisplay / SetDisplayBounds, jamais le bureau virtuel comme zone d'une page.
- Installateur : `scripts/build-installer.ps1` (Inno Setup local ou `-CompilerPath`), option `-Publish`. Test isolé `scripts/test-installer.ps1` : refuse une installation utilisateur déjà enregistrée. Définition `installer/FishaoCompanion.iss`, ne jamais y inclure les données personnelles.
- Marché : Workspace.UpdateMarket pour les seuls prix ; repli WebView2 invisible via MarketPriceReader si 403. Conserver la liste et ses filtres à l'écran, ne jamais afficher le site automatiquement ni résoudre une vérification humaine. Profil public-browser privé à exclure des livraisons. Tester l'installateur avec -TestBuild si l'identité normale est déjà installée.
- Inventaire : InventoryRecognition.Analyze croise titre et description principale, sans forcer le nom le plus proche. Une confirmation utilisateur peut être mémorisée par empreintes du titre et de la vignette avec variante, indépendamment de la quantité ; aucun alias OCR seul. Les essais et confirmations restent dans la même fenêtre.

- Illustrations demandées : seuls les PNG publics liés au wiki et identifiants du manifeste assets/fish-images.json ; téléchargement séquentiel temporisé, cache privé fish-portraits exclu des livraisons. Ne pas redistribuer les sprites ni inventer une apparence Shiny.

- Captures (02/12/2026) : identité par espèce/variante et génération du panneau, jamais par taille ni XP. Taille facultative si OCR illisible ; XP visuelle ignorée. Nouvelle demande utilisateur : sauvegarder les images d’abord dans la file privée capture-pending, fermer au point mémorisé après le délai configurable (0,3 s par défaut), puis terminer l’identification. Aucun titre/croix à revérifier après calibration. Identifiant d’observation stable pour reprendre la file sans doublon. Le calibrage observe seulement le clic utilisateur dans une fiche du jeu.

- Apparence : ShellViewport est un Grid : ne jamais mettre à l’échelle l’en-tête avec le contenu ; échelle d’accueil indépendante des grandes pages, portrait séparé, thèmes sombres ; mode bannière sans minimum de confort imposé (borne technique 1 DIP), géométrie indépendante des tailles de pages. Sauvegarder la taille cible après annulation des animations, avant de changer de page. Zone se réinitialise par un repère UTC privé sans supprimer de capture ni modifier Aujourd’hui.

- Dispositions 1.0.26 : OverlayPresentation fournit les défauts selon la zone logique du moniteur ; géométries overlay-home-v4 et overlay-page-v4 par profil. OverlayDashboard conserve 32 blocs/champs normalisés et styles en JSON privé. Ne jamais modifier les poissons pour une préférence d’apparence. Les paramètres restent une grande page indépendante du mode.

- 1.0.27 : personnalisation avec Viewbox extensible dans les deux sens, proportions conservées. Blocs actions/recommendation/button-correct/button-tools retirés, y compris au chargement d’anciennes préférences ; préserver les autres coordonnées/styles. Bannière : typographie renforcée, statut secondaire masqué pour libérer la hauteur.

- 1.0.28 : onglets intégrés à l’en-tête, polices/hauteurs de commandes constantes ; menu compact si les libellés ne tiennent pas. Organiser seulement dans les paramètres ; Terminer seulement pendant l’édition. Préserver les préférences et géométries existantes.

- Opacité 1.0.29 : Window.Opacity doit rester à 1 ; cloner uniquement les brosses de fond avec leur alpha d’origine. Ne jamais modifier les ressources partagées ni l’opacité des conteneurs/descendants. Exclure boutons, ComboBox, images et poignées ; éviter la double atténuation des brosses héritées par les modèles/lignes recyclées.

- Farm 1.0.30 : classement net/100 lancers par défaut, achats de lots neufs (stock de matériel non déduit), FB/FC séparés et budget FC ; ligne inconnue = 40 cm. Cibles valorisées seulement si max ≤ moyenne canne/ligne, sans renormaliser. Accès payants/Palm daté et énergie dans FarmCosts, hypothèses joueur dans FarmBudget ; ne pas inventer taux de réussite ni temps par lancer. Transitions : jamais animer les dimensions natives, le zoom ou l’opacité du texte ; translation du seul contenu 4 DIP/140 ms, option overlay-motion et préférence Windows.

- Accueil 1.0.31 : journées observées uniquement dans Marché ; ne pas réintroduire history-count dans les 31 blocs personnalisables, ni dans le bloc history. Migrer uniquement ce bloc, préserver les autres styles/positions. Pourcentage du bloc prix 15, bannière 16, champ indépendant 20.

- Presets 1.0.32 : OverlayLayoutPreset/OverlayLayoutPresets dans Core, OverlayWindow.Presets + OverlayDashboard.Presets pour menus/formulaire intégrés. Capturer la taille d’accueil même lorsque le formulaire l’agrandit ; préserver position/moniteur lors du chargement, sauver la disposition précédente, ne pas modifier le stock. Styles explicites ContextMenu/MenuItem dans App.xaml, y compris Popup des sous-menus.

- Visuel 1.0.33 : historique d’accueil en colonnes Minimum rose/rouge, Moyenne claire, Maximum vert, liées aux champs existants ; compteurs d’espèces cyan. Conserver couleurs personnalisées explicites, disposition/presets, calculs et données. Contour discret seulement pour les cartes avec fond activé ; ne pas remettre les journées observées hors Marché.

- Navigation 1.0.34 : menu compact uniquement Accueil/Inventaire/Marché/Farm, dans cet ordre. Utiliser les styles communs ContextMenu/MenuItem, sans style local qui efface le template ; page active marquée. Garder les autres commandes dans l’en-tête.

- Écrans 1.0.34 : CheckDisplayProfile transporte la géométrie active quand un profil d’écran change ; ne pas recharger HomeBounds de destination pendant le déplacement. Démarrage : restauration habituelle. FitHome réduit proportionnellement si nécessaire ; traiter le changement de profil avant ConstrainToDisplay pour préserver le ratio. Conserver aussi la géométrie d’accueil pendant le déplacement d’une grande page.


## Protection Git et travail Codex — 03/12/2026
- Préserver code, fonctionnalités, données, paramètres et documentation existants ; changements ciblés uniquement.
- Lire AI_INDEX.md puis les seuls documents utiles ; code actuel = source de vérité.
- Vérifier une sauvegarde cohérente des données importantes avant modification significative.
- Après modification importante : scripts/build.ps1 et scripts/test.ps1 -Filter '<composants concernés>' ; documenter les preuves et limites, sans annoncer un test non exécuté. Sans filtre, la suite complète reste disponible pour un risque transversal justifié.
- Ne jamais ajouter de secret, profil local, base personnelle, capture OCR privée ou sauvegarde à Git, même privé. Contrôler aussi les fichiers déjà suivis.
- Les ressources publiques assets/, tests/ et le code tools/ doivent rester reconstructibles ; .tools/ contient les dépendances restaurables.
- Aucun commit automatique ni push sans autorisation explicite. Aucun dépôt distant, publication, déplacement, suppression, réécriture historique ou opération destructive sans autorisation explicite.
- Ne pas réinitialiser Git, toucher aux références internes Codex ou activer Git LFS sans accord.
- Documenter les décisions importantes dans les documents concernés, TASKS.md, TEST_REPORT.md et AI_INDEX.md.
- Procédure et stratégie de versions : [docs/GITHUB_DESKTOP.md](docs/GITHUB_DESKTOP.md).

## Vérifications proportionnées — 03/12/2026
- Modification locale d’interface : vérifier la vue, les interactions et les parcours directement affectés uniquement ; aucun parcours systématique de toutes les interfaces.
- Composant partagé : tester les usages réellement affectés, avec des cas représentatifs et les tests automatisés pertinents.
- Réserver les vérifications globales aux changements transversaux ou aux risques identifiés ; en expliquer brièvement la nécessité.
- Ne pas répéter un contrôle réussi sans nouvelle modification ni raison concrète. Indiquer contrôles exécutés et limites dans le compte rendu.
- Ventes PNJ : observer uniquement les clics manuels, lire la quantité finale sur l’image avant Ok, exiger une preuve visuelle cohérente après Ok. Aucun clic Sell/Ok généré. Prix unitaires confirmés par l’utilisateur le 03/12/2026. Si identité/variante/quantité/réussite ambiguë : stock conservé ; montant inconnu explicitement si prix illisible. Perte de focus/contexte/redémarrage : abandon de l’attente. Enregistrement SQLite atomique et idempotent, correction intégrée dans l’inventaire.

- Ventes 1.0.35 : réutiliser InventoryVisualReader.Engine (en-US puis moteur du profil Windows) ; supprimer seulement les composantes isolées très fines/hautes du curseur dans le masque numérique, conserver chiffres et signes ; valider le contexte complet sans substitution I/l -> 1. Les boutons au survol sont jaunes et leur contour fait partie de la zone cliquable. Les diagnostics privés restent désactivés par défaut.

- Ventes 1.0.36 : ManualSaleInputGate lit le jeu déjà actif à l’appui ; pour le clic qui le réactive depuis l’overlay, image fraîche au relâchement seulement après premier plan. Jamais de reprise d’ancienne attente ni de capture inactive ; garder un seul échantillon par geste et invalider toute vraie perte de focus. Tester l’inventaire visible mais inactif via le même callback d’enregistrement.


## Captures et Auto-QTE — 03/12/2026
- Autorisation utilisateur du 04/12/2026 : exécuter les vérifications nécessaires de l’Auto-QTE, y compris les essais réels des directions sur lancers manuels, puis installer la mise à jour locale après vérification, sans redemander de confirmation. Cette autorisation remplace les anciennes demandes d’accord préalable pour ces tests et cette installation. Préserver les données/réglages, conserver les échecs et limites dans les résultats. Les lancers, ventes et équipements restent manuels ; aucun commit, push ni publication distante autorisé.
- Exception expressément demandée : directions gauche/droite du seul QTE « YOU HAVE A BITE! », sur option désactivée par défaut. Aucune extension aux lancers, ventes, équipement ou autres actions. Les anciennes interdictions de pêche automatisée restent applicables à ces autres actions.
- Mécanique vérifiée dans le bytecode du client installé (lecture de fichier uniquement) : gauche/A diminue la position, droite/D l’augmente, dérive aléatoire ajoutée ; progression favorable au centre. Ne pas redistribuer ce code propriétaire ni ses ressources.
- Réutiliser GameVisualCapture et l’identification FishaoGame. Plusieurs repères visuels concordants, images fraîches, deux lectures stables ; arrêter sur disparition, incertitude, changement de géométrie/premier plan, désactivation, erreur ou fermeture. Relâcher vers le jeu d’origine uniquement ; jamais d’entrée globale vers une autre application. Arrêt Ctrl+Alt+F9 et bouton intégré ; refuser l’activation si le raccourci est indisponible.
- Tests avec émetteur simulé d’abord ; aucun lancer réel de test sans accord. Distinguer vérifications du code, images statiques, tests simulés et validation réelle du transport clavier en jeu.
- Capture : continuité de la bande d’eau + bandeau et coins crème ; des portes bleues isolées ne suffisent pas. Revalider aussi les anciennes images en attente avant reconnaissance/confirmation. Calendrier prouvé par plusieurs libellés cohérents : quarantaine privée rejected-panels, sans effacement ; panneau inconnu conservé sans créer de prise ni demander un nom. Une fiche réelle à identité incertaine garde sa confirmation.
- Fermeture : absence de valeur ou valeur JSON null = désactivée. Préserver les booléens explicitement enregistrés. Aucun lien avec le réglage fishing-auto-qte.

- QTE, précision utilisateur du 03/12 : difficulté et largeur verte variables selon le poisson ; mesurer les bornes vertes et viser leur milieu, resserrer la zone neutre si elles rétrécissent. Maintenir les directions au besoin, relâcher systématiquement. Essai réel autorisé pour les directions seules sur lancer manuel ; succès initial documenté sans généraliser aux poissons rares/gros.

- Objectif QTE de 80 % demandé le 03/12 : distinguer taux observé, échantillon et limites ; inconnus/interrompus restent visibles dans les mesures. Ne jamais présenter les tests synthétiques comme un taux réel ni garantir ce taux pour tous les poissons. Appuis toujours limités à un jeu unique actif ; relâchement autorisé vers le jeu d’origine encore identifié même si une seconde fenêtre rend la sélection ambiguë.

- QTE 1.0.38 : les entrées manuelles ordinaires ne doivent pas désactiver le choix. Resynchroniser les slots gauche/droite/A/D du jeu à chaque lecture valide, sans bloquer les autres entrées ni modifier le clavier global. Perte de contexte pendant l’envoi = suspension récupérable, pas désactivation persistée ; aucun envoi si jeu hors premier plan ou QTE non lisible. Garder les arrêts volontaires explicites.

- QTE 1.0.39, installée le 04/12 : lire docs/QTE_RELIABILITY.md et TEST_REPORT.md pour les mesures et limites. Captures synchrones sans file, ROI avec origines paires pour conserver la phase du balayage, instants d’acquisition distincts de la fin d’analyse. Garder les échéances de relâchement, le garde indépendant et les contrôles de contexte avant appui ; aucun appui nouveau depuis un minuteur. La simulation comparative reste distincte d’une validation réelle, objectif de réussite universelle non démontré. Tests Auto-QTE et installation locale autorisés sans nouvelle confirmation ; lancers, ventes et équipements restent manuels.

## Acquisition 1.0.41 — demande du 04/12/2026
- Lire docs/CAPTURE_READINESS.md pour cette évolution. Première image strictement qualifiée : copie bornée, fichier FCP compatible sauvegardé, scellement sans attente systématique ; compression finale/OCR indépendants et secours conditionnel de même génération. Ne pas remplacer le fichier par une simple promesse RAM ni enlever les gardes de routage/fraîcheur.
- Ne pas activer le seuil adaptatif précoce : taille perdue au rejeu. 60 Hz retenus ; confirmations d'étude sur images RGB distinctes, pas sur l'alpha GDI. Pas de garantie de lisibilité universelle par la seule métrique de titre.
- Dix-sept admis enregistrés, une taille inconnue ; petit pilote sans vérité terrain indépendante. Quasi-fond estimé ≠ disparition complète ≠ nouveau lancer disponible. Ne pas présenter le gain d'envoi comme un gain équivalent de visibilité.
- Cette demande interdit toute modification de l'installation personnelle sans autorisation : 1.0.41 préparée, 1.0.39 installée conservée et relancée. Ne pas supprimer l'identité de test existante. Les quatre blocs réels et le maintien de l'Auto-QTE habituel ont été expressément autorisés ; aucun lancer automatisé.


## Capture rapide 1.0.40 — 04/12/2026
- Précisions utilisateur de cette session : adapter la fermeture existante et autoriser Échap ciblé après sauvegarde. Aucun spam ni Échap pendant le QTE. PostMessage down/up au jeu unique actif, image positive fraîche <100 ms, géométrie conservée ; une tentative par apparition. Ancien clic calibré sélectionnable, fermeture manuelle conservée, booléens/délai/point existants préservés. Délai zéro autorisé.
- BufferedCatchInbox : clones indépendants, 8 lots / 64 Mio réservés, seuil durable 256 fichiers / 512 Mio sans éviction. Persistance hors acquisition, lots scellés avant OCR, notification bornée. Aucun consommateur avant sauvegarde finale ni réécriture après consommation. Attendre la vidange à la fermeture normale. Lire docs/CAPTURE_PERFORMANCE.md pour mesures et limites.


- Mesures finales : 14 lots détectés/admis enregistrés ; second essai envoi Échap moyen 20,2 ms, première absence visuelle moyenne 323 ms. Le client local prévoit attente 250 ms puis fondu 250 ms. Objectif de visibilité −50/−67 % non démontré ; ne jamais confondre commande, absence détectée et rendu physique. Installation 1.0.40 non faite après interruption, garde d’installateur isolé déjà enregistré à respecter.

- Grandes images : adapter à 1–4 copies dans les 64 Mio au lieu de refuser toutes les images compatibles au-delà de 16 Mio ; limite du format 64 000 000 octets par image. La confirmation résout le jeu unique au moment du retour utilisateur, pas pendant l’analyse hors écran.


## Inventaire / historique Marché — 1.0.42
- Prix communs à Workspace ; PriceHistory centralise 7/30/90 jours/tout et la sélection quotidienne. Ne pas confondre PublishedChange (% marché) et la variation des extrémités de la période. Aucun jour manquant rempli, un seul relevé ≠ stabilité.
- Navigation InventoryView → MarketView.OpenFish par FishId/Variant, filtre bloquant neutralisé, fiche dans le même overlay. Garder les sélections et les autres actions de l’inventaire.
- Sparklines légères, lignes/colonnes virtualisées, recyclage, largeurs minimales avec défilement horizontal. Rapport et banc isolé : docs/INVENTORY_MARKET.md ; diagnostic --inventory-market-checks --report avec services désactivés.


## Marché / fiches — 1.0.43
- MarketCatalogue projette stock Held et PriceTrend par variante ; MarketFinance fournit statistiques de période et estimation à quantité actuelle constante, jamais un bénéfice réalisé. Captures suivies hors InventorySnapshot, filtrées par variante.
- MarketView conserve recherche/zone/appât/tri et détails secondaires ; cache borné variante/période invalidé par snapshots Workspace et date UTC. Sélection sombre locale, sans modifier les ressources globales.
- Retour fiche → InventoryView.FocusFish par FishId/Variant ; filtre ciblé effaçable. Rapport docs/MARKET_ERGONOMICS.md ; diagnostic isolé --inventory-market-checks --market-redesign --report.

## Marché / Inventaire / Farm 1.0.44 — 04/12/2026
- Lire docs/MARKET_INVENTORY_FARM.md pour cette évolution. La préparation initiale excluait l’installation. Nouvelle instruction utilisateur du 04/12/2026 (« Fait t’es test et met à jour ») : exécuter les contrôles puis installer et relancer personnellement la 1.0.44 après sauvegarde fraîche vérifiée ; cette instruction remplace la restriction initiale de cette évolution. 1.0.44 installée et relancée, preuves finales dans TEST_REPORT.md et TestResults/mif144-updated-delivery.json.
- FarmPlanner : raretés choisies valorisées séparément, probabilités et coûts de tous les lancers conservés ; OtherFish/PotentialNet ne supposent aucune vente. Snapshot public 615 espèces ; déblocages individuels exclus. Ne pas arrondir les probabilités rares à zéro.
- Ventes : JohnSaleTracker conserve l’attente sur incertitude temporaire jusqu’à échéance, sans réduire les deux preuves de réussite. Revue UnresolvedManualSale dans Settings et confirmation manuelle idempotente ; un redémarrage ne déduit rien. Ne pas présenter les trois références OCR comme un nouveau taux réel.

## FishDex 1.0.45 — demande du 04/12/2026
- Lire docs/FISHDEX.md. Preuves par référence dans Settings existante, état unique FishId/Variant, aucune migration de schéma autorisée ni nécessaire. Captures/ventes/manuels distincts ; retrait manuel ne supprime pas une preuve indépendante. Date d'importation ≠ première capture.
- Workspace met à jour après validation métier ; ne rien ajouter à l'acquisition, l'OCR ni la fermeture. Cache invalidé après restauration ou déclaration manuelle. Ne pas modifier Auto-QTE.
- Référentiel dynamique ; Shiny uniquement documenté ou prouvé. Décomposer les listes publiées de sous-zones sans dupliquer les compteurs globaux. Réutiliser portraits et navigation intégrée, liste virtualisée.
- Demande explicitement limitée à préparer le paquet : ne pas installer personnellement la 1.0.45 sans nouvelle autorisation. La 1.0.44 personnelle reste conservée. Diagnostic isolé --fishdex-checks --report ; jeux/services désactivés, copie de sauvegarde seulement pour les mesures personnelles.

## Candidate 1.0.61 — 06/12/2026
Lire le complément de docs/ESCAPED_CONSOLIDATION.md : délai simulé configurable, invalidation immédiate de demande, transport natif absent. Autorisations restantes = décisions techniques et accord explicite du propriétaire. Aucun profil personnel ni installation modifié.

