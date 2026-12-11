> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Ventes manuelles chez John — évolution locale du 03/12/2026

L’application observe les actions du joueur dans « JOHN’S BIDS FOR TODAY! ». Elle ne clique jamais sur Sell ou Ok. Le prix affiché est unitaire : l’utilisateur l’a explicitement confirmé le 03/12/2026. Les trois images fournies servent de références visuelles, sans établir le comportement d’une vente réelle après modification.

## Parcours et preuves

1. Un observateur natif écoute le clic gauche physique dans la seule fenêtre FISHAO au premier plan, sans consommer ni rejouer l’entrée. Il conserve en mémoire les pixels du jeu immédiatement avant son traitement, pas une ancienne valeur OCR.
2. Windows OCR (en-US prioritaire, repli sur le moteur disponible du profil Windows) repère le titre du panneau, les noms exacts du catalogue et les quantités entre parenthèses. Les composantes orange des boutons identifient la ligne cliquée ; des lectures contrastées et des zones numériques locales lisent prix et quantité. Aucun nom approché ni remplacement de chiffre. Nom canonique sans préfixe = Normal ; préfixe explicite Shiny = Shiny. Une ligne non identifiable reste inchangée.
3. Le clic manuel sur Ok est associé au champ « Number to sell » dans **l’image de ce clic**. La valeur initiale est le stock proposé par le jeu, mais la quantité finale peut différer. Une valeur illisible, nulle ou supérieure au stock de la ligne est refusée.
4. Deux acquisitions distinctes doivent montrer le message « You've successfully sold your …(s)! » avec la même espèce/variante, ou la même ligne avec une diminution égale à la quantité finale. La disparition d’une ligne seule ne prouve pas une vente complète ; le clic seul ne prouve jamais la réussite.
5. L’écriture retire exactement cette quantité de la variante concernée et actualise l’accueil, l’inventaire et les statistiques visibles. Revenu = quantité × prix unitaire lu. Un prix illisible laisse le montant explicitement inconnu ; aucune valeur wiki n’est substituée.

## Conservation des données

`Store.RecordObservedSale` crée d’abord une sauvegarde SQLite en ligne. Dans une seule transaction, il sélectionne les poissons Held de l’espèce/variante, du plus ancien au plus récent, passe Held à false, crée les Sales et inscrit l’identifiant d’observation durable dans Settings. Les mêmes primitives d’écriture sont partagées avec les ventes existantes. Stock insuffisant, erreur ou dépassement du montant : aucune modification partielle, aucun stock négatif ni compensation par une autre espèce. Catches et Attempts restent conservés.

`Sale.RevenueKnown` distingue un montant inconnu du zéro encaissé ; les anciens JSON gardent RevenueKnown=true par défaut. `Sale.ObservationId` lie les sorties d’un lot. Les statistiques calculent les revenus connus et affichent leur caractère partiel en présence de montants inconnus. Les prix de marché et valeurs aux captures ne sont pas modifiés.

Les identifiants déjà enregistrés restent refusés après réouverture et même après correction. La vente en attente reste uniquement en mémoire : un redémarrage ne la rejoue jamais. Une vente interrompue peut donc nécessiter une synchronisation manuelle du stock.

Dans Inventaire, **Corriger la dernière vente détectée** demande confirmation dans le même overlay, restaure les mêmes identifiants et annule les écritures Sales du lot. Les marqueurs d’observation et de correction sont conservés. Une resynchronisation du stock depuis la vente interdit cette correction pour éviter des doublons ; utiliser alors la synchronisation d’inventaire existante. Cette action ne rembourse ni ne modifie le jeu.

## Arrêts et limites

- Toute perte de premier plan, clic hors jeu, changement de fenêtre/géométrie/DPI, débordement de la file ou lecture ambiguë abandonne l’attente. Aucun ancien succès n’est validé au retour.
- Deux minutes au maximum pour préparer la vente, puis douze secondes pour observer son succès. Pas de validation à partir d’une image conservée avant le clic Ok.
- Une fermeture rapide de la confirmation, une animation illisible, des boutons partiellement masqués ou un nom/variant mal lu peuvent faire manquer une vente. Le stock reste alors conservé ; vérifier ou synchroniser l’inventaire.
- La région d’acquisition centrale et les gardes de premier plan réutilisent GameVisualCapture. Anglais uniquement ; aucune fiabilité universelle annoncée pour toutes les résolutions, interfaces, langues ou variantes Shiny. Les trois références sont des images recadrées de tailles différentes ; leur séquence simulée ne valide pas les coordonnées du client natif ni les timings physiques.
- Les pixels des ventes restent en mémoire, dans une file bornée ; aucune capture privée ajoutée aux sources ou à la livraison. L’observation des clics et du focus ne conserve aucune frappe clavier ni donnée d’autres applications.

## Validation proportionnée

`scripts/build.ps1` compile la solution. `scripts/test.ps1 -Filter 'FullyQualifiedName~ManualSaleTests|FullyQualifiedName~StoreTests|FullyQualifiedName~InventorySyncTests'` couvre les composants affectés ; la suite globale reste disponible si un risque transversal le justifie.

Le diagnostic App `--manual-sale-checks --report <json> --ui --reference-sequence --images <image1> <image2> <image3>` lit les références et simule la séquence sans entrée envoyée au jeu. Il crée exclusivement un profil privé neuf sous .tools/john-sale-ui-*, vérifie les vues Inventaire/accueil/statistiques et les confirmations de correction. Sans --ui, il ne crée pas de fenêtre overlay. Les rapports et rendus restent sous TestResults, exclus de Git. Voir TEST_REPORT.md pour les vérifications réellement exécutées.


## Essais natifs du 03/12/2026

Les essais initiaux ont révélé un moteur en-US absent du poste (fr-FR disponible), un rectangle OCR trop strict pour le 1 et des boutons plus jaunes au survol. Corrections dans les sources : moteur partagé avec InventoryVisualReader, contexte numérique entier strict Count <chiffres> fish, masque orange/jaune et marge de contour proportionnelle. Aucun chiffre n’est fourni par les libellés de contexte ; aucune substitution OCR approximative. 84 tests ciblés réussis après correction. Voir fin de TEST_REPORT.md pour la reprise réelle encore en cours ; aucun enregistrement réel réussi n’est annoncé à ce stade.

L’option privée manual-sale-diagnostics est désactivée par défaut. Activée sur la copie de test uniquement, elle consigne dans SyncLogs les clics reçus (indicateur d’injection et premier plan, sans frappe clavier), états structurés et mots OCR des images au clic. --manual-sale-checks --live-frame réalise une lecture native passive du jeu au premier plan, sans aucune entrée ; rapports privés sous TestResults.


## Validation 1.0.35

Après correction du moteur Windows, du 1, du survol et du curseur de saisie isolé : 2 317 tests métier, 17 contrôles UI ciblés, huit essais Windows OCR et les trois références passent. Une vente manuelle réelle Blue Striped Grunt ×1 à 6 FB a été reconnue, confirmée par deux acquisitions natives et enregistrée une seule fois sur la copie de test. Comparaison des données : un seul Held modifié, identifiants/captures/tentatives/ventes antérieures conservés. Version incrémentée après ces contrôles ; résultats de paquet/installation distincts dans TEST_REPORT.md.

SaleNumericInk retire seulement les traits isolés très fins et hauts du curseur dans le masque numérique du champ de quantité ; aucun chiffre ni signe n’est fourni ou remplacé. Le contexte complet Count <chiffres> fish reste strict. Les confirmations fermées trop vite ou les lectures incertaines conservent toujours le stock.


Livraison 1.0.35 installée et relancée le 03/12/2026 après test de l’installateur isolé. Données et paramètres personnels préservés ; aucune vente historique reconstituée. Synchroniser l’inventaire personnel pour les poissons vendus pendant les essais sur la copie privée. L’index d’audit NuGet était inaccessible (NU1900) ; cela n’a pas empêché compilation, tests fonctionnels ni installation et ne constitue pas un audit de sécurité réussi.


## Premier clic depuis l’inventaire — 1.0.36

Quand le jeu est déjà actif, l’image est lue à l’appui physique. Si l’appui sert d’abord à réactiver le jeu depuis l’overlay, seules ses coordonnées et sa géométrie sont retenues ; une image fraîche est prise au relâchement, uniquement si le jeu a effectivement récupéré le premier plan. Le relâchement ne double jamais une lecture déjà faite à l’appui. Déplacement du geste, autre fenêtre, changement de dimensions/DPI, entrée injectée ou perte de focus intermédiaire annulent cette possibilité. Aucune entrée n’est envoyée par le Companion.

La page Inventaire peut rester ouverte : après vente validée, elle est actualisée même lorsque le jeu est au premier plan. Essai réel ciblé Sardinella ×1 à 4 FB réussi sur copie privée, sans réactiver l’overlay pour voir le stock passer de 10 à 9. Les confirmations et quantités incertaines conservent les mêmes protections que la version précédente.


Correctif 1.0.36 livré et installé le 03/12/2026 après 61 tests ciblés, 20 contrôles UI du paquet, un essai réel depuis l’inventaire ouvert et validation de l’installateur isolé. Données personnelles actuelles et paramètres préservés, aucune restauration d’un ancien stock de test.

## Évolution 1.0.44 — 04/12/2026
Les règles historiques ci-dessus sont complétées par [le nouvel audit](MARKET_INVENTORY_FARM.md) : attente bornée lors d’une image temporairement incertaine, liste de transition avant la quantité, limite au titre suivant pour chaque ligne, prix contradictoire inconnu et chiffres groupés stricts. La revue durable des seuls candidats à identité/quantité lues ne rejoue jamais automatiquement une vente : elle exige une confirmation dans l’Inventaire. Les erreurs plus précoces restent signalées et invitent à synchroniser. Pas de nouvelle archive d’images ni preuve de gain de taux réel. Deux preuves de réussite, focus/géométrie et transaction idempotente restent obligatoires pour une déduction automatique.
