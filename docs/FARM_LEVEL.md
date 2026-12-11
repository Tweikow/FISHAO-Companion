> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Niveau du joueur dans Farm — 1.0.49

## Audit et cause

Avant cette correction, LiveLevelMonitor lançait une lecture toutes les 1 500 ms et LevelObservationGate exigeait trois lectures cohérentes couvrant au moins deux secondes (remise à zéro après absence, conflit ou pause > 8 s). CaptureHudRegion exigeait le jeu au premier plan : ouvrir l’overlay mettait donc cette surveillance en échec. FarmView ne demandait aucune lecture à son ouverture ; il utilisait simplement Profile.Level.

LevelVisualReader lisait d’abord la bande originale puis agrandissait uniquement les 1 300 pixels centraux. Dans l’image fournie (1 840 px), le badge à droite est hors de cet agrandissement. Le repli utilisait les coordonnées transformées vers cette bande et pouvait donc éliminer ce candidat. Ces défauts expliquent le risque de niveau 39 conservé. Sans trace des images acquises lors du passage de niveau, il n’est pas possible d’attribuer l’incident historique à une seule lecture précise.

`player-level-observation` est une valeur JSON de Settings (Level, Percent, Utc), pas un interrupteur. `profile` conserve Level et les hypothèses du joueur. Workspace.RecordObservedLevel mettait les deux valeurs à jour puis Reload émettait CurrentSession ; FarmView écoutait déjà ce signal et appelait FarmPlanner.Rank. Aucun cache de recommandations n’existe dans ce parcours : `plans` et `displayed` sont des résultats de la vue, remplacés à chaque recalcul.

La sauvegarde personnelle initiale contient déjà Profile.Level=40 et une observation niveau 40 / 2 % à 2026-12-04T19:20:05Z. La capture jointe prouve le décalage 39/40 à son instant, mais celui-ci n’était donc plus établi dans le profil sauvegardé au début des travaux. Les causes identifiées sont celles du parcours de reconnaissance/ouverture ; aucune trace historique de frames ne permet d’attribuer l’incident précis à un seul rejet OCR.

## Correction

- Chaque chargement de Farm (nouvel onglet ou retour d’historique) lance une vérification asynchrone dédiée. Les rafraîchissements de données, de prix, de disposition et le minuteur de la vue n’en lancent pas.
- Réutilisation de LevelVisualReader et du même moteur Windows OCR. La bande agrandie est prise à droite ; capture ciblée de 500 × 100 pixels à 96 DPI, adaptée au DPI natif et bornée à 1 300 × 400 pixels. Coordonnées client physiques, pas coordonnées WPF.
- Au plus cinq captures fraîches espacées de 750 ms ; consensus existant de trois images et deux secondes conservé. Lecture après acquisition et validation après OCR ; horodatage dérivé de l’instant monotone d’acquisition, pas de la fin de l’OCR.
- Même lecteur sérialisé par un sémaphore pour la vérification à l’ouverture et la surveillance habituelle. Le traitement ne bloque pas l’interface ; la continuation finale et le recalcul métier restent sur le Dispatcher. Pas de nouvelle boucle permanente.
- Lecture permise quand le jeu unique est actif ou quand cette fenêtre overlay est active. Géométrie, DPI, identité FishaoGame et visibilité revérifiés ; toute fenêtre superposée à la région de lecture invalide la capture, même si elle est transparente. Aucun clic, activation, masquage d’overlay ou PrintWindow.
- Une navigation sortante annule la demande. Les lectures achevées après annulation sont ignorées ; une nouvelle ouverture possède son propre consensus. Une observation plus ancienne que la dernière observation persistée est refusée.
- Niveau inférieur, hors bornes, lecture future/périmée et saut supérieur à un niveau refusés pour un profil déjà configuré ; profil initial niveau 1 sans observation initialisable. Les gros rattrapages exigent une confirmation explicite dans les réglages existants : répétition OCR seule ne permet pas de prouver qu’un 89 n’est pas un 39 mal lu. Aucun zéro ni estimation n’est écrit.
- `player-level-observation` est conservé et actualisé même si le niveau est identique. Un changement effectif sauvegarde le profil avec XP inconnue puis recharge le modèle. Aucun changement de schéma SQLite. L’absence de changement de niveau n’entraîne plus de rechargement complet à chaque pourcentage lu.
- Statut compact : vérification en cours, dernier niveau connu ou niveau confirmé accompagné de l’état des prix. Le dernier niveau est utilisable provisoirement pendant l’attente, avec son statut explicite.

## Calculs et conservation

Le changement de niveau déclenche le parcours existant `Workspace.Reload → CurrentSession → FarmView.Reload → FarmPlanner.Rank`. Toutes les zones et sous-zones publiées, appâts, cannes, conditions temporelles, coûts, restrictions et stratégies alternatives sont donc recalculés avec le nouveau Profile. Les probabilités publiées ne sont pas inventées ni modifiées selon le niveau. Les accès spéciaux nécessitent toujours leur confirmation ; les poissons à déblocage individuel restent exclus.

Les raretés, l’appât comparé, le tri, la ligne, les lancers, le budget FB/FC, l’énergie et les options sont relus/conservés avec leurs clés existantes. Aucun appel réseau n’est ajouté à cette chaîne ; le bouton d’actualisation des prix et la maintenance habituelle restent indépendants.

## Vérification

Diagnostic isolé : `--farm-level-checks --report <json> [--image <capture>]`. Profil synthétique uniquement, services jeu/captures/ventes/Auto-QTE désactivés ; lecteur injecté pour les navigations. La capture utilisateur est lue en mémoire, sans incorporation au paquet. Les contrôles de géométrie/DPI et les agrandissements d’image ne représentent pas un essai sur plusieurs moniteurs physiques.

Tests : LevelVerificationTests, PlayerProgressTests, FarmPlannerTests (zones nouvellement accessibles et net supérieur), plus la suite complète demandée. Diagnostic WPF : ouvertures 39→40→41, même niveau, observation en vue, persistance, échec, statuts, annulation/navigation, protection contre la baisse et conservation des options. Résultats : 2 623 tests complets, 19 contrôles WPF sur EXE autonome et smoke réussis. Image fournie : 40 / 1 % aux trois échelles ; OCR seul moyen 48,71 ms, consensus temporisé de rejeu en 2 350,71 ms / quatre lectures. Ce rejeu ne mesure pas un passage de niveau natif. Mesures et résultats finaux dans TEST_REPORT.md et TestResults/farm-level-*.json.

## Fichiers

Core : LevelVerification.cs. App : LiveLevelMonitor.cs, LevelVisualReader.cs, GameVisualCapture.Level.cs, Workspace.cs, FarmView.cs, OverlayWindow.xaml.cs. Tests/diagnostics : LevelVerificationTests.cs, FarmPlannerTests.cs, App.FarmLevelChecks.cs, App.xaml.cs, adaptation de l’ancien scénario OverlayWindow.UiSmoke.cs aux gardes de fraîcheur. Livraison : Directory.Build.props, scripts/publish.ps1, CHANGELOG.md, AI_INDEX.md, TASKS.md, TEST_REPORT.md et présent document.

## Limites

Un bandeau caché, jeu réduit, fenêtre ambiguë, mauvais contexte ou lecture incertaine garde le dernier niveau avec le statut correspondant. L’overlay doit laisser toute la région ciblée visible ; aucune action n’est faite pour la dégager. Le format testé est le client anglais fourni ; un déplacement inhabituel du HUD ou un saut de plusieurs niveaux peut demander une confirmation de profil. Aucun taux de fiabilité universel ni latence Windows garantie. Installation personnelle interdite pour cette demande : paquet préparé seulement, aucun commit/push/publication distante.
