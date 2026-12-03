# Overlay principal

Toutes les vues partagent désormais le même cadre : inventaire, outils et paramètres sont intégrés. Navigation interne « Retour » / « Pêche », pas de seconde fenêtre produit. L'élargissement nécessaire aux tableaux est temporaire. Les formulaires et confirmations sont aussi internes ; la fermeture d'un formulaire avec Retour l'annule. Les paramètres de taille choisis dans Personnaliser restent applicables au retour à la pêche.

L'application s'ouvre directement dans un panneau Windows indépendant, sans bordure, maintenu au premier plan par défaut. Le haut affiche le dernier poisson **détecté automatiquement** dans le panneau de capture du jeu, sa variante, sa taille reconnue et sa valeur au dernier prix observé. Le prix est daté et provient du wiki. Aucune session à démarrer. Le jeu et son panneau doivent être au premier plan et lisibles ; l'observation se met sinon en veille. La saisie manuelle demeure un secours.

La carte Inventaire affiche le nombre de poissons conservés dans le registre local et leur valeur totale aux derniers prix connus. Un symbole ≥ et le nombre de prix inconnus signalent un total partiel. Ce registre n'est pas une lecture de l'inventaire du client : déclarer chaque vente/sortie dans « Gérer mes poissons ».

## Personnaliser

- ⚙ : transparence de 35 à 100 %, trois tailles prédéfinies, historique et captures du jour activables séparément, premier plan activable.
- Déplacer par glissement de l'en-tête ; redimensionner avec le coin inférieur droit. Double-clic sur l'en-tête : taille Confort.
- Position, dimensions et préférences sont conservées. Le mode traversant est toujours désactivé au démarrage pour faciliter la récupération.
- « Outils avancés et sauvegardes » ouvre les outils dans le même cadre.

## Récupération

- **Ctrl + Alt + F8** : afficher/masquer le panneau.
- **Épingle à côté des paramètres** : activer/désactiver le mode traversant. Elle reste cliquable lorsque le reste du panneau est traversant.
- Un clic gauche ou droit sur l'icône FISHAO Companion de notification réaffiche le panneau et désactive le mode traversant.
- Le mode traversant est refusé si son épingle de récupération ne peut pas être créée. Le raccourci traversant F9 est supprimé.

Les combinaisons sont fixes dans cette version. Le plein écran exclusif et le multi-écran/DPI variés ne sont pas validés. Il n'y a pas d'injection, de capture automatique du jeu ni d'association à son processus.

## Autorisation

Le 30 novembre 2026, l'utilisateur a explicitement rapporté l'accord des responsables pour son projet d'overlay indépendant. L'activation repose sur ce témoignage utilisateur ; aucune nouvelle autorisation publique n'est attribuée au règlement. L'OCR sur fichiers reste séparé de la reconnaissance automatique en direct, qui nécessite des images représentatives et une calibration validée.

## Overlay limité à l’écran de droite — 30/11/2026
L’overlay choisit le moniteur actif le plus à droite (coordonnées physiques Windows) et utilise sa zone de travail, pas le bureau virtuel ni le seul écran principal. `OverlayDisplay` énumère les moniteurs ; conversion en unités WPF selon le DPI courant. `WindowGeometry.FitOverlay` limite taille/position au rectangle choisi. Ouverture d’inventaire/outils/formulaires, retour pêche, préférences, déplacement et redimensionnement appliquent cette contrainte. Le hook WM_WINDOWPOSCHANGING borne aussi le rectangle physique avant le déplacement/redimensionnement ; réévaluation lors des changements d’écrans/DPI. Le retour à la pêche restaure la géométrie compacte dans ce même écran.

Validation : 130 tests automatisés passent, dont séparation des écrans, anciennes coordonnées à gauche, coordonnées négatives, zone étroite, décalage vertical/barre des tâches et conversion à 125 %. 24 scénarios UI exécutés sur la configuration réelle passent, avec contrôle du rectangle natif entièrement inclus dans le moniteur droit à chaque vue. Zone droite relevée : 0,0,3440,1392 pixels. Résultat : TestResults/right-display-ui.json. Les données de poissons ne sont pas modifiées par ce correctif.

## Déplacement entre écrans — 1.0.5, remplace la limitation précédente
L'overlay peut être glissé entre tous les écrans. Le marché, l'inventaire et les formulaires s'agrandissent vers la droite à partir du bord gauche ; s'il manque de la place, ils sont contenus dans l'écran courant. Pendant le glissement, le passage par la séparation est permis ; après le dépôt, la fenêtre reste dans le moniteur choisi. Un déplacement effectué en vue Marché est conservé lors du retour au format compact. Les paragraphes historiques concernant le verrouillage de l'écran droit décrivent les anciennes versions.

## Paramètres épurés — 1.0.20

Deux cartes comme Farm, empilées lorsque la largeur disponible descend sous 720 DIP : Apparence et Pendant la pêche. Aucun bloc joueur. Option de fermeture automatique du résultat après enregistrement, activée par défaut. Tailles prédéfinies appliquées à l’accueil ; navigation Retour et Accueil commune.

## 1.0.24 — Zone, bannière et apparence (02/12/2026)

- Accueil : carte Zone au-dessus d’Aujourd’hui, mêmes compteurs (captures, valeur aux prix connus lors des prises, espèces). Remise à zéro indépendante par ↺, date UTC conservée ; historique, stock et Aujourd’hui préservés. Une prise ancienne traitée tardivement reste hors de la nouvelle Zone.
- Apparence : panneau ou bannière horizontale déplaçable et redimensionnable, retour depuis les pages dans la même disposition ; géométries séparées. La bannière montre dernier poisson, taille/variante, quantité possédée, prix/variation, Zone, Aujourd’hui et total inventaire, avec accès Inventaire et Farm.
- Échelle globale 60–150 % incluant textes et commandes, portrait 50–160 %, quatre thèmes sombres (Océan, Nuit, Forêt, Ardoise). Réglages privés conservés. Les pages restent dans le moniteur courant.
- Une seule poignée native dans le coin extérieur ; poignée interne non fonctionnelle retirée. Survol animé des boutons, fondu de navigation et transitions de largeur/hauteur de 180 ms ; glissement manuel libre.
- Fermeture : délai ajustable 0,1–5 s (défaut 0,3 s), appliqué à l’horloge de fermeture indépendante de l’OCR. Désactivée par défaut pour un profil nouveau ; choix existants conservés. La calibration est inchangée.

Composants : OverlayWindow.Appearance.cs, OverlayWindow.AppearanceChecks.cs, OverlayStatistics.cs ; adaptation de WindowGeometry avec minima spécifiques à la bannière. Validation : 2 214 tests métier et 100 contrôles UI réussis (TestResults/tests.trx, appearance-ui.json), inspection des captures panneau/bannière/thèmes ; ne pas assimiler les échelles calculées à une validation sur tous les matériels/DPI.

## 1.0.25 — Bannière compacte et géométries séparées (02/12/2026)

Boutons Inventaire/Marché/Farm placés sur la ligne de titre au-dessus des informations. Marges verticales réduites, contenu aligné en haut. La bannière n’a plus de minimum de confort imposé (borne déclarée 1 unité WPF, avec les contraintes natives de Windows) ; son contenu réduit proportionnellement sous 700 × 118 pour rester dans le cadre.

La géométrie de bannière est enregistrée avant chaque départ et après déplacement/redimensionnement natif ; dimensions de pages mémorisées séparément par Inventaire/Marché/Farm. Ouverture initiale des pages en taille normale 1000 × 900 adaptée à l’écran, même depuis une petite bannière. Retour bannière sans animation de dimensions : restauration exacte, anciennes animations annulées avant toute sauvegarde. Fermer depuis une page ne remplace plus la géométrie compacte. La migration corrige une fois les bannières hautes héritées de la version 1.0.24, sans changer leur largeur.

Validation : 121 contrôles UI réussis sur le paquet autonome, avec allers-retours animés, navigation rapide, dimensions des trois pages, fermeture depuis une page, petites tailles et reconstruction de la fenêtre sur le profil conservé. Preuve : TestResults/banner-fix-package-ui.json. Les valeurs cibles sont conservées explicitement pendant les animations, car les messages natifs de taille peuvent remplacer les valeurs de base WPF. Aucun changement de captures, d’inventaire ou de prix.

## 1.0.26 — Présentation adaptative et mode personnalisé (02/12/2026)

- Nouvel accueil compact : poisson et identité, prix/variation, min/moy/max, Zone, Aujourd’hui et outils. Sur une zone 1920 × 1040 à 100 %, défaut d’environ 346 × 385 DIP ; plus grand écran plafonné à 380 × 430. Bannière de 42 % de la largeur (plafond 960), hauteur 94. Paramètres et pages métier : environ 46 % × 68 % de la zone disponible, plafonds 1100 × 800, sans hériter de l’échelle de l’accueil. Les dimensions restent libres puis mémorisées.
- Mode Personnalisé : 36 blocs/champs disponibles, déplacement et redimensionnement par poignées, visibilité, superpositions, ordre des calques, coordonnées/dimensions en %, police, gras, couleur, fond/opacité, alignement, échelle de texte. Positions et tailles proportionnelles au contenu ; texte réduit pour tenir dans le bloc. Possibilité de récupérer un bloc hors cadre depuis Blocs. Titre et commandes système restent accessibles dans l’en-tête.
- Paramètres de grande page identiques quel que soit le mode choisi. Profils de géométrie privés séparés par zone de travail logique et mode, tailles métier par profil/page ; adaptation après transfert de moniteur, changement DPI/résolution. Les anciennes dimensions sont préservées sous leurs anciennes clés ; la nouvelle présentation commence avec des défauts adaptés.
- Vue globale dans ShellViewport : cadre mesuré au rapport exact de la fenêtre, ajustement uniforme sans couper les textes. Bannière entière et contenu réduits pour tenir ; total inventaire immédiatement à gauche de l’épingle, doublon supprimé. Toutes les vues restent dans le même overlay.

Composants : OverlayPresentation.cs (défauts et modèles), OverlayDashboard.cs (éditeur), OverlayWindow.Custom.cs (liaisons et profils), OverlayWindow.ResponsiveChecks.cs (contrôles UI). Les assertions géométriques de l’ancien RunPreviousUiSmoke sont conservées comme référence historique, remplacées par RunUiSmoke pour cette présentation. Validation métier : 2 226 tests réussis. Validation finale : 109 contrôles UI du paquet réussis, avec formulaire de style, poignées, retour et redémarrage, grande page des paramètres et presets relatifs. Les calculs de résolutions/DPI ne valent pas une validation physique de tous les moniteurs possibles.

Les presets Petit / Confort / Grand appliquent respectivement 80 % / 100 % / 125 % du défaut du mode sur le moniteur courant ; ils enregistrent uniquement l’accueil et ne redimensionnent pas la page des paramètres. Le double-clic de l’en-tête et la réinitialisation reviennent au défaut adaptatif.

## 1.0.27 — Contenu ajusté aux cadres et bannière lisible (02/12/2026)

En mode Personnalisé, les Viewbox utilisent désormais StretchDirection.Both : texte et image grandissent ou diminuent avec le cadre, en conservant leurs proportions. Panneau compact : réglage DownOnly conservé. Les blocs Corriger/Outils (groupés ou individuels) et Indication du prix (« Données insuffisantes ») sont retirés des dispositions et du menu ; une ancienne disposition perd uniquement ces entrées, sans changer les coordonnées/styles des autres blocs. Les outils avancés restent accessibles depuis les paramètres. Les nouveaux défauts utilisent l’espace libéré pour les compteurs ; les dispositions personnelles existantes ne sont pas déplacées.

Bannière : nom 20, détails/compteurs 13 et valeur 26 en unités de conception ; espace du statut secondaire récupéré, marges verticales réduites, hauteur logique minimale ajustée pour éviter la réduction globale précédente. Dimensions de fenêtre choisies et total d’inventaire devant l’épingle conservés. Une bannière volontairement très petite reste réduite proportionnellement.

Validation : 2 227 tests métier et 115 contrôles UI sur le paquet autonome réussis. Agrandissement du texte/portrait quand leur cadre double, proportions naturelles du portrait, retrait des anciens blocs, conservation des styles/coordonnées, migration de préférences anciennes et lignes de bannière intégralement dans le cadre. Inspection visuelle de la bannière réduite réalisée. Preuves : TestResults/widget-fit-package-ui.json et tests.trx.

## 1.0.28 — Navigation sur une ligne, commandes non réduites (02/12/2026)

L’en-tête est indépendant du redimensionnement du contenu : boutons 26 DIP, libellés 12 DIP, navigation entre la marque et le total inventaire. Les onglets partagent désormais la ligne du titre, dans les trois modes et les pages ; l’ancienne ligne n’occupe plus de place. Si les quatre libellés ne tiennent pas, un menu compact donne les mêmes accès, avec texte de taille normale. La marque se compacte avant les commandes ; la valeur reste devant l’épingle quand la largeur le permet.

ShellViewport devient un conteneur Grid sans mise à l’échelle globale. Seul le contenu redimensionnable adapte ses blocs ; l’échelle d’accueil ne réduit plus les commandes du cadre. Le statut secondaire est masqué à l’accueil. Organiser est retiré de l’accueil ; l’entrée d’édition est dans Paramètres → Apparence. Terminer reste dans la barre d’outils uniquement pendant l’édition. Aucune coordonnée ni style des blocs personnels n’est réécrit.

Composant : OverlayWindow.Header.cs. Validation : 130 contrôles UI du paquet autonome réussis, avec fenêtre 720 × 86, taille rendue des boutons, ordre des éléments d’en-tête, disposition horizontale, menu des quatre pages, édition depuis les paramètres et conservation au redémarrage. 2 227 tests métier réussis. Preuves : TestResults/header-package-ui.json et tests.trx.

## 1.0.29 — Transparence des fonds uniquement (02/12/2026)

Le réglage « Opacité des fonds » conserve la même valeur et la même clé privée overlay-opacity. Window.Opacity reste à 1 ; seules les brosses Background des surfaces sont clonées avec l’opacité choisie. Textes, images, boutons, cases, listes déroulantes et poignées ne sont pas atténués. Les états visuels normaux (survol, appui, désactivation) restent propres aux commandes.

Aucune ressource partagée n’est rendue transparente : les brosses originales sont conservées par références faibles, afin d’éviter la multiplication de l’opacité lors des changements de thème, modèles de contrôle ou lignes recyclées. Les fonds des blocs personnalisés conservent leur propre alpha, multiplié par l’opacité générale des fonds. Une mise à jour regroupée après chargement, défilement ou sélection couvre les surfaces créées ensuite.

Composant : OverlayWindow.BackgroundOpacity.cs. Validation : 151 contrôles UI sur le paquet autonome et 2 227 tests métier réussis. Niveaux 35/70/100 %, aller-retour, thème, alpha du fond rendu (environ 35 %), bouton rendu opaque (alpha au moins 250/255), nouvelles pages et lignes recyclées vérifiés. Preuves : TestResults/background-opacity-package-ui.json et tests.trx. Aucun changement de données de pêche ni de disposition.


## Accueil 1.0.31
Le nombre de journées de prix observées est réservé au Marché et aux fiches de marché. Il est retiré de Min./Moy./Max. et des blocs personnalisables de l’accueil ; les autres dimensions/styles sont conservés. Le pourcentage de variation est agrandi : 15 au lieu de 11 dans le bloc Prix (panneau/personnalisé), 16 au lieu de 13 en bannière, 20 au lieu de 18 pour le champ indépendant. Les couleurs et valeurs du marché restent inchangées.


## Presets de l’éditeur — 1.0.32
Dans Paramètres → Organiser les blocs, le menu « Presets » permet d’enregistrer la disposition sous un nom, puis de la charger, remplacer ou supprimer. Plusieurs dispositions indépendantes peuvent être conservées (par exemple « Mon panneau » et « Ma bannière »). Deux modèles de départ sont disponibles : Panneau et Bannière. Ils restent dans le mode Personnalisé et sont entièrement modifiables.

Chaque preset contient la taille de l’overlay en DIP, les positions/dimensions/visibilités des blocs, couleurs, fonds, polices, alignements, couches et échelles de texte, ainsi que l’échelle de l’accueil et la taille du portrait. L’opacité globale et le thème restent les préférences communes. Le chargement conserve le moniteur et la position courante, adapte seulement la taille à sa zone de travail, et conserve l’éditeur ouvert. La disposition précédente est sauvegardée avant tout chargement ; « Revenir à la disposition précédente » permet de la retrouver, y compris après redémarrage. Les modifications suivantes n’écrasent pas un preset enregistré : réenregistrer/remplacer explicitement pour le mettre à jour. Remplacement et suppression demandent confirmation dans l’overlay.

Stockage privé : overlay-custom-presets-v1 et overlay-custom-preset-previous-v1 dans Settings ; aucune modification des captures, prix ou inventaire. La disposition courante et les géométries existantes sont conservées lors de la mise à niveau. Les menus Blocs/Presets et leurs sous-menus utilisent les couleurs sombres du thème, textes clairs et survol lisible ; liste déroulante si trop longue. La barre d’édition revient à la ligne sur une petite largeur.


## Présentation colorée — 1.0.33
L’accueil retrouve un historique présenté en trois colonnes : Minimum rose/rouge, Moyenne claire, Maximum vert. Les valeurs gardent leurs bindings et se mettent à jour sans recréer la disposition. Les gains sont dorés, le nombre d’espèces cyan et les libellés secondaires atténués. Les cartes Prix/Historique/Zone/Aujourd’hui ont des coins arrondis et un contour discret lorsque leur fond est activé. Les fonds restent réglables et seuls les fonds sont affectés par l’opacité. Positions, tailles, couleurs personnalisées et presets enregistrés sont conservés ; aucune modification des calculs ni du stock. Les journées observées restent uniquement dans le Marché.


## Navigation compacte — 1.0.34
Le menu de l’en-tête contient uniquement Accueil, Inventaire, Marché et Farm. Il utilise les mêmes fonds sombres, coins arrondis et survols que les menus de l’overlay ; la page actuelle est indiquée par un accent de thème et une coche. Le total d’inventaire et les commandes de fenêtre restent dans l’en-tête. Aucun changement de disposition, preset ou calcul.


### Changement d’écran — 1.0.34
Le déplacement vers un autre moniteur conserve la présentation active : mode, blocs, positions normalisées, styles et taille logique. Une ancienne géométrie enregistrée pour l’écran d’arrivée ne remplace plus cette présentation. Si la fenêtre ne tient pas dans la zone de travail, sa taille est réduite proportionnellement et sa position ramenée dans l’écran. La taille obtenue est conservée ; les presets permettent de retrouver une autre taille explicitement. Les géométries enregistrées restent utilisées au démarrage ou lors d’un choix de mode. Un déplacement pendant qu’Inventaire/Marché/Farm est ouvert transporte aussi la géométrie d’accueil, pour la retrouver au retour.
