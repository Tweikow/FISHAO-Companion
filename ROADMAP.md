> État courant 1.0.81 : correctif préparé, validation Windows en attente. Voir la section 1.0.81 en fin de document.

# Feuille de route active

| Version | Objectif | État |
|---|---|---|
| 1.0.79 | Budget FC | Validation non communiquée |
| 1.0.80 | Jardin et simulation provisoire Farm | Préparé |
| 1.0.81 | Validation/calibration des probabilités Jardin | À faire |
| 1.0.82 | Scanner et diagnostics | Haute |
| 1.0.83 | Niveau et énergie | Haute |
| 1.0.84 | Tailles | Haute |
| 1.0.85 | Journal | Haute |
| 1.0.86 | Statistiques | Planifié |
| 1.0.87 | Profil et paramètres | Planifié |
| 1.0.88 | Options Farm | Planifié |
| 1.0.89 | Stabilisation | Planifié |

## Suivi 1.0.80 — Jardin (préparé, non validé)
Version 1.0.79 : correctif budget préparé, résultats de compilation et essais non communiqués. 1.0.78 : 23/24, scanner intermittent. 1.0.80 ajoute Jardin : gestion manuelle persistante par identifiant dans les paramètres SQLite (`garden-species-v1`), indépendante du stock ; catalogue Home Backyard uniquement, une entrée par espèce, ajout multiple et retrait. Présentation Farm commune, prix actuels et maximum observé, équipements et coûts. Le catalogue local contient 83 espèces et des probabilités Home Backyard publiées par catégorie. Simulation provisoire : seules les espèces ajoutées sont retenues, sans redistribution des probabilités absentes. Aucune preuve que ces probabilités décrivent un jardin personnalisé. Comparaison avec les autres zones et inclusion désactivable (`garden-include-v1`, défaut activé) ; classement en FB, dépenses FC distinctes. Les boosters et paramètres Farm sont partagés. Pas de migration ni modification du scanner, captures, Auto-QTE, ventes ou échecs. La validation des probabilités réelles reste prévue en 1.0.81. Tests .NET/WPF et jeu non exécutés ici.

## Historique (anciens numéros indicatifs)

# Feuille de route

| Version | Objectif | État |
|---|---|---|
| 1.0.77 | Scanner | 17/17 sur les essais, Guppy réapparu en 1.0.78 |
| 1.0.78 | Farm et boosts | Installée, 23/24 |
| 1.0.79 | Budget FC | Préparée, à valider |
| 1.0.80 | Scanner et diagnostics persistants, optimisation mesurée | Priorité haute |
| 1.0.81 | Niveau et énergie | Priorité haute |
| 1.0.82 | Lecture des tailles | Priorité haute |
| 1.0.83 | Journal des mouvements | Profils v1/v2, aucun revenu inventé |
| 1.0.84 | Statistiques | Planifiée |
| 1.0.85 | Profil et paramètres | Planifiée |
| 1.0.86 | Options Farm | Planifiée |
| 1.0.87 | Stabilisation, overlay, avertissements | Planifiée |

Numéros futurs indicatifs. Ne pas contourner les tests.

## Suivi 1.0.79 — 10 décembre 2026
1.0.78 installée et testée : 23/24 (économie 7/7, boosts 9/9, non-régression 7/8). Seul échec de la campagne : synchronisation, Guppy page 2/2 quantité 1 ; motif non affiché. BUG-014 réouvert ; Pacu non retesté. Niveau 74 visible mais saisi manuellement (BUG-004), taille Mad Barb absente (BUG-016), énergie potentiellement ancienne (BUG-018, à vérifier). Appâts imposés : Worms 10 361,83 FB nets / Grasshoppers 17 861,83 FB nets, 805,2 captures chacun, plan Grasshoppers 129 FC au total (BUG-017). Gains déclarés 10–15 FC/jour. Le classement automatique FB est validé sur les essais. Correction syntaxique locale du test FarmBoostPolicyTests (RadarWaitSeconds=4), nombre final de tests .NET non communiqué.
1.0.79 préparée : plafond FC visible et persistant via farm-budget-v1, défaut 15 FC si absent/illimité ; un plafond explicite existant est conservé. Gains quotidiens indicatifs modifiables (défaut 15 FC, farm-daily-fc-v1). Coût total du plan, alternatives et choix imposés bornés ; motif de dépassement si aucun plan admissible mais candidats hors plafond. Pas de conversion FB/FC, boosts supposés déjà disponibles et hors achats. Scanner, captures, Auto-QTE, chances et cannes inchangés. Compilation, tests .NET et jeu à valider.

## Historique antérieur
# Feuille de route

| Version | Objectif | État / critère de sortie |
|---|---|---|
| 1.0.75 | Suppression échecs | Installée, 17/18 essais |
| 1.0.76 | Récupération du scan | Installée, 10 réussis, 1 échec, 8 non testés |
| 1.0.77 | Lecture du panneau et navigation | Validée 17/17 en jeu : Guppy, navigation et scans complets |
| 1.0.78 | Politique économique Farm | Préparée : priorité FB avec exceptions justifiées, boosts Luck II/radar/montre, cannes inchangées ; compilation et jeu à valider |
| 1.0.79 | Journal des mouvements | Profils v1/v2, synchronisations et écarts, aucun revenu inventé |
| 1.0.80 | Optimisation scanner/mémoire | Mesurer OCR et temps avant/après, préserver les protections |
| 1.0.81 | Niveau joueur | HUD fenêtré/maximisé, persistance |
| 1.0.82 | Statistiques | Pas de taux automatique trompeur |
| 1.0.83 | Profil et paramètres | Simplification |
| 1.0.84 | Options Farm | Simplification |
| 1.0.85 | Stabilisation | Overlay, avertissements, tests et suivi |

Numéros futurs indicatifs. Ne pas contourner les tests.


## Suivi 1.0.78 — 10 décembre 2026
1.0.77 installée et validée en jeu : 17/17 (six navigation, six fiabilité, cinq non-régression). Guppy reconnu et dépassé, deux scans complets successifs, pagination, espèces/quantités, mémoire, validation et annulation correctes ; captures, fermeture, Auto-QTE, fluidité et suppression des ventes/échecs confirmées. Red Bellied Pacu non retesté. Nombre de tests .NET de 1.0.77 non communiqué. 1.0.78 préparée : appâts gratuits/FB prioritaires à catégorie/efficacité identiques ; alternative FC explicite si admissible ; cannes inchangées. Cases Luck II, radar bleu et Magic Watch, simulation déclarative et couverture réglable ; pas d’activation, achat ni renouvellement automatique. Compilation, tests .NET et validation en jeu de 1.0.78 restent à faire.


## Suivi 1.0.80 — correctif visuel Jardin (10 décembre 2026)
1.0.80 installée selon capture utilisateur ; sélection des espèces illisible (fond clair et texte blanc). Correctif préparé : fond sombre opaque, texte clair, survol, sélection et focus contrastés, style local au sélecteur. Aucun changement de logique, de données ou de probabilités. Compilation et vérification visuelle sous Windows à effectuer ; campagne 1.0.80 non communiquée.

## 1.0.81 — Farm / Jardin compact et retrait des Guides
- 1.0.80 affichage : 10/10 tests utilisateur réussis (fond, texte, survol, sélection simple/multiple, recherche, conservation de sélection, ajout, annulation, défilement).
- 1.0.81 préparée : résultats en tête, raretés sur une ligne, budget compact, options à deux colonnes et actions fixes, niveau discret dans Farm uniquement, tableaux resserrés et comparaison graphique indicative du Jardin.
- Guides retirés du menu, du code, du catalogue distribué et des tests dédiés ; données de pêche et documentation historique conservées.
- Probabilités Jardin toujours filtrées sans redistribution : modèle non calibré. Aucun nouveau coefficient.
- Compilation WPF, tests automatisés et rendu Windows non exécutés ici. Validation 1.0.79 complète non communiquée ; scanner Guppy, niveau/énergie et tailles restent ouverts.
