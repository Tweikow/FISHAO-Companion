> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Préparation locale GitHub Desktop — 03/12/2026

## État réellement constaté

Racine : dossier contenant FishaoCompanion.sln, src/, tests/, assets/, scripts/ et .git/.
Le dépôt préexistait : HEAD symbolique sur master, aucun commit utilisateur, aucun fichier
dans l'index, aucun remote. Des références internes refs/codex/turn-diffs et des objets Git
existent ; ils sont conservés sans réécriture. Ne pas initialiser un second dépôt.
Les détails privés de sauvegarde et les preuves de cette préparation sont conservés hors dépôt.

## Fichiers à conserver et exclusions

Versionner les cinq projets C#, la solution, Directory.Build.*, scripts/, installer/,
tests/, tools/FishaoCompanion.Bootstrap, les guides et licences. Le répertoire tools/
est du code source ; il est distinct de .tools/, qui contient SDK, caches et outils restaurables.
Conserver assets/seed.json (catalogue public), farm-odds.json, farm-plans.json,
fish-images.json, assets/licenses/ et docs/import-example.json. Aucune base SQLite
de référence n'a été trouvée dans le projet. Ne jamais ignorer une nouvelle ressource
de référence sans vérifier les références des projets et les tests.

Sont exclus : .tools/, bin/, obj/, dist/, TestResults/, réglages IDE, journaux,
temporaires, bases SQLite privées et fichiers associés, sauvegardes privées, secrets
et répertoires de profil connus. Les captures privées présentes sont sous TestResults/.
Aucun filtre global sur les images : une future image de test autorisée sous tests/
reste admissible. Examiner son contenu et sa provenance avant ajout.
Les profils réels vivent hors dépôt dans %LOCALAPPDATA%/FishaoCompanion : base,
réglages dans SQLite, backups, capture-pending, fish-portraits, http-cache, public-browser.
Ne jamais les copier dans un commit, même si le dépôt est privé.
Les exemples .env.example/.env.sample doivent contenir uniquement des valeurs fictives.
Un .gitignore ne protège pas un fichier déjà suivi ; vérifier la liste du commit à chaque fois.
Les guides historiques contiennent aussi des chemins locaux et des compteurs d'inventaire
observés ; ils ont été conservés. Relire ces métadonnées avant le premier commit.
La recherche par motifs n'est pas une garantie exhaustive de confidentialité.

.gitattributes définit les textes, les fins de ligne et les binaires. Il n'active pas Git LFS.
Aucune renormalisation forcée n'a été exécutée ; le contenu actuel des sources est préservé.

## Architecture et reconstruction

Version déclarée : 1.0.34 dans Directory.Build.props, conservée.
Core : règles et modèles métier .NET 10 ; Infrastructure : SQLite/imports/HTTP/HTML ;
App : WPF Windows 10 build 19041 minimum, OCR Windows et WebView2 ;
Tests : xUnit ; Bootstrap : préparation du catalogue public.
Les descriptions anciennes dans les guides sont historiques : consulter l'état en tête
de AI_INDEX.md, les sources et les dernières sections de TEST_REPORT.md.

SDK constaté : .NET 10.0.404 local sous .tools/dotnet. Sur un nouveau poste, installer
un SDK .NET 10 x64 et PowerShell, puis ouvrir un terminal à la racine. scripts/env.ps1
préfère le SDK local, sinon dotnet du PATH ; il place le cache NuGet dans .tools/packages.
Ne pas copier le SDK ou ce cache dans Git. L'accès NuGet est nécessaire à la première
restauration ; la reconstruction depuis un cache vide n'a pas été vérifiée ici.

```powershell
./scripts/build.ps1
./scripts/test.ps1
```

Ces scripts exécutent respectivement dotnet build (solution, Release) et dotnet test
(projet de tests, Release). Les tests SQLite utilisent des profils temporaires isolés.
Les résultats de cette préparation sont consignés dans TEST_REPORT.md.

Packages directs relevés dans les projets : Microsoft.Data.Sqlite 10.0.15,
SQLitePCLRaw.bundle_e_sqlite3 3.0.5, AngleSharp 1.11.0,
CommunityToolkit.Mvvm 8.4.0, Microsoft.Web.WebView2 1.0.4370.26 ;
Microsoft.NET.Test.Sdk 17.14.1, xunit 2.9.3 et xunit.runner.visualstudio 3.1.4.
Les dépendances transitives sont restaurées par NuGet ; aucun package n'a été mis à jour.

Pour une future livraison, ./scripts/publish.ps1 produit dist/ (autonome Windows x64).
Le SDK n'est pas requis pour utiliser ce paquet ; le runtime WebView2 reste distinct
et l'OCR nécessite la langue Windows adaptée. Extraire tout le paquet portable,
ou utiliser l'installateur, plutôt que copier uniquement l'EXE.
./scripts/build-installer.ps1 exige Inno Setup préparé séparément, ou -CompilerPath ;
-Publish reconstruit la livraison. Ces opérations de livraison et d'installation n'ont
pas été exécutées pendant cette préparation : les livraisons existantes restent intactes.
Ne pas lancer les tests d'installateur sur l'identité utilisateur installée ; voir README.md.
L'option ProtectCode reste désactivée ; elle dépend d'un outil Obfuscar local et n'est
pas validée pour la distribution selon la documentation existante.

## Premier commit local dans GitHub Desktop

1. File > Add Local Repository… > Choose… : sélectionner le dossier racine FISHAO
   contenant la solution, puis Add Repository. Ne pas choisir src/, dist/ ou son parent.
   Ne pas employer Create a New Repository : .git existe déjà.
2. Dans Changes, examiner chaque catégorie et le contenu des fichiers. Les sources,
   ressources JSON publiques, tests, scripts, licences et guides doivent apparaître.
   .tools, dist, TestResults, bin, obj, bases, captures et secrets doivent être absents.
   Ne jamais utiliser un ajout forcé pour contourner ces protections.
3. Vérifier son nom et son adresse d'auteur dans File > Options > Git ; utiliser
   éventuellement l'adresse privée noreply fournie par son compte GitHub.
4. Saisir « Initial import: FISHAO Companion 1.0.34 » dans Summary, puis cliquer
   Commit to master (ou le libellé de la branche réellement affichée). Cette action
   est réservée à l'utilisateur ; aucun commit n'a été créé par la préparation.
5. Après ce premier commit, utiliser Branch > Rename… pour appeler la branche main.
   Si la version de Desktop ne permet pas le renommage, créer main depuis le premier
   commit via Branch > New Branch…, la sélectionner et conserver master sans suppression.
6. S'arrêter ici pour rester entièrement local. Vérifier History et Changes.

La publication distante est une décision ultérieure de l'utilisateur : Publish repository,
nom FISHAO-Companion, case Keep this code private cochée, puis relecture avant validation.
Aucun dépôt distant, publication, push, tag ou Release n'a été créé pendant la préparation.

## Versions futures

La préparation initiale conservait 1.0.34. La version 1.0.35 a ensuite été demandée après validation des ventes manuelles. Proposition : main stable, feature/nom pour les
fonctionnalités, fix/nom pour les correctifs, revue et tests avant fusion.
Semantic Versioning : correctif compatible -> PATCH, ajout compatible -> MINOR,
rupture -> MAJOR. Tags futurs v1.0.34, v1.0.35… créés seulement par l'utilisateur
ou sur autorisation explicite. Mettre à jour Directory.Build.props et CHANGELOG.md
ensemble ; vérifier ensuite la version transmise à l'installateur par son script.
Distribuer EXE/ZIP/Setup via GitHub Releases plutôt que les intégrer à l'historique Git.
Les anciens EXE et la variante protected ne sont pas des livraisons courantes validées.
Les outils et packages restaurables restent hors dépôt.

Cinq fichiers dépassaient 50 Mio lors de l'audit, tous sous dist/ : le ZIP (~67,05 Mio),
l'EXE courant (~163,45 Mio), deux anciens EXE (~161,71 et ~161,79 Mio) et l'EXE
protected (~161,83 Mio). Les quatre EXE dépassent 100 Mio. Ils restent sur disque,
ignorés. Aucun besoin de Git LFS identifié pour les sources et ressources actuelles.
LFS ajouterait des pointeurs, un stockage distant séparé et ses quotas/coûts ;
ne pas l'activer sans décision explicite.

## Sources de la procédure

- [Ajouter un dépôt local existant](https://docs.github.com/en/desktop/adding-and-cloning-repositories/adding-a-repository-from-your-local-computer-to-github-desktop)
- [Fichiers volumineux : avertissement à 50 Mio, blocage au-delà de 100 Mio](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github)
- [Publier un projet existant avec Desktop](https://docs.github.com/en/desktop/adding-and-cloning-repositories/adding-an-existing-project-to-github-using-github-desktop)
