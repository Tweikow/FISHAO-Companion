> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Acquisition et fermeture — étude 1.0.41, 04/12/2026

## État et périmètre

Évolution locale de la 1.0.40, sans installation personnelle ni modification du jeu. Lancers manuels ; Auto-QTE habituel conservé pendant les blocs expressément autorisés. Un seul moniteur de captures et un seul pilote QTE à la fois. La fermeture ne produit qu'un geste, après sauvegarde, avec jeu unique au premier plan et géométrie fraîche. Aucun Échap global ni spam. Le clic calibré, le délai utilisateur et les choix explicites restent disponibles. Aucun changement de schéma SQLite.

Référence historique : [audit 1.0.40](CAPTURE_PERFORMANCE.md). Les 20 ms détection → commande et les 323 ms jusqu'à perte des repères ne mesuraient pas toute la visibilité. Le profil antérieur avait un délai de 0,1 s. Les nouveaux blocs diagnostiques utilisent zéro temporairement, sans réécrire ce réglage.

## Chemin critique et décision technique

La ROI GDI réutilisée reste centrée sur la fiche. Une validation légère combine les repères positifs existants (coins crème, bandeau, continuité de l'eau), la géométrie complète, le remplissage doré du titre, sa largeur/hauteur, son occupation et les contrastes de bord. C'est un filtre d'exploitabilité, pas une preuve OCR de chaque champ. La taille reste facultative comme précédemment, l'XP ignorée ; aucune garantie universelle sur les noms, variantes, langues ou résolutions n'est déduite de ce filtre.

Première image qualifiée : copie indépendante normalisée BGRA, réservation d'une image au lieu de quatre, scellement immédiat. Le writer écrit d'abord un fichier FCP compatible sans compression coûteuse, termine les flux puis remplace atomiquement le fichier cible. Il signale alors la sauvegarde. Le worker d'acquisition se réveille aussitôt, acquiert une nouvelle image et vérifie le contexte avant d'envoyer la fermeture. Pas d'attente de seconde image, de 220 ms, de prétraitement, d'OCR ou de SQLite sur ce chemin. Le délai utilisateur non nul reste respecté.

La compression finale et l'OCR sont asynchrones. Le consommateur n'obtient le lot qu'après cette dernière écriture ; pas de réécriture concurrente avec sa suppression après enregistrement. L'identifiant stable de l'observation assure la reprise sans double prise. Une première OCR incertaine ou sans taille peut demander une seule image de secours pendant 180 ms, uniquement de la même génération, du même jeu et de la même géométrie, encore visibles. Cette demande ne retarde jamais la fermeture. Une contradiction d'identité ne doit pas être acceptée comme confirmation.

Image non qualifiée : chemin conservateur avec jusqu'à quatre images et scellement après 220 ms. File saturée ou écriture non terminée : aucune fermeture automatique. Anciennes captures en attente et confirmations conservées.

## Conservation et ressources bornées

La RAM seule n'a pas remplacé le fichier persistant. La première écriture non compressée réduit le travail CPU avant fermeture, au prix d'environ 2,8 Mo transitoires pour une ROI 1000 × 700. Le format Deflate/FCP1 est identique et lisible par l'ancien lecteur. Comme auparavant, `FileStream`/remplacement ne constituent pas une garantie contre coupure électrique ou panne du support ; aucune nouvelle garantie de flush matériel n'est revendiquée.

Réservations de pixels : 64 Mio au total, secours compris ; huit lots actifs au maximum ; admission disque à 256 fichiers / 512 Mio. Les lots déjà admis peuvent dépasser ce seuil dans la limite existante ; aucune éviction d'une prise. Le working set du runtime, de WPF et de Windows OCR n'est pas cette réserve de pixels. Une panne persistante suivie d'un arrêt forcé peut perdre des pixels jamais écrits : la fermeture reste refusée avant la première écriture réussie. La sauvegarde cohérente privée avant étude a une intégrité SQLite `ok`, 14 tables, 67 réglages et 265 fichiers vérifiés.

## Première image et stratégie précoce écartée

Rejeu Windows OCR de trois apparitions réelles privées : le nom peut devenir lisible environ 100 ms avant le détecteur strict. Mais une des trois premières images donne une taille inconnue alors que la suivante lit 2 cm. La fermeture fondée uniquement sur ce nom précoce est donc écartée. La variante de seuil adaptatif reste hors ligne ; le diagnostic refuse de l'activer en jeu. Le seuil relaxé gagne environ 33–68 ms dans ce corpus, sans preuve suffisante sur tous les champs.

Il n'est pas démontré que la première image jugée bonne soit toujours la première image physiquement exploitable. Le choix retenu conserve les repères stricts, ferme dès la première image qualifiée sauvegardée et ne prétend pas résoudre les cas encore non observés.

## Fréquences de capture

Étude passive, sans entrées. Une première collecte d'images atteint le plafond privé de 512 Mio pendant le bloc 120 Hz : ses comparaisons ultérieures ne sont pas retenues. Une seconde mesure de six secondes par fréquence ne sauvegarde que les métadonnées et corrige cette limitation.

| Cible | Cadence acquise | Images distinctes / 6 s | Images répétées |
|---|---:|---:|---:|
| 30 Hz | 29,763 Hz | 60 | 66,29 % |
| 60 Hz | 58,810 Hz | 82 | 76,77 % |
| 120 Hz | 116,735 Hz | 60 | 91,44 % |
| 144 Hz | 140,136 Hz | 60 | 92,87 % |
| 240 Hz | 221,999 Hz | 60 | 95,50 % |

Les scènes diffèrent : ce tableau ne mesure pas un FPS universel du client. L'attente produit environ 10–12 images différentes par seconde, les transitions davantage. Aucun bénéfice de latence exploitable à 120–240 Hz n'est établi ; 60 Hz reste le compromis. Les confirmations supplémentaires exigent deux images RGB distinctes, en ignorant l'alpha indéfini de GDI. Pas d'OCR répété sur la même copie. Le producteur reste indépendant de l'OCR.

Mesure métadonnées : 2 968,75 ms CPU processus sur environ 30 s, pic 111 Mo, zéro pixel écrit, zéro abandon de file. GPU non mesuré. La version d'étude conserve des ancres de bord de 90 octets par image, pas une vidéo intégrale en mémoire.

Capture événementielle WGC/DXGI : pas de backend introduit sans comparaison native concluante. Sans événement de nouvelle image exposé par le chemin GDI actuel, une boucle reste nécessaire. La cadence adaptative et un historique circulaire ne sont pas activés : le corpus ne démontre ni nouvelle image sauvée ni gain justifiant une autre file ou d'autres copies. Le diagnostic utilise un historique borné pour mesurer les transitions ; ce n'est pas une nouvelle dépendance du produit.

## Protocole réel et limites de mesure

Le binaire 1.0.40 archivé a été tenté en référence pendant 90 s, sans fiche observée : aucune conclusion de performance. Un mode instrumenté `Legacy140` reproduit ensuite son acquisition, sa première sauvegarde compressée et sa cadence 16 ms. Son nom est une étiquette de version, pas un délai de 140 ms. Cinq prises en 117,916 s, cinq enregistrées, file vide ; Auto-QTE habituel conservé. Cette référence instrumentée ne doit pas être présentée comme une comparaison contrôlée du binaire archivé.

Les autres blocs enchaînent première image/Échap, confirmation RGB distincte/Échap, première image/clic calibré et fermeture manuelle à la croix, trois prises visées chacun. Tous utilisent le même moniteur, le même secours QTE et un délai diagnostique nul. Les instructions et les pauses d'activité restent des facteurs de confusion. Aucune action de lancer n'est générée.

Les ancres statiques estiment l'opacité par rapport à un fond et un état opaque locaux. Deux lectures concordantes réduisent le bruit. Première visibilité : coefficient ≥ 0,04 ; début du fondu : < 0,94 après un état opaque ; quasi-retour au fond : ≤ 0,025. Un arrière-plan changeant ou un manque d'ancres rend la mesure inconnue. Ce dernier seuil coupe la fin du fondu : **il ne prouve ni disparition complète, ni possibilité de relancer**. Il manque un acquittement de rendu ou une vérité terrain indépendante pour mesurer exactement ces deux critères sans déclencher de lancer.

La lecture hors ligne du client local indique un délai de fermeture de 250 ms puis un fondu de 250 ms pour les chemins Échap et clic. Ces 500 ms nominaux après traitement de la commande sont distincts du temps d'apparition et de la latence de transport. Les mesures de quasi-retour au fond doivent être comparées à cette animation avec leur seuil, jamais arrondies en « fermeture complète ». Aucun fichier propriétaire n'est livré ni modifié.

## Validation statistique à poursuivre

Les dénominateurs actuels comptent des fiches admises, pas tous les poissons pêchés. « Tous les admis enregistrés » n'établit pas l'absence de fiche manquée avant détection, ni une vérité terrain de chaque taille/variante. Les P50 par petite cohorte sont descriptifs ; les P95/P99 de trois à cinq prises ne sont pas des percentiles de queue fiables.

Plan proposé : 100 prises pilote annotées indépendamment, puis 1 000, puis environ 3 000 sans perte si le pilote est satisfaisant. Répartir espèces/noms difficiles, shiny, répétitions identiques, tailles, DPI/résolutions, affichages, charge CPU/disque et longues sessions. Relever manuellement toutes les fiches attendues et les champs, rapprocher identifiants en base, doublons, confirmations, tailles inconnues et fichiers en attente. Comparer les stratégies dans un ordre alterné et des conditions proches ; séparer les interruptions/focus et interventions manuelles.

Pour zéro échec parmi n essais indépendants, borne supérieure unilatérale à 95 % : `1 - 0,05^(1/n)`. Elle vaut environ 2,95 % à 100 et 0,299 % à 1 000 ; environ 2 995 essais sont nécessaires pour descendre sous 0,1 %. L'indépendance reste une hypothèse : varier les conditions est indispensable. Aucun engagement de zéro perte sur des milliers de prises n'est fait.

## Résultats réels finaux

La session continue a terminé les quatre blocs en 549,308 s : 12 admis, 12 enregistrés, neuf fermetures automatiques et trois clics manuels effectivement observés, aucun geste automatique doublé d'un clic manuel dans la même observation. Trois observations dans chaque bloc. La référence instrumentée ajoute cinq prises : **17 identifiants présents exactement une fois en base, aucun fichier en attente**. Les trois clics manuels ont été faits avant ou autour de l'annonce tardive du dernier bloc : leurs délais humains ne sont pas un benchmark de réflexe entraîné.

| Stratégie | n | Admission → commande, moyenne / P50 | Admission → sauvegarde moyenne | Sauvegarde → relâchement moyen | Apparition estimée → admission | Visible jusqu'au quasi-fond |
|---|---:|---:|---:|---:|---:|---:|
| Référence instrumentée 1.0.40, Échap | 5 | 36,52 / 33,34 ms | 21,77 ms | 13,22 ms | 141,00 ms | 639,80 ms (5) |
| Première image, Échap | 3 | 8,88 / 5,94 ms | 5,56 ms | 1,95 ms | 138,29 ms | 631,12 ms (2 ; 1 inconnue) |
| Confirmation supplémentaire, Échap | 3 | 67,98 / 68,30 ms | 62,12 ms | 5,09 ms | 137,85 ms | 672,46 ms (3) |
| Première image, clic calibré | 3 | 41,25 / 40,36 ms | 3,56 ms | 37,10 ms | 131,25 ms | 638,86 ms (3) |
| Première image, clic manuel | 3 | Pas de commande automatique | Non instrumenté séparément | Non mesuré | 142,74 ms | 3 730,94 ms (3) |

L'« admission » est le journal après copie acceptée, pas l'instant physique d'apparition ni le début de BitBlt. Les coûts de capture et copie sont distincts. Pour la confirmation, la sauvegarde mesurée est celle contenant les images requises ; la première image seule peut être écrite plus tôt. Le coût du clic comprend son maintien conservé de 16 ms et les contrôles de routage ; ce n'est pas de l'OCR. La commande est loguée après le relâchement. Aucun délai supplémentaire de 220 ms ne s'interpose pour les trois premières images qualifiées du bloc Échap.

| Méthode | Entrée → première baisse d'opacité | Fondu échantillonné jusqu'au quasi-fond | Entrée → quasi-fond |
|---|---:|---:|---:|
| Référence Échap | 265,41 ms | 198,40 ms | 463,81 ms |
| Première image Échap | 282,94 ms (3) | 203,69 ms (2) | 483,74 ms (2) |
| Confirmation Échap | 262,89 ms | 204,51 ms | 467,40 ms |
| Clic calibré | 268,60 ms | 198,36 ms | 466,96 ms |
| Clic manuel | 271,07 ms | 198,47 ms | 469,53 ms |

Le clic ne démontre pas de suppression ni d'accélération importante du fondu. Échap est retenu pour son chemin d'envoi plus court ; le clic calibré reste disponible. L'écart apparent de visibilité première image Échap/référence n'est que **1,36 %**, avec deux fins visuelles exploitables contre cinq, scènes et charge différentes : ce n'est pas une réduction contrôlée. La baisse de 75,7 % du temps admission → commande (36,52 → 8,88 ms) ne doit pas être présentée comme une baisse équivalente de visibilité. Les objectifs de visibilité totale de 250/200/160/108 ms et de réduction de 50–67 % ne sont pas atteints ou démontrés. La disparition complète et la disponibilité du prochain lancer restent non mesurées directement.

Toutes les identités admises sont enregistrées, mais une taille reste inconnue dans le bloc **confirmation supplémentaire**. La première image automatique n'a pas produit de taille inconnue sur ses six essais Échap/clic ; cela reste insuffisant pour prouver l'équivalence. Le secours a été utilisé une fois dans le bloc manuel et aboutit à 2 cm. La justesse de tous les champs ne dispose pas d'une annotation indépendante ; ne pas annoncer « 100 % de reconnaissance correcte », « zéro poisson perdu » ou un taux d'échec global nul. Les bornes statistiques doivent utiliser leur dénominateur réel et les inconnus.

Coût de la session continue, Auto-QTE inclus : 62 781,25 ms CPU / 549,308 s, soit 11,43 % d'un cœur logique ; pic working set 403 726 336 octets (385,02 Mio), aucun événement diagnostique abandonné, aucune erreur QTE rapportée. Référence avec QTE : 21 671,875 ms / 117,916 s (18,38 % d'un cœur), pic 399 671 296 octets (381,16 Mio). Temps d'attente et scènes diffèrent : pas de gain CPU causal attribué à la fermeture. GPU non mesuré.

Acquisition native dans les blocs : moyennes 1,08–1,17 ms ; validation instrumentée 0,081–0,105 ms. Exemple première image Échap, 16 028 lectures : capture P50/P95/P99 0,941/1,753/3,760 ms ; validation 0,077/0,127/0,238 ms. Ces nombreux échantillons décrivent le chemin de lecture, pas les queues de latence par poisson. Les P95/P99 par poisson présents dans le JSON sont des interpolations de trois observations : ils ne sont pas utilisés pour promettre une latence de queue.

## Vérification finale et fichiers

`scripts/build.ps1` réussi, zéro erreur, aucun avertissement C# ; NU1900 persiste (index d'audit NuGet inaccessible, audit de sécurité non validé). `scripts/test.ps1 -LogFileName capture-readiness-final-full.trx` : **2 446/2 446 réussis**, aucun ignoré. Nouveaux cas : qualité/géométrie/échelle, distinction RGB/alpha, persistance initiale compatible et récupérable, nombre d'images durable, secours borné avec annulation/expiration/identifiant incorrect et restitution mémoire. Les premiers tests ont révélé un contraste de bord unilatéral trop strict ; correction puis suite complète réussie.

La vérification privée confirme intégrité SQLite, préservation de toutes les anciennes lignes métier contrôlées, calibration et options. Deux réglages d'observation ont évolué pendant l'activité de l'ancien overlay : niveau dans `profile` (27 → 28, seul champ changé) et `player-level-observation`. Aucun autre réglage n'a changé avant relance. L'EXE installé reste **1.0.39.0**, SHA-256 `0f9ae7d333b82539e99cd410b6e519a518be0e4630ba713f495b7799e6bfeb81`. L'overlay installé a été relancé après libération du raccourci QTE. Identité de test existante intacte ; aucun cycle d'installation tenté pour la supprimer ou la remplacer.

Paquet autonome 1.0.41.0 construit par `scripts/publish.ps1`, smoke de persistance/sauvegarde/restauration réussi sur profil isolé (615 espèces, 1 230 prix). Huit contrôles capture réussis, rendu inspecté ; aucun service de jeu démarré par ces contrôles. Le raccourci QTE est occupé par l'overlay personnel restauré : l'indisponibilité affichée sur le profil de test est attendue. Ces contrôles ne constituent pas une nouvelle validation réelle du QTE. Rapport inclus au paquet local, aucune installation exécutée.

Composants modifiés : Core `CaptureFrameQuality`, `CaptureAcquisitionPolicy`, `CaptureAppearanceAnchors`, `ResultPanelVisual` ; Infrastructure `CatchCaptureInbox`, `BufferedCatchInbox`, `CatchSupplementRequest` ; App `LiveCatchMonitor`, `CatchPanelCloser`, points d'entrée et diagnostics `CaptureTransitionStudy`, `CaptureTransitionAnalyze`, `CaptureLiveCheck`, observation physique `ResultCloseGestureObserver`. Tests correspondants et outils Python d'analyse ajoutés. Version locale 1.0.41, rapport ajouté au script de paquet ; aucune interface produit supplémentaire ni changement des options par défaut.

## Sources et preuves privées

`TestResults/capture-transition-rates*.json`, `capture-transition-rate-summary.json`, `capture-transition-quality*.json`, `capture-transition-analysis.json`, `capture-cohort-legacy-assisted.json` et rapports des blocs. Les pixels restent dans `.tools` ou le profil privé, les rapports dans TestResults : rien à ajouter à Git. Outils reproductibles : `tools/analyze-capture-transitions.py`, `tools/analyze-close-cohorts.py`. Les résultats finaux et contrôles sont consignés dans TEST_REPORT.md.
