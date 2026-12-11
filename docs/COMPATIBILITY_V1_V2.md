> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Fonctions disponibles — 1.0.58

| Fonction | Profil v1 (14 tables) | Profil v2 (26 tables) |
|---|---|---|
| Bannière, poignée, huit cartes et géométries | Oui | Oui |
| Profil, Inventaire compact, Marché, prix/historique/cache | Oui | Oui |
| Recommandations communes (3 jours, 2 jours de couverture, ≤ 6 h) | Oui | Oui |
| FishDex Normal/Shiny et favoris Guides | Oui, Settings | Oui, preuves conservées |
| Guides locaux (25 articles, dix catégories), Farm six objectifs | Oui | Oui |
| Captures, ventes historiques et observation passive des échecs | Chemins compatibles hérités | Événements idempotents et journal |
| Synchronisation de l'inventaire | Chemin compatible existant | Rapprochement transactionnel complet/partiel, Revision/Epoch |
| Journal des stocks, compensations, synchronisations détaillées | Indisponible clairement signalé | Oui, événements immuables |
| Statistiques historiques | Lecture des captures/ventes/journées, inconnus conservés | Projection commune enrichie |
| Sessions manuelles/observées, correction, fusion, séparation | Gestion avancée indisponible | Oui, preuves/associations tracées |
| Transactions FB/FC, allocations et contre-écritures | Pas de grand livre v2 | Oui, sans double comptage des Sales |
| Sauvegarde/vérification/restauration de maintenance | Oui | Oui, nouvelle époque à la restauration |
| Diagnostics/export anonymisé | Oui | Oui |
| Nettoyage automatique de sauvegardes | Désactivé | Désactivé ; consentement limité à l'aperçu |
| Fermeture native des échecs | Non raccordée | Non raccordée |

Un taux horaire ou de réussite exige une durée/couverture prouvée, quel que soit
le schéma. Les probabilités Shiny manquantes ne sont pas inventées. Stock observé,
collection prouvée, revenu confirmé et valorisation estimée restent distincts.
Le démarrage normal et l'installation ne migrent aucun profil. Migration explicite
vers un nouveau dossier seulement ; aucun retour v2 vers v1 en place.
