> État courant 1.0.81 : correctif préparé, validation Windows en attente. Voir la section 1.0.81 en fin de document.

## Suivi 1.0.80 — Jardin (préparé, non validé)
Version 1.0.79 : correctif budget préparé, résultats de compilation et essais non communiqués. 1.0.78 : 23/24, scanner intermittent. 1.0.80 ajoute Jardin : gestion manuelle persistante par identifiant dans les paramètres SQLite (`garden-species-v1`), indépendante du stock ; catalogue Home Backyard uniquement, une entrée par espèce, ajout multiple et retrait. Présentation Farm commune, prix actuels et maximum observé, équipements et coûts. Le catalogue local contient 83 espèces et des probabilités Home Backyard publiées par catégorie. Simulation provisoire : seules les espèces ajoutées sont retenues, sans redistribution des probabilités absentes. Aucune preuve que ces probabilités décrivent un jardin personnalisé. Comparaison avec les autres zones et inclusion désactivable (`garden-include-v1`, défaut activé) ; classement en FB, dépenses FC distinctes. Les boosters et paramètres Farm sont partagés. Pas de migration ni modification du scanner, captures, Auto-QTE, ventes ou échecs. La validation des probabilités réelles reste prévue en 1.0.81. Tests .NET/WPF et jeu non exécutés ici.

# Guide utilisateur — état actuel

La version confirmée est 1.0.74. Après application et validation de 1.0.75 r2, les poissons échappés seront ignorés automatiquement et devront être fermés par le joueur ; la capture réussie et sa fermeture restent disponibles. Les anciennes données et la saisie manuelle d'échecs sont conservées. Aucun taux automatique global fiable après suppression.

- Pêche : jeu au premier plan, reconnaissance des captures, ajout au stock et fermeture selon les réglages. Auto-QTE conservé.
- Inventaire : ouvrir Fish dans le jeu, synchroniser, vérifier espèces/variantes/quantités puis valider. Annuler si erreur ou scan incomplet. Les confirmations sûres sont mémorisées. Red Bellied Pacu peut interrompre le scan (bug ouvert).
- Ventes : vendre librement chez John, puis synchroniser. Aucun nouveau revenu détecté ou déclaré dans le Companion. Les conseils de prix et anciennes ventes restent consultables.
- Journal : anciens mouvements consultables selon profil ; historique sync à corriger.
- Farm : choix raretés, lancers, ligne, autorisation FC et trois cases de simulation boosts (1.0.78 préparée). À efficacité équivalente, les appâts gratuits/FB sont prioritaires ; le radar requiert une mesure pour chiffrer ses effets, la montre agit sur l’attente seulement. Voir docs/FARM_BOOSTS.md. Estimation et non garantie. Corriger le niveau manuellement si HUD non reconnu.
- Sauvegardes : conserver la base SQLite et les sauvegardes ; ne pas effacer de données pour résoudre une anomalie.

## Références actives
- [État actuel](PROJECT_STATUS.md), [Décisions](DECISIONS.md), [Bugs](BUG_TRACKER.md), [Feuille de route](ROADMAP.md), [Tests](TEST_REPORT.md).
- Historique antérieur conservé sous `docs/history/suivi-avant-consolidation/` ; ne pas appliquer ses consignes anciennes comme état courant.


## Historique de préparation — 1.0.76

Le scan conserve le contrôle de toutes les pages et la validation finale. Si la sélection est confirmée mais la quantité ou l’identité est incertaine, ou si le lot est déjà lu, la confirmation permet de choisir l’espèce, la variante et la quantité. Un doublon reste interdit ; annuler conserve le stock. `InventoryScanRecovery` valide la saisie et le lot ; `InventoryGameSync` conserve le parcours et `FishNameConfirmation` affiche la récupération. Aucun changement Farm dans ce correctif.


## Historique de préparation 1.0.77 — 10 décembre 2026
La 1.0.76 est installée : 10 réussites, 1 échec (scan complet), 8 non testés. Guppy, page 1/2, quantité 1 : « L’onglet Fish ou sa disposition n’est pas reconnu. Aucun changement effectué. » Les contrôles de sélection, de pagination, de quantité et de complétude restent obligatoires. La 1.0.77 prépare une relecture OCR ciblée du libellé Fish, une invalidation du cache après refus, une reprise du contrôle avant navigation et des messages distincts. La cause exacte en jeu n’est pas confirmée ; compilation, tests et validation restent à faire. Politique Farm inchangée, prévue en 1.0.78.


## Suivi 1.0.78 — 10 décembre 2026
1.0.77 installée et validée en jeu : 17/17 (six navigation, six fiabilité, cinq non-régression). Guppy reconnu et dépassé, deux scans complets successifs, pagination, espèces/quantités, mémoire, validation et annulation correctes ; captures, fermeture, Auto-QTE, fluidité et suppression des ventes/échecs confirmées. Red Bellied Pacu non retesté. Nombre de tests .NET de 1.0.77 non communiqué. 1.0.78 préparée : appâts gratuits/FB prioritaires à catégorie/efficacité identiques ; alternative FC explicite si admissible ; cannes inchangées. Cases Luck II, radar bleu et Magic Watch, simulation déclarative et couverture réglable ; pas d’activation, achat ni renouvellement automatique. Compilation, tests .NET et validation en jeu de 1.0.78 restent à faire.

Dans Farm, saisir le budget FC et les gains quotidiens, puis cliquer Appliquer le budget. Les raccourcis appliquent le budget choisi. Les options avancées ne contiennent plus de second plafond. Un budget de zéro exclut toute dépense FC, même si la case est cochée. Les boosts déjà disponibles ne sont pas facturés.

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
