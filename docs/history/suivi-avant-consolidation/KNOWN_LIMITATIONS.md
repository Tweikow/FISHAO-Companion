> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Limites connues — version initiale


**État 1.0.71 :** détection et déclaration des ventes supprimées. Les prix et conseils restent informatifs ; synchroniser le stock après une vente dans le jeu. Les anciennes transactions sont conservées. Les instructions et rapports antérieurs relatifs à la surveillance des ventes sont uniquement historiques. Voir [Journal du stock](docs/STOCK_HISTORY.md).

## Acquisition 1.0.41 — 04/12/2026

Le filtre de qualité n'est pas une preuve OCR de chaque champ. La variante précoce perd une taille au rejeu et reste désactivée. Dix-sept prises admises sont enregistrées, une taille inconnue dans le bloc à confirmation ; pas de dénominateur indépendant de tous les poissons pêchés ni de preuve de zéro perte sur des milliers de prises. La mesure par opacité estime le quasi-retour au fond, pas la disparition complète ou le prochain lancer. Le client prévoit délai 250 ms puis fondu 250 ms ; les objectifs de visibilité totale sous 250 ms et de réduction 50–67 % ne sont pas démontrés. Fréquences élevées, DPI/espèces/charge et sessions prolongées restent à valider. Voir docs/CAPTURE_READINESS.md.

## État 1.0.35 — 03/12/2026

Après correction du moteur OCR disponible, du chiffre 1, du curseur de saisie et des boutons au survol, une vente manuelle réelle Blue Striped Grunt ×1 à 6 FB a été reconnue et enregistrée une seule fois sur le profil de test. 2 317 tests métier, 17 contrôles UI ciblés, huit essais numériques Windows OCR et trois références passent. Les sections antérieures ou notes « reprise en cours » ci-dessous sont historiques.

La validation native porte sur le poste actuel, le client anglais et un cas représentatif ; elle ne garantit pas chaque espèce, Shiny, langue ou DPI. Les lectures ambiguës et confirmations trop brèves conservent le stock. Les ventes faites pendant les anciens essais ratés n’ont pas été appliquées rétroactivement au profil personnel ; utiliser la synchronisation d’inventaire pour remettre son stock à jour.

## Ventes manuelles observées — 03/12/2026

Évolution locale décrite dans [MANUAL_SALES](docs/STOCK_HISTORY.md). Essais sur les trois images de référence et profil isolé ; aucune validation d’une vente réelle avec ce code. Anglais, noms exacts et boutons visibles requis ; autres langues/DPI et variantes Shiny natives non validés. Confirmation fermée trop vite, transition illisible ou perte de premier plan : vente éventuellement manquée, stock conservé. Aucune attente rejouée au redémarrage. Correction du dernier lot seulement, refusée après resynchronisation du stock. Aucun changement de la version installée.

Mise à jour de l'interface : tous les écrans produit et confirmations sont intégrés à la fenêtre overlay. Les fenêtres natives de choix de fichiers et les erreurs de démarrage avant création du panneau restent système. L'interface unifiée a été vérifiée sur ce PC (20 scénarios WPF, contrôle visuel inventaire/retour) ; DPI variés et autres configurations d'écran restent à valider.

Cette livraison ne couvre pas tout le cahier des charges de 44 sections.

- Catalogue complété : 615 espèces détaillées et 615 espèces avec prix normal/Shiny. Les horaires, saisons et conditions spéciales restent incomplets.
- Historique réel initial : une seule journée. Aucune recommandation robuste avant accumulation d'observations.
- Fuseau serveur et heure de renouvellement non vérifiés. Journées groupées par observation UTC, non par date économique certaine.
- Conditions horaires, saisons et règles spéciales des fiches non collectées : disponibilité inconnue, pas de faux statut « disponible ».
- Optimisation descriptive zone/appât, sans modèle probabiliste officiel ni segmentation équipement/boosters/saison ; XP inconnue conservée comme inconnue. Pas d'optimisation avancée de missions/collections.
- Profil, budgets et notes disponibles ; suivi structuré complet des missions, collections, événements, reproduction, arbres et activités non implémenté.
- Calendrier hebdomadaire du marché seulement, pas de calendrier saisonnier exhaustif.
- Inventaire individuel et sorties disponibles ; correction complète/annulation des captures et fusion des exports personnels non implémentées. Une sauvegarde SQLite permet une restauration complète.
- Overlay principal : transparence, dimensions et visibilité des cartes configurables. Ordre des cartes non réorganisable, thème unique ; modes spécialisés poisson ciblé/optimisation non livrés.
- Alertes de seuil locales seulement, sans notification système ni surveillance après fermeture ; suppression/édition des règles non livrée.
- OCR automatique calibré sur le panneau anglais réel : Bluegill 15 cm validé, anti-doublon vérifié sur quatre lectures. Les langues, Shiny et configurations d'affichage supplémentaires restent à valider. Panneau lisible et jeu au premier plan nécessaires ; une image vérifiée ou deux lectures pour une correspondance approximative. Pas de promesse de détection si le panneau est fermé trop vite, tronqué ou masqué.
- Overlay sans bordure, premier plan, mode traversant, icône de récupération et raccourcis fixes Ctrl+Alt+F8/F9 implémentés. Le dernier poisson et l'inventaire sont désormais alimentés automatiquement par les captures observées. Les poissons antérieurs au lancement et les ventes ne sont pas récupérés par lecture d'inventaire complète.
- Pas d'illustrations de poissons redistribuées : droits non établis.
- Tests multi-écran, DPI variés, plein écran, persistance sur longue durée et performances en parallèle d'une session prolongée non effectués.
- Les comparaisons et graphiques portent uniquement sur les observations réellement importées/saisies. La marge estimée est partielle si des prix manquent.

Les boutons indisponibles dans l'interface sont désactivés avec explication. Les fonctions avancées absentes ne sont pas présentées comme opérationnelles.

Synchronisation Fish : lecture d’une fiche et du compteur validée sur ce client ; parcours complet par bouton, client réellement multipage, variantes Shiny et DPI/langues différents non validés. Lecture ambiguë/vide : stock conservé. Les tailles individuelles ne figurent pas dans les fiches agrégées du jeu et restent inconnues après import. Le total est calculé sur les derniers prix wiki, pas un prix de vente garanti.

Marché : une seule journée de prix réels actuellement disponible. Les min/max indiquent des extrêmes observés, pas des records historiques exhaustifs du serveur. Aucun taux de capture chiffré n’a été trouvé dans le wiki public ; les multiplicateurs de rareté ne sont pas convertis en pourcentages. Horaires, saisons et XP absents du catalogue local restent signalés comme inconnus ; lien vers chaque fiche officielle. Les mises à jour du site peuvent être momentanément refusées (403) : conservation des relevés.

Farm 1.0.17 : classement limité aux 1–3 étoiles Dough et aux lieux explicitement documentés. Les probabilités arrondies, horaires, saisons et cannes sont un instantané public au 01/12/2026. Aucune mesure de cadence, d’échecs ou de coûts. Pas de déduction du niveau ni de l’équipement possédé : filtre et prérequis affichés. Une canne conseillée est une heuristique de confort avec un fil adapté, pas une obligation du jeu. L’actualisation à 01 h nécessite l’application ouverte ; sinon rattrapage au lancement, sous réserve d’accès à la source.

1.0.18 : lecture de l’étoile calibrée sur le client anglais fourni, limitée au jeu au premier plan et à un HUD visible. Trois observations ne constituent pas une garantie OCR universelle. Farm reste limité aux 1–3 étoiles, aux chances et accès documentés ; coûts de matériel neuf par lots, pas de déduction du stock déjà possédé, pas de calcul mesuré de cadence/échecs/énergie. FC non convertis en FB. Tournois et déblocages spécifiques non confirmés exclus. Le bouton de récupération utilise un petit HWND possédé uniquement pour rester cliquable malgré WS_EX_TRANSPARENT ; toutes les pages restent dans l’overlay.


## Farm 1.0.30
Le classement est une projection nette sur les poissons 1–3 étoiles, aux probabilités publiques arrondies. Taux de réussite déclaré, aucune performance par minute promise. Stock de matériel existant non déduit (lots neufs). Les poissons de taille maximale au-dessus de la moyenne canne/ligne ne sont pas valorisés : choix prudent, pas impossibilité du jeu. Déblocages individuels de poissons non confirmés exclus. Nombre de voyages et énergie disponibles déclarés, pas observés. Pass Palm actif déclaré par date ; accès spéciaux confirmés dans Options. Bonus de chance/puissance, variation de temps et stock de matériel restant non modélisés. Les tarifs d’accès/énergie sont ceux vérifiés le 02/12/2026 et ne sont pas resynchronisés automatiquement.


### Essai natif du 03/12/2026
Les essais initiaux réels n’ont pas retiré de stock : échecs de moteur OCR anglais indisponible, validation du rectangle du 1, masque du bouton éclairci. Ces défauts sont corrigés dans les sources, avec 84 tests ciblés réussis ; la validation d’un enregistrement réel après correction reste en attente. Le client observé reste anglais, moteur Windows en-US prioritaire avec repli du profil fr-FR désormais partagé avec l’inventaire. Les ventes réalisées pendant les essais ne sont pas automatiquement rattrapées dans le profil personnel installé ; resynchroniser son stock par la fonction existante.


## Calendrier et Auto-QTE — évolution locale 03/12/2026

Version 1.0.39 installée le 04/12 : [mesures et limites du nouveau pilotage](docs/QTE_RELIABILITY.md). Les simulations ne prouvent pas les victoires en jeu. Le modèle nominal d’impulsion/dérive et le masque vert restent approximatifs ; le cas étroit de stress échoue encore et une régression existe à cadence lente. La cadence précise et les délais de capture sont vérifiés dans une fenêtre synthétique, avec émetteur factice ; consommation du clavier et retard de présentation du client non mesurés. Objectif « tous les QTE » non validé. L’accord des tests est acquis ; aucun QTE observé pendant les 351,7 s de diagnostic réel autorisé, donc aucun nouveau taux réel mesuré.

Repères calibrés sur les images et le client anglais fournis ; aucune fiabilité universelle annoncée. Le détecteur de QTE refuse les images ambiguës, périmées, jauges incomplètes ou panels multiples ; domaine de largeur de jauge 110–599 pixels. Une capture cliente supérieure à 6000×4000 est refusée pour borner les ressources. Aucun service QTE actif sur les profils de test. Transport WM_KEYDOWN/UP adressé au jeu : fonctionnement réel sous AIR à vérifier avec accord. Aucune pêche automatique de test effectuée. Les panneaux inconnus de l’ancienne file sont conservés sans confirmation ; calendriers prouvés déplacés vers rejected-panels sans destruction.


### Actualisation après essai réel du 03/12/2026
Transport directionnel AIR validé sur une phase réelle autorisée, avec capture réussie et tous les relâchements observés. Zone verte mesurée et corrections adaptatives, maintien de touche confirmé jusqu’à 563 ms. Les limites antérieures « transport encore à valider » sont levées pour ce client/cas uniquement ; aucun test réel identifié sur poisson rare/gros à zone très étroite.


### Entrées manuelles — correctif 1.0.38
Un key-up physique pouvait effacer le maintien dans AIR alors que le contrôleur le croyait actif. Resynchronisation des quatre directions locales à chaque lecture valide ; les autres entrées ne sont pas bloquées. Boutons appuyés/survolés acceptés. Tests de continuité simulés et relecture d’images réussis ; aucun nouveau taux de victoire réel annoncé pour ce correctif. Les actions qui ferment/masquent le QTE et l’arrêt volontaire restent naturellement hors phase pilotable.


## Capture rapide 1.0.40
Voir docs/CAPTURE_PERFORMANCE.md. Les tests de conservation à 50–500 ms commencent après acquisition ; aucune garantie universelle de détection d’une fiche visible 50 ms. Trois absences arment la prochaine génération ; un intervalle jamais observé ne peut être reconstruit. File finie sans éviction, message en saturation ; une fermeture manuelle malgré refus ou une panne disque persistante suivie d’un arrêt forcé peut perdre une image non sauvegardée. GPU et session de plusieurs heures non mesurés. Les percentiles de quelques prises ne sont pas des garanties de queue.


La cohorte précise donne un envoi Échap vers 20 ms mais une première absence visuelle vers 323 ms. Le client local prévoit 250 ms d’attente et 250 ms de fondu. L’objectif de baisse de 50–67 % de la visibilité n’est pas prouvé. Les 14 lots admis conservés ne prouvent pas qu’aucune popup n’a échappé à la détection.
