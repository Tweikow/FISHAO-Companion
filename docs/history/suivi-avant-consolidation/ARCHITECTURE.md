> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Architecture réellement implémentée


**État 1.0.71 :** détection et déclaration des ventes supprimées. Les prix et conseils restent informatifs ; synchroniser le stock après une vente dans le jeu. Les anciennes transactions sont conservées. Les instructions et rapports antérieurs relatifs à la surveillance des ventes sont uniquement historiques. Voir [Journal du stock](docs/STOCK_HISTORY.md).

Interface unifiée : `OverlayWindow.Navigation.cs` héberge les vues dans le même ContentControl et maintient une pile de retour. `ToolsView` et `InventoryView` sont des UserControl, sans fenêtre native propre. `OverlayDialog` préserve le contrat synchrone des formulaires via une DispatcherFrame, mais affiche leur contenu dans l'overlay ; les confirmations imbriquées utilisent le même hôte. Les objets auxiliaires sont fermés/libérés après utilisation. Une seule fenêtre produit est affichée. Transparence et premier plan sont ceux de l'hôte ; dimensions compactes restaurées au retour à la pêche. Les dialogues natifs de choix de fichiers sont conservés pour l'accès au disque.

Acquisition rapide : producteur d'images séparé de l'OCR, délai nominal 80 ms, vérification des coins crème du panneau, Channel borné à 4 éléments sans éviction des images déjà en attente. L'absence est confirmée par trois images, puis transmise dans l'ordre au lecteur. Le nom exact ou confirmé par consensus permet la validation sur une image conservée ; les correspondances approximatives restent soumises à deux lectures. Les images ne sont pas enregistrées sur disque.

`InventoryWindow` est partagé entre overlay et outils : lignes observables, cases de sélection, filtre, résumé et commandes de retrait/annulation ; les mutations passent par Store et préservent l'historique. L'option développeur `--inventory-preview --data-dir ...` permet la vérification sur copie isolée sans lancer l'observateur du jeu.

Reconnaissance automatique ajoutée : `GameVisualCapture` isole la région du client identifié et au premier plan ; `LiveCatchMonitor` exécute la capture et l'OCR hors du thread UI (850 ms, annulation, aucun fichier image). `CatchRecognition` valide les champs ; `CaptureEventGate` attend deux lectures stables et gère absence/réapparition/redémarrage. `Workspace.RecordAutomatic` enregistre capture et tentative, sans coût/énergie supposés connus. `Store.AddCatch` sauvegarde la signature anti-doublon dans la même transaction. Les données inconnues ne participent pas à de fausses analyses de rentabilité. Les prix sont synchronisés au lancement puis toutes les six heures avec le cache existant.

Un mutex par répertoire de données empêche deux instances de surveiller simultanément le même registre. Les groupes quotidiens sont créés automatiquement et ne nécessitent aucune commande utilisateur.

- **Core** : records métier, statistiques du marché, recherche normalisée/approximative, disponibilité à trois états, simulateur, classement descriptif, machine de déduplication et géométrie persistable. Aucune dépendance WPF ou réseau.
- **Infrastructure** : SQLite via Microsoft.Data.Sqlite, migration transactionnelle v1, sauvegardes en ligne SQLite, restauration, import/export JSON/CSV, parseur HTML AngleSharp, client HTTP conservateur.
- **App** : WPF, état observable CommunityToolkit.Mvvm (`Workspace`), vues composées en XAML/C#, formulaires avec validation, thèmes, affichage compact, OCR Windows sur fichiers choisis. Les actions des vues passent par le modèle et les services ; cette première version n'utilise pas un conteneur d'injection ni un framework de navigation.
- **Tests** : xUnit, tests métier/SQLite/HTTP avec faux transport et test d'import du véritable seed distribué.
- **Bootstrap** : outil de développement qui transforme quatre pages publiques déjà téléchargées en seed, puis valide réellement son import avant écriture.

Décisions : dépendances limitées, graphiques WPF sans bibliothèque externe, cache HTTP disque, aucune exécution JavaScript du wiki. SQLite stocke des colonnes relationnelles/indexées et un document JSON versionné pour les champs secondaires. Il s'agit d'un schéma compact, pas de la totalité des entités proposées dans le cahier des charges.

Les identifiants d'espèces proviennent des liens `/wiki/fish/{id}`. Les identifiants d'équipement associent catégorie et identifiant du chemin d'image public ; les noms seuls ne sont pas uniques.

Fermeture : sauvegarde de la géométrie lors de `Closing`, avant invalidation de `RestoreBounds`, avec remplacement des valeurs non finies. Aucun assouplissement global de la sérialisation JSON.

Synchronisation du stock visible : InventoryVisualReader (OCR des zones et gardes de disposition) → InventoryGameSync (consultation des fiches et pages, deux passages identiques) → récapitulatif inline → InventorySnapshot.Validate → Store.ReplaceInventory. L’historique de pêche et le stock importé sont exposés séparément par Workspace.Catches / Workspace.Inventory.

Affichage : OverlayDisplay fournit le rectangle du moniteur droit en pixels/DIP ; NativeOverlayHost protège les positions physiques (WM_WINDOWPOSCHANGING). Toutes les géométries de navigation passent par SetDisplayBounds / WindowGeometry.FitOverlay.

Marché : MarketCatalogue (requêtes et extrêmes par variante/date), MarketView (liste et filtres), MarketFishView (fiche intégrée), PriceHistoryChart (courbe de relevés). OpenTools/Marché et le bouton de l’accueil routent vers OpenMarketPanel, sans ouvrir de nouvelle fenêtre native.

## Étoile de niveau, épingle et Farm net — 1.0.18, 02/12/2026

Le niveau actuel et la progression en pourcentage sont lus dans l’étoile et la barre du HUD du client anglais au premier plan, sans attendre un level-up. Deux rendus OCR de l’étoile, repère de couleur dorée et voisinage du pourcentage ; trois observations concordantes pendant au moins deux secondes avant application. Aucune lecture hors premier plan ni action de jeu. Absence, conflit ou pause longue réinitialisent la stabilisation. Workspace.RecordObservedLevel synchronise le niveau actuel, même après un réglage manuel erroné, et efface les anciens compteurs XP d’un autre niveau. Aucun seuil d’XP n’est fabriqué ; correction manuelle facultative dans Paramètres > Mon joueur. Lecture validée sur l’extrait utilisateur 17 / 75 % et sur HUD réel 17 / 99 % (TestResults/star-image.json et star-live.json).

Raccourci traversant Ctrl+Alt+F9 supprimé. Épingle à gauche des paramètres pour activer/désactiver ; elle reste le seul contrôle de l’overlay recevant les clics pendant le mode traversant. Windows applique WS_EX_TRANSPARENT à une fenêtre entière : NativeRecoveryPin fournit uniquement ce bouton dans une petite surface native possédée, sans activation et exclue d’Alt+Tab, superposée à l’épingle. Aucune page ni fenêtre produit supplémentaire. Position suivie en pixels/DPI, masquage/minimisation/fermeture liés au cadre. Pas d’entrée vers le jeu pour tester. Ctrl+Alt+F8 et récupération par l’icône de notification conservés.

Farm utilise automatiquement le niveau observé. Meilleur appât par défaut, choix explicite de Dough ou d’autres appâts, choix conservé au rechargement. Comparateur FarmPlanner de valeur normale 1–3 ★ pondérée par probabilités publiques, après achats d’appâts et cannes : nombre entier de paquets nécessaires pour un horizon de 100 lancers par défaut, paramétrable. Matériel neuf, reliquat et stock déjà détenu non déduits. Par défaut : aucune dépense FC ; option explicite pour les inclure, coûts FB/FC séparés sans conversion. Gain net FB prioritaire puis dépense FC minimale. Cannes au niveau requis seulement ; fil réglable, confort selon moyenne puissance/longueur. Fil inconnu : conseil conditionnel au fil affiché. Ni cadence ni taux d’échec mesurés : aucune promesse de FB/h.

Données publiques : assets/farm-plans.json, 303 espèces 1–3 ★, 904 probabilités par lieu/appât, 52 appâts et 16 cannes. 221 fiches supplémentaires lues séquentiellement à 1,5 s d’intervalle, cache des 82 premières conservé ; pas d’accès au client ni API privée. Sources : fiches /wiki/fish/{id}, /wiki/gear, /wiki/guides/fishing-basics et /wiki/guides/fishing-line. Les champs horaires/saisons/lieux viennent du module statique public lié par le wiki. Instants de compilation et provenance conservés. Prix actualisés séparément chaque cycle à 01 h Europe/Paris.

Le classement par défaut exclut les tournois (accès temporaire/coût d’entrée non renseignés), les accès spéciaux non confirmés, et 33 poissons aux fossiles/boissons spécifiques non confirmés. Bassins distincts, probabilités invalides ou prix inconnus non valorisés. Recommandations conditionnelles aux informations disponibles ; aucune capture ni vente automatique.

## Farm épuré en deux encadrés — 1.0.19, 02/12/2026

FarmView remplace les blocs empilés et la liste des combinaisons par deux encadrés alignés. À gauche : nom de la meilleure zone en titre, appât conseillé, gain net et nombre estimé de poissons ciblés, canne, Niveau de Ligne minimum et coût prévu. À droite : portraits, noms, étoiles complètes, prix et chances. Un seul plan calculé alimente les deux encadrés à chaque rechargement : les poissons et conseils correspondent toujours à la meilleure combinaison courante pour les filtres choisis.

Le choix d’appât reste directement accessible. Les paramètres de ligne, lancers, disponibilité horaire et budget FC sont regroupés derrière Options, dans une confirmation interne à l’overlay. Annuler ne modifie aucun réglage. Les détails de méthode et de fraîcheur sont accessibles en infobulle ; aucun paragraphe ni encart technique dans la vue principale. Les fenêtres étroites empilent les cartes avec défilement dans le cadre.

Colonne Rareté de 90 DIP minimum, cellules à padding réduit et glyphes Segoe UI Symbol sans retour à la ligne. Les tests comparent la largeur réelle du texte à celle disponible et réservent la place de trois étoiles. Tri numérique nom/rareté/prix/chance avec flèche et état conservé après Reload et réouverture.

Le moteur FarmPlanner, les sources et les montants calculés ne sont pas modifiés. Le nombre de poissons affiché est une estimation des seuls 1–3 étoiles (somme des probabilités × lancers, borne physique au nombre de lancers), hors échecs. Le Niveau de Ligne affiché correspond au premier niveau publié couvrant la longueur requise par le conseil de canne ; ce n’est pas le niveau actuel du joueur.

## Captures et confirmation partagée — 1.0.21

`LiveCatchMonitor` utilise `CaptureEventGate(nameOnly:true)` pour l’espèce/variante et la génération du panneau. Taille nullable, XP visuelle ignorée. La persistance de la prise précède la fermeture ; l’absence observée efface la signature de popup persistante. `CatchClosureGate` gère les reprises et la limite de trois clics. `CatchPanelCloser` compare uniquement la bande statique du titre entre le résultat enregistré et une image fraîche, repère la croix, contrôle premier plan/occlusion et convertit les coordonnées clientes en pixels d’écran. Aucune seconde OCR après sauvegarde.

`FishNameConfirmation` fournit l’écran partagé inventaire/captures. Les inconnus déclenchent une seule question par panneau après trois lectures infructueuses. `CatchVisualMemory` associe titre visuel et couleurs du portrait au choix utilisateur dans les réglages privés ; aucun alias fondé uniquement sur l’OCR. Les tailles, XP, quantités et fonds d’eau animés sont exclus de cette association. Annuler laisse le stock inchangé. Le screenshot reste en mémoire ; seuls les descripteurs du choix sont persistés.

1.0.22 : l’échelle de comparaison du titre provient des dimensions de capture, jamais du rayon estimé à l’intérieur de la croix. Recalage local des repères avant comparaison ; reprise sur une image de référence actualisée seulement après reconnaissance du même poisson déjà enregistré. La première tentative ne comporte aucune seconde OCR après sauvegarde. Les refus sont tracés localement par `catch-close-wait`, sans réarmer l’enregistrement.

## Nouveau fonctionnement demandé — 1.0.23, 02/12/2026

La proposition 1.0.22 n’a pas été installée : l’utilisateur a remplacé la stratégie par un clic fixe 300 ms après apparition de la fiche. Désormais, producteur d’images et clic temporisé sont indépendants du lecteur OCR et de l’écriture de la prise dans la base. `CatchPanelCloser.TryClick` ne reçoit aucune image, aucun nom, titre, taille ou XP. Il utilise un point mémorisé par rapport au centre client et au DPI, converti vers l’écran au moment du clic. Seuls le premier plan du jeu, le rectangle client et l’absence d’une fenêtre masquant le point limitent l’acheminement de l’entrée. La présence/absence de la fiche reste le signal qui démarre/annule le minuteur ; aucun clic récurrent sur le jeu hors fiche.

Point initialisable automatiquement une fois à partir d’une croix détectée ; `Calibrer`, à côté de l’option, permet de le définir ou remplacer par le vrai clic utilisateur. Pendant ce mode, la fermeture automatique est suspendue ; le clic de calibrage n’est ni bloqué ni rejoué. Les clics servant à pêcher sont ignorés jusqu’à l’apparition d’une fiche. Un changement d’époque annule le clic automatique de cette fiche, évitant de cliquer une seconde fois après le clic utilisateur. Le point manuel prévaut sur l’initialisation automatique, y compris lors de la persistance concurrente.

Capture : une à quatre images par apparition, de préférence la plus récente pour lire un panneau complètement dessiné. File privée compressée `capture-pending` sous le profil utilisateur, aucune éviction des prises précédentes si l’OCR est lent ou une confirmation attend. Images retirées seulement après enregistrement réussi, reprise d’un identifiant déjà enregistré ou choix explicite d’ignorer. Fichiers illisibles conservés. Une lecture incertaine réutilise la confirmation avec capture et mémoire visuelle ; un nom incertain n’est jamais forcé. Une image trop grande pour Windows OCR est réduite pour l’analyse, l’original reste conservé pour la confirmation.

Chaque apparition possède un identifiant persistant et un instant réellement observé. `Workspace.RecordAutomatic` et `Store.CatchExists` empêchent un doublon après relance, même si la prise a été enregistrée juste avant l’arrêt. Les anciennes signatures de popup sont prises en compte uniquement pour la première fiche déjà présente lors de la migration, puis effacées. La journée de session utilise la date UTC observée, même pour une capture reprise plus tard.

Validation en cours. Aucun taux de reconnaissance parfait ni délai Windows garanti n’est annoncé. La fermeture ne dépend plus de cette reconnaissance.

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


## Farm et transitions — 1.0.30 (02/12/2026)

Classement par gain net attendu pour 100 lancers par défaut. Achats de lots complets d’appâts et de cannes déduits ; un matériel achetable peut être conseillé, son prix est inclus. Le stock déjà possédé n’est pas déduit. Les FC restent une dépense séparée et ne sont jamais convertis en FB ; budget FC explicite dans Options.

Options Farm : ligne réelle (sinon hypothèse prudente niveau 1, 40 cm), taux de réussite supposé, énergie déjà disponible et achat éventuel de l’énergie manquante, budget FC, accès spéciaux confirmés, dernier jour du pass Palm Island, nombre de visites et première visite gratuite de la pyramide. Un pass Palm actif ne coûte plus rien dans la projection ; sinon achat de 50 FC/30 jours, uniquement si les FC sont autorisés et l’accès confirmé. Radeau 1 FC/10 min, bateau 5 FC/15 min, Trout Farm 3 FC/60 min, pyramide 5 FC/5 min sauf visite gratuite déclarée. Le nombre de visites est saisi par le joueur : aucune durée pour 100 lancers n’est inventée.

Les poissons 1–3 étoiles valorisés ont une taille maximale couverte par la moyenne puissance de canne/longueur de ligne. C’est une règle prudente de confort, pas une interdiction du jeu ; les espèces plus grandes restent possibles mais ne sont pas valorisées. Les probabilités restantes ne sont pas renormalisées. Poissons à déblocage individuel non confirmé exclus, bassins distincts conservés. Prix futurs, Shiny et prix manquants exclus du classement courant. Horaires UTC et saisons appliqués. La vue suit les prix/niveau/options et vérifie chaque seconde les changements de minute et l’expiration du pass ; les lignes du tableau ne sont pas remplacées si elles sont inchangées.

Le bénéfice n’est pas garanti : taux de réussite hypothétique, bonus non modélisés, attente/régénération non estimées, probabilités wiki arrondies. Le seuil de réussite d’équilibre concerne seulement les FB ; il ne rembourse pas les FC. L’énergie achetée est calculée au meilleur assemblage de packs entiers publiés, surplus autorisé.

Transitions : cadre natif placé directement à sa géométrie finale, sans interpolation de taille, rebond, zoom ni fondu des textes. Léger déplacement vertical du seul contenu (4 DIP, 140 ms, décélération), annulé proprement lors d’un changement rapide. Désactivation possible par « Transitions douces » et respect de la préférence d’animation Windows. En-tête et opacité des commandes restent stables.

Sources publiques vérifiées le 02/12/2026 :
- https://www.fishao.net/wiki/guides/fishing-basics
- https://www.fishao.net/wiki/guides/trips-and-characters
- https://www.fishao.net/wiki/guides/fishing-line
- https://www.fishao.net/wiki/gear


## Presets de l’éditeur — 1.0.32
Dans Paramètres → Organiser les blocs, le menu « Presets » permet d’enregistrer la disposition sous un nom, puis de la charger, remplacer ou supprimer. Plusieurs dispositions indépendantes peuvent être conservées (par exemple « Mon panneau » et « Ma bannière »). Deux modèles de départ sont disponibles : Panneau et Bannière. Ils restent dans le mode Personnalisé et sont entièrement modifiables.

Chaque preset contient la taille de l’overlay en DIP, les positions/dimensions/visibilités des blocs, couleurs, fonds, polices, alignements, couches et échelles de texte, ainsi que l’échelle de l’accueil et la taille du portrait. L’opacité globale et le thème restent les préférences communes. Le chargement conserve le moniteur et la position courante, adapte seulement la taille à sa zone de travail, et conserve l’éditeur ouvert. La disposition précédente est sauvegardée avant tout chargement ; « Revenir à la disposition précédente » permet de la retrouver, y compris après redémarrage. Les modifications suivantes n’écrasent pas un preset enregistré : réenregistrer/remplacer explicitement pour le mettre à jour. Remplacement et suppression demandent confirmation dans l’overlay.

Stockage privé : overlay-custom-presets-v1 et overlay-custom-preset-previous-v1 dans Settings ; aucune modification des captures, prix ou inventaire. La disposition courante et les géométries existantes sont conservées lors de la mise à niveau. Les menus Blocs/Presets et leurs sous-menus utilisent les couleurs sombres du thème, textes clairs et survol lisible ; liste déroulante si trop longue. La barre d’édition revient à la ligne sur une petite largeur.


### Changement d’écran — 1.0.34
Le déplacement vers un autre moniteur conserve la présentation active : mode, blocs, positions normalisées, styles et taille logique. Une ancienne géométrie enregistrée pour l’écran d’arrivée ne remplace plus cette présentation. Si la fenêtre ne tient pas dans la zone de travail, sa taille est réduite proportionnellement et sa position ramenée dans l’écran. La taille obtenue est conservée ; les presets permettent de retrouver une autre taille explicitement. Les géométries enregistrées restent utilisées au démarrage ou lors d’un choix de mode. Un déplacement pendant qu’Inventaire/Marché/Farm est ouvert transporte aussi la géométrie d’accueil, pour la retrouver au retour.


## Gestion des sources — 03/12/2026
Préparation documentaire et Git uniquement, sans changement d'architecture ni de comportement.
La solution contient Core, Infrastructure, App et Tests ; Bootstrap est un outil source séparé. Les ressources embarquées
restent sous assets/ ; les dépendances restaurables sous .tools/ sont ignorées, contrairement
au code tools/. Le profil SQLite et ses caches/captures restent hors dépôt.
Voir [docs/GITHUB_DESKTOP.md](docs/GITHUB_DESKTOP.md) pour la reconstruction et les versions.
