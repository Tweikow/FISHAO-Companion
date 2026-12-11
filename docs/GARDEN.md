> État courant 1.0.81 : correctif préparé, validation Windows en attente. Voir la section 1.0.81 en fin de document.

# Jardin

## Suivi 1.0.80 — Jardin (préparé, non validé)
Version 1.0.79 : correctif budget préparé, résultats de compilation et essais non communiqués. 1.0.78 : 23/24, scanner intermittent. 1.0.80 ajoute Jardin : gestion manuelle persistante par identifiant dans les paramètres SQLite (`garden-species-v1`), indépendante du stock ; catalogue Home Backyard uniquement, une entrée par espèce, ajout multiple et retrait. Présentation Farm commune, prix actuels et maximum observé, équipements et coûts. Le catalogue local contient 83 espèces et des probabilités Home Backyard publiées par catégorie. Simulation provisoire : seules les espèces ajoutées sont retenues, sans redistribution des probabilités absentes. Aucune preuve que ces probabilités décrivent un jardin personnalisé. Comparaison avec les autres zones et inclusion désactivable (`garden-include-v1`, défaut activé) ; classement en FB, dépenses FC distinctes. Les boosters et paramètres Farm sont partagés. Pas de migration ni modification du scanner, captures, Auto-QTE, ventes ou échecs. La validation des probabilités réelles reste prévue en 1.0.81. Tests .NET/WPF et jeu non exécutés ici.

Les prix et maxima proviennent des relevés normaux du marché. Les espèces non compatibles avec le plan restent visibles et leurs chances ne sont pas affirmées. Une sélection vide ne produit aucun plan Jardin. Les probabilités de référence ne sont pas des mesures du jardin réel. Ne pas redistribuer arbitrairement les probabilités.


## Suivi 1.0.80 — correctif visuel Jardin (10 décembre 2026)
1.0.80 installée selon capture utilisateur ; sélection des espèces illisible (fond clair et texte blanc). Correctif préparé : fond sombre opaque, texte clair, survol, sélection et focus contrastés, style local au sélecteur. Aucun changement de logique, de données ou de probabilités. Compilation et vérification visuelle sous Windows à effectuer ; campagne 1.0.80 non communiquée.

## 1.0.81 — Farm / Jardin compact et retrait des Guides
- 1.0.80 affichage : 10/10 tests utilisateur réussis (fond, texte, survol, sélection simple/multiple, recherche, conservation de sélection, ajout, annulation, défilement).
- 1.0.81 préparée : résultats en tête, raretés sur une ligne, budget compact, options à deux colonnes et actions fixes, niveau discret dans Farm uniquement, tableaux resserrés et comparaison graphique indicative du Jardin.
- Guides retirés du menu, du code, du catalogue distribué et des tests dédiés ; données de pêche et documentation historique conservées.
- Probabilités Jardin toujours filtrées sans redistribution : modèle non calibré. Aucun nouveau coefficient.
- Compilation WPF, tests automatisés et rendu Windows non exécutés ici. Validation 1.0.79 complète non communiquée ; scanner Guppy, niveau/énergie et tailles restent ouverts.
