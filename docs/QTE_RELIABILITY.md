> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Auto-QTE : suivi et pilotage, 04/12/2026

## État et portée

Évolution préparée pour la version 1.0.39. Le 04/12/2026, l’utilisateur a autorisé les vérifications nécessaires, les essais réels des directions sur lancers manuels et l’installation locale après vérification, sans nouvelle demande de confirmation ; cette autorisation est conservée dans AGENTS.md. L’objectif de réussir tous les QTE **n’est pas démontré** et des échecs persistent dans la simulation. Les bilans réels et de livraison sont consignés dans TEST_REPORT.md ; aucun commit, push ou publication distante autorisé.

Activation explicite, directions seules, jeu identifié au premier plan, Ctrl+Alt+F9 et arrêt intégré conservés. Les appuis manuels ordinaires n’annulent pas le choix ; la resynchronisation des slots du jeu reste effectuée sur chaque lecture valide. Aucun lancer, vente ou équipement ajouté. Le module ne modifie pas le stock ni les réglages existants.

## Constats étayés

- Les anciens journaux 1.0.37 montrent une médiane de 62–63 ms entre acquisitions traitées malgré un délai annoncé de 35 ms : ce délai s’ajoutait à la capture/analyse et subissait la granularité de Windows. Une tentative non confirmée montre jusqu’à 2,41 largeurs de jauge/seconde ; près de 15 % de déplacement peuvent donc séparer deux lectures. Ces journaux contiennent des positions, pas les images : ils ne permettent pas d’attribuer tous les échecs à la perception.
- Le client installé, examiné comme fichier local seulement, avance la physique par pas de 35 ms. Les directions appliquent une impulsion de position et multiplient la dérive par 0,8 ; des perturbations et retournements aléatoires existent. Une simple extrapolation de la vitesse totale ignore donc une partie de l’effet des propres commandes. La puissance exacte dépend de paramètres inconnus du QTE. Aucun code ni ressource du jeu n’est distribué.
- Mesure locale du délai .NET standard, 12 répétitions par valeur : demande 16 ms → moyenne 29,01 ms ; demande 35 ms → 46,42 ms. Augmenter la fréquence nominale ne suffit pas à obtenir cette fréquence réellement.
- Un défaut du **prototype ROI**, reproduit par deux tests, changeait la phase du balayage de deux pixels : un curseur immobile paraissait bouger d’un pixel selon le découpage. Origines ROI désormais paires, avec invariance exacte sur 20 lectures successives pour deux décalages de fenêtre. Ce défaut a été corrigé avant livraison ; il n’est pas présenté comme une cause prouvée des anciens échecs.

## Capture, fraîcheur et sûreté

`GameVisualCapture.QteCapture` est une surface GDI réutilisée par un seul lecteur synchrone. Recherche complète lors de la découverte, puis capture du panneau et de tous ses repères via `FishingQteRegion`. Aucun bureau capturé, aucune OCR en phase QTE, aucun stockage d’image en fonctionnement normal. Les autres lecteurs de capture/HUD gardent leur chemin existant.

Capture → analyse → décision → envoi restent séquentiels, sans file d’images ni rattrapage de commandes. La mesure de vitesse utilise l’instant d’acquisition, séparé du temps de fin d’analyse. `QteMonitorSample` expose capture, analyse, commande, âge total, intervalle, nombre de pixels et mode de cadence. Le temps d’envoi mesure la mise en file Windows, **pas** la consommation par le client ni le délai de présentation du rendu.

La cadence active vise un budget total de 16 ms, incluant le travail effectué, sur un thread d’acquisition dédié. `QteFrameWaiter` utilise un minuteur Windows haute résolution annulable ; aucune modification globale de résolution du minuteur et aucune attente active. Si indisponible, repli temporisé moins précis, visible dans les diagnostics. La recherche inactive est limitée à 100 ms. Après perte d’une ROI, une recherche complète rapide est tentée ; une incertitude persistante revient à cette cadence inactive.

Changement de fenêtre, dimensions ou DPI : arrêt et redécouverte. Déplacement simple : coordonnées clientes recalculées depuis la fenêtre, sans coordonnées écran fixes. Disparition ou lecture incertaine : relâchement immédiat et réarmement par deux lectures compatibles. Les bornes vertes doivent également rester compatibles à trois pixels près entre lectures.

L’âge supérieur à 100 ms est rejeté ; cette échéance est revérifiée avant un nouvel appui, avec premier plan et géométrie. Le garde indépendant surveille l’absence de lecture et les échéances de maintien. Une échéance ne peut qu’effectuer un relâchement, jamais créer un nouvel appui. Ce sont des bornes logicielles de sécurité, pas des garanties de temps réel Windows. Le refus d’un relâchement conserve sa demande pour le prochain arrêt de sécurité.

## Pilotage retenu et hypothèses

Position, vitesse et sens viennent de l’indicateur bleu, indépendamment du gradient. Une position répétée pendant moins d’un pas physique n’annule pas instantanément la vitesse. Les mesures et l’historique des commandes sont réinitialisés entre QTE, après perte de suivi et après changement de cible/géométrie.

Le prédicteur sépare approximativement la dérive de l’impulsion commandée, puis tient compte de l’historique réel des appuis/relâchements pendant l’âge de l’image. Il compare gauche, neutre et droite sur au moins deux pas physiques, en visant le milieu des bornes vertes observées. Une pénalité d’un demi-pixel limite les inversions sans gain utile ; la bande neutre dépend de la largeur verte et de la précision en pixels. L’échéance de maintien est fixée à 100 ms au maximum sans décision renouvelée, et se raccourcit selon l’arrivée prévue vers le centre. Une lecture fraîche peut toujours relâcher/inverser avant cette échéance ; le relâchement effectif dépend de l’ordonnanceur et du client.

L’impulsion de référence de 0,45 % de jauge par pas est **une approximation de commande**, cohérente avec l’équation examinée, pas une puissance mesurée pour chaque poisson. Le modèle d’amortissement reste approximatif entre pas et sous perturbations. La couleur fournit la cible ; aucune rareté ou taille n’est inventée. Ces hypothèses et le retard de rendu restent des limites à vérifier en jeu, particulièrement sur les zones étroites.

Le masque vert constitue un repère chromatique conservateur, pas un étalonnage de la frontière interne de progression. Le simulateur utilise sa largeur déclarée comme cible physique ; certains cas étroits peuvent donc y être artificiellement plus sévères que dans le client.

## Comparaisons reproductibles

`QteBaselineController` fige la logique 1.0.38 dans les tests uniquement. `QteDecisionReplayTests` donne exactement les mêmes 40 lectures à l’ancienne et à la nouvelle logique avec émetteurs simulés : inversions rapides, limites/zone étroite, images manquées, délais variables et successions de QTE. Ce rejeu vérifie les décisions et arrêts ; il ne prouve aucune victoire interactive.

`FishingQteVisualTests` compare 96 images générées à quatre échelles, trois largeurs vertes et huit positions, en plein client 3440×1392 puis ROI. Aucun sprite du jeu. Rejet des images sans indicateur et invariance de découpage également vérifiés. Mesure d’analyse seule, dernière exécution : médiane 2,201 ms en plein client contre 0,0985 ms en ROI ; P95 7,088 contre 0,3385 ms. Capture native et transport exclus de cette comparaison.

`QteClosedLoopTests` fournit un modèle interactif **approximatif** : impulsion directe, dérive amortie et perturbations communes indexées par le temps. Sept scénarios déclarés, indépendants d’une rareté réelle ; pas de file d’images. Modèle de progression simplifié, limite artificielle de 30 secondes, absence de rendu réel et de transport clavier. Images manquées injectées pendant 180 ms, âges de livraison 3–94 ms ; gardes temporelles et recherche à 100 ms après perte persistante inclus. Ce modèle peut être plus ou moins sévère que le jeu.

5 600 essais simulés : graines 1–40 pour la mise au point, 41–120 pour la première vérification, puis 121–200 réservées à la comparaison finale après correction de la politique de redécouverte. Quatre combinaisons séparent la logique de la cadence. Aucune retouche du pilotage à partir de la dernière cohorte.

### Dernière cohorte : 560 essais par combinaison, simulation uniquement

| Mesure | Ancienne, 62 ms | Nouvelle, 62 ms | Ancienne, 16 ms | Nouvelle, 16 ms |
|---|---:|---:|---:|---:|
| Réussites | 174/560 (31,1 %) | 167/560 (29,8 %) | 207/560 (37,0 %) | 213/560 (38,0 %) |
| Temps en zone, pondéré par durée | 68,95 % | 69,61 % | 69,33 % | 69,86 % |
| Sorties/minute simulée | 29,47 | 26,90 | 30,94 | 30,84 |
| Récupérations/minute simulée | 23,93 | 20,13 | 26,93 | 26,62 |
| Inversions/minute simulée | 62,84 | 48,23 | 110,69 | 61,33 |
| Démarrages de correction/minute | 155,16 | 134,90 | 388,07 | 175,68 |
| Plus longue excursion | 3 500 ms | 3 605 ms | 4 270 ms | 3 955 ms |

La nouvelle logique apporte un petit gain de réussite à cadence identique rapide et réduit les inversions par rapport à la seule accélération de l’ancien pilote. Elle **régresse à cadence lente**. Le gain de l’ensemble ne constitue ni une preuve de significativité statistique sur tous les cas, ni un taux de réussite en jeu.

### Échecs conservés et travaux ouverts

| Scénario, 80 essais chacun | Ancienne/62 ms | Nouvelle/16 ms | Limite observée |
|---|---:|---:|---|
| Large | 80 | 80 | Cas favorable seulement |
| Inversions rapides | 8 | 16 | 62 épuisements de progression et 2 délais limites restent |
| Zone de 6 %, perturbations élevées | 0 | 0 | 80 épuisements ; cas non résolu, aucune conclusion d’impossibilité |
| Départ près du bord, progression déjà acquise | 80 | 80 | Le modèle accorde une réserve de progression déclarée |
| Délais variables | 6 | 33 | 25 épuisements et 22 délais limites restent |
| Images manquées | 0 | 4 | 73 épuisements et 3 délais limites restent |
| Forte dérive/faible correction | 0 | 0 | 75 épuisements et 5 limites atteintes restent |

347 échecs dans la nouvelle combinaison rapide : 315 épuisements de progression, 27 délais artificiels et 5 limites. Le diagnostic individuel conserve les 24 derniers pas, position, dérive, direction, progression, durée d’excursion et pertes injectées. `tools/analyze-qte-results.py` explicite pour chaque échec les faits du modèle : ancienneté, dérive supérieure à l’impulsion, sens du déplacement final, etc. Cela ne permet pas de déclarer ces cas irrécupérables dans le vrai jeu. Les défauts de perception réels nécessitent des images synchronisées ; les anciens journaux n’en contiennent pas.

Les variantes intermédiaires défavorables restent dans les rapports privés ; elles n’ont pas été installées. Le premier modèle utilisait un pas de 20 ms, corrigé après vérification des 35 ms ; ses résultats ne sont pas directement comparables à ce tableau. Une confusion acquisition/fin d’analyse dans le prototype et des échéances trop courtes ont également été corrigées avant la comparaison finale.

## Mesures natives isolées

`--qte-pipeline-checks --report <json>` ouvre seulement une fenêtre de test générée, attend son premier plan, puis utilise la capture GDI et le contrôleur du produit avec un **émetteur factice**. Aucun Store, service de jeu ni PostMessage directionnel. Quatre échelles, 40 lectures variables, puis 40 acquisitions en boucle avec le même budget de 16 ms ; interruption d’une attente en cours. Le premier lancement s’est arrêté faute de premier plan ; les essais avec la seule fenêtre de test activée ont réussi.

Dernier bilan natif : voir TEST_REPORT.md et `TestResults/qte-native-pipeline-final.json`. Le transport réel du clavier, le délai de présentation et le comportement interactif ne sont pas mesurés par cet outil. Le 19/20 historique de 1.0.37 reste historique ; aucun nouveau taux réel annoncé.

## Reproduction et suite autorisée

```powershell
$env:FISHAO_QTE_REPORT="$PWD/TestResults/qte-closed-loop-final.json"
$env:FISHAO_QTE_DECISION_REPORT="$PWD/TestResults/qte-decision-replay.json"
$env:FISHAO_QTE_REPLAY_REPORT="$PWD/TestResults/qte-region-replay-final.json"
./scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte|FullyQualifiedName~QteClosedLoop|FullyQualifiedName~QteTrials|FullyQualifiedName~QteDecisionReplay' -LogFileName qte-predictive-final.trx
python tools/analyze-qte-results.py TestResults/qte-closed-loop-final.json
./scripts/build.ps1
```

L’accord utilisateur est acquis : utiliser le diagnostic isolé `--qte-series` sur des lancers manuels, conserver tous les QTE détectés, les inconnus/interrompus et les latences. Une victoire exige une fiche de capture ; disparition seule ≠ réussite. Cibler aussi les zones étroites et analyser chaque échec avec des observations récentes. Effectuer l’installation locale après vérification et sauvegarde cohérente, sans redemander d’accord. Les lancers, ventes et équipements restent manuels.
