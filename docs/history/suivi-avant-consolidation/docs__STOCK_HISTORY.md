> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Inventaire et historique du stock — 1.0.71

## Fonctionnement actuel
La détection des ventes chez John a été supprimée physiquement : service de surveillance, hook souris dédié, OCR, file d’attente, analyse des confirmations, diagnostics et revue des ventes. Les interfaces de déclaration manuelle des ventes ont aussi été retirées. La vente reste une action effectuée dans le jeu, sans surveillance par le Companion.

1. Vendre dans FISHAO normalement.
2. Ouvrir l’inventaire personnel du jeu et cliquer sur Synchroniser dans le Companion.
3. Vérifier le tableau avant/après, puis valider le stock lu.

La reconnaissance des captures, la mémoire sécurisée des espèces et les protections du scan 1.0.68 sont conservées. Les prix de marché et conseils de vente restent des informations, non des transactions.

## Historique et données
Les anciennes ventes et les champs historiques de la base restent conservés ; aucune migration ou suppression des anciennes données n’est effectuée. Les anciens candidats de vente ne sont plus lus ou rejoués. Les baisses de stock lors d’un scan sont des mouvements Sync, sans montant réel, jamais des ventes.

Le profil v1 enregistre dans Settings (préfixe stock-history-v1/) les nouveaux mouvements de capture, retrait, annulation de retrait et synchronisation, dans la même transaction que le stock. Les détails avant/après sont persistants ; un scan sans différence figure dans l’historique des synchronisations sans faux mouvement. Les anciennes ventes sont consultables depuis Sales. Le journal v1 est partiel : il ne reconstitue pas les événements antérieurs non enregistrés. L’annulation de synchronisation par compensation reste réservée au profil v2, qui conserve son journal natif.

L’historique v1 est inclus dans la sauvegarde SQLite. L’export JSON personnel historique n’exporte pas toutes les clés Settings : utiliser la sauvegarde SQLite pour préserver cet historique. Aucune nouvelle surveillance en arrière-plan n’est ajoutée.

## Validation attendue
Compilation et tests .NET, installation WPF, test de vente sans réaction du Companion, synchronisation correcte et vérification des mouvements. La disparition du ralentissement Windows et la vitesse du scan doivent être mesurées en jeu ; elles ne sont pas garanties par le seul retrait du code.
