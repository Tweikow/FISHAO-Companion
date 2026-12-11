> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Phase 2 — Statistiques, sessions et finances, 1.0.54

Phase 1 acceptée sur son périmètre isolé. Développement fonctionnel sans nouvel audit général, étude visuelle des ventes, migration personnelle ni nouvelle migration de schéma. Les 26 tables v2 existantes sont réutilisées. Profil personnel et installation exclus ; tests v2 sur profils synthétiques isolés.

## Fonctionnement

Statistiques est une page de la même fenêtre. Sur les pages internes, un onglet rejoint la navigation adaptée aux petites largeurs ; sur l’accueil, il reste masqué pour conserver la bannière. Accès également depuis le menu compact et les paramètres. Sept sections : vue d’ensemble, sessions, performances, zones et appâts, raretés, finances, progression FishDex. Filtres aujourd’hui, 7/30 jours, tout, dates personnalisées, zone, appât, session, rareté, Normal/Shiny. Dates de filtres locales et bornes [début, fin[ ; graphiques groupés en UTC.

Les sessions utilisent les identités de Sessions et l’extension SessionDetails, pas une seconde table de sessions. Une capture reconnue validée utilise une session Observed ; les saisies démarrent une session Manual. L’activité validée met à jour son dernier instant connu. Une inactivité configurable (15 minutes par défaut, 1 à 1 440 minutes) clôt à la dernière activité connue, jamais en inventant une durée active pendant l’attente. Contrôle applicatif toutes les 30 secondes seulement lorsqu’une session v2 est ouverte ; aucune capture de jeu ni surveillance supplémentaire. Une activité différée ne ferme pas une session plus récente.

Démarrage/fin manuels, nom, bornes, matériel déclaré, intervalles, fusion et séparation sont accessibles dans Sessions. Les anciennes journées UTC et les captures/événements d’origine restent conservés. Une correction de bornes excluant une capture est refusée. Les associations corrigées utilisent Settings avec les identifiants stables ; les preuves avant/après et les anciennes allocations sont conservées dans EvidenceSources. Les sessions remplacées restent consultables via le filtre d’archives. Les allocations connues restent bornées au montant ; fusion et séparation ne dupliquent aucun flux. La séparation d’une allocation manuelle suit la date de sa transaction, avec avertissement pour révision explicite.

Les intervalles distinguent activité observée avec référence de preuve, activité estimée, activité déclarée, interruption et non-observable documenté. Ils sont bornés et sans chevauchement. L’éditeur manuel ne permet pas de requalifier une déclaration en mesure observée. Le temps total de session n’est pas un temps actif.

Les indicateurs excluent InventorySnapshot et OpeningBalance des captures. Les montants à la capture sont des estimations historiques enregistrées ; aucun prix Market actuel ne remplace un prix de vente historique. Poissons/heure seulement si une durée observée couvre les captures retenues. Réussite seulement si la couverture des tentatives est explicitement observée, référencée et cohérente ; pas de dénominateur inventé pour les variantes/raretés inconnues des échecs. Les données inconnues/partielles sont affichées. Les découvertes FishDex nécessitent la première preuve de capture datée, sans possession héritée antérieure.

Comparaison d’au moins deux sessions : zones, appâts, matériel déclaré/inconnu, actif observé, captures/cadence, raretés, valorisation, revenus/dépenses/net FB et FC, marge estimée, nouveaux FishDex et qualité. Aucun classement automatique selon la durée totale.

## Comptabilité

FinancialTransactions, FinancialAllocations, BusinessEvents et EvidenceSources servent à la saisie manuelle date/devise/montant connu ou inconnu/sens/catégorie/session facultative/description. La provenance manuelle reste explicite. Contre-écriture liée à l’original, idempotente et sans changement de stock. Pour remplacer un montant erroné, contre-écrire puis saisir la nouvelle transaction explicitement. Les transactions héritées restent en lecture ; une correction ne les réécrit pas.

Projection unique des flux : les Sales unitaires déjà couvertes par un événement de lot ne sont pas ajoutées une seconde fois. Les contre-écritures diminuent les agrégats de la catégorie d’origine. Revenus, dépenses et net FB/FC restent séparés. Les montants inconnus ne deviennent pas zéro ; un sous-total confirmé ne représente pas un total exhaustif. Les transactions sans attribution démontrée aux filtres sont exclues et signalées ; aucune répartition arbitraire selon les captures ou leur durée.

Les coûts des tentatives restent estimés/déclarés et ne sont pas ajoutés aux dépenses confirmées. Farm ne crée aucun paiement réel. Stock estimé (ensemble du stock), valeur des captures, marge estimée et net de trésorerie ont des libellés distincts. Un bénéfice réalisé par lot reste indisponible sans coût de revient attribué aux poissons vendus. Les taux financiers horaires nécessitent des durées observées et une attribution suffisante.

La révision d’inventaire ne compte que les événements de stock ; les événements Income/Expense et les compensations exclusivement financières ne périment pas une observation d’inventaire. Une annulation financière suivie d’une annulation du stock ne contre-écrit pas deux fois le montant.

## Réutilisation et performances

Core/Statistics centralise filtres, qualité, unions d’intervalles, flux, comparaisons et performances réutilisables par Farm. MarketFinance fournit la valorisation du stock ; Workspace fournit un instantané chargé à la demande puis invalidé après Reload métier. Aucun calcul statistique ajouté à l’acquisition, à l’OCR ou à la fermeture de popup. Les graphiques WPF Canvas/Shape et composants Ui reprennent les conventions existantes sans dépendance graphique. Au plus 28 derniers points disponibles sont dessinés par graphique ; jours absents non reconstitués. Le moteur Farm, l’assistant FishDex, Profil et Guides ne sont pas développés ici.

## Limites assumées

Le signal de capture actuel fournit des instants fiables, **pas une mesure continue du temps de pêche ni tous les échecs**. Les sessions commencent et se terminent automatiquement, mais leurs durées actives et taux de réussite restent inconnus tant que les preuves requises manquent. Aucune nouvelle observation permanente du jeu n’est ajoutée pour remplir ces champs. Les durées observées des captures de démonstration sont des fixtures explicitement synthétiques.

Les lieux/appâts/matériels non lus restent inconnus. Le journal comptable ne prouve pas l’exhaustivité des dépenses du joueur. Un montant connu sans allocation ne suffit pas à mesurer la rentabilité d’une session. Les modifications v2 ne sont jamais appliquées au profil personnel ; les profils v1 restent lisibles et leurs écritures historiques compatibles.

## Vérification

Tests ciblés initiaux : 58 réussis (30 nouveaux cas de statistiques/sessions/finances et 28 du journal). Vérifications WPF, suite complète et paquets : état final dans TEST_REPORT.md. Échec de compilation initial : ancien diagnostic Codex 15920 resté bloqué faute de runtime, identifié par son chemin puis arrêté ; aucune application personnelle ciblée. Les diagnostics suivants utilisent directement le runtime local ou l’EXE autonome.

## Livraison vérifiée

**2 755 tests complets**, dont 31 nouveaux ; **30 contrôles WPF phase 2**, **30 contrôles partagés v1** et smoke autonome réussis. Huit captures sur fixtures inspectées ; les pourcentages utilisent l’échelle 100 et les coûts sans attribution ne sont pas affichés comme zéro. Les bornes temporelles non modifiées gardent leur précision initiale ; la vue se recharge après le formulaire seulement si son instantané a changé.

[Galerie des interfaces](../outputs/phase2-1.0.54/index.html). ZIP et Setup 1.0.54 dans dist, empreintes et rapports dans TEST_REPORT.md. Installateur compilé mais non exécuté. Aucun blocage restant pour cette livraison isolée ; les limites de mesure réelle restent celles décrites ci-dessus.
