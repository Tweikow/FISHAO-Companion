# FISHAO Companion — Windows x64

Application locale C# / .NET 10 / WPF / SQLite. Overlay unique, captures, inventaire, marché, FishDex, Farm et réglages. Dernière publication confirmée 1.0.74 ; 1.0.75 r2 à valider.

## Utilisation
Installer le Setup versionné ou extraire intégralement le ZIP portable. Garder les ressources à côté de l'exécutable. Les données locales sont distinctes des fichiers du projet. Après vente chez John, ouvrir l'inventaire personnel du jeu et synchroniser ; vérifier le tableau puis valider. Pas de surveillance des ventes ni de revenus déduits du stock. La suppression des échecs automatiques en 1.0.75 r2 ne concerne pas les captures réussies.

## Développement
Depuis la racine dans PowerShell 7 : `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force`, puis `./scripts/release.ps1 -Version "1.0.75"` après application du patch. Les scripts initialisent l'environnement SDK local ; `dotnet test` direct peut échouer si le SDK n'est pas dans PATH. Ne pas réutiliser un numéro déjà publié. Le Setup et le ZIP sont dans dist.

## Références actives
- [État actuel](PROJECT_STATUS.md), [Décisions](DECISIONS.md), [Bugs](BUG_TRACKER.md), [Feuille de route](ROADMAP.md), [Tests](TEST_REPORT.md).
- Historique antérieur conservé sous `docs/history/suivi-avant-consolidation/` ; ne pas appliquer ses consignes anciennes comme état courant.
