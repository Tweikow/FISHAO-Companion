# Captures, fermeture et Auto-QTE — évolution locale du 03/12/2026

Version 1.0.39 installée le 04/12/2026 : voir [fiabilité, comparaison avant/après et limites](QTE_RELIABILITY.md). Le suivi ROI, la cadence et le prédicteur décrits dans ce nouveau document remplacent le pilotage initial à projection fixe de 65 ms décrit ci-dessous. L’autorisation des tests et de l’installation sans nouvelle confirmation est conservée dans AGENTS.md. Aucun QTE observé durant l’attente réelle de 351,7 s, donc aucun nouveau taux réel annoncé. Les paragraphes datés ci-dessous restent l’historique des versions précédentes.

## Reconnaissance des captures
ResultPanelVisual exige désormais un bandeau et quatre coins crème ainsi qu’une bande d’eau continue (13 groupes sur 15, deux lignes sur trois par groupe), indépendamment du portrait et du nom. Les portes bleues du calendrier, séparées par des cases rouges/vertes, ne satisfont pas ce critère. CapturePanelEvidence croise l’en-tête du calendrier ou « DAY n » et des indications de cadeaux/ouverture ; un mot seul ne suffit pas.

LiveCatchMonitor revalide les images de l’ancienne file avant tout enregistrement, mémoire visuelle ou demande de nom. Un calendrier prouvé est déplacé vers capture-pending/rejected-panels, avec les mêmes pixels et identifiant. Les autres éléments restent dans la file. Un panneau inconnu reste récupérable sans confirmation de poisson. Une véritable fiche à nom incertain conserve le formulaire et sa mémoire visuelle. Un titre de capture cohérent empêche une exclusion due au calendrier visible derrière la fiche. Aucune suppression de captures historiques ni modification de stock.

## Réglage de fermeture
Clé privée catch-auto-close : défaut false, valeur null traitée comme false, choix explicites true/false conservés. Le code avait déjà un défaut false avant cette évolution ; aucun basculement du profil personnel n’est effectué. La case et le booléen lu par le minuteur utilisent la même valeur. Le délai et la calibration sont indépendants du QTE.

## Auto-QTE de pêche
Clé privée fishing-auto-qte, défaut false. Case et bouton d’arrêt dans Paramètres → Pendant la pêche. Ctrl+Alt+F9 désactive et enregistre le choix false, même lorsque l’overlay est masqué ou traversant. Si le raccourci est pris par un autre programme, activation refusée.

Mécanique examinée avant implémentation dans le fichier local FlashFishaoGame.swf (client installé), sans lecture mémoire ni trafic : BiteProcessPanelAsset, classe de contrôle _6a22ae1f0cb9e0d01ccbaad4. Méthode update (index ABC 8676) : LEFT/A et RIGHT/D alimentent left_down/right_down ; branche gauche soustrait à la position _22d0694328587be7f0f85dfa (offsets 0x537–0x595), branche droite ajoute (0x60e–0x66c), dérive ajoutée en 0x6e1 puis pointer.x en 0x6ee. Progression incrémentée dans la zone centrale (0x7e8), réduite aux extrémités. Méthode 8674 dessine le gradient symétrique et les seuils. Ce sont des preuves de logique, pas une validation réelle de commandes Windows. Aucun bytecode ni ressource du jeu n’est livré avec le Companion.

FishingQteVisual recherche dans l’image cliente complète : gradient rouge/jaune/vert/jaune/rouge, deux pointes bleues cohérentes, fond crème, deux boutons gris et piste de progression distincte. Position normalisée ; emplacement détecté sans coordonnées écran fixes. Le contrôleur exige deux lectures fraîches compatibles, mesure les bornes vertes par les pixels et vise leur milieu. La zone neutre vaut 20 % de la demi-largeur verte, bornée entre 0,4 et 4 % de la jauge ; l’anticipation à 65 ms est bornée selon la largeur verte (maximum 12 %). Les touches restent maintenues tant que la même correction est nécessaire. Une image vieille de plus de 100 ms ou une géométrie modifiée arrête les touches et réarme la stabilisation.

LiveFishingQteMonitor réutilise la capture Win32 du jeu identifié, uniquement au premier plan. Cadence nominale 35 ms après analyse, dépendante de Windows. Observateur de premier plan et garde temporelle de 100 ms (réveil toutes les 50 ms) : arrêt et relâchement à perte de contexte/lecture, désactivation, erreur ou fermeture. Ces délais ne constituent pas une garantie de temps réel Windows. Les images du QTE ne sont pas sauvegardées en fonctionnement normal.

Les directions utilisent WM_KEYDOWN/WM_KEYUP adressés exclusivement à la fenêtre du jeu, sans modifier l’état clavier global de Windows. Le relâchement reste adressé au jeu d’origine même après perte de premier plan ; aucune commande vers l’application nouvellement active. Un handle fermé/remplacé est refusé. Essai réel autorisé et réussi le 03/12/2026 : 42 lectures du QTE, quatre appuis adressés au jeu avec quatre relâchements, maintien maximal 563 ms, fiche de capture observée après la phase. Les 42 lectures restent dans la zone verte mesurée, large de 33,2 % de la jauge. Cela valide le transport sur ce client et ce cas ; aucun poisson rare à zone verte très étroite n’a été identifié comme cas de test.

Les lancers, ventes, équipement et toutes les autres phases restent manuels. Le module QTE n’écrit aucune capture, tentative ni vente ; la file conserve ses identifiants idempotents existants.

## Vérification ciblée
Tests FishingQteTests (émetteurs simulés), CapturePanelEvidenceTests, CatchPopupAppearanceTests, CatchCaptureInboxTests, CalibratedCatchClosingTests, CatchVisualMemoryTests et StoreTests. Diagnostic WPF --capture-qte-checks --report <json> --images <calendrier.png> <qte.png> : images utilisateur, mise à l’échelle/déplacement, profils isolés et état effectif des cases, arrêt intégré et callback du raccourci. Aucun service de jeu ni entrée réelle activé dans ces fenêtres de test. Preuves finales dans TEST_REPORT.md.


## Diagnostic réel autorisé
--qte-live-check --report <json> utilise un profil privé neuf et le même LiveFishingQteMonitor que le produit, sans démarrer les services de capture/stock/prix. Fenêtre de test masquée après initialisation, raccourci Ctrl+Alt+F9 actif ; attente maximale 90 secondes d’un lancer manuel, arrêt après disparition du signal QTE. Les messages et lectures sont consignés uniquement pour ce diagnostic. Aucun lancer ni clic de jeu généré ; aucun accès en écriture au stock personnel par le diagnostic. Une autre instance installée peut continuer à enregistrer normalement les prises réelles du joueur.


## Mesure de l’objectif de 80 %
Le diagnostic --qte-series --trials 20 --seconds 600 --report <json> observe des QTE consécutifs sur lancers manuels, dans une copie privée neuve. Une victoire exige une véritable fiche de capture après le QTE. Une simple disparition sans cette preuve reste Unknown ; une perte de premier plan reste Interrupted, même si une capture est visible ensuite. Tous les QTE détectés restent dans le dénominateur, sans éliminer les inconnus/interrompus. Les essais de sécurité provoqués sont exécutés séparément de la série.

Le bilan distingue taux conservateur observé, minimum déclaré de 20 essais et borne inférieure de l’intervalle de Wilson bilatéral à 95 %. Atteindre 80 % observés ne constitue pas une garantie de 80 % sur tous les poissons, matériels ou conditions. La largeur verte min/max observée est conservée par tentative ; les tests synthétiques de difficulté ne sont jamais comptés comme victoires réelles.

Relâchement : une seconde fenêtre du jeu bloque les nouveaux appuis par ambiguïté, mais ne doit pas empêcher le key-up du jeu d’origine. IsGameWindow valide ce destinataire indépendamment de la sélection unique, sans autoriser de key-down supplémentaire. Le diagnostic ne produit ni télémétrie distante ni données de poisson inventées.


### Résultat de la série du 03/12/2026
Objectif initial de 20 QTE : première période limitée à dix minutes, 17 tentatives (16 victoires confirmées + 1 inconnue), complétée par trois nouvelles tentatives, toutes gagnées. Aucun résultat écarté ; mêmes réglages de pilotage. Bilan conservateur : 19/20 = 95 %, objectif observé de 80 % dépassé. La borne inférieure Wilson à 95 % est environ 76,4 % : l’échantillon ne prouve pas une garantie générale de 80 %. Largeurs vertes rencontrées : 25,4–33,3 % de la jauge. Les cas synthétiques à environ 4 % ne sont pas inclus dans ce taux réel.

1 784 lectures valides, 218 appuis et 218 relâchements appariés, maintien maximal 1 922 ms ; âge d’image maximal 63 ms. Les résultats privés détaillés sont dans TestResults/qte-137-winrate.json et les deux rapports sources. Le panneau d’échec envoyé ensuite par l’utilisateur est reconnu par OCR sur image ; l’issue inconnue de la première période n’a pas été réétiquetée rétroactivement sans association certaine à cette image. Elle demeure déjà comptée comme non-victoire.

Échec explicite : QteOutcomeEvidence exige le titre « fish escaped », le corps indiquant la fuite/force du poisson et un contexte canne/ligne cohérent. Le diagnostic peut classer Loss ; un titre seul ne suffit pas. Des preuves contradictoires restent Unknown. Aucun achat ni amélioration automatique.


## 1.0.38 — continuité pendant les entrées manuelles
Le moteur ne suppose plus qu’une direction maintenue dans son état interne l’est encore dans le client : un relâchement physique peut effacer cet état côté AIR. À chaque lecture fraîche et stable, les slots directionnels locaux du jeu sont resynchronisés : relâchement d’A/D et du sens opposé, réaffirmation de la flèche choisie ; au centre, relâchement des quatre slots. Les autres touches/clics ne sont ni bloqués ni rejoués. Aucun état clavier global Windows n’est modifié.

Un événement de premier plan redondant sur le même jeu n’annule plus le contrôleur. Une perte de contexte entre la capture et le message est une suspension récupérable (QteContextChangedException), sans décocher l’option. Les commandes reprennent après deux lectures fraîches au retour du jeu. Les vrais défauts de transport conservent leur arrêt avec message. Les boutons de direction appuyés/survolés restent reconnus par plusieurs échantillons de surface.

L’Auto-QTE reste activé pendant les manipulations ordinaires tant que le jeu est au premier plan et le mini-jeu lisible. Hors premier plan, sur QTE disparu/illisible, désactivation ou fermeture : relâchement et aucune direction nouvelle. Ctrl+Alt+F9 et le bouton Arrêter restent des arrêts volontaires. Les relâchements calculés au centre sont nécessaires au pilotage et ne désactivent pas l’option.

Validation ciblée : 40 tests FishingQte, dont état côté jeu effacé par key-up manuel, direction opposée manuelle, neutralisation au centre et reprise après course de premier plan. Le taux de 19/20 documenté pour 1.0.37 n’est pas un nouveau benchmark de 1.0.38. Diagnostic --capture-qte-checks --images-only pour rejouer uniquement les images sans réserver les raccourcis ni démarrer de fenêtre/service de jeu.
