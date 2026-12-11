> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Programme d’évolution — phase 0, 05/12/2026

## Programme accepté et livraison personnelle — 06/12/2026

L’utilisateur a accepté les résultats de phase 6 et autorisé explicitement l’installation 1.0.58 ainsi que la migration de son profil v1 vers un nouveau dossier v2. Opérations réalisées après sauvegarde complète et validation ciblée de la transition 1.0.55 → 1.0.58. Correctif visuel Inventaire demandé pendant la livraison, contrôlé et installé séparément en 1.0.59 ; profil v2 actif en fonctionnement normal. Les exclusions personnelles des phases historiques ci-dessous ne décrivent donc plus l’état installé. Voir [PERSONAL_UPGRADE.md](PERSONAL_UPGRADE.md) et TEST_REPORT.md. Aucune nouvelle phase d’audit, action de jeu, suppression ou publication.

## Phase 3 autorisée — 1.0.55

Phase 2 acceptée sur copies ; nouvelle référence d’accueil à poignée/huit cartes prioritaire sur les anciennes barres horizontales. Implémentation : [PHASE3.md](PHASE3.md). 2 778 tests complets, 36 contrôles WPF du paquet, réouverture et smoke réussis ; ZIP/Setup 1.0.55 préparés. Aucun nouvel audit, installation personnelle ou action de jeu. La fermeture d’échec reste simulée sans déploiement réel ; rejeu final de l’image indisponible après disparition du fichier temporaire, réserve détaillée dans TEST_REPORT.md.

## Actualisation — phase 2 autorisée le 05/12/2026

Résultats 1.0.53 acceptés sur copies. Implémentation de Statistiques, sessions et comptabilité dans [PHASE2.md](PHASE2.md), sans nouvel audit ni étude de reconnaissance visuelle des ventes. Les profils personnels, la bannière et les phases suivantes restent hors périmètre.

## Actualisation — phase 1 autorisée le 05/12/2026

L’utilisateur a accepté les phases 0/0 bis sur leur périmètre et demandé l’implémentation directe. État courant : [PHASE1.md](PHASE1.md). Les réserves précédentes restent historiques et ne déclenchent pas une phase 0 ter. Migration v2 sur copies uniquement, aucun profil personnel modifié et aucune installation pour cette demande.

## Résultats de l’audit et statut actuel

La validation conditionnelle ajoute une **phase 0 bis — Sécurisation et consolidation technique**, avant la phase 1. Priorités, dans cet ordre : sauvegarde/restauration ; garde de compatibilité ; profilage/optimisations CPU justifiées ; navigation ; DDL et invariants ; paquet correctif v1.0.52 sans v2 ; critères de passage. Rapport : [PHASE0BIS_CONSOLIDATION.md](PHASE0BIS_CONSOLIDATION.md). Les fonctionnalités majeures ne démarrent pas en parallèle. Aucune collecte de jeu, migration/restauration personnelle, suppression ni installation n’est autorisée par cette validation.

Le cadrage est validé par l’utilisateur. Voir [l’audit détaillé](PHASE0_AUDIT.md), [la spécification SQLite](PHASE0_SQLITE.md) et [le DDL proposé](sql/PHASE1_PROPOSED.sql). Sources 1.0.51, installation 1.0.50.0 conservée. Nettoyage automatique suspendu dans les sources, aucune installation. Compilation finale réussie, 2 658 tests réussis, 25 contrôles du DDL sur copie. Audit NuGet réseau réussi, aucune vulnérabilité connue signalée ; NU1900 reste produit par les compilations dans le bac restreint.

La phase 0 reste **partiellement validée** : défaut FK de Backup/Restore reproduit sur copie, coordination de restauration à concevoir et CPU isolé élevé à expliquer. Les mesures de démarrage/capture avec services réels n’ont pas été exécutées ; mesures isolées et historiques clairement séparées. Aucun passage automatique aux phases transversales, aucune migration, restauration personnelle, suppression ou installation autorisée par le présent cadrage.

Organisation définitive : Accueil = bannière actuelle ; Profil = référence A ; Inventaire avec journal ; Marché ; FishDex ; Farm ; Statistiques avec finances ; Guides ; Paramètres avec diagnostics et sauvegardes. Même fenêtre et retour à la pêche, sans modifier apparence, dimensions, position, transparence, raccourcis ni géométries personnelles. Les images du 05/12 sont conceptuelles : aucune sauvegarde fictive ni statut simulé introduit dans l’application.

## Demande et références visuelles

La demande directe prime sur le programme joint : conserver obligatoirement la bannière comme overlay de pêche, avec dernier poisson, valeur et informations existantes. Accueil reste cette surface ; la maquette A est destinée à une page interne Profil. Ne remplacer ni les dispositions personnalisées ni les géométries enregistrées. Toutes les pages restent dans la même fenêtre, avec retour à la pêche.

Répartition des références : B = rapprochement de l’inventaire ; C = journal ; D/E = statistiques et comparaison ; F = finances ; G = objectifs Farm ; H = guides ; I = diagnostics et sauvegardes dans les paramètres. Les nombres, poissons, services et sauvegardes des maquettes sont illustratifs, sans valeur de preuve ni importation dans le profil.

## Constats vérifiés dans les sources

- Version déclarée : 1.0.51 dans Directory.Build.props ; version installée non contrôlée lors de ce cadrage.
- Navigation intégrée : OverlayWindow.Navigation.cs, géométries d’accueil/pages distinctes, retour ShowHome. CompactNavigationBar est actuellement bornée à 368 DIP : ajouter tous les onglets directement nécessite de revoir son adaptation.
- Ventes : ManualSaleObservation, ManualSaleVisualReader, Store.ManualSales et revue existante à réutiliser ; reconnaissance multimodale à évaluer sur corpus annoté, sans déduction fondée seulement sur une suggestion.
- Acquisition : BufferedCatchInbox et chaîne existante à préserver ; aucun calcul de nouvelle fonctionnalité avant fermeture. Production Auto-QTE inchangée ; améliorations du simulateur exclusivement hors ligne.
- Métier : InventorySnapshot, Analytics, MarketFinance, FarmPlanner/FarmCosts, FishDex et Workspace constituent les points de réutilisation. Leur présence ne valide pas les nouveaux parcours proposés.
- Schéma initial Store.Migrate : 14 tables, dont Sessions, Catches, Attempts, Sales et Settings ; trois index explicites. Pas de table dédiée au journal général ni aux dépenses dans cette définition.
- Store.Backup utilise BackupDatabase (sauvegarde SQLite en ligne). Cette méthode ne vérifie pas elle-même l’intégrité du fichier produit. Restore vérifie intégrité/version/tables puis sauvegarde et copie : coordination des écritures et récupération à approfondir avant toute évolution.
- Risque identifié : App.xaml.cs appelle RetainBackups au démarrage ; cette méthode supprime les sauvegardes excédentaires, avec valeur par défaut 14. Le programme demande une rétention explicitement activée : écart à traiter en priorité avant les essais avec profil personnel. Aucune sauvegarde supprimée par ce cadrage.
- Git comporte de nombreuses modifications et fichiers non suivis préexistants. Ne pas les attribuer à cette intervention ni les remplacer.

## Plan technique et validations

0. Achever l’audit : vérifier une sauvegarde cohérente sur copie isolée (intégrité, réglages, calibrations, fichiers privés), inventorier les parcours existants et mesurer démarrage, navigation, mémoire et capture. Reprendre les anciens rapports comme historique, sans les présenter comme mesures actuelles. État de cette phase : partiel.
1. Fiabilité : renforcer sauvegarde/restauration et opt-in de rétention ; établir corpus et vérité terrain des ventes ; concevoir un rapprochement complet/partiel avec point d’observation et protection des captures ultérieures ; journal transactionnel, idempotent et annulation compensatrice. Une correction de stock ne crée ni capture ni revenu.
2. Statistiques/finances : projeter les événements validés, distinguer temps observé/estimé et regroupements automatiques ; conserver le fonctionnement sans démarrage de session obligatoire. Séparer FB/FC, recettes confirmées, dépenses et valorisation. Valeur inconnue et durée insuffisante restent explicites.
3. Farm/FishDex : objectifs de vitesse, valeur, rareté et collection ; comparaisons observées uniquement avec durées/coûts suffisamment documentés. Ne pas fabriquer de taux horaire depuis les seules probabilités ni renormaliser les raretés.
4. Interface : Profil inspiré de A, Statistiques et finances intégrées, navigation compacte commune ; diagnostics fondés sur observations datées, export privé par défaut ; simulateur indépendant avec métriques normalisées par durée. Bannière et préférences conservées.
5. Guides : contenu vérifié et sourcé, recherche hors ligne et liens internes ; informations dynamiques issues des services existants. Vérifier les sources publiques avant rédaction factuelle.
6. Livraison : compilation et tests adaptés, suite complète pour le changement transversal, inspection WPF aux tailles/DPI concernés, restauration isolée, performances avant/après, audit NuGet et paquet sans données privées. Aucune validation annoncée avant exécution.

## Schéma à concevoir avant mise en œuvre sensible

Proposition conceptuelle, pas migration approuvée : mouvements de stock (identifiant unique, origine, espèce/variante, delta, date, lien de compensation), opérations de synchronisation et observations associées, écritures financières (monnaie, montant nullable, provenance), métadonnées de sauvegarde. Étudier l’extension des Sessions existantes avant d’ajouter une structure parallèle.

Définir DDL, clés étrangères, contraintes d’unicité des événements, index par date/espèce/opération, version de schéma, compatibilité de retour et récupération sur copie. Ne pas reconstruire rétroactivement des transactions historiques non prouvées. Présenter cette spécification avant toute migration personnelle ; aucune migration, restauration ou installation réalisée ici.

## Limites du cadrage initial — historique, avant l’audit complémentaire

Lecture ciblée du code et des documents, aucune compilation, test automatisé, inspection WPF, mesure actuelle de performances, vérification de sauvegarde personnelle ou audit réseau exécuté. Les 2 648 tests rapportés pour 1.0.51 restent des preuves historiques. Ce document fixe le périmètre et les points d’audit ; il ne valide pas la phase 0 complète ni les fonctionnalités des maquettes.

## Plan détaillé actualisé et critères de passage

### Phase 0 — audit et protection

Objectifs : inventorier le code réel et les données, protéger les sauvegardes, établir références et dépendances, préparer le schéma. Composants : Store/App/ToolsView, diagnostics existants et bancs isolés ; réutilisation de BackupDatabase, rapports historiques et profils de test.

Travail réalisé : suppression automatique neutralisée sans activer de nouvelle rétention ; copie vérifiée SQLite et fichiers privés, copies supplémentaires des anciennes sauvegardes, inventaire Git et version installée, cartographie, audit NuGet, rendu WPF et mesures, tests WAL/concurrence/échecs, proposition DDL. Données nouvelles : uniquement des copies et rapports privés ; aucune modification du schéma produit.

Risques : restore accepte les FK invalides, validation JSON incomplète, absence de coordinateur d’écritures, CPU à expliquer ; l’installation personnelle garde l’ancien nettoyage. Acceptation : sauvegardes réellement vérifiées, aucune suppression, comportement de protection couvert, écarts/références documentés et contrôles essentiels identifiés sans extrapolation. Tests : build/suite complète, probes Store, DDL et bancs décrits dans l’audit. Fin : rapport examiné et réserves essentielles traitées ou périmètre explicitement arbitré ; statut actuel partiellement validé.

### Phase 1 — fiabilité des données, ventes, inventaire, journal et sauvegardes

Objectifs : chaque variation traçable, aucune déduction ambiguë, récupération sûre. Composants : ManualSaleObservation/VisualReader/InputGate, InventorySnapshot/GameSync, Store.ManualSales/Backup/Restore, InventoryView/ToolsView, futurs événements/mouvements/catalogue. Réutiliser OCR, confirmations canoniques, deux preuves, GUID idempotents, BackupDatabase, snapshot et garde des captures postérieures.

Nouveau : corpus annoté et suggestions corroborées, contrôle explicite Normal/Shiny, rapprochement complet/partiel avec aperçu, journal et compensations, intégrité/FK/JSON/version après sauvegarde, restauration coordonnée, catalogue/protection individuelle, rétention opt-in avec aperçu et règles versionnées. Données : schéma proposé v2 sur copie d’abord ; profil personnel uniquement après autorisation. Sources privées et inconnus conservés, aucune transaction historique reconstituée.

Dépendances : réserves phase 0, schéma et protocoles validés, verrou/révision sur tous les écrivains. Risques : ventes doubles, pertes d’événements, déduction d’une absence partielle, changement concurrent de stock, sauvegarde incomplète, vieilles versions encore actives. Acceptation : original conservé après tout échec, aucune capture/revenu fictif après sync, replay sans effet, compensation append-only, suppression désactivée sans consentement. Tests : matrice ventes/variantes/quantités, couvertures, concurrences, crash entre écritures, rollback, migration/restauration sur copies anciennes/volumineuses, saturation/disque plein/protection. Fin : build/suite, inspection des parcours affectés et preuves de récupération ; aucune migration personnelle implicite.

### Phase 2 — statistiques, sessions et finances

Objectifs : comprendre captures, temps observé et caisse sans confondre valorisation. Composants : Sessions existantes, Analytics/Optimizer, MarketFinance/OverlayStatistics, ToolsView.Statistics, futurs SessionDetails/FinancialTransactions. Réutiliser identités de Sessions et sources métier ; pas de second système de sessions.

Nouveau : segments d’activité automatiques avec qualité de durée, déclaration manuelle facultative sans bouton de session obligatoire, historique/comparaison, dépenses/recettes FB et FC, allocations et montants inconnus. Données : extensions v2 et projections, pas de réinterprétation des journées historiques en temps actif. Dépendances : faits et journal fiables en phase 1.

Risques : double comptage Sales/événements, marge calculée avec coûts absents, achat et consommation imputés deux fois, FC convertis arbitrairement. Acceptation : période/échantillon visibles, taux horaire absent si durée insuffisante, inconnus explicitement partiels, sync sans revenu, monnaies séparées, captures manuelles/imports distingués. Tests : périodes/UTC, pauses/interruption, corrections, revenus anciens, coûts partagés, NULL et compensation ; inspection Statistiques et comparaison. Fin : agrégats réconciliés aux écritures et mêmes résultats après redémarrage, sans régression de capture.

### Phase 3 — Farm intelligent et assistant FishDex

Objectifs : objectifs personnels et recommandations documentées. Composants : FarmPlanner/Ranking/Costs, FarmView, FishDexCatalogue/Store.FishDex, Analytics et données de sessions. Réutiliser probabilités publiées, raretés, accès, budgets et preuves de collection.

Nouveau : objectifs net par lancer, vitesse observée, revenu horaire quand calculable, rareté/collection, alternatives et comparaison théorie/observé ; assistant de manquants Normal/Shiny avec disponibilité connue/inconnue. Données : préférences de présentation et projections des faits déjà stockés ; ne pas déplacer les probabilités publiques dans des observations personnelles.

Dépendances : phase 2 pour durées/coûts, phase 1 pour faits fiables, sources publiques datées. Risques : faux gain horaire, renormalisation des étoiles, faux Shiny documenté, équipements/accessibilités supposés. Acceptation : aucun taux inventé, mêmes coûts pour tous les lancers, cible/autres captures séparées, degré de confiance visible. Tests : objectifs, raretés extrêmes, prix absents, accès payants/expiration, FC, limites de matériel, manquants et probabilités inconnues. Fin : comparaisons reproductibles, options conservées et UI réactive.

### Phase 4 — Profil, ergonomie, diagnostics, simulateur hors ligne et sécurité

Objectifs : accès simple, vrais états de service et analyse technique. Composants : OverlayWindow.Navigation/Header, CompactNavigationBar, Ui/App.xaml, ToolsView, diagnostics et tests QTE. Réutiliser bannière/préréglages/géométries, styles et contrôles existants, références QTE figées.

Nouveau : Profil inspiré de A, navigation compacte proposée dans l’audit, diagnostic horodaté, sauvegardes accessibles dans Paramètres, export anonymisé avec catégories explicites, simulateur avec transport/pertes/interactions manuelles simulées et métriques par durée. Données : diagnostics locaux bornés et configurations ; aucun changement du contrôleur QTE de production ni entrée de jeu par le simulateur.

Dépendances : phases 1–3 pour indicateurs vrais, bibliothèques vérifiées. Risques : espace perdu dans la bannière, géométrie écrasée, diagnostics « activé=opérationnel », fuite de données, simulation présentée comme winrate réel. Acceptation : mêmes informations/disposition de pêche, retour exact, états En veille/Non vérifié/Erreur distincts, export privé par défaut, aucune transmission automatique. Tests : tailles/DPI/navigation/clavier, données absentes, cache/virtualisation, export sans secrets, simulateur déterministe et gardes simulées. Fin : inspection des vues concernées, références CPU/RAM expliquées et non-régression mesurée.

### Phase 5 — Guides

Objectifs : apprendre et exploiter les fonctions avec sources vérifiées. Composants : future page Guides et moteur de recherche locale, catalogue documentaire existant, projections Market/Farm/Profil/FishDex. Nouveau : contenu hors ligne organisé, liens internes et encarts dynamiques datés ; pas de nouvelle base de faits personnels.

Catégories prévues : gagner des FB ; gagner des FC ; meilleurs spots ; appâts ; matériel ; progression ; FishDex Normal ; FishDex Shiny ; Market ; rentabilité par heure. Vérifier les méthodes, conditions, versions et liens auprès des sources avant rédaction ; aucune récompense, recette, probabilité ou taux inventé.

Dépendances : navigation et services stabilisés, recherche de sources publiques autorisées. Risques : conseils périmés et données dynamiques absentes. Acceptation : provenance/date, hypothèses séparées des faits, contenu lisible hors ligne, calculs dynamiques marqués indisponibles si données insuffisantes. Tests : recherche/catégories, liens, clavier, hors ligne, valeurs manquantes et sources. Fin : contenu relu et parcours réels vérifiés, sans publier un corpus privé.

### Phase 6 — validation globale et livraison

Objectifs : preuve de cohérence, performances et récupération avant paquet. Composants : solution/tests, bancs WPF/OCR/capture/simulation, scripts de publication/installateur. Réutiliser les scripts vérifiés et profils de test ; aucune suppression d’identité de test existante.

Nouveau : rapport consolidé, paquet daté/versionné et vérifié sans données privées. Données : aucune migration supplémentaire hors spécification validée ; rapports privés séparés des artefacts distribuables. Dépendances : toutes les phases acceptées et défauts non résolus arbitrés.

Risques : paquet contenant profils/captures, ancien binaire incompatible v2, mesures trompeuses. Acceptation : build/tests complets, contrôles d’intégrité et reprise sur copie, DPI et UI affectées, performances avant/après sans régression inexpliquée, audit de dépendances réellement abouti, contenu et empreintes de paquet vérifiés. Tests réels seulement dans un périmètre autorisé distinct, aucun lancer/vente/équipement automatique. Fin : paquet prêt et rapport final factuel ; aucune installation personnelle, publication, migration ou suppression n’est impliquée par cette préparation. Demander l’autorisation requise uniquement quand l’opération sensible est concrète et prête.


## Phase 4 — 05/12/2026

Implémentation 1.0.56 sur profils isolés : inventaire compact, recommandation partagée, Profil, diagnostics et version dynamique. Réutilisation des moteurs de synchronisation/statistiques/Farm et de sauvegarde ; aucune phase 5. Périmètre, critères et limites : [PHASE4.md](PHASE4.md). Installation personnelle et jeu exclus.

## Phase 5 — 1.0.57
Guides intégrés, 25 articles dans dix catégories ; périmètre et limites dans PHASE5.md, sources dans GUIDE_SOURCES.md. Aucun déploiement personnel ou début de phase 6.

## Phase 6 — consolidation finale 1.0.58, 05/12/2026

Programme livré comme candidate **prête avec réserves non bloquantes**, sans installation personnelle. Deux corrections ciblées (recommandations au retour et erreur locale Guides), pas de nouveau moteur ou schéma. 2 810 tests complets réussis ; 1 081 assertions WPF et 73 supplémentaires sur ZIP extrait. Migration/restaurations et interruptions sur copies, concurrence, 42 archives protégées, audit NuGet abouti, cycle Inno isolé complet, liste blanche/empreintes et galerie finale vérifiés.

[Rapport de livraison](PHASE6_DELIVERY.md), [périmètre technique](PHASE6.md), [capacités v1/v2](COMPATIBILITY_V1_V2.md), [procédure personnelle](PERSONAL_UPGRADE.md). Installation réellement identifiée : 1.0.55.0 / v1, conservée. Aucun jeu, changement du contrôleur QTE, suppression, opération personnelle, commit/push/publication. Réserves OCR, transport natif d’échec, DPI physiques et essais longs explicitement maintenues ; pas de phase supplémentaire créée.
