> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Phase 4 — Inventaire, Profil et diagnostics — 1.0.56

Développement isolé demandé le 05/12/2026. Aucune installation, migration ou restauration personnelle ; aucune action de jeu, suppression de sauvegarde, publication ou opération Git d’écriture. Les changements préexistants de phase 3 sont conservés. Copie des sources et documents avant intervention dans `.tools/phase4-source-before` ; image OCR dans `.tools/phase4-private`, hors Git et paquets.

## Implémentation

- Version utilisateur extraite de l’assembly, format à trois composantes si la révision est nulle ; en-tête partagé.
- Inventaire : liste virtualisée de 42 DIP, miniatures existantes, quantités, prix, maximum de l’historique complet, proximité numérique, total et détails. Tous/Normal/Shiny/À vendre ; deux cartes globales indépendantes de la recherche. Les colonnes restent accessibles par défilement horizontal aux petites largeurs.
- Recommandation commune `Core.SaleRecommendations` : quantité positive, identité/variante connues, prix non négatif et maximum strictement positif, **trois jours distincts au minimum couvrant au moins deux jours**, prix acquis depuis au plus **six heures** (cycle de cache WikiSync). Aucun relevé futur ni remplissage des jours absents. Seuil inclusif en décimal non arrondi, 95 % par défaut, 80–100 %. Cette couverture minimale ne garantit ni représentativité ni futur retour au maximum.
- Curseur sans réseau, sans Reload du Workspace, sans reconstruction des lots ; paramètres enregistrés après temporisation ou départ de la vue. Contrôle de péremption limité à la vue visible, une fois par minute. Les recommandations ne modifient jamais stock, ventes ou FishDex.
- Synchroniser en tête de page, progression/annulation et moteur InventoryGameSync réutilisés ; verrou Workspace contre les lectures concurrentes. Rapprochement v2/Revision/Epoch, historique, compensations, confirmations v1 et sauvegardes préventives conservés.
- Fiche unique dans la vue, charge le graphique uniquement à la demande ; détails historiques, tailles, dates, couverture, gain hypothétique et navigation exacte FishId/Variant vers Market. Repère de maximum observé sur le graphique. Sélections masquées retirées des actions groupées ; vider tout garde sa confirmation explicite.
- Profil : Statistics/MarketFinance via les projections existantes et la même recommandation ; captures tracées, durées/taux inconnus explicites, flux confirmés séparés des estimations. FishDex Normal/Shiny avec navigation filtrée. Farm et objectifs accessibles à la demande dans le moteur existant, sans calcul permanent.
- Diagnostics : états datés avec preuves et limites, intégrité SQLite manuelle, historique de sauvegardes existant, état du schéma v1/v2. Un choix QTE actif n’est pas présenté comme une preuve de fonctionnement. Export JSON local avec aperçu exact, liste blanche d’états sans message arbitraire, compte, chemin, stock, image ni calibration.
- Simulateur hors ligne existant : test de reproductibilité, durées et taux de commandes normalisés, total et commandes redondantes. Contrôleur/transport de production inchangés. Aucun résultat simulé présenté comme taux réel.

## Compatibilité et limites

Aucune table nouvelle ni migration de démarrage. Sur v1, les capacités transactionnelles v2 sont explicitement indisponibles. Les durées et flux ne deviennent pas connus par changement de présentation. Aucun diagnostic permanent coûteux ; OCR et intégrité restent non vérifiés sans preuve. La dernière sauvegarde est décrite comme vérifiée **à la création**, pas revalidée à la consultation.

L’image fournie est uniquement le titre recadré : le rejeu ne peut prouver ni fenêtre complète, ni transport Échap natif. ESCAPEDI demeure la seule confusion finale explicitement admise ; ESCAPO reste rejeté. Aucun raccordement de la fermeture des échecs au jeu réel.

## Validation

Validation finale : 2 799 tests complets et 87 contrôles WPF du paquet réussis. Empreintes consignées dans TestResults/phase4-delivery.json et TEST_REPORT.md. Les contrôles WPF utilisent uniquement des profils synthétiques, services de jeu désactivés.


## Résultats définitifs du paquet autonome

- Compilation Release et publication autonome réussies ; **2 799 tests complets réussis**, aucun échec (phase4-full.trx). Le premier lot ciblé comptait 53 réussites ; la suite finale inclut 19 tests de recommandation et 37 tests InventorySync/Journal.
- **87 contrôles WPF réussis** : 40 sur v1, 47 sur v2. Quatre onglets et Synchroniser visible, seuils 80/90/95/100, sélection masquée, graphique à la demande, navigation Market/FishDex/À vendre, actualisation stock/annulation, intégrité SQLite explicite, export par liste blanche et sauvegardes. Rapprochements complets/partiels et leurs compensations validés sur copie v2. Aucun scanner ni clic de jeu réel exécuté.
- Banc de 408 variantes synthétiques : 21 sauts de défilement, moyenne 41,94 ms et maximum 55,32 ms sur cet hôte ; lignes réalisées bornées, aucun graphique par ligne invisible. Ce banc ne mesure ni latence utilisateur complète ni performance universelle. Prix absents conservés comme inconnus.
- Rendus WPF inspectés à 620/900 DIP et 96/144 DPI (144 : rendu hors écran, pas un changement de DPI physique). Galerie : outputs/phase4-1.0.56/index.html. Miniatures via le composant/cache existant ; profils isolés sans réseau, donc pictogrammes de repli dans les démonstrations.
- Rejeu du titre original : reconnu à 100 %, 150 % et 200 % ; échec conservé à 75 % (texte illisible). Formes THE FISH ESCAPED! et THE FISH ESCAPEDI admises ; THE FISH ESCAPO! rejetée par le test négatif. **Titre recadré uniquement**, aucune preuve de fenêtre entière ni fermeture native.
- Smoke du paquet : persistance et sauvegarde/restauration réussies sur profil temporaire synthétique uniquement. Aucun profil personnel restauré.
- Simulateur : 5 600 essais hors ligne réutilisant le banc existant, reproductibilité vérifiée, durée/commandes/commandes par seconde/redondances rapportées. Les tests de sécurité existants restent dans la suite complète ; aucun transport natif ajouté.
- Audit NuGet ciblé tenté une fois : restauration/service indisponible, NU1900 ; **aucune conclusion d’absence de vulnérabilité**. Avertissements xUnit2031 préexistants et message VSTEST_ARTIFACTS_DIRECTORY conservés dans les logs.

Les données, réglages, calibrations, géométries, installation personnelle et 42 copies protégées antérieures n’ont pas été modifiés par cette intervention. Les corrections préexistantes de phase 3 ont été conservées. Aucun commit/push/publication distante.


## Paquets préparés

- `dist/FishaoCompanion-1.0.56-Windows-x64.zip` : autonome Windows x64, exécutable contrôlé par empreinte.
- `dist/FishaoCompanion-Setup-1.0.56-Windows-x64.exe` : compilé avec la liste explicite de fichiers Inno Setup. Aucun cycle d’installation/désinstallation effectué durant cette phase.
- Vérification ZIP : 44 entrées, aucune base/capture/cache privé ; fichiers de documentation et ressources statiques uniquement autour de l’exécutable. Empreintes finales dans `TestResults/phase4-delivery.json`.
- Aucun problème bloquant détecté sur le périmètre synthétique ; limites OCR à 75 %, audit NuGet indisponible, absence d’essai de jeu et de validation physique multi-DPI conservées.
