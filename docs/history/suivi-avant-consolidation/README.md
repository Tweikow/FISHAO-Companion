> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# FISHAO Companion — Windows x64


**État 1.0.71 :** détection et déclaration des ventes supprimées. Les prix et conseils restent informatifs ; synchroniser le stock après une vente dans le jeu. Les anciennes transactions sont conservées. Les instructions et rapports antérieurs relatifs à la surveillance des ventes sont uniquement historiques. Voir [Journal du stock](docs/STOCK_HISTORY.md).

Application personnelle en français : catalogue local, marché et historique réel, captures manuelles, inventaire déclaré, sessions, analyses, simulateur et recherche locale. C# / .NET 10 LTS / WPF / SQLite. Aucun abonnement ni API d'IA.

L'interface principale est désormais un **overlay sans bordure**, pas le tableau de bord détaillé. Il affiche le dernier poisson enregistré et sa valeur, l'inventaire déclaré avec son total et les informations de session. ⚙ règle la transparence, la taille, les cartes et le premier plan. « Outils » ouvre les pages détaillées uniquement à la demande.

Tous les écrans restent désormais **dans cette même fenêtre overlay** : inventaire, outils, réglages, formulaires et confirmations. Utiliser « Retour » ou « Pêche » pour revenir au panneau compact. Le format s'élargit pour les tableaux puis se restaure ; la transparence et le premier plan sont conservés. Les choix de fichiers restent les dialogues Windows standard.

## Lancer

Ouvrir `dist/FishaoCompanion.exe`, ou extraire **tout** `dist/FishaoCompanion-Windows-x64.zip` puis ouvrir l'EXE. Conserver `assets/seed.json` et `docs` à côté. Le runtime .NET est inclus ; aucun SDK, Python, Node ou administrateur n'est nécessaire à l'utilisation normale. Windows 10 2004 ou plus récent, x64.

Au premier lancement, la base est créée dans `%LOCALAPPDATA%/FishaoCompanion/`. Le référentiel officiel embarqué est importé une seule fois. Les anciennes observations ne sont pas présentées comme les prix du jour. Le catalogue embarqué contient 615 espèces détaillées, 24 zones, 52 appâts, 28 autres équipements et 1 230 prix normaux/Shiny observés le 30 novembre 2026 UTC. Les horaires et saisons non vérifiés restent inconnus.

**Mise à jour automatique du 30/11/2026 :** le référentiel embarqué contient désormais les **615 espèces détaillées** et **1 230 observations de prix** (normal/Shiny, même journée, aucun historique fabriqué). Il est fusionné au premier lancement de cette version avec sauvegarde préventive, sans suppression des captures personnelles. Les conditions horaires/saisonnières restent non vérifiées.

## Utilisation automatique

Dernière version : la lecture rapide conserve en mémoire les images des panneaux brefs ; un nom vérifié peut être enregistré dès la première image. Il n'est plus nécessaire d'attendre systématiquement deux secondes. Un panneau fermé avant la toute première image ne peut pas être reconnu.

L'inventaire est maintenant un tableau avec cases de sélection, tailles, valeurs et dates. Il permet de supprimer une sélection, tout vider après confirmation et annuler le dernier retrait, sans supprimer l'historique des captures.

Lancer le raccourci **FISHAO Companion** du Bureau, puis jouer normalement. Aucun démarrage de session ni saisie de poisson n'est nécessaire. Lorsque le client FISHAO est au premier plan, le panneau « CAUGHT! » est lu localement : espèce, taille, variante explicitement marquée et XP si lisible. Deux lectures cohérentes sont nécessaires avant ajout à l'inventaire et mise à jour du dernier poisson. Le prix vient du wiki local, actualisé automatiquement, pas de l'image du jeu.

Le panneau doit pouvoir être acquis au moins une fois ; une image validée peut être traitée après sa fermeture. La lecture se met en veille hors du jeu ; aucune autre application n'est capturée. Les cas ambigus ou les tailles incohérentes ne créent pas de faux poisson. Les ventes et poissons possédés avant le démarrage ne sont pas reconstitués automatiquement : l'inventaire est le registre des captures observées et conservées.

« Corriger / ajouter » reste un outil de secours, sans être nécessaire au fonctionnement normal. Les compteurs Aujourd'hui sont calculés automatiquement ; les anciennes mentions de session dans les outils statistiques désignent des regroupements techniques internes.

Le raccourci peut être recréé avec `scripts/create-shortcut.ps1`. Il cible `dist/FishaoCompanion.exe` ; conserver ce dossier à son emplacement.

## Utilisation

- **Progression** : renseigner niveau, budgets, objectif et accès spéciaux. Laisser le fuseau serveur vide tant qu'il est inconnu.
- **FishDex** : recherche avec tolérance aux fautes, filtres zone/appât/rareté, favoris, espèces non capturées et fiche sourcée.
- **Marché** : prix observés, variantes, historique, statistiques et recommandations justifiées. Moins de 7 journées : données insuffisantes. Les pourcentages publiés ne reconstituent pas les prix d'hier.
- **Tableau de bord / Capture** : commencer une session ou enregistrer une capture ; déclarer les échecs séparément. Les données persistent après fermeture.
- **Inventaire** : déclarer ventes et sorties manuellement. Aucun ordre n'est transmis au jeu.
- **Optimiseur** : classement descriptif de vos observations accessibles ; simulateur à hypothèses entièrement manuelles.
- **Paramètres** : synchronisation publique, import/export, OCR d'image manuelle, sauvegarde et restauration.

## Synchronisation et import

Synchronisation déclenchée manuellement, au plus toutes les 6 heures. Le collecteur respecte robots.txt de manière conservatrice, espace les requêtes et conserve les données lors d'une erreur. Les pages HTML initiales contiennent seulement 100 lignes. Un import HTML peut compléter les pages sauvegardées après « Show all » ; selon le navigateur, vérifier que les lignes développées sont réellement enregistrées. Le collecteur ne charge pas les scripts du site et n'utilise pas d'API privée.

Le format JSON est celui de l'export du référentiel (`docs/import-example.json` fournit une enveloppe vide). Le CSV de prix se réimporte avec les mêmes colonnes. Un prix importé doit référencer une espèce connue. Les captures personnelles exportées ne disposent pas encore d'import fusionné : restaurer une sauvegarde SQLite pour récupérer l'ensemble du registre.

## OCR et overlay

L’OCR Windows lit automatiquement les captures et le niveau dans l’étoile du client anglais au premier plan. La synchronisation d’inventaire reste déclenchée par le joueur et limitée aux fiches et pages Fish. L'overlay indépendant est activé sur la base de l'accord des responsables rapporté explicitement par l'utilisateur le 30/11/2026. Mode traversant : épingle à côté des paramètres ; afficher/masquer : Ctrl+Alt+F8. L'icône de notification permet la récupération. Voir [OCR_GUIDE.md](OCR_GUIDE.md) et [OVERLAY_GUIDE.md](OVERLAY_GUIDE.md).

## Sauvegarde et restauration

Sauvegarde automatique au démarrage, rétention par défaut de 14 fichiers. Dans Paramètres, exporter une sauvegarde `.db` ou restaurer un fichier compatible après confirmation. La restauration sauvegarde d'abord la base active. La réinitialisation de la disposition ne supprime pas les historiques. Ne pas modifier la base pendant l'utilisation de l'application.

## Reconstruction

Installer un SDK .NET 10 x64, ou utiliser `.tools/dotnet` installé localement pendant cette session. Depuis la racine :

```powershell
./scripts/build.ps1
./scripts/test.ps1
./scripts/publish.ps1
```

L'accès à NuGet est nécessaire pour la première restauration. Les scripts utilisent un cache local au projet et désactivent la télémétrie du SDK. Ils ne suppriment pas les données utilisateur. Le SDK n'est pas distribué dans l'archive portable.

## Dépannage

- « Identifiants dupliqués » au démarrage : utiliser l'EXE **et le dossier assets corrigés** ; ne pas réutiliser l'ancien seed.
- Ancienne erreur JSON NaN à la fermeture : corrigée par enregistrement de la géométrie avant destruction de la fenêtre et validation des valeurs.
- Wiki inaccessible : les données locales restent disponibles, importer manuellement si nécessaire.
- OCR indisponible : une langue OCR Windows doit être installée ; les images trop grandes sont refusées.
- Erreur locale : `%LOCALAPPDATA%/FishaoCompanion/errors.log`. Ne pas transmettre ce journal sans en vérifier le contenu.

État réel et fonctions restant à développer : [TASKS.md](TASKS.md), [KNOWN_LIMITATIONS.md](KNOWN_LIMITATIONS.md), [TEST_REPORT.md](TEST_REPORT.md).

## Installateur à partager — 30/11/2026

Distribuer `dist/FishaoCompanion-Setup-Windows-x64.exe` (environ 50 Mo). Assistant en français, installation pour l'utilisateur courant sans administrateur, raccourci Bureau sélectionné par défaut et entrée dans le menu Démarrer. .NET est inclus. Windows 10 build 19041 minimum, architecture compatible x64. La désinstallation est disponible dans les applications Windows ; les données personnelles dans `%LOCALAPPDATA%/FishaoCompanion` sont conservées.

Reconstruction : `./scripts/build-installer.ps1` utilise la publication existante ; ajouter `-Publish` pour la reconstruire. Inno Setup 6.7.4 est préparé localement dans `.tools/installer/compiler`, ou fournir `-CompilerPath` vers ISCC.exe. Le script ne télécharge et n'installe aucun compilateur automatiquement. Test isolé : `./scripts/test-installer.ps1` ; il refuse de remplacer une installation utilisateur existante.

Le paquet contient uniquement l'EXE publié, le catalogue public, les licences et les guides sélectionnés. Aucun inventaire, réglage, cache ou sauvegarde personnel n'est inclus. L'installateur produit n'est pas signé numériquement. Validation réalisée sur le PC de développement, pas encore sur un autre ordinateur.

## Correctifs 1.0.1 — 01/12/2026
La reconnaissance traite les traits OCR ajoutés aux noms (DABI -> Dab), le décalage du panneau et le retard de la file d'images. Dans le Marché, « Actualiser les prix » ouvre la page publique dans le même overlay lorsque le serveur refuse la lecture HTTP ; les 1 230 prix sont repris après chargement complet. Un runtime Microsoft Edge WebView2 est requis pour ce lecteur. 169 tests automatisés, 30 scénarios UI, une capture réelle et une actualisation réelle ont été vérifiés. Setup disponible : `dist/FishaoCompanion-Setup-Windows-x64.exe`, version 1.0.1.0 (~50 Mo), non signé. Voir USER_GUIDE.md pour le parcours et TEST_REPORT.md pour les preuves et limites.

## Marché 1.0.2
« Actualiser les prix » conserve la liste à l'écran ; lecture en arrière-plan, filtres conservés, fiches et graphiques rafraîchis après import complet. Aucun affichage du site. En cas de vérification manuelle requise ou d'erreur, les derniers prix sont conservés. Le lecteur WebView2 reste nécessaire en cas de refus HTTP. Min/max historiques fondés sur les relevés réellement enregistrés.

## 1.0.3 — Pourcentages et colonnes
Variation plus grande (18 px semi-gras), baisses rouges et hausses vertes. En-têtes du Marché cliquables pour trier les noms, prix actuels, zones, appâts et min/max ; second clic pour inverser, flèche ▲/▼ et menu synchronisés. Filtres et ordre conservés au retour d'une fiche. 36 scénarios UI de l'EXE autonome passent. Installateur mis à jour dans dist/FishaoCompanion-Setup-Windows-x64.exe.

## Inventaire 1.0.4
Lecture renforcée par plusieurs rendus de titre et de description, traitement des noms tronqués et des comparaisons entre espèces. Relecture ciblée puis, si nécessaire, confirmation de la seule fiche difficile dans le même overlay pour poursuivre le scan. Vérification réelle : 13 espèces / 240 poissons / deux pages, deux passages identiques sans confirmation de nom. 2 032 tests automatisés et 38 scénarios d'interface passent. Le corpus comprend 6 765 cas textuels ; ce résultat ne garantit pas la lecture de toute image, langue ou résolution. Les données existantes restent conservées en cas d'échec ou d'annulation.

## Version 1.0.5
L'overlay peut être déplacé entre les écrans et s'agrandit vers la droite en ouvrant ses pages. Les nouvelles confirmations de poissons sont mémorisées dans le profil par titre et vignette, indépendamment de la quantité ; les anciennes confirmations sans empreintes ne peuvent pas être récupérées rétroactivement. « Oublier les noms confirmés » permet de remettre à zéro uniquement cette mémoire. 2 049 tests et 40 scénarios UI passent ; tests de transfert sur les deux écrans physiques, calculs DPI variés.


## Sources et GitHub Desktop — 03/12/2026
La préparation Git locale conserve la version 1.0.34, les données privées et les livraisons existantes.
Voir [le guide GitHub Desktop](docs/GITHUB_DESKTOP.md) pour les prérequis, la compilation,
les exclusions, l'installation, le premier commit local et la stratégie de versions.
Le dépôt existe déjà ; ne pas en créer un second. Aucun commit ni publication automatique.
