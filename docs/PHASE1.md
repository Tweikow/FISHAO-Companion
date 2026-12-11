> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Phase 1 — ventes et inventaire, 1.0.53

> Archive historique : depuis la 1.0.71 le module de vente est retiré. Les anciens parcours et tests de reconnaissance des ventes ne sont plus applicables. Voir [Journal du stock](STOCK_HISTORY.md).

Le développement utilise les fondations 1.0.52. Le profil personnel reste v1 ; aucune migration, installation, restauration personnelle, suppression de sauvegarde ou action de jeu n’est autorisée pour cette livraison.

## Fonctionnement livré

- Migrateur **explicite sur copie** : nouveau dossier, sauvegarde v1 vérifiée conservée, DDL des douze structures, transaction unique et rollback. Les quatorze tables historiques sont préservées ; seul DatabaseMigrations reçoit la version 2. Le stock initial est un événement OpeningBalance, jamais de nouvelles captures ou ventes. Aucun démarrage normal ne migre un profil.
- Stock v2 : journal ajouté dans la transaction de chaque capture/ajout, vente observée ou déclarée, retrait manuel et synchronisation. Révision monotone et contrôle préalable stock/journal ; écrivains Store sérialisés par profil, y compris entre processus. Les doublons d’observation ne retirent rien une seconde fois. Un même identifiant de capture avec des données contradictoires est refusé.
- Synchronisation complète : toutes les pages doivent être intégralement vérifiées. Sur copie v2, application après lecture stable et sauvegarde vérifiée, sans seconde confirmation de remplacement. Une lecture interrompue peut proposer les seules pages entièrement vérifiées ; une annulation volontaire n’applique rien. Les espèces absentes d’une observation partielle restent conservées.
- Revision/Epoch : changement pendant la lecture → nouvelle lecture ; mouvements survenus après l’observation → quantités cibles ajustées par leurs deltas. Changement d’époque ou observation antérieure à une synchronisation plus récente → refus. Une restauration v2 renouvelle l’époque. La couverture, les observations, la sauvegarde et chaque écart sont conservés.
- Annulation : événements et mouvements originaux immuables, nouveaux mouvements inverses liés aux originaux. Les ventes historiques ne sont plus supprimées en v2 ; leurs flux sont compensés et les agrégats existants consultent les ventes effectives. Stock insuffisant pour une compensation négative → transaction entièrement annulée. Le solde initial se corrige par synchronisation.
- Journal dans Inventaire : date, identité/variante, type, delta, origine, montant réellement connu ; filtres période, poisson, variante et type. Fiche Marché par FishId/Variant dans le même overlay. Historique des synchronisations avec avant, quantité observée, delta appliqué et annulation.
- Ventes : OCR exact/canonique, géométrie des boutons, variante, quantité finale au clic manuel et deux preuves fraîches restent requis par le pipeline existant. Les textes de confirmations incertaines sont conservés plutôt que remplacés par les lignes de fond. Suggestions textuelles classées dans la revue, choix manuel explicite et identifiant d’observation conservé ; aucune suggestion approximative n’est utilisée pour déduire du stock. Changement d’identité/variante invalide le prix antérieur.
- Sauvegardes dans Paramètres : historique local, date, motif/version connus, taille, dernière vérification déclarée, protection individuelle, création et vérification manuelles. Les sauvegardes anciennes sans métadonnées affichent les inconnues. L’état « vérifiée à la création » ne constitue pas un nouveau contrôle d’intégrité. Restauration maintenue en maintenance.
- Rétention : aperçu excluant protection individuelle, âge minimal, sauvegardes non vérifiées et minimum des plus récentes. Mémorisation avec consentement limité aux règles d’aperçu. Enabled reste à zéro ; aucun exécuteur de suppression. Les copies d’audit sont conservées.

## Portée et limites

Le moteur et les vues transactionnelles sont utilisables sur des copies v2 isolées uniquement dans ce périmètre. Un profil v1 garde ses chemins compatibles et affiche l’absence de journal v2 ; le gestionnaire de sauvegardes et les suggestions sont également accessibles en v1. Aucune activation personnelle implicite.

Les miniatures ne sont pas un classificateur activé : le corpus existant porte sur des écrans/OCR, sans jeu annoté suffisant de miniatures multi-espèces et variantes permettant de mesurer collisions, séparation et faux positifs. Les comparaisons exactes de titres et vignettes déjà confirmés de l’inventaire sont conservées ; elles ne sont pas transférées sans preuve aux lignes de vente. Aucun modèle complexe, ni nouvelle prétention de taux réel.

Les tests synthétiques du journal et les contrôles WPF ne remplacent pas une vente ou une synchronisation réelle en jeu. Les onze cas OCR historiques sont des rejeux structurés ; les images répétées ne sont pas onze nouvelles transactions. Aucun essai de jeu dans cette phase. Les fenêtres/panneaux de capture, fermeture du dernier poisson, bannière et contrôleur Auto-QTE de production sont inchangés.

## Validation

Compilation réussie ; 2 724 tests complets réussis, dont 28 nouveaux tests du journal/migration/rapprochement et 7 suggestions OCR. Tests ciblés intermédiaires : 145 réussis après correction de deux échecs (compatibilité v1 avec table auxiliaire de test, horodatage de la répétition synthétique d’une capture). Rejeu structuré : 11 cas historiques, aucune régression par rapport à la référence historique 1.0.50 sur ses cas réussis ; un cas déjà récupéré en 1.0.51 reste récupéré. Aucun gain de taux réel nouvellement mesuré.

16 contrôles WPF sur profil synthétique : filtres, montants, détails de synchronisation, navigation Market exacte, sauvegardes et revue. Largeurs/contraste corrigés après inspection des captures ; contrôle final du paquet consigné dans TEST_REPORT.md. NU1900 dans la restauration NuGet restreinte : métadonnées de vulnérabilité indisponibles sur ce chemin.

## Points d’entrée techniques

Infrastructure : Store.Journal, Store.Reconciliation, Store.BackupHistory ; branchements des écrivains Store/Store.ManualSales. App : InventoryLedgerView, BackupManagementView, InventoryView, InventoryGameSync, ManualSaleVisualReader ; Core : SaleOcrSuggestions. Aucune nouvelle table au-delà des douze proposées.

Diagnostic isolé : `--phase1-checks --report <json>` génère un profil synthétique et ses captures dans le dossier du rapport, sans services de jeu. Migration d’une sauvegarde vers un nouveau dossier : `--phase1-migrate-copy --snapshot <copie-v1.db> --target-profile <nouveau-dossier> --report <json>`. Ce chemin copie d’abord l’entrée dans .tools ; ne lance pas l’overlay sur le profil personnel. Pour consulter une copie : `--maintenance --data-dir <copie-v2>`. Ne jamais utiliser un dossier personnel comme cible.

## Livraison vérifiée

ZIP et Setup 1.0.53 préparés dans dist, sans installation. EXE autonome : 16 contrôles WPF phase 1, 30 contrôles ventes, 8 essais OCR, rejeu de l’image Longhorn et smoke réussis. Migration de la copie d’audit : 14 tables historiques préservées, v1 conservée à empreinte identique, 26 tables au total et aucun nouvel événement de capture/vente. Installateur compilé mais non exécuté. Empreintes et preuves détaillées dans TEST_REPORT.md.

[Galerie des interfaces sur données synthétiques](../outputs/phase1-1.0.53/index.html) : journal, synchronisation, sauvegardes et suggestions OCR. Ces captures ne contiennent pas le profil personnel.
