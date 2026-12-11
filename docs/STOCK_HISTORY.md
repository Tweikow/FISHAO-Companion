# Journal du stock — état actuel

Ventes automatiques/manuelles retirées en 1.0.71. Vendre dans le jeu, synchroniser l'inventaire personnel, vérifier et valider. Les baisses sont des mouvements Sync sans revenu. Le code v1 prévoit des clés Settings `stock-history-v1/` ; v2 conserve son journal natif. L'ancien historique Sales est lisible. Aucun historique manquant ne doit être fabriqué. **BUG-010/011 :** baisse non visible et historique sync inaccessible selon les essais 1.0.71, malgré stock exact et persistant. Persistance et affichage à diagnostiquer séparément. Compensation sync v2 uniquement selon la documentation technique existante. Sauvegarde SQLite recommandée pour conserver les clés Settings ; export JSON non exhaustif.

Voir [BUG_TRACKER.md](../BUG_TRACKER.md).
