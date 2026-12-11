> État courant 1.0.81 : correctif préparé, validation Windows en attente. Voir la section 1.0.81 en fin de document.

## Suivi 1.0.80 — Jardin (préparé, non validé)
Version 1.0.79 : correctif budget préparé, résultats de compilation et essais non communiqués. 1.0.78 : 23/24, scanner intermittent. 1.0.80 ajoute Jardin : gestion manuelle persistante par identifiant dans les paramètres SQLite (`garden-species-v1`), indépendante du stock ; catalogue Home Backyard uniquement, une entrée par espèce, ajout multiple et retrait. Présentation Farm commune, prix actuels et maximum observé, équipements et coûts. Le catalogue local contient 83 espèces et des probabilités Home Backyard publiées par catégorie. Simulation provisoire : seules les espèces ajoutées sont retenues, sans redistribution des probabilités absentes. Aucune preuve que ces probabilités décrivent un jardin personnalisé. Comparaison avec les autres zones et inclusion désactivable (`garden-include-v1`, défaut activé) ; classement en FB, dépenses FC distinctes. Les boosters et paramètres Farm sont partagés. Pas de migration ni modification du scanner, captures, Auto-QTE, ventes ou échecs. La validation des probabilités réelles reste prévue en 1.0.81. Tests .NET/WPF et jeu non exécutés ici.

# Rapport de tests — état consolidé

| Version | Résultats communiqués | Limites |
|---|---|---|
| 1.0.65 | 10 captures réelles, compteur 4 → 14 ; 1/5 ventes retirées, 0/5 visibles dans historique | Comptage global, pas preuve individuelle de zéro doublon |
| 1.0.66 | 13/13 inventaire | Confirmations répétées |
| 1.0.67 | 10 puis 1 puis 1 confirmation après redémarrage | Betta Brownorum reste bloquant |
| 1.0.68 | 10/10 inventaire, Betta Brownorum reconnu | Échantillon du joueur |
| 1.0.69 | 14 réussis, 3 échecs, 2 non testés | Historique corrigé ; ventes successives/totales instables |
| 1.0.70 | 13 réussis, 6 échecs | Blocage Windows/souris signalé |
| 1.0.71 | 22 réussis, 2 échecs, 2 non testés | Suppression ventes 9/9, journal sync deux échecs |
| 1.0.72 | 10 réussis, 1 échec, 6 non testés | Fermeture échecs non fonctionnelle |
| 1.0.73 | 10 réussis, 3 échecs, 3 non testés | Fermeture B/C et échecs successifs échoués |
| 1.0.74 | 9 réussis, 3 échecs en jeu ; 2 754/2 754 automatisés | Fermeture B/C et cinq fermetures successives échouées ; cinq échecs enregistrés |
| 1.0.75 r2 | 17 réussis, 1 échec | Scan Red Bellied Pacu conditionnel ; utilisateur indique que le scan reprend après vente |
| 1.0.76 | 10 réussis, 1 échec, 8 non testés | Arrêt sur Guppy, page 1/2 ; récupération et validation finale non testées |
| 1.0.77 | 17/17 essais en jeu réussis | Red Bellied Pacu non retesté ; nombre de tests .NET non communiqué |
| 1.0.78 | Total .NET non communiqué | 23/24 en jeu |
| 1.0.79 | Non exécutés | 5 nouveaux cas de budget et alternatives ; à valider |

## Preuve de publication 1.0.74
Journal utilisateur `Texte collé(20261209-224457).txt` : compilation réussie, 4 avertissements xUnit2031 (JournalTests.cs), 2 754 tests en 18,4 s, Setup et ZIP versionnés et deux fichiers SHA256 générés. Le test C échouait avant l'ajustement à 0,6 %. Ne pas extrapoler ces résultats à 1.0.75.

## Recette 1.0.75 — utilisateur
Les six tests captures/Auto-QTE, les quatre tests suppression des échecs et sept tests de non-régression réussis. Synchronisation seule en échec : blocage Red Bellied Pacu observé précédemment, scan de nouveau fonctionnel après vente. Pas de journal de compilation 1.0.75 reçu.

## Recette 1.0.76 — partiellement exécutée, contrôles restants
- Suite automatisée complète et publication ; 12 nouveaux cas de test Core.
- Scanner l’inventaire actuel, vérifier espèces, variantes et quantités ; annuler puis valider.
- Tester Red Bellied Pacu lorsqu’il est disponible ; quantité illisible ou doublon : confirmation explicite, pas de fusion ni saut.
- Vérifier les entrées invalides, annulation en cours de confirmation, conservation du stock et mémoire après redémarrage.
- Vérifier captures réussies et absence de réactivation ventes/échecs.

## Recettes futures
Journal : capture, scan avec hausse/baisse, scan sans écart, annulation, redémarrage, ancien historique, profils v1/v2. Inventaire : Red Bellied Pacu, plusieurs pages, identité ambiguë, quantités, annulation, mémoire, délai avant/après et charge CPU. Niveau : fenêtre/maximisé, changement réel et persistance.


## Historique de préparation 1.0.77 — 10 décembre 2026
La 1.0.76 est installée : 10 réussites, 1 échec (scan complet), 8 non testés. Guppy, page 1/2, quantité 1 : « L’onglet Fish ou sa disposition n’est pas reconnu. Aucun changement effectué. » Les contrôles de sélection, de pagination, de quantité et de complétude restent obligatoires. La 1.0.77 prépare une relecture OCR ciblée du libellé Fish, une invalidation du cache après refus, une reprise du contrôle avant navigation et des messages distincts. La cause exacte en jeu n’est pas confirmée ; compilation, tests et validation restent à faire. Politique Farm inchangée, prévue en 1.0.78.

Recette 1.0.78 : comparer FB/FC par catégorie, accès/budget et appât imposé ; tester chaque boost seul et combiné, couverture partielle, durée sans mesure/avec mesure, aucun changement de chances par la montre, désactivation et non-régression inventaire/captures.


## Suivi 1.0.78 — 10 décembre 2026
1.0.77 installée et validée en jeu : 17/17 (six navigation, six fiabilité, cinq non-régression). Guppy reconnu et dépassé, deux scans complets successifs, pagination, espèces/quantités, mémoire, validation et annulation correctes ; captures, fermeture, Auto-QTE, fluidité et suppression des ventes/échecs confirmées. Red Bellied Pacu non retesté. Nombre de tests .NET de 1.0.77 non communiqué. 1.0.78 préparée : appâts gratuits/FB prioritaires à catégorie/efficacité identiques ; alternative FC explicite si admissible ; cannes inchangées. Cases Luck II, radar bleu et Magic Watch, simulation déclarative et couverture réglable ; pas d’activation, achat ni renouvellement automatique. Compilation, tests .NET et validation en jeu de 1.0.78 restent à faire.

## Suivi 1.0.79 — 10 décembre 2026
1.0.78 installée et testée : 23/24 (économie 7/7, boosts 9/9, non-régression 7/8). Seul échec de la campagne : synchronisation, Guppy page 2/2 quantité 1 ; motif non affiché. BUG-014 réouvert ; Pacu non retesté. Niveau 74 visible mais saisi manuellement (BUG-004), taille Mad Barb absente (BUG-016), énergie potentiellement ancienne (BUG-018, à vérifier). Appâts imposés : Worms 10 361,83 FB nets / Grasshoppers 17 861,83 FB nets, 805,2 captures chacun, plan Grasshoppers 129 FC au total (BUG-017). Gains déclarés 10–15 FC/jour. Le classement automatique FB est validé sur les essais. Correction syntaxique locale du test FarmBoostPolicyTests (RadarWaitSeconds=4), nombre final de tests .NET non communiqué.
1.0.79 préparée : plafond FC visible et persistant via farm-budget-v1, défaut 15 FC si absent/illimité ; un plafond explicite existant est conservé. Gains quotidiens indicatifs modifiables (défaut 15 FC, farm-daily-fc-v1). Coût total du plan, alternatives et choix imposés bornés ; motif de dépassement si aucun plan admissible mais candidats hors plafond. Pas de conversion FB/FC, boosts supposés déjà disponibles et hors achats. Scanner, captures, Auto-QTE, chances et cannes inchangés. Compilation, tests .NET et jeu à valider.


## Suivi 1.0.80 — correctif visuel Jardin (10 décembre 2026)
1.0.80 installée selon capture utilisateur ; sélection des espèces illisible (fond clair et texte blanc). Correctif préparé : fond sombre opaque, texte clair, survol, sélection et focus contrastés, style local au sélecteur. Aucun changement de logique, de données ou de probabilités. Compilation et vérification visuelle sous Windows à effectuer ; campagne 1.0.80 non communiquée.

## 1.0.81 — Farm / Jardin compact et retrait des Guides
- 1.0.80 affichage : 10/10 tests utilisateur réussis (fond, texte, survol, sélection simple/multiple, recherche, conservation de sélection, ajout, annulation, défilement).
- 1.0.81 préparée : résultats en tête, raretés sur une ligne, budget compact, options à deux colonnes et actions fixes, niveau discret dans Farm uniquement, tableaux resserrés et comparaison graphique indicative du Jardin.
- Guides retirés du menu, du code, du catalogue distribué et des tests dédiés ; données de pêche et documentation historique conservées.
- Probabilités Jardin toujours filtrées sans redistribution : modèle non calibré. Aucun nouveau coefficient.
- Compilation WPF, tests automatisés et rendu Windows non exécutés ici. Validation 1.0.79 complète non communiquée ; scanner Guppy, niveau/énergie et tailles restent ouverts.
