> État courant 1.0.81 : correctif préparé, validation Windows en attente. Voir la section 1.0.81 en fin de document.

## Suivi 1.0.80 — Jardin (préparé, non validé)
Version 1.0.79 : correctif budget préparé, résultats de compilation et essais non communiqués. 1.0.78 : 23/24, scanner intermittent. 1.0.80 ajoute Jardin : gestion manuelle persistante par identifiant dans les paramètres SQLite (`garden-species-v1`), indépendante du stock ; catalogue Home Backyard uniquement, une entrée par espèce, ajout multiple et retrait. Présentation Farm commune, prix actuels et maximum observé, équipements et coûts. Le catalogue local contient 83 espèces et des probabilités Home Backyard publiées par catégorie. Simulation provisoire : seules les espèces ajoutées sont retenues, sans redistribution des probabilités absentes. Aucune preuve que ces probabilités décrivent un jardin personnalisé. Comparaison avec les autres zones et inclusion désactivable (`garden-include-v1`, défaut activé) ; classement en FB, dépenses FC distinctes. Les boosters et paramètres Farm sont partagés. Pas de migration ni modification du scanner, captures, Auto-QTE, ventes ou échecs. La validation des probabilités réelles reste prévue en 1.0.81. Tests .NET/WPF et jeu non exécutés ici.

> Mise à jour 1.0.78 (préparée) : voir [Farm et boosts](FARM_BOOSTS.md). Les descriptions antérieures du classement et de la vente sont historiques.

> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Marché, Inventaire et Farm — 1.0.44

> Archive historique : depuis la 1.0.71 le module de vente est retiré. Les anciens parcours et tests de reconnaissance des ventes ne sont plus applicables. Voir [Journal du stock](STOCK_HISTORY.md).

## Périmètre et état

Évolution locale demandée le 04/12/2026, initialement préparée **sans installation personnelle**, puis installée et relancée sur nouvelle demande après nouveaux contrôles et sauvegarde fraîche. La restriction explicite de cette demande prime sur l’autorisation permanente d’installation. Aucun commit, push ni publication distante. Les modifications 1.0.43 déjà présentes sont conservées. Rapport chiffré final et liens de preuves dans TEST_REPORT.md ; galerie locale dans outputs/Rapport-Marche-Inventaire-Farm-1.0.44.html.

## Marché

La ligne « Variation publiée… dernier écart observé… » disparaît de l’affichage. Les données restent disponibles dans MarketFinance. Le pourcentage placé sous le prix est uniquement PublishedChange, avec signe et couleur ; absence = tiret neutre, jamais zéro inventé. La date d’observation passe dans son infobulle.

Une carte à trois colonnes contient uniquement lieux, appâts et taille documentée du référentiel. Ces valeurs ne sont plus répétées dans les détails. Conditions, XP et record personnel restent dans « Conditions et détails ». Le graphique conserve périodes, jours absents, extrêmes et estimation du stock ; Normal/Shiny restent distincts. Aucune valeur de maquette utilisée comme donnée.

## Audit des ventes

Chaîne conservée : clic physique → ManualSaleInputGate / ManualSaleClickObserver → capture cliente centrale GameVisualCapture → ManualSaleVisualReader → JohnSaleVisual → ManualSaleTracker → callback du Dispatcher → Store.RecordObservedSale. Aucune commande Sell/Ok générée. Le panneau connu présente une vente d’une seule espèce par geste ; sa liste peut contenir plusieurs espèces. Aucune interface de vente groupée non observée n’a été inventée.

Le lecteur utilise les moteurs Windows partagés avec l’inventaire, mais les modifications OCR sont limitées au lecteur des ventes. Les titres/noms/quantités sont lus en coordonnées de l’image, les boutons orange/jaunes en composantes connexes. La quantité finale est relue dans la zone « Number to sell » au clic Ok. Le prix observé est unitaire ; le Market ne sert jamais de preuve d’identité ni de remplacement d’un prix de vente inconnu. Nom canonique exact et préfixe Shiny explicite ; aucune correspondance approximative fondée sur le stock.

### Causes établies dans le code et corrections

- Une seule image Uncertain après Ok annulait le suivi : les incertitudes temporaires réinitialisent maintenant le compteur des preuves mais gardent l’attente jusqu’à son échéance de douze secondes. Deux nouvelles acquisitions positives consécutives restent obligatoires. Autre contexte, mauvais message de réussite, changement de focus/géométrie ou disparition de ligne sans preuve ne valident rien.
- La liste de transition encore visible entre Sell et la quantité annulait la sélection : elle n’annule plus à elle seule une sélection avant la boîte de quantité ; l’échéance de deux minutes et les gardes de contexte restent applicables.
- La recherche de boutons d’une ligne pouvait déborder sous le titre suivant : ce titre borne désormais la ligne, même si son nom est inconnu. Une ligne reconnue reste indépendante d’une autre ligne ambiguë.
- Deux lectures contrastées concordantes sur identité/quantité pouvaient conserver arbitrairement le premier prix malgré un désaccord : ce montant devient inconnu. La vente peut conserver son identité/quantité sans inventer de revenu.
- Le titre est d’abord recherché sur la passe RGB ; la passe dorée complète n’est exécutée que si nécessaire. Sur les trois références disponibles, elle reste nécessaire : aucune réduction mesurée de ces passes n’est revendiquée sur ce corpus.
- Les groupements de trois chiffres séparés par un séparateur constant (virgule ou espace) sont acceptés, sans transformation I/l en 1, sans décimale ni interprétation de groupes incomplets.

Ces causes sont reproductibles par tests ; elles ne prouvent pas à elles seules la fréquence des problèmes réels du joueur. Les journaux historiques documentent aussi moteur en-US absent, chiffre 1 étroit, curseur et survol jaunes, déjà corrigés en 1.0.35–36 : ces corrections ne sont pas présentées comme nouvelles.

### Ambiguïtés et intégrité

Dès le traitement d’un Ok dont identité/variante/quantité ont été lus, le candidat UnresolvedManualSale est enregistré dans Settings avant l’attente des preuves de réussite. Une interruption du processus après cette sauvegarde le laisse disponible pour revue. « Ventes à vérifier » affiche heure, poisson, variante, quantité et raison. L’utilisateur peut confirmer une vente réelle ou écarter la détection, avec confirmation intégrée. Aucun enregistrement automatique au redémarrage. Les ventes confirmées utilisent le même identifiant : retrait idempotent, y compris si un autre examen de la ligne est effectué. Les marqueurs d’audit restent conservés.

Les erreurs plus précoces, sans identité ou quantité sûre, conservent le stock et un dernier signalement durable/journalisé ; le formulaire indique alors de synchroniser l’inventaire. Il ne propose pas une identité inventée. Les pixels restent temporaires : cette version n’ajoute pas d’archive permanente des images ambiguës. Les diagnostics privés existants restent optionnels. La résolution automatique de tous ces cas n’est pas démontrée.

Store conserve sauvegarde SQLite en ligne, transaction unique, sélection exacte des Held de la variante, contrôle du stock et marqueur d’événement. Une quantité supérieure au stock annule l’opération ; aucun retrait partiel ni stock négatif. Une erreur injectée à la deuxième écriture Sales vérifie le retour arrière du premier retrait. Deux ventes réellement distinctes ont deux identifiants. Annuler une vente ne supprime pas sa protection contre le rejeu. Aucun schéma ni migration ajouté ; aucun historique personnel corrigé rétroactivement.

## Inventaire

Ordre : sélection, portrait/nom, variante, quantité, prix actuel, minimum, moyenne, maximum, évolution, valeur du stock, accès Marché, taille et pourcentage publié secondaires. Les trois nouvelles colonnes sont numériques et triables ; elles suivent la période sélectionnée. Alignement à droite des chiffres et défilement horizontal plutôt qu’écrasement des champs. Sélection, suppression avec confirmation, annulation et navigation par FishId/Variant sont conservées.

PriceHistory reste le calcul commun. MarketFinance fournit la position `(prix actuel − min) / (max − min)`. Le prix utilise un dégradé continu rouge → or → vert entre minimum et maximum, sans seuil de catégorie arbitraire. Historique vide, unique ou constant : couleur neutre. Ce niveau historique reste distinct du signe de la variation. L’infobulle du prix explique cette différence.

L’infobulle Évolution contient nom/variante, période, prix, sparkline, trois statistiques, écart et pourcentage de période, tendance, nombre de jours et actualisation. Elle est construite au survol des seules cellules concernées. Les autres cellules ont une aide spécifique : période/extrême, quantité/valeur ou accès direct Marché. WPF gère le placement natif du ToolTip. Les jours manquants ne sont pas interpolés.

## Farm

Le choix persistant de raretés 1–5 est indépendant pour chaque étoile. « Toutes » choisit les cinq ; « Réinitialiser » revient au défaut historique 1–3. Une sélection vide donne une explication, pas une recommandation. Le changement agit sur FarmPlanner.Rank et son classement, sans réseau. Les mécanismes existants recalculent aussi lors des changements de prix, niveau, appât, ligne, budget, lancers et contraintes horaires.

Le référentiel passe de 303 espèces 1–3 à 615 espèces, avec 1 547 probabilités publiées. 303 pages provenaient du cache public existant ; les 312 pages manquantes ont été collectées séquentiellement avec délai de 1,5 s. Les 68 espèces exigeant un déblocage individuel documenté sont exclues par prudence. Les conditions publiques et catégories d’appâts sont réutilisées. Les scripts tools/collect-farm-probabilities.ps1 et tools/build-farm-probabilities.py documentent les entrées de reconstruction ; le second utilise aussi les métadonnées publiques privées restaurables `.tools/wiki-public-data.json` et le manifeste de zones/sous-zones déjà présent dans le snapshot. Le cache HTML n’est pas livré.

Pour une combinaison zone/appât/canne, les probabilités restent celles de toutes les espèces disponibles dans le pool. Les cibles sont les raretés choisies dont la taille maximale est couverte par la moyenne canne/ligne ; aucun poids n’est renormalisé. Les espèces non ciblées compatibles restent dans OtherFish. Les espèces trop grandes ne sont pas valorisées, sans supposer qu’elles deviennent capturables.

Pour N lancers et un taux de réussite supposé s :

- Captures ciblées attendues = N × s × somme des probabilités ciblées.
- Revenu ciblé = N × s × somme(probabilité × prix ciblé).
- Net ciblé = revenu ciblé − coûts FB de tous les N lancers.
- Autres captures/revenus calculés séparément ; net potentiel = net ciblé + revenu des autres captures compatibles.
- Coût FB par cible = coûts FB / captures ciblées attendues ; FC toujours séparés.

Le classement principal maximise le net des cibles ; alternatives compactes conservées. Un appât plus coûteux peut donner davantage de cibles et moins de net : ces objectifs ne sont pas confondus. La colonne contribution affiche le revenu brut estimé par lancer après le taux de réussite configuré ; elle est triable comme prix, rareté et probabilité. Les très faibles probabilités gardent trois décimales de pourcentage afin de ne pas afficher artificiellement 0,0 %.

Appâts/cannes : achats de lots complets selon durabilité ; canne illimitée achetée une seule fois. Stock de matériel existant non déduit, comme dans le moteur antérieur. Énergie achetée et accès payants selon budget ; aucun FC converti en FB. Aucun prix de ligne inventé. La réussite vaut 100 % par défaut, hypothèse modifiable et affichée, pas taux observé. Prix ciblé manquant : stratégie non chiffrable, non considérée comme nulle. Prix d’autres captures manquant : net ciblé possible, net potentiel incomplet. Les configurations non rentables restent visibles.

## Validation et limites

Les tests distinguent logique pure, OCR Windows sur images, simulation de séquence, transactions isolées, rendu WPF et réalité du jeu. Aucun essai de nouvelle vente réelle n’a été effectué pendant cette intervention. Le petit corpus de trois images est déjà correctement lu avant : il ne peut pas démontrer une hausse de reconnaissance réelle ni un taux de ventes manquées. Shiny, ambiguïtés et interruptions sont couverts par scénarios contrôlés, pas par un nouveau corpus réel annoté.

Les vues sont effectivement rendues et inspectées. Les mesures de performances et leurs régressions éventuelles sont conservées dans le bilan, sans transformer un temps de diagnostic en garantie de fluidité. Quatre thèmes ; DPI natif 96, exports 144/192 hors écran : pas de validation physique universelle sur tous les moniteurs.

L’identité Inno Setup de test est déjà enregistrée. Elle n’est pas supprimée ni réutilisée de force ; le nouveau cycle d’installation/mise à niveau/désinstallation n’est donc pas annoncé comme validé. Le paquet autonome est contrôlé séparément. NU1900 : index d’audit NuGet inaccessible ; aucun audit de sécurité réussi annoncé.

Auto-QTE, capture du dernier poisson et client du jeu inchangés. Les contrôles utilisent des profils neufs dans .tools, services de jeu désactivés ; seules les copies en lecture seule du profil personnel servent aux vérifications d’intégrité.

## Mise à jour personnelle — nouvelle demande du 04/12/2026

La nouvelle instruction « Fait t’es test et met à jour » autorise l’installation après tests. Suite complète à nouveau réussie : 2 515 tests. Les contrôles autonomes et le cycle Inno Setup sont validés ; pour préserver l’identité de test préexistante, un exemplaire de test strictement isolé utilise un nouveau GUID et est ensuite désinstallé. Aucune modification du code produit ni suppression d’une identité existante.

Sauvegarde fraîche cohérente après fermeture normale : 14 tables SQLite, 73 réglages, 880 fichiers privés et copie de l’ancienne 1.0.43 vérifiés. Installation de la 1.0.44.0, EXE identique au paquet SHA-256 ; avant relance, toutes les tables et tous les réglages sont identiques. Après relance, fenêtre visible/répondante ; aucune ancienne ligne métier modifiée ou supprimée, Auto-QTE=true et réglages/calibrations préservés. Seuls de nouveaux événements et l’observation habituelle du niveau évoluent. Aucun taux de réussite des ventes réelles déduit de ces contrôles. Les anciens fichiers temporaires du corpus à trois images ont disparu : ce rejeu n’est pas annoncé comme répété ; ses preuves historiques restent conservées.

Preuves actuelles : TestResults/mif144-updated-delivery.json et section finale TEST_REPORT.md. Les anciennes mentions de préparation seule et de garde bloquant le test décrivent l’étape initiale.


## Farm — priorité aux Fishbucks, 1.0.50 (04/12/2026)

Quand un appât ou une canne possède un prix positif en Fishbucks et en Fishcoins, FarmPlanner.Payments retient maintenant uniquement le paiement Fishbucks. Autoriser les FC ne permet plus d’effacer artificiellement les coûts FB dans le classement. Les achats exclusivement en FC et les accès payants conservent leurs autorisations et budgets existants. Pas de conversion FB/FC ni de changement des probabilités, raretés ou préférences.

Ancienne cause : les modes de paiement entraient tous deux dans le classement par Net (revenu − coûts FB), tandis que les FC n’intervenaient qu’en budget et en départage. Le paiement FC gagnait ainsi dès qu’il économisait des billets. Exemple contrôlé : 100 lancers avec Worms à 150 FB ou 1 FC par lot de 20 utilisent désormais 750 FB d’appâts, au lieu de 5 FC ; avec la canne à 99 FB et 1 000 FB de revenu théorique, le net affiché est 151 FB. Il reste une estimation, sans achat automatique.

L’option existante conserve sa valeur ; son infobulle précise la priorité FB et le maintien des achats/accès FC autorisés. Tests couvrant les deux états de l’option, les cannes, le budget d’appât FC exclusif et le classement réel Dough/Worms. Aucun changement de données, schéma, captures ou Auto-QTE. Livraison préparée sans installation personnelle dans la continuité de la demande précédente.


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
