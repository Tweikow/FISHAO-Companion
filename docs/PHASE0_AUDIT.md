> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Audit phase 0 — 05/12/2026

> Archive historique : depuis la 1.0.71 le module de vente est retiré. Les anciens parcours et tests de reconnaissance des ventes ne sont plus applicables. Voir [Journal du stock](STOCK_HISTORY.md).

## Conclusion et statut

Suite au présent audit, la [phase 0 bis](PHASE0BIS_CONSOLIDATION.md) traite les défauts de sauvegarde/restauration et ajoute la garde de compatibilité dans les sources 1.0.52. Les résultats ci-dessous restent les constats historiques de phase 0 ; ils ne décrivent pas comme encore présents les défauts désormais corrigés. L’installation personnelle reste conservée, aucun déploiement implicite.

Le cadrage graphique est confirmé : Accueil reste la bannière de pêche actuelle ; Profil reçoit la maquette A. Journal depuis Inventaire, finances dans Statistiques, diagnostics et sauvegardes dans Paramètres. Aucun nouveau tableau de bord ne remplace la bannière.

Audit du code, inventaire Git, sauvegardes, dépendances, mesures isolées et spécification proposés réalisés. **Phase 0 partiellement validée**, sans autorisation de passage automatique au développement transversal : contrôles de sauvegarde/restauration métier incomplets dans le produit, référence CPU élevée à expliquer, démarrage avec services réels et capture/fermeture en jeu non mesurés dans cette intervention. L’interdiction d’action de jeu et d’installation reste respectée. Les faits observés, défauts établis et vérifications manquantes sont distingués ci-dessous.

## Version actuelle, installation et Git

- Sources : Directory.Build.props = 1.0.51. Pas de changement de version ni de paquet produit pour cet audit.
- Installation personnelle lue : 1.0.50.0 ; EXE SHA-256 `C20E607B2B192E527B6A5D0D8446B5DC40C72B433FB8B3B68D2032901CDD1A28`. Fenêtre personnelle observée parmi les fenêtres Windows ; aucune interaction réalisée avec elle. Le dossier des sources n’est pas la version installée.
- Git : branche master, HEAD `30d294e` (`v1.0.42`), origin configuré. 212 chemins suivis. L’état d’entrée est sauvegardé dans `TestResults/phase0/git-before.txt` (privé). Les nombreuses modifications/untracked préexistants, dont FishDex, ventes, Farm et documentation, sont conservés et ne sont pas attribués à cet audit. Aucun commit, indexation, push, modification de référence ou accès Git distant.
- Les anciennes mentions « aucune remote » et « version 1.0.44 installée » sont historiques. Le présent relevé les remplace pour cette intervention sans réécrire leurs preuves.

## Protection et état des sauvegardes

### Vérification personnelle en lecture seule

Copie SQLite fraîche via l’API de sauvegarde en ligne depuis une connexion source en lecture seule, sans construire Store sur le profil personnel. Copie : 22 069 248 octets, schéma 1, integrity_check=ok et foreign_key_check vide. Les paramètres et calibrations présents dans Settings sont inclus sans export de leurs valeurs dans le rapport public.

La copie contient : 615 Fish, 24 Areas, 80 Gear, 6 150 Prices, 13 942 Catches, 2 764 Attempts, 1 321 Sales, 31 Sessions, 15 379 Settings et 7 334 SyncLogs. Ces chiffres décrivent l’instantané privé et ne sont pas un catalogue figé de futures versions. Catches comprend du stock importé ; ne pas assimiler 13 942 lignes à des poissons pêchés.

Au premier inventaire, 29 sauvegardes existantes (553 345 024 octets cumulés) ont été contrôlées individuellement : intégrité correcte, FK cohérentes et version 1. Le profil restait actif : le second inventaire a trouvé 42 sauvegardes. Ces 42 fichiers ont été copiés hors du profil, empreintes source/copie égales, et les 42 copies ont passé intégrité et FK. Ce changement est une activité concurrente du profil, pas une création de ces sauvegardes par cet audit. Aucune sauvegarde source supprimée.

366 fichiers privés de capture/revue/quarantaine ont également été copiés avec empreintes concordantes. SQLite constitue un instantané cohérent ; les fichiers annexes sont copiés séparément et ne bénéficient pas d’une atomicité globale avec la base. Les caches de portraits, navigateur et HTTP sont reconstructibles et ne font pas partie de cette copie de sécurité métier. Contrôle final : les 42 sauvegardes sources copiées sont toujours présentes et identiques par empreinte ; l’EXE installé conserve son empreinte. Preuve privée : `TestResults/phase0/final-preservation.json`.

Preuves privées ignorées par Git : `.tools/phase0-personal-snapshot/audit.json`, `existing-backup-copies.json`, `copied-backups-integrity.json` et sous-dossier `existing-backups`. Aucun de ces fichiers ni leur contenu ne doit être distribué. Script reproductible : `tools/audit-phase0-data.py`.

### Suppression automatique — correction de protection limitée

Avant : App.xaml.cs appelle Backup puis RetainBackups avec `backup-retention` défaut 14. RetainBackups supprime tout fichier `companion-*.db` au-delà du nombre, trié par LastWriteTimeUtc. Ni consentement, ni âge minimal, ni protection individuelle. ImportSettings peut modifier le nombre ; il ne constitue pas un consentement au nettoyage.

Après : l’appel de nettoyage au démarrage est retiré ; l’ancienne méthode RetainBackups est conservée comme compatibilité non destructive. L’interface indique explicitement que la suppression est désactivée et que le nombre enregistré n’est qu’une préférence. Aucun paramètre existant n’active une suppression, même `backup-retention-enabled=true` : ce paramètre hypothétique ne constitue pas encore une fonctionnalité livrée.

Cette mesure ne développe pas prématurément le moteur de rétention. Sa future activation reste en phase 1 : désactivée par défaut, nombre 1–365, âge minimal proposé 30 jours configurable, protection individuelle et protection conservatrice des anciennes sauvegardes, avertissement disque configurable, aperçu des fichiers et octets concernés, consentement daté/versionné. L’aperçu ne supprime rien. Toute règle modifiée exige une nouvelle approbation ; aucune autorisation de développement n’autorise à supprimer les fichiers déjà présents. Refuser les chemins hors du répertoire autorisé, liens/reparse points, fichiers actifs, protégés, incomplets ou non reconnus. Préserver une sauvegarde de récupération vérifiée même si le nombre cible est inférieur.

**Limite personnelle importante :** ce correctif est uniquement dans les sources compilées. La 1.0.50 installée conserve son ancien comportement au démarrage ; elle n’a pas été remplacée puisque l’installation est interdite. Les copies privées des sauvegardes existantes constituent la protection supplémentaire disponible ici.

### Autres nettoyages et restauration

Recherche des appels Backup/Restore/RetainBackups et suppressions dans src/scripts/tests : aucun second moteur de nettoyage de sauvegardes trouvé. CatchCaptureInbox.Complete supprime une image de travail consommée, pas une sauvegarde ; ses quarantaines sont distinctes. Les suppressions des tests ne concernent que leurs répertoires temporaires. Les scripts d’installation et de livraison ne sont pas exécutés pour cet audit.

BackupDatabase est la bonne primitive SQLite pour une base ouverte ; elle prend en compte son état transactionnel. Le wrapper Microsoft peut bloquer les autres écrivains pendant la copie : il ne faut pas placer cette opération dans le chemin de fermeture des prises. Store.Open active les FK et un délai d’attente ; le mode WAL n’est pas imposé. L’instantané personnel est en mode `delete` ; les essais WAL ci-dessous sont explicitement synthétiques.

Limites établies dans le produit :

- Backup ne contrôle ni integrity_check, ni foreign_key_check, ni version/JSON après création ; nom à la milliseconde sans garantie absolue d’unicité, pas de publication de fichier temporaire vérifié ni de gestion complète de disque plein.
- Restore vérifie intégrité structurelle, max version=1 et présence d’un sous-ensemble de tables, mais pas les FK ni la sémantique JSON. Un test dédié sur copie avec une référence Fish manquante démontre que Backup retourne le fichier et Restore l’accepte : une violation FK reste présente après restauration.
- Restore réalise Backup puis File.Copy et Migrate sans coordinateur global des écrivains, sans protocole de remplacement/récupération complet et sans fermeture imposée de toutes les connexions. ToolsView refuse si Workspace.Busy, mais cette propriété ne couvre pas tous les services d’acquisition/vente.
- Les clés d’apparence/calibrations/FishDex sont dans Settings et sont restaurées avec SQLite ; images FCP/PNG, caches et journaux externes ne sont pas restaurés par Store.Restore. Un export de paramètres via SettingsExport ne contient qu’un sous-ensemble ; ne pas le présenter comme sauvegarde de toutes les calibrations.

Tests nouveaux exécutés sur profils temporaires : données WAL validées incluses, écritures non validées exclues, cohérence d’un couple de valeurs pendant un écrivain concurrent, sauvegarde/restauration de réglages et FishDex, refus de fichier tronqué et de version future, erreur de destination sans modification source, absence totale de suppression par l’ancienne API. Probe supplémentaire : une restauration WAL avec une connexion ouverte a restauré la valeur attendue dans ce scénario précis ; cela ne prouve pas une coordination sûre de tous les écrivains ni la récupération après coupure d’alimentation. Rapport : `.tools/phase0-store-probes/results.json`. Le défaut FK est un résultat d’audit conservé, pas un test de sécurité réussi.

Procédure cible de restauration : voir [PHASE0_SQLITE.md](PHASE0_SQLITE.md). Aucun test sur un profil personnel, aucune restauration personnelle, aucune migration.

## Cartographie des composants et réutilisation

| Composant | Rôle et capacités existantes | Dépendances | Limites et adaptation nécessaire |
|---|---|---|---|
| InventorySnapshot | Validation des pages complètes, quantités, unicité espèce/variante ; modèle de snapshot daté | Fish, InventoryPage/Stack, Store.ReplaceInventory | Pas de couverture partielle ni journal permanent ; `Enum.IsDefined` autorise actuellement Unknown malgré le message d’ambiguïté. Exiger explicitement Normal/Shiny dans le futur rapprochement ; garder protection des prises postérieures |
| Analytics | MarketMath, Search, Simulator, Optimizer ; statistiques descriptives et scénarios | Price, Attempt, Catch, Area, Profile | Search approximatif n’est pas une preuve de vente ; pas de temps actif observé à partir de zéros OCR ; réutiliser les fonctions pures sans transformer les estimations en faits |
| MarketFinance | Valorisation à quantité actuelle constante et variation de période | PriceHistory, PriceTrend | Ni caisse ni bénéfice réalisé ; conserver ce rôle, ajouter une projection financière distincte |
| FarmPlanner | Plans zone/appât/canne, raretés choisies, coûts FB/FC, probabilité totale conservée | FarmPlanData, Fish, Prices, Area, Profile, FarmCosts/FarmRanking | Classement net/100 lancers ; hypothèses déclarées, pas de temps réel par lancer ; ajouter objectifs et données suffisantes avant toute recommandation horaire |
| FarmCosts | Coût énergétique, accès et budget | FarmBudget, zone/spot/date | Dépenses estimées de plan, pas paiements observés ; ne pas les poster automatiquement en comptabilité |
| FishDex | Preuves par référence, variantes indépendantes, filtres et zones ; notifications après résultat validé | Fish/Area/Prices, FishDexProof, Store.FishDex | Collection ≠ inventaire actuel ; importation ≠ première capture. Réutiliser les preuves, ajouter seulement l’assistant de manquants et disponibilité prouvée |
| Workspace | Agrège les données, Reload, actualisation Market, session automatique UTC, validation métier et événement FishDexDiscovered | Store, WikiSync, FarmPlans/Odds, MVVM Toolkit | Reload relit les collections et synchronise FishDex ; pas de bus métier durable général. Découpler projections après commit, sans travaux avant la fermeture |
| ManualSaleObservation | Types OCR, parseur canonique, état du suivi de vente et observations datées | Fish, variantes, gardes/fraîcheur | Deux preuves fraîches et quantité finale conservées ; pas de déduction sur fuzzy matching. Suggestions multimodales à évaluer avec corpus indépendant |
| ManualSaleVisualReader | Windows OCR, RGB/or/sombre et découpes pour lignes/quantité/prix | OcrEngine, CapturedPixels, InventoryVisualReader, JohnSaleVisual | Dépendance Windows/langue/DPI ; passes d’une image corrélées, corpus Shiny et quantités limité. Réutiliser la pipeline, mesurer erreurs réelles avant modèle lourd |
| Store.ManualSales | Transaction de vente, contrôle du stock, marqueur idempotent, revue et correction | Store, Catches/Sales/Settings, ObservedManualSale | Une vente par unité ; marqueurs dans Settings ; annulation supprime Sales. Transformer en compensation traçable avant FK du nouveau journal |
| BufferedCatchInbox | Admission bornée, copies indépendantes, writer unique, durabilité puis consommation après scellement | CatchCaptureInbox/FCP, channels, CaptureAcquisitionPolicy | 8 lots, 64 Mio réservés, seuil disque 256 fichiers/512 Mio, aucune éviction ; pannes et saturation restent possibles. Brancher les nouvelles projections après validation métier uniquement |
| OverlayWindow.Navigation | Vues internes, retour ShowHome, historique, dialogs intégrés, géométries d’accueil/pages séparées | WPF, OverlayDisplay, WindowGeometry, pages | Garder positions/DPI/profils ; nouvelles pages exigent clés propres et mapping du menu, jamais de remplacement de l’accueil |
| CompactNavigationBar / Header | Cinq raccourcis, largeur 368 DIP, menu sombre si manque de place | UniformGrid, HeaderMenu, styles App.xaml | Huit/neuf onglets ne tiennent pas dans 368 DIP ; ne pas simplement ajouter des colonnes. Proposition ci-dessous |
| Store.Backup / Restore | Sauvegarde SQLite en ligne, vérification partielle de restauration | Microsoft.Data.Sqlite, système de fichiers | Corrections de validation, coordination et récupération nécessaires, catalogage inexistant ; pas de doublon avec un simple export JSON |

### Fonctionnalités présentes, partielles et nouvelles

Présentes dans le code et vérifiées par les tests/diagnostics concernés : bannière et navigation, Inventaire groupé, Marché/historique, Farm par raretés et coûts, FishDex, reconnaissance visuelle et revue des ventes, sauvegarde/restauration simple. Les observations réelles historiques ne sont pas répétées ici ; ne pas généraliser une réussite de diagnostic à toutes les conditions de jeu.

Partielles : statistiques et finances existent déjà dans ToolsView.Statistics (périodes, captures/tentatives, valeur connue, revenus connus/inconnus, coûts enregistrés, distinction marge/flux) ; Dashboard, Optimizer et Simulator existent aussi. Session est déjà persistée et Workspace.StartSession regroupe automatiquement par journée UTC ; ce n’est ni une mesure du temps actif ni un historique de stratégies homogènes. Préserver cette infrastructure et l’étendre.

À développer : Profil moderne, journal complet append-only, rapprochement à delta/annulation, sessions actives comparables avec durées de qualité connue, dépenses FB/FC normalisées, assistant FishDex stratégique, Guides vérifiés, catalogue/restauration complète de sauvegardes, diagnostics réellement observés et exports anonymisés. Aucun état de service « opérationnel » n’est déduit de son seul réglage d’activation.

### Proposition de navigation compacte

Conserver exactement les dimensions de l’Accueil et ses raccourcis actuels. Garder les cinq accès directs existants lorsqu’ils tiennent ; ajouter un accès secondaire « Plus » pour Profil, Statistiques et Guides dans l’espace disponible, ou les inclure dans le menu existant si cet ajout ne tient pas. Paramètres reste accessible par ⚙, Inventaire offre Journal. Sur les petites largeurs, un menu unique liste Accueil, Profil, Inventaire, Marché, FishDex, Farm, Statistiques, Guides, Paramètres dans cet ordre. Sur grandes pages, les mêmes destinations peuvent utiliser des onglets plus larges sans agrandir la bannière.

Calculer la largeur réelle des textes + commandes + stock à DPI courant au lieu d’un seuil fixe supposant cinq onglets. Styles sombres communs, page active accessible au clavier, nom complet dans menu/infobulle, pas de défilement horizontal de navigation. Taille/position/transparence/préréglages personnels inchangés ; nouvelles pages ont des clés de géométrie propres. Critères : 560/760/1100 DIP et 96/144/192 DPI, noms longs, compteur large, retour à la pêche restituant la géométrie d’origine. Proposition seulement, pas nouveaux onglets déjà livrés.

## Sources de données et événements

Référentiels publics embarqués assets/seed.json, farm-plans.json, farm-odds.json et manifeste fish-images.json ; collecte WikiSync limitée aux pages autorisées www.fishao.net, séquentielle/cache/annulation ; MarketPriceReader comme repli 403 WebView2 privé. Les portraits publics sont des illustrations, aucune preuve automatique de variante. L’actualité et l’exhaustivité des données wiki ne sont pas déduites du fait qu’un JSON est chargé.

Événements actuels : Store.AddCatch écrit Catch/Attempt/signature ensemble ; RecordObservedSale écrit stock/Sales/marqueur ensemble ; ReplaceInventory écrit snapshot/stock et protège les captures postérieures ; Reload déclenche les projections/notifications FishDex. Pas de journal événementiel durable unifié ; PropertyChanged et FishDexDiscovered sont des notifications mémoire, pas des garanties de livraison transactionnelle. Le futur BusinessEvents doit être écrit avec les données et repris après crash, sans doubler Sales ou les preuves FishDex.

## Mesures de référence nouvellement exécutées

### Protocole

Mesures Windows/WPF à 96 DPI sur copie de l’instantané vérifié, jeu et réseau désactivés dans cette instance. Le jeu et l’application personnelle continuent indépendamment sur le poste : charge de fond non contrôlée. Les images du diagnostic sont privées dans TestResults/phase0 ; elles ne sont pas des assets publics. Les temps d’ouverture incluent construction/layout et Dispatcher ApplicationIdle, pas une mesure de cadence physique à l’écran. Un seul cycle final par page : aucune promesse statistique de latence universelle.

Le premier essai UI et le premier rejeu sont conservés séparément. Le premier fichier FCP sélectionné était négatif (0/30 repères positifs, OCR non reconnu) et le banc utilisait la voie compressée historique. Il n’est pas utilisé comme preuve de performance de la capture rapide. Le diagnostic a été étendu, sans modifier la production, pour choisir une image strictement qualifiée et activer rapidFirst.

### Démarrage, pages, listes, CPU et RAM

Relevé final `TestResults/phase0/ui-final.json` :

| Mesure | Résultat actuel isolé |
|---|---:|
| Âge du processus à l’Accueil rendu | 2 696 ms |
| Copie du snapshot + Store/Workspace + premier rendu | 2 471 ms |
| Inventaire | 1 022 ms |
| Marché | 457 ms |
| FishDex | 291 ms |
| Farm | 218 ms |
| Paramètres overlay | 67 ms |
| Statistiques déjà présentes | 75 ms |
| Page outils/sauvegardes | 58 ms |
| Défilement programmatique Inventaire, 20 positions | moyenne 33,65 ms ; maximum 65,02 ms |
| FarmPlanner.Rank, 12 appels | moyenne 4,70 ms ; maximum 15,62 ms |
| Working set / mémoire privée / pic working set | 218,63 / 183,41 / 233,68 Mio |
| CPU du processus pendant le banc complet | 13 281 ms cumulées |
| CPU après 2 s de stabilisation, fenêtre de 5 s | 290,50 ms CPU/s, soit environ 29 % d’un cœur |

Le démarrage est celui du diagnostic avec copie/validation/projections et services désactivés ; ce n’est pas le démarrage personnel complet en jeu. La consommation CPU mesurée reste élevée pour une instance sans services, sans attribution causale démontrée ; ne pas annoncer un repos quasi nul ni un gain. Le banc de listes mesure des changements programmatiques de position, pas les FPS du défilement utilisateur. La géométrie Accueil avant/après les sept pages est identique (903×152 DIP et même position dans la copie).

### SQLite et sauvegarde

Lecture Python de `Catches WHERE Held=1` sur copie : 25 requêtes, moyenne 6,03 ms, maximum 8,26 ms, distinctes des temps de désérialisation C#/Reload. Sauvegarde Microsoft.Data.Sqlite sur copie : cinq mesures, moyenne 73,61 ms (première 122,42 ms), fichier 22 069 248 octets. Vérifications structurelle/FK après la sauvegarde et après restauration isolée réussies ; restauration 150,35 ms. La copie de sécurité initiale via l’API Python a pris 104,37 ms : autre wrapper/protocole, pas une comparaison de versions.

### Capture et OCR hors ligne

`TestResults/phase0/capture-qualified-rapid.json` : une seule image privée qualifiée, 1000×700 ; 30 répétitions de qualification/persistance, dix appels Windows OCR sur les mêmes pixels. Repères positifs 30/30, identité reconnue 10/10 ; ces répétitions ne constituent pas dix prises réelles indépendantes ni un taux de fiabilité.

Qualification moyenne 0,086 ms ; copie 0,694 ms ; admission → première durabilité observée par polling 11,37 ms ; disponibilité scellée/finale 27,24 ms ; OCR 75,94 ms ; parse métier 2,86 ms. CPU 6 531 ms, durée 6 025 ms, pic working set environ 331,55 Mio. Le banc comprend également des sauvegardes synchrones de comparaison historique ; son CPU total n’est pas la consommation de production.

La première durabilité du banc inclut l’ordonnancement/polling ; elle n’est ni détection → Échap, ni apparition → disparition, ni disponibilité du prochain lancer. Aucun transport clavier, acquisition live de la fenêtre du jeu, test de fermeture réelle ou taux réel de vente/QTE mesuré. Les résultats historiques de docs/CAPTURE_READINESS.md, CAPTURE_PERFORMANCE.md et SALES_QTE_STABILITY.md restent historiques et ne sont pas présentés comme une nouvelle mesure.

## Sécurité et dépendances

.NET SDK local ; Core net10.0, Infrastructure net10.0, App net10.0-windows10.0.19041.0/WPF, tests xUnit. Dépendances directes : WebView2 1.0.4370.26, CommunityToolkit.Mvvm 8.4.0, Microsoft.Data.Sqlite 10.0.15, AngleSharp 1.11.0, SQLitePCLRaw.bundle_e_sqlite3 3.0.5 ; outils de tests Microsoft.NET.Test.Sdk 17.14.1, xUnit 2.9.3 et runner 3.1.4. Liste transitive exacte : `TestResults/phase0/dependencies.json`.

Compilation/restauration dans le bac restreint : NU1900, index NuGet inaccessible. Audit séparé avec accès réseau : commande `dotnet list FishaoCompanion.sln package --include-transitive --vulnerable --no-restore --format json`, code de sortie 0, aucun problème/vulnérabilité connu signalé ; preuve `nuget-audit-direct.json`. Aucune mise à jour de dépendance. Cela ne garantit pas l’absence de faille inconnue ni un audit du client de jeu.

.gitignore exclut .tools, TestResults, dist, SQLite et journaux WAL, sauvegardes, profils/caches et secrets courants. Aucun fichier SQLite/certificat/clé/env trouvé parmi les chemins suivis interrogés. Un contrôle des 212 fichiers suivis n’a trouvé ni fichier binaire ni les motifs recherchés de clés privées/tokens GitHub/OpenAI ; rapport privé `tracked-files-audit.json`. Le contrôle de secrets est ciblé, pas une certification exhaustive : les rapports historiques peuvent contenir chemins/mesures personnels et doivent être revus avant toute publication. La nouvelle copie privée et ses captures sont ignorées ; aucune transmission de ces données par l’audit réseau NuGet.

## Vérifications graphiques et tests

Inspection native via le skill Computer Use sur la seule instance de diagnostic : paramètres avancés, défilement jusqu’à la carte de rétention, lecture du texte de désactivation, enregistrement du nombre, fermeture normale. La fenêtre personnelle et le jeu n’ont reçu aucune action. Le nombre souhaité reste une préférence et n’active pas de nettoyage. Carte lisible à la taille testée ; certaines anciennes phrases des outils débordent horizontalement et le texte statique « reconnaissance activée » ne décrit pas l’état réel dans un diagnostic sans services : à corriger avec les vrais états de service en phase 4, sans prétendre les avoir réparés ici.

Le diagnostic a rendu Accueil/Inventaire/Marché/FishDex/Farm/Paramètres/Statistiques/sauvegardes, avec captures privées et vérification de retour à la géométrie d’origine. Pas de validation exhaustive de tous les parcours ou de tous les DPI dans cette phase.

- Compilation initiale : réussite, 0 erreur, NU1900.
- Suite initiale : 2 648 réussis, 0 échec, 0 ignoré.
- Compilation finale : réussite, 0 erreur, sept avertissements NU1900 ; aucun nouvel avertissement C# restant.
- Suite finale : 2 658 réussis, 0 échec, 0 ignoré ; dix nouveaux tests BackupProtectionTests. Le risque partagé de sauvegarde/restauration justifie la suite complète.
- DDL proposé : 25 contrôles isolés réussis, aucune connexion à la base personnelle pour appliquer le schéma.
- Probes Store : commande compilée/exécutée séparément ; défaut FK reproduit, scénario WAL décrit plus haut. Une première invocation `dotnet run` a échoué sans diagnostic de compilation exploitable ; build explicite puis exécution de la DLL réussis, traces conservées.

Commandes reproductibles : scripts/build.ps1 ; scripts/test.ps1 -LogFileName phase0-final.trx ; outils audit-phase0-data.py et check-phase0-ddl.py avec répertoire de sortie neuf ; App --phase0-audit-checks --snapshot <copie-vérifiée> --report <rapport-privé> ; App --capture-performance --batch <fcp-privé> --qualified --rapid-first --report <rapport-privé>. Ne jamais omettre le profil/copie isolé dans les vérifications, ne pas utiliser les modes live ou native durant cet audit.

## Décisions et suite

Le plan détaillé est dans [EVOLUTION_PROGRAMME.md](EVOLUTION_PROGRAMME.md), la spécification dans [PHASE0_SQLITE.md](PHASE0_SQLITE.md). Aucune autorisation n’est demandée pour publier ou installer une version, puisque ces opérations ne sont pas engagées.

Avant mise en œuvre sensible : valider le schéma/protocole proposé et les règles de rétention ; corriger validation FK/JSON/schéma et protocole de restauration sur copies ; expliquer la référence CPU et compléter les mesures manquantes dans un périmètre autorisé. Toute migration/restauration personnelle, suppression d’anciennes sauvegardes ou installation exige une nouvelle autorisation selon la demande actuelle. Ne pas confondre approbation du plan et autorisation d’effacer les fichiers candidats.

## Fichiers attribuables à cette intervention

Modifiés : App.xaml.cs (désactivation du nettoyage et entrée diagnostic), Store.cs (ancien nettoyage rendu inoffensif), ToolsView.xaml.cs (texte et préférence), App.CapturePerformance.cs (sélection qualifiée/mode rapide uniquement du banc, timeout), docs/EVOLUTION_PROGRAMME.md, AI_INDEX.md, TASKS.md, TEST_REPORT.md, CHANGELOG.md et AGENTS.md (consignes actuelles).

Créés : App.Phase0AuditChecks.cs, BackupProtectionTests.cs, tools/audit-phase0-data.py, tools/check-phase0-ddl.py, tools/FishaoCompanion.Audit/{csproj,Program.cs}, docs/PHASE0_AUDIT.md, docs/PHASE0_SQLITE.md et docs/sql/PHASE1_PROPOSED.sql. Sorties privées : .tools/phase0-* et TestResults/phase0*. Aucun autre changement Git préexistant n’est revendiqué. Aucun paquet, installation, migration personnelle, action de jeu, commit, push ni publication.

Sources techniques consultées : [Microsoft.Data.Sqlite BackupDatabase](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/backup), [SQLite Online Backup API](https://www.sqlite.org/backup.html), [PRAGMA](https://www.sqlite.org/pragma.html). Les références de code local restent la vérité pour le comportement du Companion.
