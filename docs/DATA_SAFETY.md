> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Protection des données — 1.0.55

La version 1.0.55 conserve les profils SQLite v1 et prend en charge le journal v2 sur copie explicitement migrée. Aucun profil n’est migré automatiquement. La bannière, l’inventaire et les réglages existants sont conservés. Le déploiement des cartes sous la bannière possède ses propres préférences, distinctes de la géométrie compacte.

L’observation passive des résultats échappés réutilise les images déjà acquises. Elle ajoute des tentatives idempotentes, sans stock, découverte FishDex ou revenu ; les coûts inconnus restent inconnus. La fermeture automatique de ces échecs n’est pas raccordée aux entrées natives : sa porte de commande est testée uniquement avec un émetteur simulé.

## Sauvegardes

Le nettoyage automatique est suspendu. Un ancien nombre de sauvegardes enregistré n’autorise aucune suppression. Les sauvegardes existantes ne sont pas remplacées ; choisir un nouveau nom pour un export manuel.

Les nouvelles sauvegardes de base passent par un fichier temporaire unique, des contrôles de schéma, d’intégrité SQLite, de clés étrangères et de JSON métier, puis une empreinte et une publication contrôlée. Conserver le fichier `.verification.json` avec la base lorsqu’il est présent.

Une sauvegarde **SQLite** contient les données et les paramètres/calibrations qui se trouvent dans cette base. Elle n’inclut pas les images de captures en attente, les images de revue ni les autres fichiers privés externes. L’**export des paramètres** est partiel. Une sauvegarde complète de profil doit préserver séparément tous les fichiers métier nécessaires, avec un instantané cohérent de SQLite.

## Restauration en maintenance

Une restauration remplace les données, réglages et calibrations présents dans la base choisie. Lire et confirmer les conséquences ; conserver une copie récente complète du profil.

Fermer normalement le Companion afin de terminer la persistance des captures en attente. Lancer ensuite l’exécutable avec `--maintenance` pour ouvrir une instance sans services de pêche ni réseau automatique. Les FCP persistés et les revues durables restent conservés ; la maintenance ne reprend pas une attente de vente ambiguë.

Dans les outils avancés, ouvrir Paramètres puis Restaurer. Terminer/annuler toute lecture, OCR manuel ou synchronisation en attente. Le Companion vérifie la source, crée une sauvegarde de sécurité vérifiée de l’état courant, prépare et vérifie une nouvelle base, refuse les connexions SQLite externes actives, puis remplace et vérifie le résultat. Les fichiers externes ne sont pas inclus dans une restauration SQLite seule.

Après réussite, un message explique la fermeture du Companion. La fermeture ne réenregistre pas l’ancienne géométrie par-dessus les réglages restaurés. Relancer normalement pour reprendre les services et leurs options enregistrées.

Une interruption peut laisser un marqueur de restauration : l’application refuse alors d’écrire. Ne pas supprimer ce marqueur ni les fichiers de sécurité pour forcer le démarrage. Conserver le répertoire et demander une récupération explicite à partir de la sauvegarde vérifiée. Une base plus récente/incompatible est préservée et refusée, jamais convertie automatiquement vers v1.

Les essais de panne sur copies ne constituent pas une garantie contre toutes les pannes de disque, coupures électriques ou interventions d’un ancien logiciel qui ignore les nouveaux verrous.

## Versions et retour arrière

La garde protège les accès de cette nouvelle version ; elle ne protège pas rétroactivement les anciennes versions déjà distribuées. Ne pas ouvrir une base v2 avec une ancienne version. Le migrateur explicite crée un profil distinct et conserve une sauvegarde v1 compatible ; le retour arrière nécessite une décision explicite sur les données créées depuis.

Le gestionnaire dans Paramètres affiche les sauvegardes locales et leur protection. « Vérifiée à la création » décrit le dernier contrôle déclaré ; « Vérifier maintenant » vérifie le fichier actuel. Les motifs et versions des anciens fichiers restent inconnus s’ils ne sont pas documentés. Les règles de rétention sont un aperçu avec consentement limité à sa mémorisation : aucune suppression n’est exécutée.

Sur copie v2, les modifications de stock et leur journal sont transactionnels. Les annulations ajoutent des compensations et conservent les événements d’origine. Les vérifications de sauvegarde incluent la concordance du stock et du journal. Une restauration v2 renouvelle l’époque pour invalider les observations antérieures.

Les statistiques 1.0.54 conservent les captures, événements et ventes d’origine. Les corrections de sessions sont des associations tracées ; les transactions sont corrigées par contre-écriture. Revenus FB/FC confirmés, montants inconnus et valorisation estimée restent séparés. Une durée active ou un taux de réussite non prouvé reste indisponible. Aucune nouvelle migration de schéma ni surveillance permanente du jeu n’est ajoutée.
