> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Phase 3 — Farm, accueil et résultats échappés — 1.0.55

Phase 2 acceptée sur copies. Développement ciblé ; aucune migration/installation/restauration personnelle, suppression de sauvegarde ou action de jeu. Aucun changement du contrôleur QTE. Les quatorze tables v1 et les douze extensions v2 existantes sont réutilisées.

## Farm et FishDex

Six objectifs : net pour 1 000 lancers, net horaire estimé, rapidité de capture, cibles rares 4–5 étoiles, FishDex Normal et Shiny manquants. FarmPlanner conserve les candidats d’équipement avant que FarmObjectives choisisse selon l’objectif ; anciens appels compatibles. Le filtre multi-raretés, le niveau vérifié à chaque ouverture, les contraintes d’accès/sous-zone, appât, taille, ligne, achats et budgets FB/FC existants sont conservés. Prix absents explicités ; aucune probabilité renormalisée. L’objectif 1 000 utilise un vrai lot de 1 000, les autres le lot configuré.

Les recommandations et alternatives affichent leur critère. La cadence personnelle exige durée active observée, tentatives suffisamment couvertes et matériel déclaré concordant ; sinon, taux horaire inconnu. Simulation facultative en lancers/heure explicitement hypothétique, non enregistrée comme performance. La comparaison réutilise Core.Statistics : échantillon, cadence, valorisation historique, coûts attribuables, marge estimée, fréquences par rareté et écarts descriptifs. Aucun petit échantillon ne remplace automatiquement les probabilités publiques.

Normal et Shiny suivent FishDex, indépendamment du stock ou des ventes. Pour Normal : probabilité d’au moins une découverte, espérance de découvertes et lancers moyens sous hypothèse de lancers indépendants à probabilités constantes. Les poissons d’un même lancer sont exclusifs ; aucune indépendance entre espèces manquantes n’est supposée. Prix/coût et rapidité peuvent orienter la priorité de complétion.

**Aucun taux Shiny inventé** : seules variantes documentées accessibles et manquantes présentées ; chances, rendement, valeur attendue et rentabilité Shiny inconnus. Le tableau utilise les prix Shiny exacts disponibles, pas les prix Normal. Les tailles et compatibilités proviennent des données d’espèce documentées ; pas de taille Shiny supplémentaire inventée. Navigation FishId/Variant exacte vers Marché et FishDex, informations de zone. Matériel possédé non documenté : achats de lots neufs, sans déduction de stock supposé.

## Accueil dépliable

Bannière existante conservée avec ses champs, portrait, dispositions, styles et préférences. La barre horizontale/menu principal est remplacée par une poignée centrale et huit cartes : Profil/Inventaire, Marché/FishDex, Farm/Statistiques, Guides/Paramètres. Cartes entièrement cliquables, descriptions demandées, destinations dans la même fenêtre. Profil et Guides indiquent explicitement leur disponibilité future.

La poignée déplie sous la bannière, sans changement de largeur ou position du portrait lorsque l’espace suffit. État et hauteur de navigation séparés de la géométrie compacte et des pages ; anciens réglages conservés. Défilement limité au panneau si nécessaire ; si même un panneau minimal ne tient pas sous la bannière, destination Navigation interne plutôt que déplacement forcé de celle-ci. Retour normal conserve l’état ; « Retour à la pêche » replie. Aucun Workspace.Reload sur changement de mode, aucune page lourde préconstruite. Transition immédiate, sans animation des dimensions natives.

## Échecs de pêche

Titre complet THE FISH ESCAPED reconnu canoniquement, jamais le seul mot FISH. Lecture passive opportuniste à partir des images **déjà acquises** du moniteur existant : travail borné à un échantillon en cours, au plus deux offres par seconde, hors branche de capture positive. OCR du titre localisé après repères de panneau crème et bouton de fermeture unique. Contexte/focus/géométrie revérifiés ; deux lectures distinctes ; perte de contexte invalide les preuves. Une fenêtre persistante n’ajoute pas de nouvel échec à chaque lecture.

Enregistrement idempotent dans Attempts, lié à la session temporelle disponible, sans inventer une correspondance avec une ancienne tentative. Provenance conservée dans Settings et EvidenceSources en v2 ; aucun poisson, preuve FishDex, revenu, coût ou énergie supposé. Les coûts/énergie restent inconnus. Désactivation possible dans Paramètres, appliquée au moniteur. Captures/échecs confirmés alimentent les résultats observés et leur taux, **distinct du taux global**, qui reste inconnu sans couverture complète.

La fermeture ciblée par Échap est implémentée comme porte de commande avec émetteur simulé : autorisation explicite, contexte identique, preuve positive fraîche, absence de menu concurrent, une seule tentative. **Elle n’est pas raccordée à un émetteur natif sur le jeu réel**. Sa conformité et son autorisation de déploiement restent à établir. Le contrôleur Auto-QTE, l’émetteur des captures réussies, la persistance durable, les files et leur consommation ne sont pas remplacés.

L’image fournie est un titre recadré : un OCR positif ne prouve pas le contexte complet d’une fenêtre réelle ni une fermeture réelle. Les tests distinguent texte synthétique, rejeu de cette image et scènes/interfaces synthétiques. Aucun essai de jeu dans cette intervention ; aucune garantie universelle de langue, DPI, détection ou performance.

## Validation et livraison

Tests ciblés intermédiaires : 60 réussis ; suite complète : 2 778 réussis. Le paquet autonome passe 36 contrôles WPF, la réouverture avec état déplié et le smoke v1 ; dix captures synthétiques inspectées, dont les six objectifs Farm. Tests métier de l’enregistrement d’échec sur v1 et v2. ZIP/Setup 1.0.55 préparés sans installation ; empreintes dans TestResults/phase3-delivery.json.

Premier rejeu réel du titre fourni : OCR « THE FISH ESCAPO! » puis « THE FISH ESCAPEDI », initialement rejetés. La seconde forme précise (point d’exclamation lu I) est désormais admise et couverte par les tests ; ESCAPO reste rejeté. Le fichier temporaire a disparu avant le rejeu final : aucune réussite finale multiscale d’image n’est annoncée. Le diagnostic final ne fournit donc que les contrôles WPF, sans FailureImageReplay. Aucun contexte complet ni essai de jeu validé. Avertissements NU1900 : métadonnées d’audit NuGet inaccessibles sur cette compilation, pas un audit réussi.

Les anciennes vérifications de barre de navigation horizontale ne décrivent plus la référence graphique officielle ; le diagnostic de phase 3 couvre les huit cartes et la poignée.
