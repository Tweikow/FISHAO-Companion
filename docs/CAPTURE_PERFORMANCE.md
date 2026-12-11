> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Capture rapide du dernier poisson — 1.0.40, 04/12/2026

## Périmètre et autorisations

Optimisation externe des images du résultat de pêche. Lancers, ventes et équipements restent manuels. La demande initiale conservait une fermeture manuelle ; les précisions suivantes autorisent l’adaptation de la fermeture existante et Échap. Un seul appui/relâchement est adressé au jeu après acquisition sauvegardée ; aucun spam ni Échap anticipé au QTE. Fermeture manuelle toujours possible. Option existante préservée, désactivée sur les nouveaux profils. Aucun commit, push ni publication distante.

## Architecture auditée avant modification

`GameVisualCapture.CaptureResultRegion` : GetDC de la fenêtre au premier plan, BitBlt SRCCOPY vers un DIB BGRA32, copie managée, alpha opaque. ROI centrée 1000 × 700 à 96 DPI, décalage de 26 px à gauche pour la barre latérale ; dimensions adaptées au client/DPI. DC, DIB et tableau réalloués à chaque lecture. Aucun bureau complet, mémoire du jeu ni trafic réseau.

`LiveCatchMonitor` : tâche d’acquisition distincte du consommateur OCR. Détection légère `ResultPanelVisual` : quatre coins crème, bandeau et continuité de la bande d’eau. Trois absences consécutives distinguent les apparitions. Chaque apparition possède déjà un GUID et un instant UTC. Jusqu’à quatre images espacées d’au moins 70 ms. À chaque ajout, compression Deflate et réécriture SYNCHRONE de toutes les images du lot sur le worker d’acquisition ; attente de 40 ms après le travail. Fréquence réelle antérieure en jeu non instrumentée : 25 Hz était seulement une borne nominale, pas une mesure.

File d’identifiants non bornée, images dans `capture-pending`. Consommateur retardé jusqu’à apparition + 350 ms pour laisser le lot se remplir. Reprise des fichiers après relance. Moteur Windows.Media.Ocr réutilisé : original puis masque du remplissage doré agrandi ×2 si possible ; réduction uniquement si l’image dépasse la limite Windows OCR. Analyse du catalogue, espèce/variante, taille facultative, XP ignorée ; confirmation intégrée et mémoire visuelle pour les identités incertaines. Aucun nom forcé. Calendriers prouvés en quarantaine ; panneaux inconnus conservés sans prise inventée.

`Workspace.RecordAutomatic`, `Store.CatchExists` et transaction `Store.AddCatch` assurent l’identité stable, la session de la date observée, la capture et la tentative atomiques. Le titre n’est pas un identifiant d’événement : deux poissons identiques peuvent donner deux GUID. Les prix respectent leur date d’observation. Pas de changement de schéma SQLite.

La fermeture automatique existante était déjà indépendante de l’OCR : elle attendait le premier Save et le délai configuré, puis utilisait le point calibré. L’hypothèse « tout le retard vient de l’OCR » est donc fausse. Le profil de l’utilisateur avait un délai explicite de 0,1 s. Le défaut historique de 0,3 s n’est pas présenté comme son délai réel.

## Référence objective avant changement

`TestResults/capture-performance-before.json`, 30 répétitions sur un panneau réel privé 1000 × 700, dont 10 OCR. Rejeu hors ligne, PAS un test de cadence ni de durée d’affichage dans le jeu :

| Étape | Moyenne |
|---|---:|
| Détection pixels | 0,275 ms |
| Copie BGRA | 0,512 ms |
| Première sauvegarde compressée | 8,564 ms |
| Quatre sauvegardes successives (1, 2, 3, 4 images) | 79,162 ms |
| Prétraitement + deux OCR | 69,899 ms |
| Validation catalogue | 6,052 ms |

Le coût de 79 ms est la SOMME des quatre réécritures, pas le coût nécessaire avant la première fermeture. Le minimum ancien de 100 ms et l’attente OCR de 350 ms sont des bornes du code, pas des latences écran mesurées. Aucun pourcentage avant/après en jeu de l’ancien binaire n’est inventé.

## Optimisations retenues

- Même GDI et même ROI. `GameVisualCapture.ResultCapture` réutilise la surface déjà éprouvée pour le QTE, sans modifier son contrôleur. Tableau emprunté jusqu’à la lecture suivante ; seules les images admises sont clonées avec alpha opaque.
- Acquisition sur un worker dédié, cadence budgétée à 16 ms avec minuteur Windows précis réutilisé. Le travail de capture/détection est inclus dans la période ; aucun rattrapage en rafale, attente interruptible, veille à 100 ms hors jeu.
- `BufferedCatchInbox` : admission en RAM, jusqu’à quatre images par apparition, un writer disque distinct. Première sauvegarde immédiatement, notification atomique de disponibilité pour la fermeture. Lot scellé à la disparition, à 220 ms ou à l’arrêt/perte de contexte ; une dernière sauvegarde seulement si le lot a grandi. OCR ne voit que les lots scellés intégralement sauvegardés. Cela élimine la réécriture tardive qui pourrait recréer un fichier déjà traité.
- Réveil du consommateur par une notification bornée et inventaire des fichiers prêts ; pas de balayage disque toutes les 20 ms, pas de file illimitée d’identifiants ni de barrière artificielle de 350 ms.
- Fermeture Échap ciblée par PostMessage down/up, sans clavier global ni déplacement de souris. Fenêtre FishaoGame unique, premier plan, géométrie/DPI inchangés, échantillon de moins de 100 ms, détection positive actuelle et première sauvegarde terminée. Une tentative par apparition ; relâchement adressé au jeu d’origine. Aucun appui depuis un minuteur indépendant, ni après disparition, changement de méthode/calibrage ou perte de contexte.
- Paramètres intégrés : Échap rapide par défaut de méthode, ancien clic calibré sélectionnable, délai 0–5 s. Zéro signifie « dès que l’image est sauvegardée », pas « avant la capture ». Booléens existants, délai explicite et point calibré conservés. Aucun lien avec l’option Auto-QTE.
- Original et masque doré conservés pour ne pas diminuer la précision. OCR de pixels identiques réutilisé seulement DANS le même lot ; contexte inter-poissons indépendant. Petits tableaux de repères visuels réutilisés. Fermeture normale de l’overlay attend la vidange du worker sans bloquer le dispatcher.

## Bornes et erreurs

Maximum huit observations en cours et 64 Mio réservés aux quatre copies possibles de chaque lot (hors surface GDI, OCR et anciennes images relues). Les grandes images compatibles avec le format (jusqu’à 64 000 000 octets) conservent une à trois alternatives lorsque quatre dépasseraient le budget ; elles ne sont pas toutes refusées pour ce seul motif. Au-delà de la limite du format, refus avant copie. La file durable utilise un seuil d’admission de 256 fichiers / 512 Mio ; les observations déjà admises peuvent dépasser ce seuil d’au plus huit lots / 64 Mio. Les fichiers déjà présents, y compris les anciennes files plus volumineuses, ne sont jamais évincés. Reconnaissance lente ou confirmation ouverte n’arrête pas la persistance.

Admission refusée : message explicite invitant à garder la fiche ouverte, pas de fermeture automatique ; nouvelle tentative tant qu’elle reste visible. Une charge infinie avec une file finie ne peut garantir zéro perte si l’utilisateur ferme malgré la saturation. Erreur disque : copies gardées dans la mémoire bornée, sauvegarde réessayée toutes les 250 ms, lots non exposés à l’OCR. Une panne persistante suivie d’un arrêt forcé du processus peut perdre les copies jamais écrites ; aucune garantie contre panne matérielle ou coupure électrique. Les fichiers illisibles restent récupérables. Échec OCR/identité incertaine : image conservée, confirmation existante, pas d’enregistrement approximatif.

## Options écartées

Ring buffer de tout l’écran : coûteux en copies et RAM, conserve des images sans poisson et ne récupère pas une frame jamais acquise. Le producteur indépendant et la surface réutilisée offrent une solution plus simple ; le tampon borné ne garde que les apparitions visuellement reconnues. Une amélioration future ne sera justifiée que par des pertes mesurées avant détection.

Windows Graphics Capture et DXGI Desktop Duplication : pas de remplacement ni de gain revendiqué sans benchmark dans ce client. GDI ciblé reste mesurable et suffisamment rapide dans les essais. Aucun nouveau composant de capture GPU, consentement système ni dépendance WinRT/D3D ajouté.

OCR sur titre seul, suppression de la passe dorée, moteurs OCR parallèles : écartés pour cette livraison. Le délai d’affichage n’en dépend plus et le corpus ne prouve pas une précision équivalente. Pas de sélection de netteté sophistiquée : ordre récent d’abord, secours sur les autres images, contrôles métier existants préservés.

## Première cohorte réelle

`TestResults/capture-performance-live.json` : 121,35 s, 5 apparitions admises, 5 commandes Échap, 5 disparitions, 5 enregistrements, 0 fichier restant et 0 identifiant enregistré en double. Pas de lancer ni de direction automatique. Moyenne détection → envoi : 30,767 ms ; traitement total depuis observation : 548,876 ms. Capture native moyenne 1,128 ms et analyse visuelle 0,078 ms (3 887 frames). OCR/validation 116,632 ms et enregistrement 97,716 ms en moyenne. Pic working set 246 243 328 octets ; CPU processus 7 500 ms / 121,35 s, soit environ 6,18 % d’un cœur logique en moyenne. GPU non mesuré.

Cette cohorte a révélé une période réelle de 31,218 ms avec Task.Delay(16), d’où le passage au minuteur précis pour la seconde cohorte. Les commandes Échap se sont poursuivies sans perdre l’accès aux outils ; aucune frappe globale n’est utilisée.

Le délai depuis la VRAIE apparition dans la composition du jeu n’est pas directement connu : la mesure part du premier échantillon positif. La disparition est confirmée après trois absences et ne correspond pas à l’instant exact du rendu de fermeture. Les 5 prises ne permettent pas d’estimer une fiabilité universelle ni des percentiles de queue stables.

## Seconde cohorte réelle et résultat principal

`TestResults/capture-performance-live-precise.json` : 121,408 s, 9 observations admises, 9 commandes Échap suivies de 9 absences confirmées, 9 enregistrements, 0 fichier restant et aucun identifiant en double. Les 14 identifiants des deux cohortes sont présents dans la base personnelle et aucun autre enregistrement de même espèce/variante n’a été trouvé dans les trois secondes autour de ces identifiants. Le dénominateur est celui des apparitions DÉTECTÉES, pas celui de tous les poissons réellement pêchés : un taux de perte global ne peut en être déduit.

| Mesure | Moyenne | P50 | P95 | P99 | Effectif |
|---|---:|---:|---:|---:|---:|
| Acquisition GDI | 1,085 ms | 1,001 | 1,561 | 1,906 | 7 437 |
| Analyse visuelle légère | 0,078 ms | 0,070 | 0,115 | 0,220 | 7 437 |
| Intervalle entre frames (horloge TickCount, descriptif) | 16,323 ms | 16 | 16 | 32 | 7 436 |

Sur seulement neuf poissons, les statistiques descriptives du JSON ne sont pas des percentiles de queue fiables : délai détection → envoi Échap moyen **20,178 ms**, médiane 16,178 ms ; prétraitement 17,308 ms ; OCR Windows 92,767 ms ; validation 4,035 ms ; enregistrement/rafraîchissement Workspace 79,893 ms ; traitement total depuis observation 504,131 ms en moyenne. Le temps OCR/validation global de 116,034 ms comprend aussi la préparation de la validation, sans attente de confirmation sur cette cohorte.

**Le critère principal n’est pas le délai d’envoi.** Premier échantillon ne contenant plus les repères du résultat : 297 à 359 ms après première détection, moyenne **323,111 ms**, médiane 328 ms. La cohorte précédente était à 343,8 ms en moyenne. La baisse descriptive est donc environ **6,0 %** sur cet indicateur visuel, et **34,4 %** sur le délai d’envoi entre les DEUX ITÉRATIONS NOUVELLES (30,767 → 20,178 ms). Il ne s’agit pas d’une comparaison contrôlée avec l’ancien binaire. Les seuils de détection, le fondu et la résolution de TickCount influencent l’instant de première absence ; ce n’est ni le début physique exact de l’apparition ni la disparition totale des pixels.

La réduction demandée de **50–67 % du temps d’affichage n’est pas démontrée**. Aucun pourcentage ancien/nouveau en jeu ne peut être publié avec les données disponibles. Le plancher historique de délai utilisateur était 100 ms et le profil observé utilisait 100 ms ; le nouveau délai zéro supprime ce plancher, mais le remplacer par 20 ms pour annoncer 80 % de gain visible serait incorrect.

### Origine du délai visuel résiduel

Lecture hors ligne du bytecode déjà extrait du client local, sans mémoire/processus, modification ni redistribution. La fiche de prise autorise la fermeture par Échap ; le gestionnaire KeyboardEvent/ESCAPE appelle close sur le dialogue actif. Sa chaîne de classes rejoint la fermeture du gestionnaire de couche. La durée de fermeture est initialisée à **0,25 s**, et l’appel TweenMax de fermeture contient aussi un **delay de 0,25 s**, avec alpha cible zéro. Cette séquence est cohérente avec l’absence des repères après environ 300 ms, puis la fin du fondu plus tard. Il s’agit d’une explication par le code local et les échantillons, pas d’une mesure de fin d’animation ni de disponibilité pour un nouveau lancer.

Repères privés permettant de réexaminer la lecture : méthode ABC 4100 (canClosedByEsc), 1189 (gestion Échap), 4104/262/1200/5229 (chaîne de fermeture), 5222 (durée) et 5230 (fondu/délai). Les fichiers d’inspection restent exclusivement dans `.tools/qte-source`. Aucune instruction ou ressource propriétaire n’est incorporée au projet livré. Le client et ses paramètres d’animation n’ont pas été modifiés. Le spam de touches n’a pas été ajouté : il ne constitue pas une preuve de suppression de cette animation et compliquerait les gardes de contexte.

### Ressources et fiabilité

CPU processus : 10 875 ms / 121,408 s, environ **8,96 % d’un cœur logique** ; pic working set **244 514 816 octets** (233,2 Mio). Le doublement de cadence accroît le coût d’acquisition, sans croissance du pic mémoire par rapport à la première cohorte. Les deux cohortes rencontrent des poissons et une charge différents ; une compilation concurrente a également eu lieu, ce n’est pas un benchmark CPU/GPU contrôlé. Pas de mesure GPU. RAM de la file strictement bornée indépendamment du working set global du runtime/OCR.

Reconnaissance : **14/14 lots détectés et admis enregistrés**, 0 lot restant, 0 identifiant répété. Ni toutes les langues/DPI ni les poissons rares ou une session prolongée ne sont couverts. Les lancers et QTE ont été manuels ; aucune vente/équipement. Aucun comptage de tous les lancers réels n’a été fourni, donc aucune garantie zéro capture manquée avant détection.

## Vérifications et limites

- Première suite complète : 2 421 tests réussis. Après ajout des cas d’animation : 118 tests ciblés réussis. Après reconstruction complète forcée incluant les deux derniers tests de notification : **2 426 tests réussis**, aucun échec. Résultats finaux complémentaires dans TEST_REPORT.md.
- Tests 0/50/100/150/200/300/500 ms : conservation APRÈS admission en mémoire, pas preuve de détection d’une popup de 50 ms en jeu. Deux poissons identiques, cent lots successifs, ancien format, saturation RAM/disque, fichier corrompu, erreur temporaire de remplacement, absence de réécriture après consommation et arrêt du consommateur couverts.
- Première tentative du nouveau test de bandeau incomplet mal définie : effacer seulement 130 px laissait une géométrie compatible avec les décalages autorisés. Cas corrigé pour une section réellement manquante de 220 px ; seuils du détecteur inchangés. Toutes les phases d’animation réelles et tous les poissons ne sont pas prouvés.
- Essai de capture native sur fenêtre isolée initialement arrêté par perte de premier plan, conservé dans capture-performance-native.json. Le contrôle a refusé la capture, conformément aux gardes ; aucun résultat de performance natif n’en est déduit.
- Ancien contrôle UI global interrompu par raccourci QTE indisponible dans cet environnement. Vérification limitée à l’interface de capture ensuite réussie : huit contrôles et rendu inspecté, sans changer l’Auto-QTE.
- Charge système extrême, GPU, session de plusieurs heures, toutes langues/DPI et détection de panneaux entièrement apparus/disparus entre deux échantillons : non validés. Aucune promesse de zéro perte universelle.

## Fichiers et reproduction

Production : `GameVisualCapture.Result.cs`, horodatage de `CapturedPixels` et de la surface réutilisée, `LiveCatchMonitor.cs`, `CatchPanelCloser.cs`, `BufferedCatchInbox.cs`, `CalibratedCatchClosing.cs`, `ResultPanelVisual.cs`, paramètres `OverlayWindow.xaml` / `.Appearance.cs` / `.xaml.cs`.

Diagnostics : `App.CapturePerformance.cs`, `App.CaptureLiveCheck.cs`, routage `App.xaml.cs`, contrôles de capture `App.CaptureQteChecks.cs`, `tools/analyze-capture-performance.py`. Tests : `BufferedCatchInboxTests.cs`, `CatchPopupAppearanceTests.cs`, `CalibratedCatchClosingTests.cs`. Version dans Directory.Build.props, documentation et scripts de livraison documentés dans TEST_REPORT.md. Aucun pixel ni fichier personnel ajouté aux sources.

Commandes hors ligne : `scripts/build.ps1`, `scripts/test.ps1 -Filter 'FullyQualifiedName~BufferedCatchInbox|FullyQualifiedName~CatchCaptureInbox|FullyQualifiedName~CatchPopupAppearance|FullyQualifiedName~CalibratedCatchClosing|FullyQualifiedName~CapturePanelEvidence|FullyQualifiedName~FishingQte|FullyQualifiedName~Qte'`. Le mode `--capture-performance --batch <fichier privé .fcp> --report <json privé>` mesure le rejeu ; `--native` ouvre une fixture distincte qui doit avoir le premier plan. `--capture-qte-checks --capture-only --report <json>` vérifie uniquement les paramètres concernés. Le mode `--capture-live-check --data-dir <profil sauvegardé> --seconds 120 --report <json>` demande un essai réel expressément autorisé, avec lancers manuels et un seul Companion actif ; il enregistre les vraies prises et utilise temporairement Échap/délai zéro sans persister ces préférences.

Analyse : `C:/Python315/python.exe tools/analyze-capture-performance.py <rapports JSON>`. Statistiques du rejeu à 30 échantillons, P99 descriptif seulement ; cohortes réelles de quelques poissons : publier surtout effectifs et valeurs observées. Les rapports et sauvegardes sont privés, ignorés par Git.

## État de livraison et réserves

Version locale préparée **1.0.40**, publication autonome et installateurs construits. Vérifications du paquet autonome : persistance/sauvegarde/restauration SQLite sur profil isolé réussies ; huit contrôles des paramètres de capture et rendu inspecté. Les premières exécutions directes du bundle n’ont pas produit de rapport dans le bac à sable ; une extraction explicitement située sous `.tools/bundle-capture-check` et Start-Process -Wait ont ensuite donné des rapports Success=true.

La validation installation/mise à niveau/désinstallation `test-installer.ps1 -TestBuild` a été REFUSÉE par sa garde car une identité de test était déjà enregistrée. Elle n’a été ni effacée ni réinstallée ; l’ancien rapport d’installation n’est pas présenté comme preuve de 1.0.40. Installateurs construits, cycle d’installation 1.0.40 non validé. Installation personnelle et relance par Codex non effectuées après interruption du contrôle Windows. L’état d’une application éventuellement relancée par l’utilisateur n’a pas été modifié.

Deux dernières validations de notification manquaient dans une compilation incrémentale partie avant leur ajout : une reconstruction complète a été exécutée puis le TRX final vérifié, 2 426 tests dont ces deux noms. Toutes les mesures et les anciens échecs restent conservés. Une correction finale du mode diagnostic natif évite un code de sortie zéro sur perte de premier plan ; aucune modification supplémentaire du pipeline de jeu après le second essai. Les trois essais natifs sur fixture isolée ont échoué sur la garde de premier plan/activation interrompue ; aucun gain comparatif GDI ancien/réutilisé n’est revendiqué.

Revue de compatibilité finale : budget adaptatif au nombre de copies pour les grandes images, test 4200×1000 conservant trois vues sous 64 Mio ; retour au jeu après confirmation résolu uniquement au moment du choix utilisateur, sans dépendance de l’OCR à une fenêtre présente. Compilation de cette correction réussie ; preuve ciblée finale dans TEST_REPORT.md.

Dernier contrôle ciblé : **121 tests réussis**, cas grandes images et notifications présents dans le TRX. La dernière version personnelle lue sur disque reste 1.0.39.0 ; aucun installateur personnel n’a été exécuté par Codex pour cette évolution.
