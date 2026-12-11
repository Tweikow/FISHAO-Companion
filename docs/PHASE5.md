> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Phase 5 — Guides, connaissances et progression — 1.0.57

## Périmètre
25 articles dans dix catégories. Référentiel JSON local versionné `assets/guides.json`, métadonnées séparées des encadrés dynamiques. Aucun texte dans la base personnelle ; favoris par identifiant stable dans Settings existante, y compris les anciens identifiants absents conservés. Aucun schéma nouveau, téléchargement documentaire automatique ni calcul dans le chemin de capture.

## Interface et intégration
Carte Guides fonctionnelle, catégories en une/deux colonnes selon largeur, listes compactes et un article détaillé à la fois. Recherche locale normalisée sur titres/catégories/résumés/contenu, favoris et retour interne. Textes inertes dans TextBlock, aucune exécution de Markdown/HTML ou commande provenant des articles. Sources externes explicitement ouvertes par bouton via le garde HTTPS/wiki existant.

Encadrés : recommandations communes InventoryItem/Core.SaleRecommendations, valorisation partielle du stock, dernière observation du niveau avec ancienneté, progression FishDex et flux Statistics. Catalogues zones/équipements/appâts réutilisés depuis Workspace. Farm est accessible à la demande : aucun deuxième classement ni stratégie calculée continuellement. Les informations inconnues restent explicites. La consultation n’entraîne aucune migration, restauration ou action de jeu.

## Sources et limites
Voir [GUIDE_SOURCES.md](GUIDE_SOURCES.md). Synthèses originales des guides publics, missions et code/documentation locale. Une règle publiée ne garantit pas sa disponibilité individuelle. La divergence de récompense de l’arbre est visible dans l’article ; aucun tarif réel d’achat FC ni conversion FB/FC inventé. Les événements ne possèdent pas de calendrier personnel confirmé. Catalogue documentaire utile mais non exhaustif ; les données personnelles de matériel, quêtes et arbre ne sont pas observées.

Toutes les réserves phase 4 restent conservées : audit NuGet indisponible, titre OCR à 75 %, fenêtre entière d’échec non validée, Échap natif non raccordé, DPI physiques incomplets et cycle installateur non effectué. Aucun nouveau banc sur ces sujets.

## Protection
Aucune installation/migration/restauration personnelle, suppression de sauvegarde/copie protégée, action de jeu, commit, push ou publication. Modifications préexistantes conservées ; fichiers ciblés copiés dans .tools/phase5-before avant intervention.

## Validation
Résultats finaux et empreintes dans TEST_REPORT.md et TestResults/phase5-delivery.json. Captures synthétiques dans outputs/phase5-1.0.57. Tests de structure et UI distincts de la revue factuelle des sources.

## Validation finale — 05/12/2026

- Compilation Release et publication autonome réussies ; 10 tests ciblés puis **2 809 tests complets réussis** (phase5-full.trx).
- **52 contrôles WPF du paquet réussis**, 26 par profil v1/v2 : carte d’accueil, six catégories, six articles, favoris ajout/retrait et réouverture SQLite, recherche/accents/sans résultat, navigation À vendre et Shiny, retour et largeurs bornées. Les captures couvrent les autres parcours visuels demandés avec rendus 96/144 DPI hors écran ; aucun changement physique de DPI validé.
- 25 articles réellement rédigés, dix catégories ; catalogue inclus dans assets/guides.json, lecture locale sans téléchargement. Les contrôles de structure ne prouvent pas l’exactitude des faits : revue documentaire distincte dans GUIDE_SOURCES.md.
- Encadrés stock/recommandations, niveau ancien ou inconnu, FishDex, statistiques et catalogues existants. Farm reste calculé à la demande dans sa page, sans nouveau moteur. Réouverture de la base testée pour les favoris ; aucun redémarrage Windows requis ni validé.
- Limites conservées : aucune validation réelle de disponibilité des quêtes, possession du matériel ou achats FC ; récompense arbre contradictoire affichée, calendrier événementiel non vérifié. Réserves de phase 4 maintenues sans nouvelle étude. NU1900 et avertissements xUnit préexistants dans les logs, aucune conclusion de sécurité nouvelle.
- Aucun profil personnel ni copie protégée modifié, aucune installation/migration/restauration personnelle ou action de jeu. Aucun cycle d’installation/désinstallation effectué.

Paquets : dist/FishaoCompanion-1.0.57-Windows-x64.zip et dist/FishaoCompanion-Setup-1.0.57-Windows-x64.exe. Empreintes et contrôle du contenu dans TestResults/phase5-delivery.json.
