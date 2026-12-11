> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Spécification SQLite proposée — phase 0, 05/12/2026

## Statut et limites d’autorisation

Actualisation phase 0 bis : voir [la consolidation](PHASE0BIS_CONSOLIDATION.md). Le DDL reste proposé uniquement. Il comprend maintenant transitions de synchronisation, contrôles d’allocation/signe, SaleObservationId, Epoch/BasisEpoch ; 44 contrôles SQL et prototypes sur copies. Le nouveau Store 1.0.52 refuse les structures v2 et protège le schéma v1 avant écriture ; les constats sur l’absence de garde dans ce document décrivent le code antérieur à la consolidation.

Proposition de schéma v2, non intégrée à Store.Migrate. Aucune migration personnelle autorisée ou exécutée. Le DDL est dans [sql/PHASE1_PROPOSED.sql](sql/PHASE1_PROPOSED.sql). Le banc [../tools/check-phase0-ddl.py](../tools/check-phase0-ddl.py) l’exécute uniquement sur une nouvelle copie de sauvegarde. Son succès vérifie les contraintes exercées, pas une migration produit ni les futurs traitements métier.

## Schéma actuel constaté

Store.Migrate déclare 14 tables. La copie personnelle vérifiée possède le même schéma version 1 :

| Table | Clé et contenu | Relations et limites |
|---|---|---|
| DatabaseMigrations | Version INTEGER PK, AppliedUtc | Une ligne version 1 ; contrôle de version avant écritures absent du constructeur actuel |
| Fish | Id TEXT PK, Name, Json | Référentiel espèce |
| Areas / Gear | Id TEXT PK, Json | Référentiels sans FK depuis le JSON métier |
| Prices | PK FishId/Variant/Day, Value, Json | FK Fish ; variante Normal/Shiny, prix non négatif |
| PriceCorrections | Id INTEGER PK, FishId, Day, OldJson, NewJson, Utc | Pas de FK explicite Fish |
| Sessions | Id TEXT PK, Json | Modèle Session(Id, Start, End nullable) |
| Catches | Id TEXT PK, SessionId, FishId, Held, Json | FK Sessions et Fish ; variante/date/coût dans JSON ; Held dupliqué dans JSON |
| Attempts | Id TEXT PK, SessionId, CatchId UNIQUE nullable, Json | FK Sessions et Catches ; coût/énergie/durée et indicateurs de connaissance dans JSON |
| Sales | Id TEXT PK, CatchId UNIQUE, Json | FK Catches ; revenus entiers, RevenueKnown et ObservationId dans JSON ; une vente par unité de stock |
| Settings | Key TEXT PK, Json | Profil, géométries, calibrations, preuves FishDex, marqueurs de ventes et dernier snapshot |
| Alerts / Notifications | Id TEXT PK, Json | Règles et notifications locales |
| SyncLogs | Id INTEGER PK, Utc, Status, Message | Diagnostics et synchronisations ; pas un journal métier de stock |

Index explicites : Prices(Day), Catches(SessionId), Catches(FishId), auxquels s’ajoutent les index de PK/UNIQUE. Open active les FK pour chaque connexion du Store, Pooling=false, busy_timeout=5000. Le mode journal n’est pas imposé par Open ; mesurer le profil plutôt que supposer WAL.

## Extensions retenues pour étude

Les 14 tables sont conservées. Les 12 tables additionnelles proposées sont :

| Structure | Responsabilité | Identité, relations et invariants |
|---|---|---|
| EvidenceSources | Provenance d’une observation/déclaration | Id stable ; UNIQUE Kind/Reference ; payload JSON limité et privé, aucune image embarquée |
| SessionDetails | Extension normalisée des Sessions actuelles | SessionId = PK et FK Sessions ; aucune seconde identité de session ; type LegacyDaily/InventoryImport/Observed/Manual, dates et qualité de durée |
| BackupArtifacts | Catalogue des fichiers et vérifications | Id, chemin relatif unique, profil local opaque, motif/version/taille/hash/contenu ; Valid nécessite VerifiedUtc ; Protected=true par défaut |
| BackupRetentionPolicy | Politique par profil | Désactivée par défaut ; activation nécessite consentement daté/versionné ; nombre, âge minimal et seuil disque explicites |
| BusinessEvents | Enveloppe durable d’un fait validé | Id stable + IdempotencyKey UNIQUE ; provenance obligatoire ; liens facultatifs Session/Catch/Sale ; append-only |
| InventoryRevision | Jeton de concurrence global | Ligne Id=1 ; incrément atomique dans chaque écriture du stock, pas seulement la synchronisation |
| SyncOperations | En-tête d’un rapprochement | Id stable, couverture, point d’observation, pages attendues, état, révision initiale, événement et sauvegarde vérifiée avant application |
| SyncPages | Preuve des pages effectivement lues | PK opération/page, date et provenance ; page validée explicitement |
| SyncObservations | Quantités observées par espèce/variante | PK opération/espèce/variante ; FK composite page ; quantité zéro explicite, absence de ligne = non observé |
| StockMovements | Journal des variations de possession | Delta signé non nul ; événement/espèce/variante unique ; compensation exacte du mouvement d’origine, au plus une compensation directe |
| FinancialTransactions | Flux confirmés ou montants inconnus | FB et FC séparés, entrée/sortie, catégorie, montant nullable ; UNIQUE événement/ligne ; compensation inverse tracée ; aucune recette issue de Sync/OpeningBalance/Removal/Catch |
| FinancialAllocations | Attribution explicite de coûts/revenus à une session | PK transaction/session ; aucun coût d’achat imputé deux fois ; somme plafonnée au montant connu dans le service transactionnel |

Les dépenses sont des sorties FinancialTransactions, sans deuxième comptabilité. Les estimations de Farm et la valeur du stock restent des projections ; elles ne sont jamais des encaissements. Un montant inconnu est NULL, pas zéro ; sa présence rend les agrégats partiels. Une durée inconnue interdit le taux horaire ; une journée UTC historique n’est pas convertie arbitrairement en temps actif.

## Flux transactionnels et idempotence

1. Capture : conserver l’acquisition et fermeture existantes ; après qualification métier seulement, enregistrer Catch/Attempt, événement et mouvement dans la même transaction. ObservationId reste stable, avec clé idempotente `catch/<id>`. Aucune statistique avant fermeture.
2. Vente : conserver identité exacte, variante et quantité finale, deux preuves fraîches ; déduire les unités Held et écrire événement/mouvements/flux dans une transaction. Une clé de vente est stable même après revue. Les sorties financières par lot sont calculées sans additionner ensuite les mêmes lignes Sales historiques.
3. Synchronisation : enregistrer les observations sans toucher au stock ; distinguer complet et partiel. Prévisualiser les écarts ; réaliser/vérifier la sauvegarde ; reprendre un verrou métier et contrôler que InventoryRevision n’a pas changé entre snapshot et écriture. Si elle a changé, abandonner/recalculer : aucune capture ou vente postérieure perdue. Toutes les pages sont exigées pour interpréter une absence comme zéro. La couverture partielle ne permet que des lignes explicitement observées et confirmées.
4. Application : un seul événement Sync, différences nettes par espèce/variante et mises à jour du stock dans la même transaction ; incrément de révision. Ne créer aucun Attempt ni revenu. Le mécanisme actuel ReplaceInventory reste conservé tant que son remplacement transactionnel n’est pas validé ; ne pas conserver deux écrivains de stock concurrents.
5. Annulation : nouvel événement Compensation avec nouveaux mouvements inverses liés aux originaux ; ne pas effacer l’histoire. Vérifier la révision et le stock disponible. Une compensation bloquée par des opérations ultérieures est refusée ou recalculée explicitement, jamais forcée. L’actuel UndoObservedSale supprime des lignes Sales : il doit évoluer avant de relier ces lignes aux nouvelles FK restrictives.
6. Finances : contre-écriture de même monnaie et montant (NULL reste NULL), sens inverse, référence unique. L’allocation à une session est explicite et ne change pas la caisse. Les garanties de somme et de transitions d’état sont vérifiées dans le service transactionnel, en complément des contraintes SQL.

Le DDL n’impose pas à lui seul tous les invariants applicatifs : identifiants UTC normalisés, transitions Draft → Validated → Applied → Compensated, appariement événement/espèce, révision de tous les anciens chemins d’écriture et plafond des allocations nécessitent encore implémentation et tests. Ne pas annoncer un journal fiable sur la seule création des tables.

## Migration, compatibilité et récupération

- Préflight : processus compatible, arrêt des services/écritures, garde globale par profil, intégrité + FK, version exactement 1, espace disponible, inventaire des fichiers privés et sauvegarde SQLite en ligne vérifiée. Aucune simple copie d’une base ouverte.
- Travailler d’abord sur copie. Le schéma proposé est additif ; ne modifier ni identifiants ni JSON existants. Transactions DDL et marqueur DatabaseMigrations version 2 écrits ensemble par le futur migrateur, seulement après validations. Le fichier proposé n’insère volontairement aucun marqueur de version.
- Avant toute migration produit, renforcer le démarrage : refuser une base plus récente AVANT Migrate et AVANT toute écriture. La version 1.0.50 installée et le Store actuel ne possèdent pas cette garde ; faire fonctionner une ancienne application sur v2 n’est pas sûr. Une base v2 n’est pas promise compatible en écriture avec v1.
- Aucune reconstitution de ventes/captures/dépenses historiques. Les Sessions connues peuvent recevoir une extension LegacyDaily ou InventoryImport en conservant leur Id, seulement si le type est établi. Les anciennes preuves FishDex restent indépendantes dans Settings pendant cette phase.
- Pour le journal, prévoir un état initial explicitement daté et étiqueté OpeningBalance à l’activation (stock présent, pas capture ni revenu). Ne pas afficher ce solde comme une pêche passée. Le stock Catches.Held reste la source opérationnelle jusqu’à la validation d’une projection unique ; contrôle de somme initial + mouvements à chaque commit.
- Échec DDL : rollback intégral et réouverture de la v1 inchangée. Échec après publication : fermer les connexions, conserver tous les fichiers en cause ; restaurer la sauvegarde de sécurité vérifiée seulement selon procédure autorisée, avec capture des événements postérieurs à reprendre. Aucun retour silencieux qui écrase des faits récents.
- Restauration future : suspendre l’ensemble des écrivains, vérifier archive et fichiers privés, préparer dans un emplacement temporaire, tester schéma/JSON/FK, sauvegarder l’état courant, fermeture de toutes connexions, remplacement contrôlé et réouverture ; rollback de remplacement si contrôle final échoue. Le Store.Restore actuel ne garantit pas cette coordination ni le traitement de compagnons WAL.
- Métadonnées de sauvegarde : fichier d’abord fermé/vérifié puis enregistrement du catalogue. Un manifeste externe privé permet de réidentifier une sauvegarde dont le catalogue ne contient pas sa propre dernière entrée. La taille et le hash sont des preuves de fichier, pas de sémantique métier.

## Tests et passage en phase 1

25 contrôles exécutés sur copie : syntaxe DDL, FK, variante invalide, mouvement nul, compensation exacte/incorrecte/doublée, immutabilité, rejeu, absence de revenu de synchronisation, NULL monétaire, FB/FC, consentement, sauvegarde vérifiée, pages manquantes, révision périmée, contournement par INSERT et rollback DDL après erreur. Résultat privé : `.tools/phase0-ddl-check/results.json`.

À réaliser pendant la phase 1 : vrais writers concurrents via tous les services, rollback entre chaque écriture, correction après nouvelle capture/vente, couverture partielle, reprise de processus, migration/reprise multi-version, JSON invalides, archive manquante/disque plein, allocation cumulée et annulation après stock insuffisant. Exécuter le migrateur sur copies anciennes et volumineuses avant de proposer une migration personnelle concrète à autoriser.

Références : [sauvegarde Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/backup), [API de sauvegarde SQLite](https://www.sqlite.org/backup.html), [PRAGMA integrity_check et foreign_key_check](https://www.sqlite.org/pragma.html). Les contrôles d’intégrité structurelle et de FK sont distincts ; BackupDatabase n’est pas un export complet des fichiers privés du profil.
