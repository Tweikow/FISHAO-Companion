> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Phase 0 bis — Sécurisation et consolidation technique

## Portée et statut

Intervention du 05/12/2026, après validation conditionnelle de la phase 0. La version corrective visée est **1.0.52**, schéma pris en charge **v1 uniquement**. Aucune activation des douze structures proposées, aucune nouvelle statistique/finance/Guide/Farm, aucune modification de la bannière, des géométries personnelles, de l’acquisition, de la fermeture des prises ou du contrôleur QTE.

La version est préparée localement après contrôles ; aucune installation personnelle n’est autorisée dans cette demande. Les preuves finales de build, tests et paquet sont consignées dans TEST_REPORT.md. Les traces, copies, résultats détaillés et images restent privés dans `.tools/phase0bis-*` et `TestResults/phase0bis`.

## Sauvegarde SQLite vérifiée

`Store.Backup` utilise toujours l’API SQLite en ligne, adaptée aux bases ouvertes/WAL. Le protocole est désormais :

1. Acquérir la coordination du profil ; refuser un schéma incompatible avant tout accès en écriture.
2. Choisir un nom GUID unique, sans réutiliser les anciens fichiers ; un chemin final déjà présent est refusé. Créer un temporaire GUID dans le même répertoire et contrôler l’espace disponible.
3. Copier avec BackupDatabase ; fermer les connexions de copie.
4. Contrôler version, définition des quatorze tables/index indispensables, contraintes déclarées, absence de déclencheurs non pris en charge en v1, integrity_check et foreign_key_check.
5. Parser tous les JSON des tables métier/Settings ; vérifier les identités dénormalisées, espèces/sessions/captures, dates et valeurs essentielles, profil, géométries/calibration lorsqu’elles sont présentes, preuves FishDex et références JSON. Ne pas inventer un paramètre absent : les anciennes valeurs nulles autorisées restent nulles.
6. Calculer SHA-256 et taille ; publier par déplacement du temporaire validé vers un nom final inexistant. Écrire un manifeste de vérification séparé. La publication ne transforme jamais un fichier partiel en sauvegarde annoncée valide.

Si une erreur survient avant publication, le temporaire peut rester pour examen ; il ne porte pas le nom d’une sauvegarde finale et aucun ancien fichier n’est effacé. Si le manifeste échoue après publication, le fichier SQLite déjà validé reste conservé, mais l’appel signale l’erreur. Le contrôle ultérieur peut revalider une ancienne sauvegarde sans manifeste ; un manifeste présent dont l’empreinte ne correspond pas est refusé à la restauration.

Les erreurs d’espace, permissions et E/S sont remontées. Tests d’espace insuffisant et fautes d’E/S/permissions injectées : ce sont des simulations, pas un remplissage du disque personnel ni une modification de ses ACL. Les écrivains SQLite externes restent gouvernés par les verrous SQLite ; la sauvegarde donne un instantané des écritures validées, sans inclure les transactions non validées.

**Trois périmètres distincts :** une sauvegarde SQLite comprend les données et Settings/calibrations/FishDex qu’elle contient ; une sauvegarde complète du profil doit aussi inclure les fichiers nécessaires hors SQLite ; l’export actuel des paramètres est partiel. L’interface de sauvegarde et de restauration SQLite l’indique désormais explicitement. Les archives privées FCP/PNG ne sont pas incluses silencieusement dans un `.db`.

Le travail de sauvegarde/validation n’est ajouté à aucun chemin d’acquisition ou de fermeture. Les fichiers de ce chemin et le contrôleur QTE de production sont conservés. Les traces existantes du moniteur de prises sont déjà asynchrones et ne deviennent pas des sauvegardes.

## Coordination des écrivains et restauration

### Coordination commune

Chaque opération publique Store utilisant plusieurs lectures/écritures acquiert un verrou réentrant partagé par chemin de profil normalisé. Les connexions Open sont également couvertes jusqu’à leur libération. Un mutex nommé par empreinte de profil coordonne les processus de cette nouvelle implémentation. Cela englobe les décisions préalables, les transactions de stock, les confirmations/annulations, les imports, FishDex, paramètres, journaux et lectures nécessaires. Toutes ces API sont synchrones : aucune attente asynchrone n’est tenue à l’intérieur d’un verrou de thread.

L’application refuse une restauration pendant les services de pêche. L’utilisateur doit d’abord fermer normalement l’instance active, puis ouvrir le Companion avec `--maintenance`. Cette instance démarre sans capture, OCR en direct, ventes, lecture de niveau, QTE ni actualisation réseau automatique. Les FCP déjà persistés restent dans la file et ne sont pas consommés par la maintenance ; les revues de ventes durables restent en Settings. Les attentes de reconnaissance non prouvées ne sont pas reprises comme des ventes.

La restauration vérifie aussi les activités asynchrones réellement suivies : synchronisation Market, lecture d’inventaire et OCR manuel, en plus de Busy. Une opération en attente doit se terminer ou être annulée avant restauration. La reprise des services se fait par une fermeture puis un lancement normal explicites ; aucun ancien callback d’une session de pêche suspendue n’est réactivé dans la base remplacée.

### Protocole de remplacement

1. Valider la sauvegarde source en lecture seule et, si présent, son manifeste.
2. En maintenance sans activité en attente, acquérir la coordination globale du profil.
3. Vérifier la place pour la préparation, la copie de sécurité et le remplacement.
4. Créer une sauvegarde **vérifiée** de l’état courant. Si l’état courant est invalide, ne pas annoncer une copie valide et refuser le remplacement normal ; une récupération spécialisée doit préserver le fichier défectueux.
5. Préparer une nouvelle base par l’API de sauvegarde dans un emplacement temporaire et la valider.
6. Vider le WAL par checkpoint, fermer la connexion et vérifier l’absence de connexions/fichiers WAL/SHM encore actifs. Un lecteur/écrivain externe conservant une connexion provoque un refus ; aucun WAL/SHM utilisateur n’est supprimé pour forcer le passage.
7. Écrire et flusher un marqueur de restauration contenant les chemins de sécurité/préparation/retour. Effectuer un remplacement File.Replace qui conserve la base précédente dans un fichier distinct.
8. Revalider la base publiée. Retirer le marqueur seulement après réussite et avancer la génération partagée de restauration pour invalider les projections FishDex.
9. Recharger le Workspace puis fermer la maintenance après information, sans sauvegarder l’ancienne géométrie de fenêtre. La reprise normale est une action explicite ultérieure.

Un échec géré après remplacement tente un retour atomique à la base précédente et conserve l’image de restauration échouée. Si le retour ne peut être vérifié, le marqueur reste et le démarrage suivant refuse d’écrire. Les sauvegardes de sécurité ne sont jamais purgées.

### Interruption et récupération explicite

Le constructeur et Open refusent les accès normaux avec un marqueur de restauration interrompue. `Store.RecoverInterruptedRestore` est une opération explicite de récupération, pas un mécanisme automatique au lancement : elle utilise la copie de sécurité validée dans le profil, conserve les fichiers intermédiaires et revalide le résultat. Un chemin de récupération hors du profil est refusé. L’outil de test n’autorise ses sorties de crash que sous `.tools`.

Trois sous-processus de test ont été terminés immédiatement avec le code 83, sans dérouler les finally, avant remplacement, après remplacement et après validation. Chaque reprise a été bloquée, puis la récupération explicite a rétabli la valeur et l’état pré-restauration sur la copie. Cela simule un arrêt brutal de processus ; aucun arrêt électrique, crash du système ni panne matérielle n’a été provoqué ou prouvé couvert universellement.

Limites : les anciens exécutables et clients SQLite tiers n’adoptent pas le nouveau mutex. Le mode maintenance, le mutex d’instance de l’application et le refus des connexions SQLite externes sont nécessaires ; aucun protocole ne doit être présenté comme une protection rétroactive de tous les anciens logiciels. Les fichiers annexes ne sont pas restaurés par l’opération SQLite seule.

## Garde de compatibilité avant écriture

Le constructeur ouvre une base existante en lecture seule avant de considérer Migrate. Version exactement v1, métadonnées uniques et datées, structures/contraintes indispensables sont exigées. Migrate ne crée le schéma que si le fichier de base est absent. Une base existante sans métadonnées valides n’est pas assimilée à un nouveau profil vide.

Chaque Open vérifie à nouveau la version avant d’ouvrir en écriture ; une instance déjà construite refuse donc de modifier une base devenue future/incompatible. Les structures connues de v2 accompagnées d’un marqueur v1 sont également refusées. Un fichier supprimé après ouverture n’est pas remplacé silencieusement par une base vide.

Tests : v1 normale, versions 2/999, ligne de version absente, table absente, métadonnées invalides et structures v2 avec mauvais marqueur ; empreinte du fichier inchangée après refus du constructeur et d’une écriture. Tables/index manquants, JSON/calibration invalides, FK invalides et déclencheur inattendu sont refusés à la sauvegarde/restauration.

Pour une future migration autorisée vers v2, utiliser un emplacement de profil versionné distinct, avec copie/migration vérifiée et sélection explicite par le nouveau lanceur. L’ancienne installation conserve son profil v1 ; elle n’est pas dirigée vers la base migrée. Un simple ACL par utilisateur ne distingue pas deux exécutables du même compte. Le retour à une ancienne version nécessite une sauvegarde v1 et un arbitrage sur les faits produits depuis ; aucune migration descendante automatique ni écrasement silencieux.

## Profilage CPU et allocations

### Protocole reproductible

Outil Microsoft dotnet-trace 10.0.750501, profils `dotnet-sampled-thread-time,gc-verbose`, processus isolés avec services/réseau désactivés et copie d’un même instantané vérifié. Deux processus avant et deux après, alternés. Pour chaque état : stabilisation 3 s puis trois fenêtres indépendantes de 2 s. États : Accueil, Inventaire première ouverture/réouverture, Marché, FishDex, Farm, Statistiques existantes, Paramètres, inactive, minimisée et navigation.

Mesures : CPU processus et threads, working set/mémoire privée, allocations, collections GC 0/1/2, ouvertures SQLite, Dispatcher posted/completed, PropertyChanged, nombre de DispatcherTimer lorsque l’introspection du runtime est disponible. Aucun abonnement CompositionTarget.Rendering n’est ajouté : il pourrait lui-même demander du rendu. Le poste utilisateur reste un environnement partagé, sans contrôle de la charge des autres applications.

Les premières explorations sont conservées sous `profile-before*` et `profile-after*`. L’instrumentation de description des threads ajoutait des allocations dans la fenêtre mesurée : le protocole final prend les compteurs avant cette introspection et utilise des versions appariées du diagnostic. Les traces `final-*` et rapports `final-profile-*` sont la référence finale, les premiers essais ne sont pas effacés ni mélangés.

### Interprétation et limites

Les premières répétitions longues ne reproduisent pas les 290,50 ms CPU/s de la fenêtre historique : Accueil autour de 20–29 ms CPU/s, sans ouvertures SQLite ni PropertyChanged répétés pendant les fenêtres stables. La mesure historique n’est donc pas une preuve de consommation permanente à 29 % d’un cœur.

Les piles .NET les plus échantillonnées sont notamment WaitHandle.WaitOneNoCheck, LowLevelLifoSemaphore.WaitForSignal, Dispatcher.GetMessage, GetQueuedCompletionStatus et le finalizer. **Le profil sampled-thread-time mesure des piles dans le temps, y compris les attentes ; ces pourcentages ne sont pas des pourcentages CPU.** Le compteur CPU par thread montre qu’une partie du coût provient de threads sans piles managées exploitables. Le module de départ n’est pas résolu dans cette configuration. Il n’est donc pas démontré que WPF, le jeu, un timer métier ou une fonction native précise soit responsable de tout le coût.

Les fonctions métier coûteuses à la navigation ont en revanche une cause vérifiable : Workspace.Latest effectuait des filtrages/tris répétés du tableau des prix, notamment une fois par unité possédée dans RefreshState ; InventoryView.RefreshRows reconstruisait la projection au constructeur puis au Loaded sans changement de snapshot. Leur correction est mesurée séparément. Aucune baisse de cadence de capture, temporisation artificielle ou modification du QTE n’est utilisée.

Le timer Farm actif visible est attendu : il vérifie le changement de minute et l’expiration d’accès. Une fenêtre traversant une minute peut comporter un recalcul/lectures SQLite ; elle doit être distinguée d’un repos sans événement. Aucun rafraîchissement permanent des pages cachées n’est démontré par les compteurs. Les mesures d’une centaine de secondes par processus ne valent pas un test de plusieurs heures.

## Navigation et cohérence des caches

- Workspace reconstruit un index des derniers prix et des historiques **à chaque Reload**, après lecture des prix. Latest devient un accès par espèce/variante ; History retourne une copie du tableau pour empêcher la modification externe du cache.
- InventoryView ne reconstruit pas un snapshot identique au Loaded : références Inventory/Prices/Fish, période et jour UTC doivent tous être inchangés. Un Reload change les snapshots et déclenche la mise à jour ; les changements de stock/prix et de période restent visibles.
- L’historique de navigation est borné aux seize vues précédentes, pour éviter de conserver une suite illimitée de contrôles WPF. Retour conserve les vues récentes ; Accueil continue de vider cet historique et de restituer sa géométrie.
- Aucun cache de vue qui masquerait un stock périmé, aucun changement de dimensions/position/transparence, aucun nouvel onglet graphique. Les abonnements d’une vue d’inventaire déchargée sont testés en observant l’absence de reconstruction après Reload.

Les mesures exploratoires appariées montrent un gain de première ouverture Inventaire d’environ 1 185 → 766 ms et de réouverture 730 → 443 ms. Le retour Accueil bénéficie surtout de l’index de prix. Ces chiffres sont remplacés pour la conclusion par la matrice finale ; ils ne sont pas des latences garanties ni des FPS. Les autres pages n’ont pas toutes gagné et aucun gain général du CPU au repos n’est revendiqué.

La décomposition complémentaire distingue lecture brute SQLite et désérialisation sur la copie, projection InventoryItem.Build, construction des contrôles et rattachement/layout WPF. Les portraits réseau sont désactivés : ces mesures ne décrivent pas un téléchargement ni tous les caches d’images personnels. Les phases de layout et de rendu physique ne sont pas séparées par une simple attente Dispatcher idle.

## Schéma proposé et invariants du futur journal

Toujours douze structures additionnelles, quatorze tables existantes conservées ; pas de second stock maître ni de seconde identité de session. `SessionDetails` reste une extension 1–1 de Sessions. Les responsabilités et liens détaillés restent dans PHASE0_SQLITE.md.

Le DDL proposé est renforcé : transitions d’état de synchronisation, correspondance événement/mouvement et signe du delta, compensation rattachée à l’original, limites d’allocation de montants connus, événement Sync obligatoire lors de l’application et identifiant d’observation de vente unique. Les flux sont séparés de la valorisation Market et des estimations Farm.

**Double comptabilisation :** les futures Sales par unité portent le même ObservationId que l’événement de lot (SaleObservationId unique). La projection prend le flux financier du lot et exclut alors les anciennes lignes unitaires correspondantes ; elle ne somme pas les deux sources. Les ventes historiques non reliées restent des faits hérités ; elles ne sont pas arbitrairement transformées en nouveaux événements. Une contre-écriture conserve l’original et annule son flux ; stock corrigé et OpeningBalance ne créent aucun revenu.

Le contrôle SQL initial est renforcé à 26 cas et complété par 18 contrôles d’intégration de prototype : signes, allocations, cinq unités/lot unique, compensation financière sans effacement, rollback après chacune de cinq écritures, deux écrivains concurrents dont un rejeté pour révision périmée, rejet d’une ancienne époque de profil, replay et préservation des quatorze tables historiques dans la copie d’étude. Total : 44 contrôles. Le prototype modifie une copie séparée pour les essais de commit ; il n’est pas le journal de production.

### Inventaire des écrivains à intégrer en phase 1

| Chemin actuel | Mutation et transaction existante | Participation future à InventoryRevision |
|---|---|---|
| AddCatch | Catch + Attempt + signature OCR atomiques | Même transaction : événement de capture, +1 et révision ; stable ObservationId |
| RecordObservedSale | Held, Sales par unité, marqueur d’observation | Même transaction : événement/lot, mouvements négatifs, flux FB connu/inconnu, révision |
| DisposeCatch → DisposeInventory | Sortie déclarée de sélection, Sales par unité | Identifiant stable de lot à créer ; aucune addition parallèle des flux |
| DisposeInventoryAtPrices | Vérification de prix puis sortie atomique | Événement de déclaration et provenance du prix, révision et journal ; prix wiki n’est pas preuve d’une vente réelle |
| RemoveInventory | Held=false et dernier retrait | Mouvement Removal, pas revenu, incrément une fois par opération |
| UndoInventoryRemoval | Rétablissement des unités encore admissibles | Compensation liée à l’original, état courant/revision vérifiés, pas capture |
| ReplaceInventory | Remplacement de stock/snapshot en transaction | Écarts observés, couverture et révision/époque validées ; conserver prises et ventes postérieures |
| UndoObservedSale | Rétablit stock et supprime actuellement Sales | À remplacer en v2 par compensation append-only avant activation des nouvelles FK ; aucune correction historique personnelle ici |
| Import(DataBundle) | Référentiels/prix, aucune écriture directe du stock | Pas faux événement de pêche ; invalidation de projections de prix ; import de stock passe par ReplaceInventory |
| Restore / récupération | Remplacement de tout l’état | Maintenance, nouvelle époque de profil durable en v2, invalidation de toutes les attentes/projections |
| Set / FishDex / sessions / logs | Métadonnées/preuves, pas de stock Held direct | Les métadonnées métier de stock doivent être écrites avec leur opération dédiée ; ne pas créer un écrivain parallèle dans Settings |

Le DDL proposé inclut désormais un jeton Epoch dans InventoryRevision et BasisEpoch dans SyncOperations, en complément de Revision, pour qu’une ancienne révision restaurée ne réautorise pas une attente antérieure. Le futur service de restauration v2 devra renouveler cette époque avant reprise ; le format v1 courant n’ajoute pas ce champ. Tous les chemins devront être testés avec rollback après chaque étape ; un seul chemin oublié invaliderait la protection. Les tests de prototype ne prouvent pas cette intégration encore inexistante.

## Architecture de navigation préparée, interface actuelle conservée

Une future liste centrale de destinations décrira titre, fabrique, page active et clé de géométrie. En largeur suffisante, conserver les cinq accès directs actuels et ajouter Plus pour Profil/Statistiques/Guides ; sinon utiliser le menu existant avec les mêmes destinations. Paramètres reste dans ⚙, Journal dans Inventaire. Les largeurs seront calculées à DPI courant avec le stock et les commandes fixes ; aucune rangée horizontale débordante et aucun agrandissement forcé de la bannière. Profil/Statistiques/Guides auront leurs propres clés de taille, sans migration arbitraire des clés existantes. Navigation clavier, sélection active et Ui.Dialog intégrés seront partagés. Cette architecture n’est pas une refonte déjà développée.

OpeningBalance est une photographie datée de possession au démarrage du journal, sans Capture/Attempt/Sale/recette ni faux déblocage FishDex historique. Ne pas reconstruire d’anciennes transactions non prouvées, convertir NULL en zéro ou comptabiliser les hypothèses Farm comme dépenses.

## Protocole passif en jeu — préparé, non activé

Autorisation spécifique requise avant une nouvelle collecte. Aucun nouvel observateur de jeu ni transport clavier n’a été activé pour cette intervention.

Proposition : un seul moniteur existant, lancers manuels et options existantes inchangées ; instrumentation légère par ObservationId et horloge monotone. Événements : acquisition/début-fin qualification, admission, première durabilité, scellement/fin de persistance, début-fin OCR, enregistrement validé, commande de fermeture existante et observations visuelles de disparition. La collecte ne crée aucune commande et ne remplace pas le contrôleur ni le fermeur existants.

Séparer admission → commande, première absence détectée, disparition complète si observable et disponibilité du prochain lancer. Si une borne ne peut pas être observée, la laisser inconnue. Enregistrer CPU/RAM/file/saturations/erreurs et identités non reconnues ; ne pas exclure les interruptions ou échecs du dénominateur. Rapporter nombre d’apparitions indépendantes, distributions p50/p95/max et caractéristiques du poste ; les passes d’un même pixel ne sont pas plusieurs prises.

Écriture des traces hors acquisition dans une file bornée ; aucune attente de rapport, compression supplémentaire ou calcul statistique avant fermeture. Pas de capture d’autre application, collecte limitée au jeu déjà identifié ; images privées uniquement sur sélection explicite, sans envoi réseau. Arrêt de la collecte au changement de contexte ; préserver le fonctionnement existant et ses réglages. L’essai réel ne conditionne pas les tests isolés pouvant avancer maintenant.

## Version intermédiaire et conditions de passage

1.0.52 reste sur schéma v1. Le paquet doit être créé dans un répertoire neuf et sélectionne les seuls contenus distribuables ; les rapports internes racine, profils, FCP, PNG privés, sauvegardes et traces ne sont pas copiés par défaut. ZIP/installateur locaux seulement, aucun commit/push/publication distante ni installation personnelle.

Passage à la phase 1 après les contrôles finaux : défaut FK corrigé ; sauvegarde/restauration et récupération éprouvées sur copies ; garde avant écriture ; limites du profilage explicites ; références reproductibles ; plan de concurrence couvrant tous les écrivains ; cohérence des caches/retour géométrique vérifiée ; aucune régression significative inexpliquée. Les réserves natives, matériel, réseau partagé, longue durée et mesures de jeu restent visibles ; elles ne sont pas transformées en garanties.

La validation conceptuelle du schéma ne vaut toujours pas autorisation de migration personnelle. La reprise normale après maintenance, une restauration personnelle, une migration, une collecte en jeu, l’installation corrective et toute suppression de sauvegarde nécessitent les autorisations requises ; aucune de ces actions n’est effectuée ici.

Références : [outil officiel dotnet-trace et limites des piles natives](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-trace), [sauvegarde Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/backup), [atomicité SQLite et limites matérielles](https://www.sqlite.org/atomiccommit.html). Les observations du Companion sont établies par les rapports privés de cette intervention, pas déduites de ces seules documentations.


## Résultats finaux et livraison locale

- Suite complète finale : **2 689 tests réussis**, aucun échec/ignoré (phase0bis-delivery.trx). Compilation/publication réussies ; NU1900 dans le bac restreint. Audit NuGet réseau finalement exécuté avec code 0 et aucune vulnérabilité connue signalée. La tentative précédente avait été bloquée par une limite du contrôle d’approbation ; elle n’avait pas été exécutée ni contournée.
- DDL : **44 contrôles** sur copies (26 + 18) ; trois arrêts abrupts de processus récupérés ; défaut FK désormais refusé à la sauvegarde et à la restauration. Le WAL externe actif est refusé pour remplacement, plutôt que supprimé.
- Paquet autonome : 13 contrôles WPF de consolidation réussis, contrôle Inventaire/Marché existant réussi, smoke de persistance réussi et rejeu qualifié rapide réussi. Aucun test de fermeture réelle en jeu ni de cycle d’installation personnelle.
- Protection supplémentaire du parcours UI : maintenance inactive sans effacer le choix QTE, géométrie/calibration/choix QTE restaurés préservés à la fermeture. Une preuve FishDex retirée et incertaine peut être archivée ; une preuve active avec référence invalide est refusée.

### Référence finale de navigation

Quatre processus alternés, instrumentation identique : première ouverture Inventaire **1 240 → 715 ms**, réouverture **631 → 456 ms**, retour Accueil **259 → 33 ms**. Les deux ouvertures par version restent un petit échantillon, pas une garantie.

Des boucles rapides montrent des sous-temps de rattachement plus longs pour certaines pages. Le banc complémentaire stabilise 200 ms hors chronométrage après l’Accueil et mesure aussi le cycle complet (travail Accueil + ouverture, pause exclue), huit mesures chaudes :

| Page | Ouverture seule avant → après (ms) | Cycle complet avant → après (ms) |
|---|---:|---:|
| Inventaire | 488 → 332 | 587 → 358 |
| Marché | 265 → 305 | 369 → 345 |
| FishDex | 128 → 159 | 236 → 197 |
| Farm | 166 → 187 | 263 → 218 |
| Statistiques | 46 → 50 | 143 → 78 |
| Paramètres | 38 → 42 | 130 → 63 |

Le cycle complet gagne sur les six pages, mais tous les sous-temps ne gagnent pas : ne pas annoncer une accélération uniforme. Les temps Dispatcher/layout ne sont pas un chronométrage physique de présentation ; les coûts natifs et la charge du poste restent des limites. En décomposition complémentaire : construction Inventaire environ 12,5 ms puis rattachement/layout environ 468 ms sur le paquet testé. Lectures chaudes sur copie : Catches ~14 ms bruts + ~92 ms de désérialisation ; Prices ~5,6 + ~43,2 ms ; ce ne sont pas tous des coûts répétés à chaque ouverture.

CPU au repos final : Accueil ~20,8 → 39,1 ms CPU/s, sans lecture SQLite ni notification métier répétée ; aucun gain global au repos démontré. Les 290,5 ms/s historiques ne sont pas reproduits comme charge permanente. Les fenêtres GC au repos restent sans collection ; des pics Dispatcher/FishDex et le passage de minute Farm restent visibles dans les rapports. Les limites d’attribution native sont établies, pas remplacées par une hypothèse WPF.

### Passage à la phase 1

Consolidation validée sur le périmètre isolé de protection et de cohérence ; navigation globalement améliorée avec les sous-coûts ci-dessus conservés comme réserves. L’analyse native fine et les mesures de jeu ne sont pas présentées comme acquises. Le schéma v2 n’est pas activé et le futur journal reste à intégrer/tester sur tous les écrivains. Le lancement des fonctionnalités majeures, la migration/restauration personnelle, l’installation et la collecte en jeu ne sont pas exécutés par cette livraison.

Fichiers principaux : Store.cs/Store.Protection.cs/Store.ManualSales.cs/Store.FishDex.cs/AssemblyInfo.cs ; Workspace, InventoryView, OverlayWindow.Navigation et OverlayWindow.xaml.cs, ToolsView.Forms/ToolsView.xaml.cs, App.xaml.cs/App.ConsolidationProfile.cs ; StoreProtectionTests et adaptation du test de rollback ManualSaleTests ; outil Audit, contrôles SQL, DDL proposé ; version, scripts de publication/installateur et documentation. Les modifications antérieures sont conservées et ne sont pas attribuées à cette intervention.

## Contrôle final de conservation et artefacts

Les 42 copies protégées dans `.tools/phase0-personal-snapshot/existing-backups` sont intactes par SHA-256. Dans le dossier actif, 30 des fichiers initialement relevés ne sont plus présents ; les douze restants ont la même empreinte et le dossier contient actuellement 18 sauvegardes. Aucune commande de cette intervention n’a supprimé une sauvegarde source. La cause externe n’a pas été instrumentée ; le nettoyage de l’ancienne installation est compatible avec ce constat, sans être démontré. Aucune restauration personnelle n’est effectuée pour masquer cet écart. Preuves privées : preservation-final.json et source-backup-drift.json.

EXE personnel toujours identique, version 1.0.50.0. Paquets locaux préparés : `dist/FishaoCompanion-1.0.52-Windows-x64.zip` et `dist/FishaoCompanion-Setup-1.0.52-Windows-x64.exe`. ZIP contrôlé (43 entrées, intégrité, exclusion des données privées et des chemins personnels), installateur compilé sans installation. SHA-256 ZIP : 3919c6b36a6e3934f39ffc1c5fe0dd5c8e519dfd35340d2bad1ff949cb89f68a ; installateur : A482A2C1FBE6159DFE8CC05B42DBB0F6FD71197AF267F44000A8C56A7DFD56B4. L’installateur n’a pas subi de nouveau cycle installation/désinstallation : aucune identité de test existante n’a été supprimée.
