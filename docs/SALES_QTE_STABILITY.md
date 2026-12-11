> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Ventes et étude de stabilité QTE — 1.0.51, 04/12/2026

> Archive historique : depuis la 1.0.71 le module de vente est retiré. Les anciens parcours et tests de reconnaissance des ventes ne sont plus applicables. Voir [Journal du stock](STOCK_HISTORY.md).

## Portée et protection

Préparation locale uniquement, sans installation personnelle, selon la demande jointe. Aucun commit, push, publication, action Sell/Ok, lancer, modification du client ou correction rétroactive du stock. Aucun changement de schéma SQLite. La fermeture des prises, l’acquisition des prises, FishDex, Marché et Farm sont conservés. Une sauvegarde SQLite en ligne fraîche du profil personnel a été créée dans `.tools/sale-qte-151-baseline/companion.db` et vérifiée par `PRAGMA integrity_check = ok` avant modification. Sources initiales et EXE autonome précédent conservés dans le même répertoire privé.

## Ventes — audit du pipeline

Entrée : `ManualSaleClickObserver` observe le clic physique dans le jeu unique identifié. `ManualSaleInputGate` prélève au press dans le jeu déjà actif, ou au release du clic réactivant le jeu. Aucun clic généré. Perte de focus, géométrie/DPI, fenêtre ou époque : attente invalidée. Une file bornée de huit images conserve les gestes ; dépassement et geste de plus de deux secondes sont refusés.

Acquisition : `GameVisualCapture.CaptureResultRegion`, région centrale au maximum 1000 × 700 pixels multipliée par le DPI, décalage horizontal existant de 26 DIP. Ce n’est ni une capture permanente du bureau ni un nouveau service sur le chemin critique des prises. Une vente située hors de cette région peut rester manquée ; cette version ne prétend pas résoudre toutes les géométries.

OCR : moteur Windows partagé avec l’inventaire, en-US puis langue disponible ; RGB et masques or/brun et sombre, agrandissement borné par Windows OCR. Boutons orange/jaunes en composantes connexes, dimensions/rapport/densité contrôlés. Le titre du panneau reste obligatoire. Prix lu dans un recadrage propre au bouton, quantité finale dans le recadrage « Number to sell » au clic Ok. Le contexte `Count <chiffres> fish` ne fournit aucun chiffre. Groupements de milliers stricts et suppression des seules composantes isolées de curseur restent inchangés.

Identité : comparaison exacte des clés canoniques du référentiel ; casse, espaces et ponctuation neutralisés, aucune distance approximative, aucun choix selon le stock. Préfixe Shiny explicite, sinon variante normale du nom complet reconnu. Deux noms canoniques donnant la même clé sont refusés. Les portraits publics sont des illustrations, pas un classificateur de variantes. Aucun modèle de miniature n’est ajouté sans corpus annoté démontrant son bénéfice ; les images de vente sont désormais disponibles pour l’examen des seuls candidats non résolus.

Avant la vente : la ligne cliquée est mémorisée (espèce, variante, quantité proposée, prix unitaire et rectangle du bouton). Aucun retrait. Le candidat obtient son identifiant GUID au clic final sur Ok, avec la quantité effectivement lue ; deux minutes maximum avant Ok, douze secondes après. Le contexte n’est jamais repris au redémarrage. L’observation préparatoire repose sur les gestes et le suivi déjà existants, sans nouveau balayage permanent de toutes les lignes.

Après Ok : deux acquisitions fraîches positives consécutives du message exact et de sa variante, ou de la diminution exacte de la même ligne. Une image temporairement incertaine remet le compteur de preuves à zéro sans inventer une réussite. Une confirmation sans quantité préalable ne crée pas de vente. La disparition seule ne prouve pas une vente intégrale. Le prix personnel ou de marché ne remplace jamais une quantité ou une identité manquante.

Écriture : `Store.RecordObservedSale`, sauvegarde SQLite existante, transaction unique, stock Held exact de l’espèce/variante, contrôle du stock suffisant, montant vérifié et marqueur d’événement durable. Le GUID reste identique lors d’une correction explicite. Rejeu, concurrence, réouverture et correction n’autorisent pas une seconde déduction. Deux gestes distincts ont deux GUID. Capture/Attempts et anciennes ventes sont conservés. La notification acceptée utilise le Dispatcher et actualise l’inventaire inactif comme l’accueil.

## Causes établies et changements

1. **Confirmation mélangée au fond.** Le parseur initial concaténait toutes les lignes OCR triées seulement par Y. Sur l’image utilisateur, du texte de l’inventaire et de l’arrière-plan s’insère entre l’introduction et le nom pourtant correctement lu. Le nom devient invalide. Extraction désormais locale : introduction reconnue, lignes suivantes proches et alignées, arrêt au premier point d’exclamation, refus de plusieurs messages.
2. **Grammaire trop stricte.** Le parseur exigeait exactement `(s)!`. Prise en charge des espaces internes, du suffixe optionnel et du pluriel simple après essai du nom canonique complet. Un vrai nom terminé par s n’est pas amputé. Apostrophes et tirets utilisent la normalisation canonique existante. Les substitutions de lettres OCR ne sont pas forcées : un nom illisible reste incertain.
3. **Informations OCR jetées.** La passe dorée ne fournissait que le titre ; ses noms étaient écartés. Elle est maintenant réutilisée et exécutée à la demande si un bouton n’a aucune ligne associée. La passe sombre pouvait reconnaître une popup mais le résultat final était réécrit en liste/incertitude ; succès et quantité récupérés sont désormais conservés. Des lectures contradictoires pour un bouton restent refusées.
4. **Noms de lignes répartis sur plusieurs lignes.** Reconstruction bornée à trois lignes contiguës, centrées, terminées par une quantité stricte ; validation du nom complet dans le catalogue. Le calcul d’échelle utilise la hauteur d’une ligne, pas celle du bloc reconstruit. Le titre suivant reste une limite de ligne.
5. **Clic fermant la confirmation.** Un clic sur une popup de réussite annulait le candidat avant de traiter son image. Cette image fraîche est désormais une observation normale ; elle ne dispense pas de la deuxième preuve. Les autres gardes sont conservées.
6. **Revue peu informative.** Conservation du texte de confirmation et du nom extrait dans Settings, sans migration. Une erreur ultérieure de contexte ou de stock conserve ces informations. La revue affiche date, référence, quantité finale, variante, prix connu/inconnu et raison. L’utilisateur peut corriger espèce, variante et quantité, puis confirmer explicitement dans le même overlay. Changer d’identité/variante rend le prix inconnu. Même identifiant, même protection transactionnelle.

### Cas Longhorn Cowfish

Le rejeu Windows OCR de l’image entière fournie est reproductible : le précédent EXE 1.0.50 renvoie `Uncertain`, la nouvelle version `Success / 713 / Normal`, texte « You've successfully sold your Longhorn Cowfish(s)! ». Le nom était déjà correctement lu en RGB : ce cas n’était donc pas simplement un défaut du moteur OCR.

La capture affiche aussi « Ligne de vente non identifiée ». Ce statut provient de la sélection initiale au clic Sell, qui échoue en amont de la confirmation. La capture ne contient ni ce clic, ni la ligne avant vente, ni le champ final. Le profil personnel conserve des signalements, mais pas les pixels/OCR détaillés de ce geste. **La cause exacte de ce premier échec n’est pas démontrée** : région, segmentation du nom, association de bouton ou autre lecture restent possibles. Les corrections génériques de lignes/passes réduisent des causes reproductibles, sans prétendre prouver celle du geste historique. Aucun retrait rétroactif des cinq poissons sélectionnés dans l’overlay : cette sélection ne prouve pas la quantité réellement vendue.

### Images privées et ambiguïtés

Le candidat final est durable avant l’attente de réussite. En mémoire : image au clic Ok et dernière image de confirmation, attachées au même événement uniquement. Lorsqu’il devient non résolu, sauvegarde PNG privée dans `sale-review` du profil, puis références dans Settings. Plafond de 128 fichiers / 64 Mio, réservation conservatrice selon la taille brute, aucune éviction ni suppression. Fichier final publié après encodage via staging `.pending`. Archive indisponible/saturée : stock inchangé, revue textuelle conservée. Les images ne sont pas une preuve suffisante de vente et ne sont pas distribuées. La revue charge uniquement des chemins dans son répertoire privé, à taille d’affichage réduite.

Limites : une interruption brutale peut laisser seulement le candidat textuel ; les échecs avant toute identité/quantité fiable conservent le signalement existant et demandent une synchronisation, sans candidat arbitraire. Aucune liste de poissons « proches » non démontrée n’est proposée automatiquement.

## Corpus et mesure des ventes

Audit privé : 49 signalements personnels, 180 événements de diagnostic de l’ancien profil John et 64 du profil inventaire/focus, lus sans modification. Les anciens journaux documentent aussi erreurs de coordonnées, quantité, focus et moteur OCR déjà traitées en 1.0.35–44 ; ils ne constituent pas une vérité terrain complète. Les anciennes trois images temporaires de référence ne sont plus présentes. Leurs rapports OCR et validations historiques sont réutilisés ; aucun nouveau rejeu pixel de ces images n’est revendiqué.

`tools/build-sale-replay-corpus.py` produit un corpus privé à partir des rapports locaux, sans inclure leurs données dans le dépôt. Huit lectures RGB/header distinctes archivées : trois résultats attendus retrouvés par le parseur précédent, quatre par le nouveau, dont la confirmation Longhorn récupérée ; aucun ancien résultat correct perdu. Quatre cas restent non reconstruits à partir de cette seule passe (quantités nécessitant le recadrage ou lignes nécessitant les passes complémentaires). **Ce n’est ni le taux complet du pipeline OCR ni un taux de ventes réelles.** Résultats : `TestResults/sale151-corpus.results.json`.

Une seule nouvelle image réelle disponible ne permet pas de mesurer les ventes rares, Shiny, grandes quantités, ventes successives, masquage et toutes résolutions/DPI. Les nouveaux tests textuels/métier contrôlent les noms composés, suffixes, variantes, segmentation, collisions et ambiguïtés. Les tests existants couvrent quantité finale, stock insuffisant, transaction annulée à la deuxième écriture, doublons concurrents, reprise/correction et ventes distinctes. Zéro nouvelle vente réelle exécutée par cette intervention ; aucun taux réel avant/après, aucune absence universelle de double déduction ou de mauvaise reconnaissance annoncée.

## QTE — audit et décision

`LiveFishingQteMonitor` : cadence nominale 16 ms en suivi, 100 ms en recherche inactive, capture/analyse synchrones sans file. ROI stable, fenêtre unique active, deux lectures compatibles, âge maximal 100 ms. Garde indépendant toutes les 10 ms pour les relâchements, échéances de maintien bornées, Ctrl+Alt+F9 et désactivation intégrale conservés. Aucun appui nouveau depuis un timer.

Le contrôleur estime la dérive en distinguant ses propres commandes et l’âge d’acquisition, compare gauche/neutre/droite et vise le milieu vert. La zone neutre et la pénalité de changement sont petites : des améliorations subpixel entraînent relâchements/reprises. Autre cause distincte : `SynchronizeArrows` réémet les états A/D/gauche/droite à chaque image valide, y compris sans changement de décision. Cela resynchronise les relâchements physiques qui peuvent effacer l’état AIR ; supprimer ces messages sans gestion des interactions manuelles réintroduirait un défaut déjà corrigé en 1.0.38.

Référence 1.0.39 figée dans `QteReference139Controller` (tests seulement), source de production conservée. Prototype `QteStabilityCandidateController` : hystérésis d’un pixel, maintien de la direction seulement lorsque sa prévision reste dans 80 % du demi-vert. Même acquisition, âge, perturbations et gardes temporelles pour les deux branches. Sept scénarios, 200 graines, cadences 16/62 ms : 5 600 essais, dont comparaison finale 560 essais par branche/cadence. Pas de modèle de transport/rendu, de rareté ou d’interaction manuelle ; paramètres approximatifs, pas une mesure de réussite en jeu.

### Dernière cohorte, simulation uniquement

| Mesure | Référence 16 ms | Candidat 16 ms | Référence 62 ms | Candidat 62 ms |
|---|---:|---:|---:|---:|
| Victoires / 560 | 213 | 245 | 167 | 177 |
| Démarrages de correction | 14 026 | 9 540 | 7 809 | 6 677 |
| Messages clavier estimés | 924 813 | 970 921 | 211 472 | 220 922 |
| Down répétés, direction inchangée | 149 401 | 180 887 | 28 785 | 36 141 |
| Durée moyenne des maintiens, moyenne par essai (ms) | 211,48 | 357,86 | 256,38 | 362,05 |
| Inversions de direction | 4 896 | 5 904 | 2 792 | 3 305 |
| Plus longue excursion (ms) | 3 955 | 3 745 | 3 605 | 3 780 |

Messages estimés à partir des quatre états envoyés par synchronisation et des releases supplémentaires ; ce n’est pas un comptage de messages dans un client réel. Totaux influencés par les durées des essais (davantage de victoires peut prolonger le contrôle). Durée de maintien = intervalle continu avec renouvellement par lectures fraîches, pas dépassement de l’échéance sans image.

**Décision : candidat non déployé.** Moins de reprises et davantage de victoires simulées, mais plus d’inversions, de down redondants et de messages totaux. Le gain recherché sur le système d’entrée n’est pas démontré. Réduire uniquement la fréquence retire de l’information et les anciennes simulations montrent des régressions ; supprimer la resynchronisation sans gérer les gestes manuels est insuffisant. Les touches maintenues fonctionnent déjà ; aucune temporisation pseudo-humaine ou dissimulation ajoutée. Pas de nouvel essai réel ni de nouvelle commande de jeu. Les résultats complets/échecs restent dans `TestResults/qte151-stability.json`. CPU natif et transport clavier réels non mesurés dans cette étude ; aucun gain CPU en jeu annoncé.

## Vérifications et livraison

Voir la section 1.0.51 de TEST_REPORT.md pour les vérifications finales, leur nombre, les empreintes et le paquet. Les premiers contrôles réussis ne valent pas validation des modifications ultérieures : compilation, suite complète et contrôles WPF sont exécutés sur l’état final. NU1900 indique l’indisponibilité de l’audit NuGet, sans audit de sécurité réussi annoncé.

Fichiers applicatifs : Core/ManualSaleObservation ; Infrastructure/Store.ManualSales ; App/ManualSaleVisualReader, LiveManualSaleMonitor, ManualSaleEvidence, InventoryView et branchement OverlayWindow. Diagnostics App.ManualSaleChecks et OverlayWindow.ManualSaleChecks. Nouveaux tests SaleRecognitionTests, SaleHistoricalReplayTests et références/étude QTE ; outil de construction de corpus privé. Version Directory.Build.props, documentation et script de livraison mis à jour. Aucun fichier du contrôleur QTE de production ni du chemin de fermeture des prises modifié.

### Derniers résultats autonomes

EXE 1.0.51.0 : 30 contrôles WPF, huit essais numériques OCR et smoke persistance/sauvegarde/restauration réussis. Le banc de cinq démarrages par EXE donne 5/5 confirmations Longhorn reconnues contre 0/5 auparavant, sur la même image répétée ; médianes de processus complet 1 237,04 → 917,07 ms. Ces temps incluent le démarrage et ne mesurent pas la capture en jeu. Le recadrage de cette unique image redimensionné à 100/150/200 % est lu 3/3, sans valider tous les DPI natifs.

Base personnelle : integrity_check=ok, clés étrangères conformes, aucune ancienne ligne métier supprimée/modifiée. Activité concurrente de l’application conservée (nouvelles captures et deux réglages d’affichage modifiés), sans restauration. EXE personnel 1.0.50.0 de même empreinte que la référence initiale. Vérification détaillée et paquets : TEST_REPORT.md et TestResults/sale151-package-verification.json. Pas d’installation personnelle.
