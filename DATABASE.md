# Base locale — état et contraintes

SQLite, profil v1 observé dans les diagnostics utilisateur. Le profil v2 existe dans le code ; ne pas migrer pour corriger l'affichage. Les anciennes ventes restent en lecture seule. Le code 1.0.71 prévoit les mouvements v1 dans Settings (`stock-history-v1/`) avec la modification du stock et le journal natif v2. Les tests utilisateur n'ont pas validé la visibilité des synchronisations : ne pas affirmer que leur persistance est prouvée. Examiner `Store.LegacyStockHistory.cs`, `Store.Journal.cs`, `InventoryLedgerView.cs`. Une baisse de stock ne crée jamais de vente. Les anciennes captures/échecs restent conservés. Le patch 1.0.75 ne prévoit pas de changement de schéma. Sauvegarder SQLite ; l'export JSON historique ne garantit pas la conservation de toutes les clés Settings. Voir [docs/STOCK_HISTORY.md](docs/STOCK_HISTORY.md).

## Références actives
- [État actuel](PROJECT_STATUS.md), [Décisions](DECISIONS.md), [Bugs](BUG_TRACKER.md), [Feuille de route](ROADMAP.md), [Tests](TEST_REPORT.md).
- Historique antérieur conservé sous `docs/history/suivi-avant-consolidation/` ; ne pas appliquer ses consignes anciennes comme état courant.
