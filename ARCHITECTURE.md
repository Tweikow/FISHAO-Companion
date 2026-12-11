# Architecture — synthèse active

WPF : overlay unique, vues hébergées, navigation retour. Core : règles métier, reconnaissance, calculs. Infrastructure : SQLite, stockage et projections. App : acquisition visuelle, OCR Windows, orchestration, interfaces. Le chemin capture réussie est conservé ; le chemin ventes a été supprimé en 1.0.71. Le chemin échecs automatiques est encore présent en 1.0.74 mais retiré dans le patch 1.0.75 r2. Ne pas confondre architecture cible et installation attestée.

Inventaire : sélection de fiches, lectures concordantes, mémoire sûre, validation de stock, écriture. Journal : lecture historique Sales, mouvements v1 dans Settings et journal natif v2 ; affichage sync à diagnostiquer. Voir [AI_INDEX.md](AI_INDEX.md) pour les points d'entrée et [DATABASE.md](DATABASE.md) pour le stockage. Ne pas ajouter de hooks permanents inutiles.

## Références actives
- [État actuel](PROJECT_STATUS.md), [Décisions](DECISIONS.md), [Bugs](BUG_TRACKER.md), [Feuille de route](ROADMAP.md), [Tests](TEST_REPORT.md).
- Historique antérieur conservé sous `docs/history/suivi-avant-consolidation/` ; ne pas appliquer ses consignes anciennes comme état courant.
