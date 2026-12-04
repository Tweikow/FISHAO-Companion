# Rapport de tests

## Interface unifiée — dernier état vérifié

- Thème de scrollbar ajouté à toutes les vues : template WPF commun vertical/horizontal, PART_Track et commandes de pagination préservés. Compilation sans erreur/avertissement et 20 scénarios d'intégration réussis après ajout du thème. L'inspection visuelle spécifique du survol/glissement n'a pas été effectuée après l'interruption Échap.

- Compilation Release finale : réussie, **0 erreur / 0 avertissement**.
- **97 tests xUnit réussis**, 0 échec / 0 ignoré ; moteur OCR, données et opérations d'inventaire préservés.
- **Test WPF d'intégration : 20 scénarios réussis** (`TestResults/overlay-inline-ui.json`) : inventaire, personnalisation, les 14 modules, formulaire, confirmation imbriquée et retour pêche ; une seule fenêtre visible, contenu hébergé dans l'overlay, aucune fenêtre auxiliaire restante après fermeture des formulaires. Transparence, premier plan, géométrie compacte et préférences de taille vérifiés.
- **Contrôle visuel sur copie isolée du registre** : inventaire affiché dans le cadre sans bordure de l'overlay, boutons Retour/Pêche, mêmes transparence et en-tête. Clic sur Pêche vérifié : retour au dernier poisson et largeur compacte dans la même fenêtre. Aucun retrait ni vente du registre utilisateur durant les tests.
- Les sélecteurs de fichiers restent les dialogues Windows natifs ; les pages produit et leurs confirmations n'ouvrent plus de fenêtres séparées. Les erreurs avant création de l'overlay conservent une boîte système de démarrage.
- Un aperçu isolé a brièvement verrouillé la DLL pendant une compilation ; après fermeture, la compilation finale et les 20 scénarios ont réussi.
- Publication autonome finale et archive : réussies. Le contrôle du bureau a été interrompu par Échap avant la fermeture de l'ancienne application. Son EXE a été renommé en sauvegarde sans arrêter son processus, puis le nouveau a été publié au chemin habituel. Le raccourci reste valable. Le chargement de la nouvelle interface sur le registre réel nécessite de fermer l'ancienne instance et relancer le raccourci ; ce redémarrage n'a pas été effectué par les outils.

Les sections suivantes décrivent les étapes antérieures.

## Détection rapide et nouvel inventaire — dernier état

- Compilation WPF Release : réussie, 0 avertissement / 0 erreur sur le dernier passage.
- **97 tests réussis**, 0 échec / 0 ignoré. Ajouts : validation sur une image exacte, maintien des deux lectures en cas de nom approximatif, champs incomplets, confusion Bream/Brearn et lectures contradictoires ; retrait multiple transactionnel, vidage, doublons d'identifiants, conservation de l'historique et des tentatives, absence de fausses ventes, annulation persistante après réouverture et rollback d'une sélection invalide.
- Test réel du panneau : **Bream 35 cm, 21 XP**, repéré par le filtre visuel ; un seul événement sur quatre lectures, en 1 240 ms pour l'ensemble du test avec pauses de 160 ms. Ce temps n'est pas une mesure de latence de la boucle de production. Rapport : `TestResults/fast-recognition-final.json`.
- L'ancien OCR lisait « Brearn » et « Brécm » ; correction rn/m limitée aux espèces connues, rapprochement des lectures et rejet des noms contradictoires. Le nom peut être vérifié par lecture exacte ou consensus de deux prétraitements.
- Acquisition séparée de l'OCR : objectif d'intervalle 80 ms entre captures, file bornée de quatre images. Les images sont conservées temporairement en mémoire pour être analysées même après fermeture du panneau. Aucun fichier image écrit. La cadence réelle dépend de la durée de capture ; fermeture avant toute acquisition toujours non garantie. La fermeture rapide réelle par l'utilisateur n'a pas été mesurée durant ce test.
- **UI inventaire vérifiée visuellement et via accessibilité sur copie isolée** : quatre poissons, colonnes nom/variante/taille/valeur/date, cases visibles ; cocher une ligne passe le compteur à 1 et active le bouton de suppression. Aucune suppression du registre utilisateur n'a été effectuée par les outils.
- Suppression/vidage : confirmation demandée dans l'application, sauvegarde préventive, retrait de l'inventaire uniquement (Held=false), annulation du dernier lot. Les tests de mutation ont utilisé des bases temporaires.

Les sections suivantes conservent les validations des versions précédentes.

## Mise à jour automatique — état final du 30/11/2026

- Compilation Release de l'application : réussie, 0 erreur / 0 avertissement au passage vérifié. Publication win-x64 autonome réussie.
- **85 tests xUnit réussis**, 0 échec / 0 ignoré, dernier passage 905 ms (`TestResults/tests.trx`). Nouveaux tests : titre réel, confusion C/G, taille, ambiguïtés, Shiny textuel, XP inconnue, lectures stables, panneaux persistants, absence/réapparition, poissons identiques, redémarrage et sauvegarde transactionnelle de la signature.
- **Test OCR réel** : sur le panneau anglais du client, Bluegill 15 cm reconnu quatre fois ; **un seul événement** produit. Le moteur original ne reconnaissait pas la taille ; masque doré agrandi ajouté, puis test réussi (`TestResults/live-recognition-gold.json`). XP « IO » laissée inconnue.
- **Bout en bout sur le registre réel** : EXE lancé depuis le raccourci du Bureau, 2 captures d'origine `Ocr` enregistrées sans saisie : espèce 20 / 15 cm / 5 FB, puis espèce 64 / 52 cm / 17 FB. Vérification SQLite en lecture seule. Le registre contient 615 espèces et 1 230 prix. Il s'agit de captures réellement observées pendant que l'utilisateur jouait, pas de données de démonstration.
- Raccourci vérifié : `C:/Users/remyd/Desktop/FISHAO Companion.lnk`, cible `C:/Users/remyd/Documents/ChatGPT/FISHAO/dist/FishaoCompanion.exe`.
- Aucun bouton de session sur l'overlay ; compteurs quotidiens automatiques, une instance par registre.
- Contrôle visuel final arrêté par la touche physique Échap. Aucun autre contrôle du bureau effectué ensuite. L'application reste lancée. Les captures en base prouvent l'enregistrement automatique ; la dernière inspection visuelle n'a pas été terminée.
- Limites : panneau anglais normal validé sur ce PC ; autres langues/résolutions/DPI/Shiny non validés sur client réel, panneau tronqué/fermé trop vite non garanti. Pas de test prolongé CPU/mémoire. Aucun clic ni touche de pêche envoyé au jeu.

Les passages ci-dessous conservent le rapport de la version initiale ; les statuts ci-dessus décrivent la version courante.

Dernier état vérifié : 30 novembre 2026. Ce fichier est complété avec les vérifications finales avant livraison.

- Compilation de la solution après refonte overlay et dialogue d'inventaire : **réussie, 0 erreur, 0 avertissement**, 8,28 s sur ce passage sans restauration. Publication autonome finale et scripts vérifiés séparément.
- xUnit final par `scripts/test.ps1` : **64 tests réussis**, 0 échec, 0 ignoré, 626 ms sur le dernier passage. Résultat brut : `TestResults/tests.trx`.
- Couverture fonctionnelle : statistiques marché, égalités/prix constants, données insuffisantes, trous de dates, variantes, médianes/moyennes mobiles ; disponibilité inconnue, niveaux, accès spéciaux, saisons et horaires de nuit ; simulateur/coûts/devises ; recherche approximative et ambiguïté ; déduplication de panneaux ; migrations, intégrité et validation d'import, persistance, sauvegarde/restauration, CSV/JSON, ventes atomiques et notifications ; HTTP 404, restrictions robots, cache, Retry-After, annulation ; import du véritable seed et géométrie NaN/Infinity.
- EXE autonome final publié : lancé sans interface avec `--smoke-test`, code retour **0** ; 180 espèces / 200 prix importés, capture persistante, paramètres persistants, sauvegarde/restauration validées. Résultat final : `TestResults/smoke-final.json`. Ce test ne valide pas le comportement Win32 de l'overlay.
- UI via skill computer-use : tableau de bord et marché affichés, navigation FishDex/Optimiseur/Zones/Appâts/Équipements/Inventaire/Progression/Calendrier/Statistiques/Assistant/Alertes/Paramètres vérifiée, formulaire de capture ouvert. Deux défauts visuels repérés et corrigés dans les sources, nouvelle inspection à effectuer.
- Régression utilisateur : démarrage avec identifiants d'appâts homonymes corrigé et couvert par le test du seed. Erreur JSON à la fermeture corrigée par snapshot dans Closing et normalisation des valeurs non finies, avec tests de régression. La fermeture de la fenêtre détaillée corrigée a été commandée sans nouvelle erreur observée ; la fermeture/relance du nouvel overlay reste non vérifiée.
- Audit final explicite `dotnet list FishaoCompanion.sln package --vulnerable --include-transitive --no-restore` : **aucun package vulnérable signalé sur les 4 projets** par les sources NuGet disponibles le 30/11/2026. Les premières versions vulnérables ont été remplacées. Certaines restaurations sous restriction réseau ont produit NU1900 : ces erreurs d'accès ne constituent pas un audit propre et sont distinguées du contrôle final connecté.
- OCR manuel de la maquette fournie : **réussi**, 109 ms pour ce passage ; nom Giant Oarfish, taille 245 cm et valeur 477 FB présents dans le texte brut, erreurs sur d'autres chaînes. Résultat : `TestResults/ocr.json`. Pas de benchmark ni de taux de précision sur le véritable client.
- Nouvel overlay sans bordure, personnalisation, mode traversant et raccourcis : **implémentés, compilation et publication via scripts/publish.ps1 réussies, validation manuelle restante**. Le contrôle du bureau a été arrêté par la touche physique Échap avant leur inspection finale. Aucun test de clic n'a été envoyé au jeu. Une première publication a été bloquée par le processus isolé de test verrouillant l'EXE ; après identification et arrêt de ce seul processus, la publication a réussi.
- Pipeline OCR avancé, multi-écran, DPI variés et plein écran exclusif : **non testés**. OCR en direct non activé faute de calibration.
- Performances CPU/mémoire prolongées et benchmarks OCR représentatifs : **non mesurés**. Aucun objectif CPU/mémoire n'est déclaré atteint.

## Synchronisation réelle de l’inventaire — dernière vérification
- 106 tests xUnit : validation d’instantané 1/multipage, refus des lectures partielles/inconnues/dupliquées et quantités invalides, remplacement/idempotence, sauvegarde, historique/tentatives/ventes préservés, capture arrivée pendant la confirmation, ancien instantané et annulation du retrait après synchronisation.
- 20 scénarios d’interface intégrée : même fenêtre, navigation, dialogues, géométrie et transparence. Contrôle supplémentaire : stock importé exclu de l’historique/statistiques, garde visuelle Fish sur image synthétique. Résultat `TestResults/inventory-sync-ui.json`.
- Lecture réelle locale : `TestResults/inventory-words-final.json` : page 1/1, six fiches, Barbel normal × 2. Lecteur Windows avec langue utilisateur de secours ; champs courts prétraités et accompagnés de libellés hors zone source.
- Six fiches consultées dans le client : Barbel 2, Bitterling 9, Bluegill 51, Common Carp 14, Bream 14, Common Nase 68. Import transactionnel de 158 poissons réussi (`TestResults/real-inventory-import.json`). Tailles et dates de pêche non disponibles : laissées inconnues, date libellée « Observé ».
- Parcours complet déclenché par le bouton, changements de pages réels et Shiny : non validés sur client réel. Le contrôle Windows a été interrompu à nouveau par Échap avant ce test ; aucun succès de bout en bout du scanner n’est annoncé. Tests multipages limités aux données et gardes synthétiques.
- Aucun clic de vente, équipement, utilisation ni pêche. Aucune image enregistrée en usage normal. Trois petits champs PNG produits uniquement via option explicite de diagnostic, hors livraison et données versionnées.

Publication finale : scripts/publish.ps1 réussi. EXE autonome : 169 635 888 octets. Test de persistance et sauvegarde/restauration de cet EXE réussi, 615 espèces et 1 230 prix (TestResults/inventory-release-smoke.json). Archive vérifiée : empreinte de son EXE identique à celle de dist/FishaoCompanion.exe. Le processus personnel encore ouvert est une ancienne version : fermer puis relancer le raccourci pour utiliser le nouveau bouton.

## Correction de reconnaissance des noms — 30/11/2026
Validation des noms renforcée : conservation des lectures originale et prétraitée, extraction du titre même collé au libellé de contexte, rapprochement avec le nom complet dans la description de la même fiche. Accord de deux titres approximatifs distincts accepté uniquement si chacun désigne la même espèce unique avec une marge suffisante ; conflits refusés. Un titre absent peut être remplacé par un nom explicite au début de la description, jamais par une mention incidente. Deux lectures stables par fiche, jusqu’à huit tentatives ; observation retentée pendant les transitions de redimensionnement. Aucun remplacement partiel.

Régression réelle corrigée : Bitterling (titre lu BITTERUIbEI), Bluegill (}LUEGIL / BLLŒGIUL), Common Nase (titre prétraité collé au libellé Fish). Parcours complet réel via le bouton réussi : deux passages identiques sur les six fiches de la page 1/1, 167 poissons (Barbel 2, Bitterling 11, Bluegill 53, Common Carp 15, Bream 14, Common Nase 72). Confirmation validée dans le registre isolé, stock affiché 167 / 1 223 FB aux prix wiki ; lecture appliquée au registre personnel avec sauvegarde. Fichier de preuve : TestResults/verified-inventory-applied.json, instantané privé sous .tools/verified-inventory.json (non livré).

123 tests passent, dont vérification de la résolution exacte des noms du catalogue de 615 espèces, erreurs réelles, ambiguïtés et stabilisation. Cela ne constitue pas un benchmark OCR des 615 espèces. La navigation sur un véritable inventaire multipage et les autres DPI/langues/Shiny restent à valider ; tests de complétude multipage du moteur conservés.

Livraison du correctif : publication autonome réussie, 20 scénarios UI réussis (TestResults/inventory-names-ui.json), test de persistance/sauvegarde de l’EXE réussi (TestResults/inventory-names-release.json), empreinte de l’EXE archivé identique à celle de l’EXE publié. Overlay personnel relancé puis vérifié visuellement : 167 poissons, 1 223 FB, état AUTO ACTIF, dernier poisson Common Nase 35 cm conservé. Aucune saisie de captures inventée et aucune vente effectuée dans le jeu.

## Overlay limité à l’écran de droite — 30/11/2026
L’overlay choisit le moniteur actif le plus à droite (coordonnées physiques Windows) et utilise sa zone de travail, pas le bureau virtuel ni le seul écran principal. `OverlayDisplay` énumère les moniteurs ; conversion en unités WPF selon le DPI courant. `WindowGeometry.FitOverlay` limite taille/position au rectangle choisi. Ouverture d’inventaire/outils/formulaires, retour pêche, préférences, déplacement et redimensionnement appliquent cette contrainte. Le hook WM_WINDOWPOSCHANGING borne aussi le rectangle physique avant le déplacement/redimensionnement ; réévaluation lors des changements d’écrans/DPI. Le retour à la pêche restaure la géométrie compacte dans ce même écran.

Validation : 130 tests automatisés passent, dont séparation des écrans, anciennes coordonnées à gauche, coordonnées négatives, zone étroite, décalage vertical/barre des tâches et conversion à 125 %. 24 scénarios UI exécutés sur la configuration réelle passent, avec contrôle du rectangle natif entièrement inclus dans le moniteur droit à chaque vue. Zone droite relevée : 0,0,3440,1392 pixels. Résultat : TestResults/right-display-ui.json. Les données de poissons ne sont pas modifiées par ce correctif.

Correctif écran droit livré : EXE autonome publié et test de persistance/sauvegarde réussi (TestResults/right-display-release.json). Overlay personnel redémarré ; ouverture réelle de son inventaire vérifiée visuellement avec les colonnes et boutons intégralement visibles. Les 170 poissons et leur total de 1 232 FB sont conservés. Le contrôle natif des 24 scénarios confirme le confinement à la zone de droite.

## Synchronisation : pause et reprise du premier plan — 30/11/2026
Le passage de l’overlay au jeu ne provoque plus un arrêt immédiat. `GameForegroundGate` exige 250 ms de premier plan stable et attend jusqu’à 30 secondes à chaque reprise ; progression avec décompte, annulation explicite conservée. `InventoryGameSync.WaitForFrame` réidentifie la fenêtre, suspend capture/navigation hors jeu et retente si le focus change entre vérification et acquisition. Les clics sont revérifiés immédiatement avant envoi et leurs coordonnées sont recalculées sur une image fraîche après une pause. Une page effectivement modifiée reste refusée ; aucun remplacement partiel.

Lecture du panneau renforcée quand Windows omet ou tronque INVENTORY : seconde lecture agrandie ; sinon repère géométrique fondé sur Fish + au moins deux libellés latéraux et les couleurs du panneau. Le nom/quantité ne sont jamais déduits de ce repère. Description explicite acceptée si un titre long est absent (Honeycomb Cowfish), mentions incidentes ou ambiguës refusées.

Validation réelle : bouton lancé, pause hors jeu observée avec décompte et bouton Annuler toujours disponible, reprise puis deux parcours identiques des pages 1/2 et 2/2. Onze espèces / 181 poissons, confirmation validée dans le profil isolé puis instantané appliqué au profil habituel avec sauvegarde. Preuves privées : TestResults/focus-multipage-scan.json et focus-personal-inventory.json ; aucun contenu personnel ajouté à l’archive. Les captures historiques restent conservées.

138 tests automatisés passent, dont bascule de focus, stabilité avant lecture, perte entre vérification et acquisition, décompte/limite et fluctuations répétées ; tests de reconnaissance et de complétude multipage conservés. Ce résultat valide les deux pages actuelles, pas toutes les langues/DPI/variantes possibles.

Vérification finale : 138 tests passent sur les sources finales ; 24 scénarios UI réussis (TestResults/focus-ui-final.json), dont confinement au moniteur droit. Deux pages du véritable client validées sur deux parcours identiques : 11 espèces / 181 poissons, 1 332 FB aux prix wiki. La copie de test a été fermée après transfert de l’instantané au registre personnel. La pause hors jeu a gardé la lecture active avec décompte, puis reprise vérifiée jusqu’au résultat complet.

## Nouveau Marché dans l’overlay — 30/11/2026
`MarketView` remplace le marché détaillé de ToolsView : accès direct depuis l’accueil, 615 espèces, recherche, zone et appât combinables, Normal/Shiny, tri nom/prix/rareté/min/max, remise à zéro, actualisation conservatrice. Clic simple ou Entrée sur une ligne : `MarketFishView`, fiche dans le même cadre, retour conservant les filtres. `PriceHistoryChart` : périodes 7/30/90 jours/tout, axes, points survolables, lignes uniquement entre jours consécutifs, relevés consultables. Fenêtre toujours contrainte à l’écran droit ; taille compacte restaurée au retour.

Min/max : calculés sur l’historique local des prix publics réellement observés, variante séparée, avec nombre de jours et dates de couverture. Une seule journée existe actuellement : point unique et texte explicite, aucune courbe ni extrême antérieur inventé. Aucune archive historique consultable n’a été trouvée dans les pages publiques vérifiées. Taux de capture chiffré non trouvé : « Non publié », jamais déduit des étoiles. Les 47 multiplicateurs de rareté explicitement publiés sont importés depuis les pages publiques conservées ; ce sont des raretés relatives, pas des probabilités.

Catalogue enrichi (révision de seed 3, schéma SQLite inchangé) : `Fish.RarityMultiplier` facultatif, borné et sourcé par la fiche. Découpage des zones corrigé pour conserver les virgules à l’intérieur des parenthèses (Palm island et ses lieux). Valeurs des prix et horodatages du seed conservés ; sauvegarde avant mise à niveau, prix personnels plus récents préservés.

Validation : 151 tests automatisés passent. 30 scénarios UI passent : filtres combinés, fiche/retour, conservation des filtres, graphiques zéro/un/trois points et jours manquants, géométrie/transparence/confinement au moniteur droit. Inspection visuelle de la liste et de la fiche réalisée ; filtres Laketown + Dough et ouverture d’Acanthodes constatés. HTTP 403 rencontré pendant l’actualisation du site : relevés conservés, message utilisateur simple, aucune tentative de contournement. L’avertissement NU1900 du bootstrap concerne un audit NuGet non accessible, pas un test de sécurité réussi.

Marché livré : publication autonome réussie ; test de persistance/sauvegarde de l’EXE réussi (TestResults/market-release.json), 615 espèces / 1 230 prix. Empreinte de l’EXE archivé identique à l’EXE publié. Overlay personnel relancé, nouvelle page Marché ouverte via le bouton d’accueil et inspectée visuellement : liste A→Z, filtres, prix/min/max, rareté relative et explications d’historique visibles. Les 186 poissons du registre sont conservés.

## Installateur Windows — 30/11/2026

Compilation Inno Setup 6.7.4 réussie via `scripts/build-installer.ps1`. Artefact : `dist/FishaoCompanion-Setup-Windows-x64.exe`, version 1.0.0.0, 49 849 840 octets. Signature du compilateur téléchargé valide, éditeur Pyrsys B.V. ; installateur produit non signé.

`scripts/test-installer.ps1` exécuté avec succès : installation puis réinstallation silencieuses dans un répertoire isolé avec espaces, EXE et seed installés identiques à la publication, aucun .db/.db-wal/.db-shm/.pdb/.zip ni ancien EXE, démarrage autonome réussi avec persistance et sauvegarde/restauration, désinstallation réussie et inscription de désinstallation retirée, fichier utilisateur non géré préservé. Aucun raccourci créé pendant le test (`/NOICONS /TASKS=""`), overlay personnel non remplacé. Rapports : `TestResults/installer-validation.json`, `installer-app-smoke.json` ; journaux installation/mise à jour/désinstallation associés. Les raccourcis sont configurés et acceptés par le compilateur, sans test de création sur le Bureau personnel. Aucun test sur un second PC ni certificat de signature. Code de l'application inchangé : pas de nouvelle exécution des 151 tests métier ni des 30 scénarios UI déjà validés pour la publication emballée.

## 01/12/2026 — 1.0.1, captures et prix
Compilation Release : zéro erreur/zéro avertissement. 169 tests passent (TestResults/tests.trx), dont 615 noms avec trait vertical ajouté, DABI/DABL/DAB1 en présence de Dace, consensus, séquences après saturation, panneaux décalés, refus de page non officielle/partielle, préservation après 403, absence de dépendance catalogue/zones/appâts, cache du jour précédent. 30 scénarios UI passent (TestResults/overlay-dec01-ui.json).

Test réel sans pêche/clic de gameplay : Common Nase 29 cm, 12 XP, quatre lectures reconnues, quatre repérages visuels vrais et un seul événement, 1 026 ms au total (TestResults/capture-dec01-live.json). Un premier essai hors premier plan a été refusé comme prévu. Le premier essai au premier plan a révélé le décalage visuel en fenêtre ; repérage corrigé et retesté. Aucun panneau DAB réel fourni : test de régression texte uniquement.

HTTP réel : robots 200, marché 403 avec l'agent déclaré de l'application. Aucun contournement de protection. Navigateur intégré normal, visible, profil séparé : import réussi de 1 230 prix, observation 01/12/2026 13:41 UTC (TestResults/market-browser-live.json). Aucune entrée dans un CAPTCHA, aucun accès privé ou lecture de cookies. La publication normale conserve ses limites documentées ; l'essai antérieur d'obfuscation n'est pas activé et aucun certificat de signature n'est disponible.

Validation de livraison 1.0.1 : l'EXE autonome importe 1 230 prix via WebView2, dans une unique fenêtre overlay (TestResults/market-browser-release.json). Parcours visuel réel bouton -> lecteur intégré -> Retour : prix du 01/12 et deux journées d'historique affichés. L'installateur de test possède une identité séparée pour préserver l'installation utilisateur ; installation, réinstallation, empreintes, démarrage/persistance/sauvegarde, désinstallation et préservation de fichier passent (TestResults/installer-validation.json). Setup final : 50 097 090 octets, version 1.0.1.0, SHA256 E98F61F1EB6CBE9E82ACDDA57FCC1CD124BFFC10FB0599F47F26AEFB03961BCB. Mise à jour réelle du Companion installé réussie ; empreinte de l'EXE installé identique à la publication ; 214 poissons toujours affichés après redémarrage, sans doublon du panneau resté ouvert. Journal TestResults/installer-personal-update-dec01.log. Aucun certificat de signature, aucune obfuscation activée dans cette publication.

Dernier contrôle sur le Companion utilisateur installé : la page Marché affiche bien les prix du 01/12 à 14:49, 615 espèces, deux journées d'historique et « 1230 prix lus sur la page publique ». Confirmation visuelle/accessibilité après interaction de l'utilisateur ; aucune action de gameplay effectuée. L'inventaire personnel n'a pas été remplacé par le profil de test.

## 1.0.2 — Actualisation discrète
Test réel de `Workspace.UpdateMarket` depuis une liste filtrée : 1 230 prix lus, aucune erreur, Marché toujours chargé et hébergé dans l'overlay, filtres préservés et une seule fenêtre visible (`TestResults/market-background-live.json`). Le contrôleur WebView2 est rendu invisible avant toute navigation, sans vue navigateur WPF. Challenges refusés, pas de simulation d'interaction ni de modification d'agent. Compilation : zéro erreur/avertissement ; 30 scénarios d'interface passent (`TestResults/overlay-background-ui.json`). Historique/min/max inchangés dans leur définition : observations réelles seulement.

Livraison 1.0.2 validée : EXE autonome, 1 230 prix importés en arrière-plan, MarketRemainedVisible/FiltersPreserved/SingleWindow vrais (TestResults/market-background-release.json). 169 tests automatisés réussis et 30 scénarios UI. Installateur testé sous identité isolée : installation, réinstallation, empreintes EXE/seed, démarrage/persistance/sauvegarde, désinstallation et préservation de fichier réussis. Mise à jour utilisateur appliquée et relancée ; version 1.0.2.0, EXE installé identique à la publication. Journal TestResults/installer-background-personal.log. Setup : 50083668 octets, SHA256 91B6CD6A266B425E054E0315428B70B992DD7055DDF81232BB59990A268B718E. Aucun certificat disponible ; cette publication n'active pas l'essai de protection de code non validé.

## 1.0.3 — Tri et variation
Compilation Release sans avertissement ni erreur. TestResults/market-sort-ui.json : succès, 36 vues/scénarios, tris numériques croissants/décroissants du prix actuel/min/max et tris alphabétiques du nom/zone/appâts, ordre conservé au retour de fiche. Première vérification a révélé que le remplacement d'ItemsSource effaçait les glyphes : état de tri rendu indépendant du contrôle, glyphes appliqués après remplacement ; vérification complète suivante réussie. Transparence, écran droit, filtres, graphiques et fenêtre unique toujours validés.

Livraison 1.0.3 : EXE autonome vérifié par les 36 scénarios UI, dont tris numériques et texte et ordre conservé. Installateur test : installation/réinstallation/démarrage/persistance/sauvegarde/désinstallation réussis (installer-validation.json). Setup final : 50122095 octets, SHA256 FC2C8ECA06BA8D519C94B15F13AEE8E665569F36D6426E41F0E11E58EA6421CA. Mise à jour utilisateur appliquée et relancée ; empreinte installée identique à la publication. Contrôle visuel : variation positive agrandie (18 px semi-gras, +59 %), colonne Prix actuel cliquée réellement, ordre croissant et menu synchronisé constatés ; variations négatives rouges définies dans RefreshState, pas de capture négative réelle affichée pendant ce contrôle. Marqueur de tri explicite ▲/▼ ajouté au thème puis EXE autonome revérifié avec 36 scénarios. Aucun inventaire remplacé. Les 169 tests métier n'ont pas été réexécutés pour ces changements de présentation.

## 1.0.4 — Validation de la reconnaissance d'inventaire
Compilation sans erreur ni avertissement. 2 032 tests passent (TestResults/inventory-upgrade.trx). Corpus : 615 espèces, sept cas de nom/corroboration/contradiction, trois suppressions de lettre et un titre tronqué par espèce, soit 6 765 scénarios de lecture ciblés, plus les tests antérieurs et régressions réelles. Un titre endommagé peut être refusé mais ne doit jamais être associé à une autre espèce. Les tests de corpus sont textuels, pas 6 765 captures photographiques.

Cas réels observés et corrigés : Common Carp (description explicite), Honeycomb Cowfish lu G@WFISH, Smooth Trunkfish réduit à TRUNKFISH, Mirror Carp dont la description compare Common Carp, Common Nase réduit à NASE. Un essai hors premier plan s'est arrêté comme prévu, sans action ni import. Après correction générale des titres tronqués et de la notion d'espèce principale dans la description, Scan sans callback de confirmation réussit deux passages complets identiques : pages 1/2 et 2/2, 13 espèces, 240 poissons (TestResults/inventory-identity-full.json). Aucun remplacement de l'inventaire personnel pendant ces essais.

Interface : confirmation ciblée acceptée et annulée dans l'unique overlay, aucune modification de stock par la confirmation seule ; 38 scénarios d'interface validés (TestResults/inventory-identity-ui.json). La confirmation de secours ne réutilise un choix que pour la même page/fiche, quantité/variante et empreinte de vignette, au cours du scan ; aucun alias ni image privée persisté. Les quantités illisibles, pages changeantes ou vrais conflits entre deux passages restent refusés. Aucune garantie universelle sur tous les DPI/langues/graphismes ; aucun choix forcé du plus proche.

Livraison 1.0.4 : 50098243 octets, SHA256 199ED1D42895F7C83A9236D9F19C54C0BC1AC260E514F00FA56FFFCFC9C243BC. Installateur test : installation, mise à jour, empreintes EXE/seed, démarrage/persistance/sauvegarde, désinstallation et préservation de fichier réussis (installer-validation.json). Setup final appliqué au Companion installé, version 1.0.4.0 et empreinte identique à la publication, puis relancé (installer-identity-personal.log). Inventaire personnel conservé ; aucun instantané de test appliqué. 2 032 tests et 38 scénarios d'interface passent, lecture réelle de 13 espèces / 240 poissons / deux pages par deux passages identiques. Signature numérique toujours absente, aucune protection de code non validée activée.

## 1.0.5 — Écrans et confirmations répétées
Compilation sans erreur/avertissement. 2 048 tests passent (TestResults/multi-memory.trx). Nouvelles vérifications : nom distinctif ANCHOVY, préfixe EUROPEAN rejeté seul, suffixe partagé rejeté, identité mémorisée après rechargement du profil, changement de titre/vignette/variante refusé, conflit entre choix conservés refusé. L'empreinte inclut chaque pixel quantifié des deux régions et leurs dimensions ; aucune image n'est persistée. Le test UI modifie le pixel de quantité sans modifier les empreintes, puis un pixel du titre et de la vignette et exige des empreintes différentes.

TestResults/multimonitor-ui.json : 40 scénarios réussis, deux écrans physiques utilisés, déplacement natif, ouverture du marché à gauche conservée et agrandissement vers la droite, déplacement d'une page puis retour compact sur le moniteur de destination. Les modes DPI 125/150/200 % sont couverts par calcul ; pas de validation sur matériel ayant des DPI mixtes. Essais de souris avec sky : destination hors fenêtre refusée par l'outil, essais près du bord provoquant l'accrochage Windows ou aucun transfert ; aucune réussite manuelle de glissement entre écrans annoncée. La suppression de la contrainte du hook natif et la suspension des limites pendant la boucle native sont testées par l'application.

Sur l'image fournie, le nom lisible humainement est EUROPEAN ANCHOVY, quantité 1. Le texte brut OCR de la machine de l'ami n'est pas fourni : ne pas inventer une lettre précisément confondue. La limitation de mémoire précédente est confirmée par le code : choix limité au scan, donc répétition possible au scan suivant. La nouvelle version mémorise uniquement les confirmations explicites effectuées à partir de cette version ; elle ne peut pas récupérer rétroactivement les empreintes jamais enregistrées.

Finition 1.0.5 : mémoire visuelle recalée sur un décalage commun maximum de deux pixels pour le titre et la vignette, sans seuil de ressemblance. Toutes les positions compatibles doivent désigner une seule identité, sinon confirmation nécessaire. Test UI sur image synthétique texturée avec repère décalé, quantités exclues et modifications de titre/vignette détectées. Dernière suite : 2 049 tests automatisés réussis et 40 scénarios UI sur deux moniteurs. Les images synthétiques vérifient les empreintes, pas la fiabilité OCR d'une photo inconnue.

Livraison finale 1.0.5 : EXE autonome vérifié, 40 scénarios passent sur deux moniteurs (multimonitor-release-ui.json), 2 049 tests automatisés réussis (multi-memory.trx). Installation/réinstallation/démarrage/persistance/sauvegarde/désinstallation testés sous identité isolée (installer-validation.json). Setup final : 50126285 octets, SHA256 B96AB54F18E8713B15A853D461EFC79B463528D8FB23704300124C3F6751F207. Installation utilisateur mise à jour et relancée en 1.0.5.0, empreinte de l'EXE installé identique à la publication (installer-multi-memory-personal.log), inventaire conservé. Aucune mémoire visuelle ni donnée personnelle incluse dans l'installateur. Les nouvelles confirmations sont persistées ; les anciennes sans empreintes ne peuvent pas être récupérées. Détail repliable de la lecture ajouté à la confirmation : raison du refus et texte effectivement reconnu.


## Scan rapide avec vérification immédiate — 01/12/2026, version 1.0.6

Le scanner parcourt chaque page une seule fois et exige deux lectures fraîches consécutives de chaque fiche : même espèce, variante et quantité. Une sélection différente réinitialise la vérification. La quantité, le titre et la description sont relus ; seuls les repères statiques du panneau sont réutilisés tant que leurs pixels concordent (titre Inventory, onglet Fish actif, compteur de page, taille/fenêtre/origine). Aucun nom ni quantité de la fiche précédente n'entre dans ce cache. Un changement impose une nouvelle localisation complète. Le premier plan est stabilisé à l'acquisition ou à la reprise, sans ajouter 250 ms à chaque capture. Les clics restent précédés d'une capture et des contrôles de panneau, page, grille, premier plan et fenêtre sous le pointeur.

Mesure privée sur le client anglais actuel : ancien exécutable 1.0.5, 57 299 ms ; nouveau parcours, 7 544 puis 7 418 ms au total (démarrage compris), 13 espèces / 240 poissons / 2 pages, 32 lectures OCR par parcours. Trois résultats optimisés sont strictement identiques aux pages du relevé initial, sans confirmation humaine. Objectif 5–10 s atteint sur cet inventaire ; durée non garantie sur davantage de pages, une autre machine, un autre DPI ou une fiche nécessitant des reprises. Les lectures incertaines gardent les reprises renforcées et la confirmation ciblée ; aucune identité n'est forcée pour tenir le délai. Le remplacement reste soumis au récapitulatif utilisateur et conserve l'historique.

Preuves privées non livrées : TestResults/inventory-speed-baseline-time.json, inventory-fast-time-2.json, inventory-fast-time-3.json et les instantanés associés. Validation : 2 050 tests métier réussis (inventory-fast.trx), 40 scénarios interface réussis (inventory-fast-ui.json), dont contrôle supplémentaire des repères modifiés, exclusion des noms/quantités du cache et invalidation après déplacement/changement de fenêtre. Ces tests ne constituent pas une garantie OCR universelle.

Validation finale de publication 1.0.6 : dist/FishaoCompanion.exe, 6 114 ms au total (5 474 ms dans le scanner), 13 espèces / 240 poissons / 2 pages strictement identiques au relevé initial ; preuve privée TestResults/inventory-fast-release-time.json.

Installateur 1.0.6 : test isolé réussi (TestResults/installer-validation.json) : installation, mise à niveau, contenu vérifié, aucune base personnelle incluse, smoke test, désinstallation et conservation des fichiers non gérés.

## Livraison 1.0.6 — scan inventaire accéléré (01/12/2026)

Setup à partager : dist/FishaoCompanion-Setup-Windows-x64.exe, 50 119 582 octets. SHA-256 : 49B8770F3658172BE970027426C41890B4F574CDCD198B3E98D5BB24D88F1EAD (fichier .sha256 adjacent). Version personnelle mise à niveau et relancée ; empreinte de l'exécutable installé identique à la publication. Le setup reste non signé, aucun certificat disponible. Mesure réelle finale : 6,114 secondes pour 13 espèces / 240 poissons / 2 pages, résultats identiques au relevé initial de 57,299 secondes. Double lecture immédiate par fiche. Tests : 2 050 métier, 40 scénarios interface, cycle installateur isolé réussi. Aucune base ni capture personnelle dans le setup.

## Inventaire regroupé — version 1.0.7, 01/12/2026

Une ligne par espèce et variante (Normal/Shiny séparés), quantité, taille ou plage des tailles connues, prix unitaire, valeur totale et pourcentage de variation publié avec le dernier prix du marché. Rouge si négatif, vert si positif, gris si nul ou absent (—). Ce pourcentage n'est ni une prévision ni un taux de capture ; aucune variation inventée quand la source ne la publie pas. Les dates et le nombre de tailles connues sont disponibles au survol ; * indique des tailles partiellement connues. Totaux et sélection comptent toujours les poissons individuels, pas les lignes.

Regroupement uniquement à l'affichage : aucune migration ni suppression de captures. Une case sélectionne tous les poissons du lot ; suppression/vidage confirmés et annulation conservés. Une vente déclarée permet de choisir une quantité du lot et un revenu total réel ; Store.DisposeInventory réalise la sortie et les écritures de vente dans une transaction. Répartition entière du revenu entre captures, reste inclus, somme exacte conservée ; aucun clic de vente envoyé au jeu.

Validation : 41 scénarios interface réussis (TestResults/inventory-groups-ui.json), dont lots de 12 normaux/3 Shiny, sélection de tous les identifiants, persistance de la sélection au rafraîchissement, prix totaux, tailles mixtes et couleurs/absence de variation. Tests de vente par lot ajoutés : revenu total exact, autres poissons conservés, rollback complet si un poisson manque, dédoublonnage et entrées invalides.

Validation 1.0.7 : 2 054 tests métier réussis, zéro échec (TestResults/inventory-groups.trx) ; 41 scénarios interface réussis (inventory-groups-ui.json).

Installateur 1.0.7 validé : installation/mise à niveau, empreintes, exclusion des données personnelles, smoke test et désinstallation/conservation des fichiers non gérés réussis (TestResults/inventory-groups-installer-test.log).

## Livraison 1.0.7 — inventaire par lots

Installateur : dist/FishaoCompanion-Setup-Windows-x64.exe, 50 118 552 octets. SHA-256 C54DFA210946A6D45F5E1CC27F53923E81073CBF9A8BFCF2E2CD2890D5F44F86. Version 1.0.7 installée et relancée, empreinte de l'exécutable conforme à la publication. Inventaire personnel affiché après redémarrage : 241 poissons, comme avant la mise à niveau. 2 054 tests métier, 41 scénarios interface et cycle installateur isolé réussis. L'ouverture manuelle de la liste par l'outil de contrôle a été refusée après détection d'entrée utilisateur ; ne pas la présenter comme une inspection visuelle finale de la liste personnelle. La vue regroupée et ses couleurs sont vérifiées dans les scénarios interface isolés. Setup non signé, aucune base ni capture personnelle incluse.

## Correctif du fond de l'inventaire — 1.0.8, 01/12/2026
Le RowStyle local ajouté en 1.0.7 pour les infobulles empêchait le fond des lignes de reprendre le thème sombre du DataGrid. Il est supprimé ; les infobulles sont maintenant liées dans LoadingRow, sans modifier le style des lignes. Couleurs communes RowBackground #1C2937 et AlternatingRowBackground #202F3E conservées, texte clair et pourcentages colorés.
Validation : compilation réussie ; 42 scénarios interface réussis (TestResults/inventory-theme-ui.json), dont contrôle des propriétés Background/Foreground de lignes réellement créées par WPF, en plus du regroupement et des pourcentages. Aucun changement de données ou de logique métier.

Livraison du correctif 1.0.8 : installée et relancée, empreinte de l'exécutable conforme à dist. Stock personnel affiché après redémarrage : 243 poissons, inchangé depuis avant mise à niveau. Setup final de 50 107 870 octets, fichier SHA-256 adjacent. Rapports : TestResults/inventory-theme-delivery.json et inventory-theme-ui.json. Les 42 scénarios vérifient les propriétés de couleur des lignes WPF réalisées ; contrôle manuel de la liste personnelle non effectué, l'outil de clic ayant signalé une géométrie indisponible.

## Accueil simplifié et portraits — 1.0.9, 01/12/2026

Suppression de l'annotation fishao.net et de la carte Mon inventaire de l'accueil. Les boutons Inventaire et Marché sont dans l'en-tête au-dessus du séparateur ; la valeur globale (dernier prix connu × quantité, total partiel indiqué ≥) est en haut à droite avec quantité en infobulle. L'ancienne préférence de masquage de la carte n'agit plus sur ce total permanent. Raccourcis désactivés pendant les confirmations intégrées. Les statistiques du jour et options existantes restent disponibles.

FishPortraitCache charge uniquement les PNG publics /images/fish/{id}.png liés aux pages du wiki, pour les 615 identifiants vérifiés dans assets/fish-images.json. Cache privé sous %LOCALAPPDATA%/FishaoCompanion/fish-portraits ; aucun sprite redistribué. Requêtes séquentielles, intervalle 1,5 s, annulation, timeout 10 s, échecs temporisés, limites de taille/dimensions ; image en cache disponible hors connexion. Le nom/variante n'est jamais reconnu à partir de cette image. Les marges transparentes sont retirées uniquement à l'affichage pour agrandir le poisson dans la vignette. Illustration de l'espèce ; aucune variante graphique Shiny distincte n'est inventée. Sans image disponible, repère neutre, jamais la vignette précédente.

Correctif intégré de fermeture : une source d'annulation libérée est remise à null pour éviter ObjectDisposedException après changement de portrait. Test d'interface effectué jusqu'à la sortie du processus, sans alerte. Mode technique --overlay-preview sur profil isolé : aucune acquisition OCR ni mise à jour des prix.

Validation 1.0.9 : 2 059 tests métier réussis (TestResults/overlay-portraits.trx), 45 scénarios UI réussis (overlay-header-ui.json) avec sortie de processus 0 après fermeture ; lecture du portrait depuis le cache, disparition de l’ancienne image après changement, boutons en-tête et total vérifiés. Aperçu réel sur copie privée du profil : Bluegill, portrait public affiché, total en haut à droite et ancienne carte absente.

Livraison 1.0.9 installée et relancée : empreinte de l'exécutable conforme, setup dist/FishaoCompanion-Setup-Windows-x64.exe de 50 128 580 octets (SHA-256 adjacent). Cycle installateur isolé réussi. Contrôle visuel sur l'instance personnelle : boutons Inventaire/Marché en haut, annotation fishao.net absente, carte Mon inventaire supprimée, total 2 499 FB / 258 poissons en haut à droite, portrait Bluegill réel agrandi dans la vignette, source présente dans le cache privé 20.png (21 332 octets), détection automatique active après relance. Stock de 258 poissons identique au relevé avant redémarrage. L'annulation/fermeture est testée sans alerte avec le correctif ObjectDisposedException. Rapport TestResults/overlay-header-delivery.json.

## Images du marché et quantité possédée — 1.0.10, 01/12/2026

MarketView affiche une vignette par poisson dans la colonne Poisson ; MarketFishView affiche le portrait en grand à côté du nom et de la rareté. FishPortraitView charge seulement les contrôles réellement visibles, annule au déchargement/recyclage et efface immédiatement l'ancienne image si l'identité change. Cache réseau privé FishPortraitCache partagé avec l'accueil ; cache mémoire borné à 128 images décodées, PNG locaux réutilisés, aucun téléchargement global du catalogue, aucune image ajoutée au setup. Images de l'espèce ; Normal/Shiny ne prétendent pas avoir des dessins distincts. Filtres, tri et graphique inchangés.

Accueil : ligne « Possédé : x » sous la taille du dernier poisson, calculée sur le stock conservé de la même espèce ET variante. Mise à jour à chaque rechargement du stock (captures, synchronisation, retrait ou vente déclarée).

Validation : 47 scénarios UI réussis, sortie de processus 0 après fermeture (TestResults/market-images-ui.json). Tests de la vignette réelle WPF depuis le cache, portrait agrandi de la fiche, recyclage sans ancienne image, filtre/tri conservés et quantité possédée 12 normaux distincte des 3 Shiny. Les cinq tests métier existants de cache d'images restent inchangés ; aucune modification d'Infrastructure/Core sur cette version.

Livraison 1.0.10 installée et relancée : empreinte de l'exécutable conforme à dist, setup de 50 115 628 octets avec SHA-256 adjacent. Stock conservé : 271 poissons / 2 566 FB avant et après mise à niveau. Ligne réelle vérifiée sur l'accueil : Largemouth Bass, « Possédé : 3 ». Les portraits liste/fiche et leur recyclage sont validés dans les 47 scénarios isolés ; l'ouverture manuelle du marché par l'outil de contrôle a signalé une géométrie indisponible, donc ne pas annoncer une inspection visuelle finale sur le profil personnel. Rapports : TestResults/market-images-ui.json et market-images-delivery.json.

## Espacement et inventaire étendu — 1.0.11, 01/12/2026

Inventaire : suppression du bouton inférieur Retour à la pêche et du paragraphe au-dessus ; les boutons Retour/Pêche supérieurs restent disponibles. Le tableau conserve sa ligne Grid Star et récupère toute la hauteur libérée, avec sélection et actions groupées en bas.

Accueil : portrait porté de 88 × 78 à 104 × 90 DIP ; libellé Dernier poisson et valeur globale partagent la même ligne immédiatement sous le séparateur. Le libellé disparaît sur les pages secondaires, le total reste à droite. QueueHomeFit / TrimHomeWhitespace réduisent uniquement la hauteur excédentaire de l'accueil après mise en page, sans changer largeur ou position, sans agir sur les pages détaillées ou pendant un déplacement ; les petites tailles continuent de défiler. Hauteur minimale et zone de travail du moniteur respectées.

Validation : 49 scénarios interface réussis (TestResults/compact-layout-ui.json), sortie du processus 0 : tableau étendu jusqu'au pied de page, actions inférieures simplifiées, alignement vertical du titre et total, portrait agrandi, suppression de 120 DIP d'espace ajouté en test, préférences de petite taille et retours entre vues, moniteurs et thèmes. Aperçu visuel sur copie du profil : Stone Loach, ligne titre/total alignée et bas de l'accueil compact. Aucune modification Core/Infrastructure ou du stock.

Livraison 1.0.11 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 138 605 octets, SHA-256 adjacent. Vérification SQLite avant/après installation : 279 poissons conservés, identifiants strictement identiques (TestResults/compact-layout-stock-check.json). Après relance, une nouvelle capture a porté le stock à 280, détection automatique toujours active. Contrôle visuel personnel effectué : portrait Largemouth Bass agrandi, titre et total sur la même ligne, accueil compact ; ouverture de l'inventaire vérifiée avec tableau agrandi, ancien paragraphe et bouton inférieur absents ; retour à l'accueil via Pêche. Rapports TestResults/compact-layout-ui.json (49 scénarios réussis) et compact-layout-delivery.json.

## Barre d'action et format commun — 1.0.12, 01/12/2026

Les vues Inventaire et Marché utilisent les mêmes constantes CatalogueWidth=1000 et CatalogueHeight=900 DIP, toujours limitées à la zone de travail du moniteur courant. La navigation globale devient une barre pleine largeur à trois boutons égaux : Pêche, Inventaire, Marché ; hauteur 40 DIP, texte 14 semi-gras, vue active cyan/vert. L'ancien bouton Pêche à droite du titre des pages est retiré ; Retour reste disponible. Les trois boutons sont désactivés pendant les confirmations intégrées. Le retour Pêche restaure le panneau compact.

Validation : 50 scénarios UI réussis, sortie de processus 0 (TestResults/action-bar-ui.json). Contrôle de dimensions identiques depuis l'accueil, retour par le nouveau bouton Pêche, ordre/hauteur/largeur utilisables de la barre à 350, 440 et 1000 DIP, confirmations, transparence, images, inventaire et géométrie multi-écran conservés. Aucun changement de données ou de logique métier.

## Navigation compacte et valeur des prises — 1.0.13, 01/12/2026

Les trois boutons sont réduits à 30 DIP de hauteur (texte 12) et alignés verticalement sur la même ligne que l'indicateur En veille / Auto actif. Ordre : Accueil, Inventaire, Marché ; Accueil remplace le libellé Pêche sans changer sa fonction. Taille Inventaire/Marché commune 1000 × 900 conservée, repérage de la vue active et blocage pendant les confirmations inchangés.

« Valeur connue » devient « Valeur des prises » avec unité FB et infobulle : somme brute des ValueAtCatch des captures enregistrées aujourd'hui en date locale, y compris les poissons vendus ou retirés. Ce montant n'est ni la valeur actuelle du stock, ni le revenu réellement encaissé, ni un bénéfice. Captures importées par synchronisation exclues de l'historique, comme auparavant. Si des captures n'ont pas de prix enregistré, le total est préfixé ≥ et l'infobulle indique le nombre de prises manquantes. La présentation du nombre se réduit si nécessaire pour rester dans sa colonne.

Validation : 50 scénarios UI réussis, sortie du processus 0 (TestResults/compact-nav-ui.json), dont alignement boutons/statut et mesure du texte sans troncature à 350, 440 et 1000 DIP, retour Accueil, calcul/explication du total brut et maintien des dimensions catalogue. Aucun changement de stockage ou de logique des valeurs enregistrées.

Livraison 1.0.13 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 122 084 octets, SHA-256 adjacent. Vérification du stock avant/après installation : 292 poissons, identifiants strictement identiques (TestResults/compact-nav-stock-check.json). Inspection visuelle personnelle réussie : Accueil/Inventaire/Marché compacts alignés avec Auto actif, vue active visible ; carte Aujourd'hui affichant Valeur des prises et 1 004 FB avec infobulle expliquant les prix au moment de la capture. Rapports TestResults/compact-nav-ui.json (50 scénarios réussis) et compact-nav-delivery.json.

## Navigation fixe, vente calculée et tri persistant — 1.0.14, 01/12/2026

CompactNavigationBar mesure 292 DIP au maximum, conserve les boutons compacts de l'accueil et s'aligne à droite sur les pages Inventaire/Marché. Réduction uniquement si la largeur disponible l'impose sur une petite fenêtre. Les vues de catalogue conservent le format commun 1000 × 900.

Inventaire : « Vendre la sélection » fonctionne sur tous les lots sélectionnés. Une seule confirmation intégrée et centrée présente quantités, prix unitaires wiki et total, avec uniquement Confirmer la vente / Annuler ; aucun champ de quantité ou de revenu. La sélection représente tous les poissons des lots cochés. Sans prix connu, le bouton est désactivé avec explication. Store.DisposeInventoryAtPrices vérifie dans une transaction que chaque poisson est encore conservé et que les prix confirmés correspondent aux derniers relevés enregistrés ; aucun retrait partiel si une vérification échoue. Chaque vente conserve son prix unitaire propre (Normal/Shiny distincts), la source et la date d'observation. Sale.PriceSource et PriceObservedUtc sont facultatifs, anciens enregistrements JSON compatibles, schéma SQL inchangé. Le montant reste fondé sur le dernier prix observé, pas sur une lecture de reçu ni une vente effectuée automatiquement dans le jeu.

Tri de l'inventaire : colonne et sens mémorisés dans le profil (inventory-sort), réappliqués lors d'un rechargement, filtre, bascule de focus ou réouverture de la vue. Flèches textuelles ▲/▼ visibles dans l'en-tête actif ; nouveau clic inverse le sens. Tri numérique sur prix, quantité et pourcentage.

Validation interface : 53 scénarios réussis avec sortie de processus 0 (TestResults/auto-sale-ui.json), dont largeur identique des boutons sur les vues larges, calcul/confirmation/annulation de vente sur profil isolé, absence de champs, stock inchangé après annulation, tri maintenu après rechargement et changement de vue, flèches dans les deux sens. Tests métier de ventes wiki : prix par poisson, provenance, distinction Normal/Shiny, retour arrière transactionnel, prix corrigés, doublons et compatibilité des anciennes ventes.

Validation métier 1.0.14 : 2 065 tests réussis, zéro échec (TestResults/auto-sale.trx). Validation UI : 53 scénarios réussis (auto-sale-ui.json), y compris confirmation et annulation de vente sur profil isolé.

Essai UI multi-lots final : 2 poissons normaux et 3 Shiny sélectionnés ensemble, confirmation du total individuel correct et annulation sans modification du registre, bouton Vendre la sélection actif (TestResults/auto-sale-ui.json, MultiLotSale=true).

Livraison 1.0.14 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 120 592 octets, SHA-256 adjacent. Stock vérifié avant/après installation : 292 poissons, identifiants strictement identiques (TestResults/auto-sale-stock-check.json). Inspection personnelle effectuée : boutons compacts à droite de la vue Inventaire ; Poisson ▲ puis % marché ▲/▼ visibles et ordre numérique constaté. Confirmation de test sur 9 Barbel × 40 FB = 360 FB, aucun champ de saisie, annulation effectuée, stock et valeur globale 2 794 FB inchangés. Sélection de test retirée. Le contrôle manuel du bouton Actualiser a été interrompu par une entrée utilisateur ; la persistance après actualisation et changement de vue est validée par les scénarios UI isolés. Le profil conserve le tri % marché décroissant. Rapports auto-sale-ui.json (53 scénarios), auto-sale.trx (2 065 tests) et auto-sale-delivery.json.

## Annotations de quête entre parenthèses — 1.0.15, 01/12/2026

InventoryRecognition.WithoutParentheticalAnnotations retire les contenus entre parenthèses des seuls titres d'inventaire avant normalisation du nom. Règle générale pour les 615 espèces, sans liste de PNJ ni alias appris : groupes multiples, imbriqués, en début/milieu/fin de titre et parenthèses Unicode pleine chasse. Une parenthèse ouvrante dont la fermeture manque à l'OCR masque le reste de l'annotation. Les descriptions, zones, catalogue, quantités et données utilisateur ne sont pas modifiés. Le nettoyage est aussi appliqué avant détection de la mention Shiny : un PNJ nommé (Shiny) ne transforme pas un poisson normal, une vraie mention hors parenthèses reste reconnue. Contradictions titre/description et double lecture par fiche conservées.

Validation : 2 074 tests métier réussis, zéro échec (TestResults/quest-names.trx) ; test d'annotations sur chaque espèce du catalogue, cas LARGEMOUTH BASS (Herb), annotations multiples/imbriquées, ouverture incomplète et contradictions. 53 scénarios UI réussis, sortie de processus 0 (quest-name-ui.json) : espèce/quantité/variante inchangées avec (Herb), (Bluegill) ou (Shiny).

Lecture réelle sans navigation ni remplacement du stock : panneau LARGEMOUTH BASS (Herb), nom canonique FishId=18, Normal, quantité=5, aucune ambiguïté ; titre OCR LARGEM@UTH BASS corroboré par sa description (TestResults/quest-name-live.json, privé). Ne pas assimiler ce contrôle d'une fiche à un parcours complet de l'inventaire.

Livraison 1.0.15 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 133 625 octets, SHA-256 adjacent. Registre personnel Held déjà vide avant la mise à niveau et strictement inchangé après (TestResults/quest-name-stock-check.json) ; aucune synchronisation ni réimport automatique effectué. La fiche de quête réelle a été testée en lecture seule avant publication : Largemouth Bass normal × 5 reconnu sans confirmation, preuve privée quest-name-live.json. Rapports quest-names.trx (2 074 tests), quest-name-ui.json (53 scénarios) et quest-name-delivery.json.

## Sélection des lignes d'inventaire — 1.0.16, 01/12/2026

L'inventaire utilise la sélection native WPF DataGrid Extended / FullRow : clic simple = une ligne, Maj + clic = plage de lignes, Ctrl + clic = ajout/retrait individuel. Un clic simple sur une autre ligne remplace la sélection précédente. Les cases sont des indicateurs visuels en lecture seule et ne capturent plus les clics ; cliquer sur cette zone sélectionne la ligne. Les actions Vendre la sélection et Supprimer la sélection utilisent exactement les lignes sélectionnées.

Synchronisation protégée contre les boucles entre SelectedItems et InventoryItem.IsSelected, y compris les boutons Tout sélectionner/Tout désélectionner. Le rechargement, le filtre et le tri restaurent la sélection visible sans effacer les indicateurs métier pendant le remplacement de la source. Une sélection utilisateur explicite repart des lignes réellement sélectionnées et efface les anciennes sélections masquées.

Validation : 54 scénarios UI réussis, sortie de processus 0 (TestResults/row-selection-ui.json), dont sélection d'un lot normal de 12, ajout du lot Shiny de 3, 15 poissons pour les actions, conservation des deux lignes après actualisation, remplacement par la seule ligne Shiny (3), puis désélection complète. Tri, ventes multi-lots et annulation, thème sombre, annotations de quête, images et géométrie restent vérifiés. Aucun changement de Core/Infrastructure ou du stockage.

Livraison 1.0.16 installée et relancée : empreinte de l'exécutable conforme à dist ; setup de 50 149 161 octets, SHA-256 adjacent. Stock vérifié avant/après installation : 123 poissons, identifiants strictement identiques (TestResults/row-selection-stock-check.json). Contrôle personnel réussi sans vente/suppression : clic au milieu de la ligne Pike → 1 poisson / 156 FB ; Maj+Bas → Pike + Common Nase, 4 poissons / 174 FB ; clic simple Stone Loach → seule cette ligne, 2 poissons / 34 FB. Sélection de test ensuite effacée. Maj+clic repose sur le même DataGrid natif Extended/FullRow ; le geste Maj+Bas a été vérifié en contrôle réel. Rapports row-selection-ui.json (54 scénarios) et row-selection-delivery.json.

## Farm du jour — 1.0.17, 01/12/2026

Compilation Release sans avertissement ni erreur. 58 scénarios UI isolés passent (TestResults/farm-ui.json), dont nouvelle navigation Farm, classement non vide, canne et poissons, conservation du lieu après Reload et filtre de niveau. Les trois pages de catalogue partagent la taille ; les quatre boutons restent compacts et alignés sur des largeurs 350/440/1000. Profil de test séparé, aucun remplacement de stock personnel.

Contrôle visuel sur profil de prévisualisation : carte du meilleur potentiel, avertissement de prix anciens, classement par lieu, prix/probabilités/contributions et Simple rod avec fil ≥45 cm affichés. Finition suivante : sélection sombre dans les deux tableaux et noms de lieux sur plusieurs lignes. Le contrôle PC a ensuite été arrêté par Échap ; aucune interaction PC supplémentaire ni redémarrage personnel effectué.

Tests Farm : étoiles/appât stricts, pondération sans renormalisation, prix Normal/correction récente, prix absents, bassins séparés, probabilités invalides/dupliquées, horaires nocturnes/saisons, couverture des 82 espèces et conseils de canne. Tests du calendrier Paris : hiver/été, passage à 01 h, journées de 23/25 h, reprise après échec et nouveau cycle prioritaire. Tests de collecte : actualisation forcée malgré cache récent et date économique Paris sans modifier le timestamp UTC.

Validation métier finale : **2 113 tests réussis, zéro échec** (TestResults/farm.trx). La publication utilise les dépendances déjà présentes ; le service d’audit NuGet est inaccessible dans cet environnement (NU1900), distinct des résultats de compilation et de tests.

Livraison 1.0.17 : publication autonome et installateur final dist/FishaoCompanion-Setup-Windows-x64.exe, SHA-256 adjacent. 2 113 tests métier et 58 scénarios UI isolés réussis. Paquet final testé en installation/mise à niveau/désinstallation isolées, empreintes EXE et farm-odds.json vérifiées, aucune base personnelle incluse (TestResults/installer-validation.json). Tri numérique explicite des colonnes prix, chance et contribution Farm. Rapport TestResults/farm-delivery.json. Le contrôle PC ayant été arrêté par Échap, l’installation habituelle n’a pas été modifiée ni relancée ; nouvelle version prête à installer manuellement après fermeture de l’overlay.

## Version 1.0.18 — 02/12/2026

Compilation Release réussie, zéro erreur. Les avertissements NU1900 concernent l’indisponibilité du service d’audit NuGet, pas une erreur de compilation. **2 145 tests métier passent** (TestResults/star-plans.trx), dont stabilisation du niveau, séparation niveau/pourcentage, changement de niveau, reprise après absence, compatibilité des profils, accès selon niveau, coûts d’appâts/cannes par lots, séparation FB/FC, prix absents et respect du fil/niveau des équipements.

**63 scénarios UI isolés passent** (TestResults/star-net-ui.json) : quatrième onglet, niveau du profil appliqué après chargement, filtre Dough, budget sans FC, sélection conservée après Reload, épingle de récupération seule interactive côté natif, retour au mode interactif par l’événement réel du bouton, observation 17 puis 18 appliquée sans seuil XP inventé. Transparence, formulaires, stock de test, inventaire, ventes et géométrie multi-écran restent contrôlés.

Reconnaissance visuelle : image utilisateur 17 / 75 % reconnue dans star-image.json ; client réel au premier plan reconnu 17 / 99 % dans star-live.json. Étoile dorée, voisinage du pourcentage et deux rendus OCR recoupés. La forme OCR 750/0 est normalisée en 75 % uniquement dans le champ du pourcentage, pas dans le niveau. Pas de calibration universelle d’autres résolutions/langues ni de clic de gameplay.

Comparaison actuelle : source publique marché relevée le 02/12/2026 02:42 UTC, niveau 17 et fil 70 cm observés. Meilleure combinaison standard sans achat FC : Pinheira Beach / Dough / Bamboo rod, brut et net estimés 858,8 FB pour 100 lancers ciblés 1–3 étoiles, avant échecs, temps et énergie (farm-current-recommendation.json). Ce n’est pas une mesure de gains réels. Pas de déduction du stock déjà possédé. Les tournois et déblocages fossiles/boissons non confirmés sont exclus.

Le contrôle Windows manuel a été interrompu par Échap ; pas de validation par clic physique de l’épingle annoncée. Son HWND possédé, l’absence du style traversant sur ce seul bouton, la présence du style sur le cadre et le retour interactif par son événement sont vérifiés dans les scénarios UI. Les essais n’ont pas remplacé l’inventaire personnel.

Calibration réelle complémentaire : personnage passé au niveau 18 pendant le travail. Les rendus OCR original et agrandi s’accordent sur 18, autour de l’étoile dorée et du pourcentage. Trois lectures successives 18 / 14 % couvrent plus de deux secondes (star-calibration-3.json à -5.json). En absence d’accord des deux rendus, le rendu local contrasté reste un repli, sinon la lecture est refusée. L’extrait 17 / 75 % reste une référence de calibration distincte. Initialisation personnelle uniquement à partir de ces observations réelles, aucun seuil d’XP inventé.

Livraison 1.0.18 installée et relancée le 02/12/2026 : empreintes EXE et assets farm-odds/farm-plans conformes à dist ; sauvegarde privée avant mise à niveau. Ancienne version refermée proprement par le gestionnaire de redémarrage de l’installateur. Stock avant/après installation : 192 poissons, identifiants strictement identiques (star-stock-check.json). Niveau initialisé sur trois lectures réelles concordantes 18 / 14 %, fil niveau 4 observé initialisé seulement si absent, sans défaut de fil 4 pour les autres joueurs. Après relance, le moniteur a actualisé seul le profil à 18 / 27 %, puis 18 / 30 % : star-runtime-level.json. La recommandation aux prix du cycle courant reste Pinheira Beach / Dough / Bamboo rod, net estimé 858,8 FB pour 100 lancers ciblés 1–3 ★ avant échecs/temps/énergie, achats FB/FC nuls dans ce scénario. Budget FC activable et choix d’appât disponibles dans Farm. 2 145 tests métier, 63 scénarios UI isolés et installateur test isolé réussis. Vérification manuelle Windows interrompue par Échap ; pas de clic physique sur l’épingle annoncé, tests natifs et événement de récupération validés. Setup final dist/FishaoCompanion-Setup-Windows-x64.exe, SHA-256 adjacent ; rapport star-delivery.json.

## Farm en deux encadrés — 1.0.19, 02/12/2026

Paquet autonome testé sur profil isolé : **68 scénarios UI réussis** (farm-clean-ui.json), puis seconde ouverture du même profil avec tri mémorisé : 68 scénarios réussis (farm-clean-reopen-ui.json). Vérifications ajoutées : cartes alignées, meilleure combinaison unique affichée dans les conseils et les poissons, mesures du texte des étoiles, tri numérique conservé après Reload, application/annulation des options intégrées, disposition empilée à 700 DIP et retour à la largeur de catalogue. Un premier contrôle repérait les étoiles par nom de template plutôt que leur liaison effective ; le test a été corrigé pour inspecter les TextBlock réellement liés à Stars. La largeur de 90 DIP laisse de la place à trois étoiles entières après padding.

Inspection visuelle native sur profil de prévisualisation isolé au niveau 18 : deux cartes, zone en titre, appât, net, nombre de poissons estimés, canne, Niveau de Ligne minimum, coût et choix d’appât ; portraits et étoiles 1/2/3 complètes constatés sur les sept espèces. Ouverture des Options dans le même overlay constatée. Les prix de l’aperçu proviennent de la copie publique déjà relevée, pas de captures ni d’inventaire synthétiques présentés comme réels. L’export farm-clean-preview.png est un rendu du contrôle de test, distinct d’une capture du profil personnel.

Le moteur de classement, les tarifs et les accès ne sont pas modifiés dans cette version. Le dernier passage des 2 145 tests métier reste celui de 1.0.18 ; cette refonte est contrôlée par les tests UI et le chargement du paquet. Le contrôle manuel Windows a ensuite été interrompu par Échap ; pas de nouvelle interaction native annoncée après cet arrêt. Les éventuels NU1900 indiquent le service d’audit NuGet indisponible, pas une erreur de compilation.

Livraison 1.0.19 installée et relancée directement sur Farm le 02/12/2026 : EXE installé identique à la publication, sauvegarde privée avant mise à niveau, 241 poissons conservés avec identifiants strictement identiques (farm-clean-stock-check.json). Aucun réglage de profil ni stock recalibré par cette refonte. Les 68 scénarios UI du paquet passent, puis 68 autres au rechargement du même profil avec tri mémorisé. Installateur testé en installation/mise à niveau/désinstallation isolées, fichiers vérifiés et base personnelle exclue (installer-validation.json). Aperçu natif des deux cartes et des étoiles 1/2/3 vérifié avant interruption du contrôle par Échap ; pas de contrôle visuel final du profil personnel annoncé. Rapport farm-clean-delivery.json ; setup dist/FishaoCompanion-Setup-Windows-x64.exe et SHA-256 adjacent.

## Paramètres, fermeture du résultat et tri Farm — 1.0.20, 02/12/2026

- Paramètres : deux cartes Apparence/Pendant la pêche dans l’overlay, sans bloc joueur, disposition étroite empilée. Opacité, taille, premier plan, historique, captures du jour et fermeture ; lien discret vers les outils avancés.
- Captures : fermeture activée par défaut, après succès de l’enregistrement uniquement. Croix repérée dans les pixels, relecture du même poisson et nouvelle validation avant conversion des coordonnées clientes vers l’écran. Refus si hors premier plan, masqué, périmé, ambigu ou annulé. Échec de clic séparé de l’enregistrement pour éviter les doublons.
- Farm : Prix ▼ par défaut sans préférence préalable ; choix du joueur conservé.
- Vérification : compilation réussie ; 2 153 tests métier réussis, dont huit cas visuels nouveaux. 71 scénarios UI isolés réussis (`TestResults/settings-close-ui.json`). Fermeture réelle réussie sur Sardinella : une seule capture de test enregistrée, panneau absent après clic (`TestResults/catch-close-live.json`). Données personnelles non utilisées par ces essais.
- Limites : autres écrans/DPI couverts par les cas synthétiques et la conversion native, sans validation réelle de chaque configuration. Le cadrage OCR existant reste limité à la région centrale. Audit des vulnérabilités NuGet indisponible (NU1900), compilation et tests réussis.

Livraison 1.0.20 installée et relancée le 02/12/2026 : EXE installé identique par SHA-256 à dist, version de fichier 1.0.20.0. Sauvegarde SQLite privée avant mise à niveau ; les 259 poissons Held et tous leurs identifiants sont conservés (`TestResults/settings-close-stock-check.json`). Les scénarios du paquet passent deux fois : 71 à l’ouverture puis 71 après réouverture du même profil. Installateur testé en installation/mise à niveau/désinstallation isolées, fichiers vérifiés et base personnelle exclue (`TestResults/installer-validation.json`). Les premiers essais lancés dans le bac à sable ne voyaient pas le processus du jeu ; l’essai réel a ensuite été exécuté dans la session Windows du client. L’avertissement NU1900 concerne l’audit NuGet indisponible. Aucun contrôle réel de tous les DPI/écrans n’est revendiqué.

## Correctif fermeture immédiate — 1.0.21, 02/12/2026

Retour utilisateur : popup restant ouverte malgré l’option cochée. La capture fournie affiche encore Smooth Trunkfish alors que le jeu présente Marbled Headstander ; la ligne d’état signale une taille illisible. Reproduction OCR sur l’image : nom exact présent, taille 11 cm absente des deux rendus OCR.

Décision explicitement précisée par l’utilisateur : identité basée sur le nom de l’espèce et sa variante ; ni taille ni XP exigées pour reconnaître/fermer la capture. L’XP visuelle est ignorée. La taille lisible reste une métadonnée facultative ; inconnue ou contradictoire, elle reste nulle, jamais inventée. L’absence/réapparition du panneau et sa génération distinguent deux captures identiques.

Après sauvegarde, suppression de la seconde passe OCR : fermeture immédiate sur une image fraîche, croix et en-tête statique correspondant au panneau enregistré. Le titre reste validé en pixels ; dessin animé, taille et XP sont exclus de la comparaison. Une fermeture en attente peut reprendre après perte de focus/masquage, sans réenregistrer le poisson. Jusqu’à trois clics au maximum, espacés de 250 ms ; la fermeture n’est annoncée qu’après absence observée. Le panneau sauvegardé encore visible au redémarrage reste fermable sans nouvelle capture.

Validation en cours, ne pas confondre avec la livraison précédente 1.0.20.

### Confirmation d’un poisson inconnu — complément 1.0.21

`FishNameConfirmation` est désormais partagé par l’inventaire et les captures : même recherche, tableau, aperçu de l’image et confirmation interne à l’overlay. Après trois lectures infructueuses d’un vrai résultat CAUGHT et une croix reconnue, une seule question est présentée pour ce panneau. L’utilisateur choisit l’espèce et peut corriger Normal/Shiny. Annuler/ignorer n’enregistre aucune prise ni association et ne ferme pas la popup du jeu.

Le choix confirmé produit une seule capture. Son association visuelle est conservée dans `catch-confirmed-visuals-v1` : empreinte normalisée des lettres dorées du titre et histogramme de couleurs du portrait en excluant l’eau bleue/turquoise. Les champs taille/XP, l’OCR brut et la quantité ne font pas partie de cette association. Un titre différent, un portrait incompatible ou des confirmations contradictoires ne sont pas devinés. Cette mémoire ne constitue pas un benchmark de toutes les illustrations, DPI et variantes. Le bouton existant « Oublier les noms confirmés » réinitialise les associations de l’inventaire et des captures après confirmation, sans retirer les poissons.

Pendant une question, le scan conserve au plus quatre images en mémoire. Après confirmation, retour au jeu s’il est toujours présent, puis vérification fraîche du panneau avant fermeture. La signature persistante de la popup est effacée lorsque son absence est réellement observée, afin de ne pas confondre une prise du même poisson après redémarrage avec la prise précédente déjà fermée.

Validation 1.0.21 : compilation réussie ; 2 181 tests métier réussis, dont identité sans taille/XP, reprise de fermeture, absence avant réarmement, comparaison du titre et mémoire visuelle (persistance JSON, variantes, corrections et refus des ambiguïtés). 73 contrôles UI isolés réussis, y compris confirmation/annulation du choix de poisson et absence de seconde fenêtre (`TestResults/catch-confirm-ui.json`). Relecture de l’image utilisateur : ancien parseur strict sans résultat, nouveau mode automatique = Marbled Headstander (71), taille inconnue et XP nulle (`TestResults/close-regression-image-after.json`). Les 11 cm visibles ne sont pas inventés puisque Windows OCR ne les lit pas dans cette image. Essai natif et livraison en cours.

Essai réel réussi sur Blue Striped Grunt : une prise enregistrée dans le registre isolé, fermeture confirmée par l’absence du panneau ; délai mesuré entre retour de sauvegarde et envoi du clic : 306,55 ms (`TestResults/catch-close-fast-live.json`). Cette mesure ponctuelle n’est pas une garantie de latence universelle. Le mini-jeu de la prise suivante reste présent et n’est pas actionné. Les choix inconnus sont contrôlés par les scénarios UI isolés et les tests de mémoire visuelle ; aucun essai manuel sur un poisson naturellement inconnu n’est annoncé.

Livraison 1.0.21 installée le 02/12/2026 : empreinte de l’EXE installé identique à la publication, version 1.0.21.0. Sauvegarde privée juste avant la mise à niveau ; les 279 poissons Held et tous leurs identifiants sont conservés (`TestResults/catch-confirm-stock-check.json`). Les 73 contrôles UI du paquet passent à l’ouverture puis après réouverture du même profil (`catch-confirm-package-ui.json`, `catch-confirm-package-reopen-ui.json`). Installateur validé en installation/mise à niveau/désinstallation isolées, fichiers conformes, aucune base personnelle incluse (`installer-validation.json`). Les associations inconnues sont vérifiées par tests de mémoire visuelle et dialogues isolés ; la fermeture native réelle est validée séparément sur Blue Striped Grunt, un seul enregistrement de test, environ 307 ms entre sauvegarde et clic. Aucun benchmark de toutes les langues/DPI/illustrations n’est revendiqué. Les NU1900 concernent le service d’audit NuGet indisponible ; compilation et tests réussis.

## Fermeture dès affichage : recalage de la croix — 1.0.22, 02/12/2026

Retour utilisateur Smooth Trunkfish déjà enregistré, popup encore ouverte. Diagnostic sur l’image fournie : panneau et vraie croix reconnus, douze positions de hit-test voisines possibles à 1–2 pixels près, rayon 14 ou 15 pour le même bouton. La comparaison 1.0.21 réutilisait ce rayon comme échelle du titre : onze positions sur douze rejetaient la même image. Cela constitue une reproduction déterministe du défaut de comparaison ; ce n’est pas une preuve que chaque refus passé avait cette seule cause.

Correction : échelle issue de la capture plutôt que du rayon de hit-test, recalage local de la bande du titre à ±3 pixels (ajusté au DPI), critère de correspondance conservé. Les douze repérages de l’image utilisateur valident désormais le même titre (`TestResults/trunkfish-badge-registration.json`). Si une reprise nécessite une nouvelle lecture habituelle et retrouve le poisson déjà enregistré, son image de référence est rafraîchie sans nouvel enregistrement. La première tentative reste immédiatement après le retour de sauvegarde/affichage dans l’overlay, sans seconde OCR ni dépendance à la taille/XP. Les causes d’attente sont consignées localement dans le journal ; la ligne d’état indique la fermeture en attente.

Compilation et 2 184 tests métier réussis, dont trois cas de jitter du centre/rayon ajoutés et les refus des titres différents conservés. Une première attente de Smooth Trunkfish sur client réel n’a rencontré aucune prise de cette espèce (zéro capture de test, aucune entrée envoyée), sans échec de fermeture d’un poisson enregistré. Autres essais et livraison en cours.

Validation native du clic 1.0.22 sur Clownfish : une seule capture enregistrée dans le registre de test isolé, clic envoyé à 121,71 ms après retour de sauvegarde et absence du panneau confirmée (`TestResults/anchor-close-live.json`). L’état de transition a aussi rencontré une croix non reconnue pendant la fermeture ; ce dernier diagnostic reste dans LastCloseIssue, mais le succès final est confirmé par l’absence réelle. Les deux attentes ciblées de Smooth Trunkfish n’ont enregistré aucune prise de cette espèce ; aucun succès natif Smooth n’est annoncé. La capture Smooth de l’utilisateur, elle, est vérifiée par les douze positions de hit-test voisines.

Validation du paquet autonome 1.0.22 : 73 contrôles UI réussis (`TestResults/anchor-close-ui.json`), y compris le choix de poisson et son annulation dans le même overlay. Fonctions de reconnaissance et de mémoire des noms inconnus conservées. Aucune base personnelle ni portrait privé ajouté à la publication. Le service d’audit NuGet indisponible produit NU1900, sans erreur de compilation ni de test.

## Nouveau fonctionnement demandé — 1.0.23, 02/12/2026

La proposition 1.0.22 n’a pas été installée : l’utilisateur a remplacé la stratégie par un clic fixe 300 ms après apparition de la fiche. Désormais, producteur d’images et clic temporisé sont indépendants du lecteur OCR et de l’écriture de la prise dans la base. `CatchPanelCloser.TryClick` ne reçoit aucune image, aucun nom, titre, taille ou XP. Il utilise un point mémorisé par rapport au centre client et au DPI, converti vers l’écran au moment du clic. Seuls le premier plan du jeu, le rectangle client et l’absence d’une fenêtre masquant le point limitent l’acheminement de l’entrée. La présence/absence de la fiche reste le signal qui démarre/annule le minuteur ; aucun clic récurrent sur le jeu hors fiche.

Point initialisable automatiquement une fois à partir d’une croix détectée ; `Calibrer`, à côté de l’option, permet de le définir ou remplacer par le vrai clic utilisateur. Pendant ce mode, la fermeture automatique est suspendue ; le clic de calibrage n’est ni bloqué ni rejoué. Les clics servant à pêcher sont ignorés jusqu’à l’apparition d’une fiche. Un changement d’époque annule le clic automatique de cette fiche, évitant de cliquer une seconde fois après le clic utilisateur. Le point manuel prévaut sur l’initialisation automatique, y compris lors de la persistance concurrente.

Capture : une à quatre images par apparition, de préférence la plus récente pour lire un panneau complètement dessiné. File privée compressée `capture-pending` sous le profil utilisateur, aucune éviction des prises précédentes si l’OCR est lent ou une confirmation attend. Images retirées seulement après enregistrement réussi, reprise d’un identifiant déjà enregistré ou choix explicite d’ignorer. Fichiers illisibles conservés. Une lecture incertaine réutilise la confirmation avec capture et mémoire visuelle ; un nom incertain n’est jamais forcé. Une image trop grande pour Windows OCR est réduite pour l’analyse, l’original reste conservé pour la confirmation.

Chaque apparition possède un identifiant persistant et un instant réellement observé. `Workspace.RecordAutomatic` et `Store.CatchExists` empêchent un doublon après relance, même si la prise a été enregistrée juste avant l’arrêt. Les anciennes signatures de popup sont prises en compte uniquement pour la première fiche déjà présente lors de la migration, puis effacées. La journée de session utilise la date UTC observée, même pour une capture reprise plus tard.

Validation en cours. Aucun taux de reconnaissance parfait ni délai Windows garanti n’est annoncé. La fermeture ne dépend plus de cette reconnaissance.

Validation des composants 1.0.23 : 2 201 tests métier réussis, notamment minuteur à 300 ms sans signal OCR/enregistrement, annulation à disparition, un clic par apparition, point relatif et changement de DPI, conservation/relecture de vingt captures en attente et fichier corrompu préservé. Compilation WPF réussie, sans avertissement C# ; NU1900 reste lié au service d’audit NuGet indisponible. Le prix à la prise d’une capture reprise n’est renseigné que si un relevé était déjà observé à cet instant ; aucun historique de prix n’est reconstitué.

Validation UI 1.0.23 : 76 contrôles isolés réussis (`TestResults/timed-close-ui.json`), dont installation/annulation de l’observateur de clic, présence du bouton Calibrer et délai affiché, reprise idempotente d’un identifiant d’observation avec date/session UTC d’origine. Les confirmations de poisson et leur annulation restent intégrées à la même fenêtre. Le geste physique de calibrage par l’utilisateur n’est pas assimilé à ces tests synthétiques.

Contrôle de la détection d’apparition 1.0.23 : l’ancien repère « coins crème » pouvait aussi désigner un panneau de réglages du jeu. Avant toute conservation/OCR/minuteur, le producteur exige désormais la disposition visuelle d’une fiche avec bandeau crème et image d’eau bleue. Ce signal ne dépend ni du nom, ni du poisson dessiné, ni de la croix. Diagnostic sur l’image utilisateur Smooth : fiche acceptée ; autre panneau de jeu réel : rejeté (`TestResults/timed-popup-classification.json`). Les deux instantanés de diagnostic hors périmètre et leur rendu temporaire ont été supprimés ; aucun de ces panneaux n’a donné lieu à un clic ni à une prise enregistrée. 2 206 tests métier réussis, dont exclusion d’un panneau crème et invariance aux couleurs du portrait. Le clic au point calibré n’exécute toujours aucune comparaison d’image.

Validation finale du paquet 1.0.23 : 76 contrôles UI réussis sur le paquet actualisé (`timed-close-package-final-ui.json`). Lors d’un essai parallèle à l’ancienne version encore installée, une image réelle de Common Minnow a été conservée avant sa fermeture par l’ancienne version ; le nouveau minuteur a été annulé avant 300 ms, sans clic supplémentaire. Le diagnostic isolé sans écran de résolution a gardé cette image en attente plutôt que d’inventer un nom (`timed-close-live-final.json`, cliché privé de test). Ce cas vérifie la conservation d’une fiche très brève et l’annulation du clic quand elle a déjà disparu ; il ne valide pas à lui seul un clic temporisé à 300 ms. L’essai réel du minuteur sera relevé sur l’application mise à jour, sans deux systèmes de fermeture concurrents.

Livraison 1.0.23 installée et relancée le 02/12/2026 : EXE installé identique par SHA-256 à la publication, version 1.0.23.0. Sauvegarde privée juste avant installation ; les 399 poissons Held et tous leurs identifiants sont conservés (`timed-close-stock-check.json`). Les 2 206 tests métier et 76 contrôles UI du paquet final passent. Installateur validé en installation/mise à niveau/désinstallation isolées, fichiers conformes et données personnelles exclues (`installer-validation.json`). Les versions intermédiaires 1.0.22 et les premiers essais 1.0.23 n’ont pas été installés sur le profil personnel. La validation du geste physique de calibrage par l’utilisateur reste distincte des tests d’installation/annulation de son observateur et des tests de géométrie.

Validation réelle après installation 1.0.23, sans autre système de fermeture concurrent : trois apparitions ont donné trois clics, trois absences confirmées et trois enregistrements portant exactement les mêmes identifiants d’observation. Espèces : Blue Striped Grunt, puis deux Sardinella. Délais depuis la détection d’apparition jusqu’au retour du clic : 339,97 / 355,98 / 356,52 ms, incluant la cadence d’acquisition et le relâchement du bouton. Le délai configuré est 300 ms ; Windows et l’acquisition ajoutent une latence, aucune promesse de temps réel strict. Zéro image en attente au relevé (`TestResults/timed-close-runtime.json`). Ces trois prises ne constituent pas une validation universelle de chaque espèce/langue/DPI. Le clic est indépendant de l’OCR, et l’observation est conservée jusqu’à son enregistrement ou sa confirmation.

## 1.0.24 — Zone, bannière et apparence (02/12/2026)

- Accueil : carte Zone au-dessus d’Aujourd’hui, mêmes compteurs (captures, valeur aux prix connus lors des prises, espèces). Remise à zéro indépendante par ↺, date UTC conservée ; historique, stock et Aujourd’hui préservés. Une prise ancienne traitée tardivement reste hors de la nouvelle Zone.
- Apparence : panneau ou bannière horizontale déplaçable et redimensionnable, retour depuis les pages dans la même disposition ; géométries séparées. La bannière montre dernier poisson, taille/variante, quantité possédée, prix/variation, Zone, Aujourd’hui et total inventaire, avec accès Inventaire et Farm.
- Échelle globale 60–150 % incluant textes et commandes, portrait 50–160 %, quatre thèmes sombres (Océan, Nuit, Forêt, Ardoise). Réglages privés conservés. Les pages restent dans le moniteur courant.
- Une seule poignée native dans le coin extérieur ; poignée interne non fonctionnelle retirée. Survol animé des boutons, fondu de navigation et transitions de largeur/hauteur de 180 ms ; glissement manuel libre.
- Fermeture : délai ajustable 0,1–5 s (défaut 0,3 s), appliqué à l’horloge de fermeture indépendante de l’OCR. Désactivée par défaut pour un profil nouveau ; choix existants conservés. La calibration est inchangée.

Composants : OverlayWindow.Appearance.cs, OverlayWindow.AppearanceChecks.cs, OverlayStatistics.cs ; adaptation de WindowGeometry avec minima spécifiques à la bannière. Validation : 2 214 tests métier et 100 contrôles UI réussis (TestResults/tests.trx, appearance-ui.json), inspection des captures panneau/bannière/thèmes ; ne pas assimiler les échelles calculées à une validation sur tous les matériels/DPI.

Validation finale 1.0.24 : 2 214 tests métier réussis, 100 contrôles UI sur le paquet autonome, installation/mise à niveau/désinstallation isolées réussies. Installation personnelle mise à jour et relancée le 02/12/2026 ; empreinte EXE identique au paquet, 289 poissons Held et tous leurs identifiants conservés, sauvegarde préalable privée. Preuves : TestResults/appearance-package-ui.json, installer-validation.json, appearance-personal-install.json, tests.trx. Les anciens choix de fermeture automatique sont préservés ; le défaut False concerne seulement les nouveaux profils.

## 1.0.25 — Bannière compacte et géométries séparées (02/12/2026)

Boutons Inventaire/Marché/Farm placés sur la ligne de titre au-dessus des informations. Marges verticales réduites, contenu aligné en haut. La bannière n’a plus de minimum de confort imposé (borne déclarée 1 unité WPF, avec les contraintes natives de Windows) ; son contenu réduit proportionnellement sous 700 × 118 pour rester dans le cadre.

La géométrie de bannière est enregistrée avant chaque départ et après déplacement/redimensionnement natif ; dimensions de pages mémorisées séparément par Inventaire/Marché/Farm. Ouverture initiale des pages en taille normale 1000 × 900 adaptée à l’écran, même depuis une petite bannière. Retour bannière sans animation de dimensions : restauration exacte, anciennes animations annulées avant toute sauvegarde. Fermer depuis une page ne remplace plus la géométrie compacte. La migration corrige une fois les bannières hautes héritées de la version 1.0.24, sans changer leur largeur.

Validation : 121 contrôles UI réussis sur le paquet autonome, avec allers-retours animés, navigation rapide, dimensions des trois pages, fermeture depuis une page, petites tailles et reconstruction de la fenêtre sur le profil conservé. Preuve : TestResults/banner-fix-package-ui.json. Les valeurs cibles sont conservées explicitement pendant les animations, car les messages natifs de taille peuvent remplacer les valeurs de base WPF. Aucun changement de captures, d’inventaire ou de prix.

Validation finale 1.0.25 : 121 contrôles UI sur le paquet autonome, dont restauration après reconstruction de la fenêtre, trois pages avec dimensions conservées, retours animés/rapides et très petites tailles. Installation, mise à niveau et désinstallation isolées réussies. Version installée et relancée le 02/12/2026, empreinte EXE identique au paquet ; 289 poissons Held et tous leurs identifiants conservés, sauvegarde préalable privée. Preuves : TestResults/banner-fix-package-ui.json, banner-fix-installer.json, banner-fix-personal-install.json. Aucun changement de code Core/Infrastructure sur ce correctif.

## 1.0.26 — Présentation adaptative et mode personnalisé (02/12/2026)

- Nouvel accueil compact : poisson et identité, prix/variation, min/moy/max, Zone, Aujourd’hui et outils. Sur une zone 1920 × 1040 à 100 %, défaut d’environ 346 × 385 DIP ; plus grand écran plafonné à 380 × 430. Bannière de 42 % de la largeur (plafond 960), hauteur 94. Paramètres et pages métier : environ 46 % × 68 % de la zone disponible, plafonds 1100 × 800, sans hériter de l’échelle de l’accueil. Les dimensions restent libres puis mémorisées.
- Mode Personnalisé : 36 blocs/champs disponibles, déplacement et redimensionnement par poignées, visibilité, superpositions, ordre des calques, coordonnées/dimensions en %, police, gras, couleur, fond/opacité, alignement, échelle de texte. Positions et tailles proportionnelles au contenu ; texte réduit pour tenir dans le bloc. Possibilité de récupérer un bloc hors cadre depuis Blocs. Titre et commandes système restent accessibles dans l’en-tête.
- Paramètres de grande page identiques quel que soit le mode choisi. Profils de géométrie privés séparés par zone de travail logique et mode, tailles métier par profil/page ; adaptation après transfert de moniteur, changement DPI/résolution. Les anciennes dimensions sont préservées sous leurs anciennes clés ; la nouvelle présentation commence avec des défauts adaptés.
- Vue globale dans ShellViewport : cadre mesuré au rapport exact de la fenêtre, ajustement uniforme sans couper les textes. Bannière entière et contenu réduits pour tenir ; total inventaire immédiatement à gauche de l’épingle, doublon supprimé. Toutes les vues restent dans le même overlay.

Composants : OverlayPresentation.cs (défauts et modèles), OverlayDashboard.cs (éditeur), OverlayWindow.Custom.cs (liaisons et profils), OverlayWindow.ResponsiveChecks.cs (contrôles UI). Les assertions géométriques de l’ancien RunPreviousUiSmoke sont conservées comme référence historique, remplacées par RunUiSmoke pour cette présentation. Validation métier : 2 226 tests réussis. Validation finale : 109 contrôles UI du paquet réussis, avec formulaire de style, poignées, retour et redémarrage, grande page des paramètres et presets relatifs. Les calculs de résolutions/DPI ne valent pas une validation physique de tous les moniteurs possibles.

Les presets Petit / Confort / Grand appliquent respectivement 80 % / 100 % / 125 % du défaut du mode sur le moniteur courant ; ils enregistrent uniquement l’accueil et ne redimensionnent pas la page des paramètres. Le double-clic de l’en-tête et la réinitialisation reviennent au défaut adaptatif.

Validation finale 1.0.26 : 2 226 tests métier et 109 contrôles UI sur le paquet autonome réussis. Vérifications : trois modes, petite fenêtre et bannière sans débordement du cadre, stock avant épingle, styles et coordonnées via formulaire, poignées de déplacement/redimensionnement, taille des paramètres indépendante des modes/presets, retour et reconstruction de la fenêtre, transferts sur deux moniteurs disponibles. Installation/mise à niveau/désinstallation isolées réussies. Installation personnelle mise à jour et relancée le 02/12/2026, empreinte identique au paquet ; 316 poissons Held et tous leurs identifiants conservés, sauvegarde préalable privée. Preuves : TestResults/responsive-package-ui.json, responsive-installer.json, responsive-personal-install.json, tests.trx. Les résolutions et DPI calculés restent distincts des vérifications sur le matériel disponible.

## 1.0.27 — Contenu ajusté aux cadres et bannière lisible (02/12/2026)

En mode Personnalisé, les Viewbox utilisent désormais StretchDirection.Both : texte et image grandissent ou diminuent avec le cadre, en conservant leurs proportions. Panneau compact : réglage DownOnly conservé. Les blocs Corriger/Outils (groupés ou individuels) et Indication du prix (« Données insuffisantes ») sont retirés des dispositions et du menu ; une ancienne disposition perd uniquement ces entrées, sans changer les coordonnées/styles des autres blocs. Les outils avancés restent accessibles depuis les paramètres. Les nouveaux défauts utilisent l’espace libéré pour les compteurs ; les dispositions personnelles existantes ne sont pas déplacées.

Bannière : nom 20, détails/compteurs 13 et valeur 26 en unités de conception ; espace du statut secondaire récupéré, marges verticales réduites, hauteur logique minimale ajustée pour éviter la réduction globale précédente. Dimensions de fenêtre choisies et total d’inventaire devant l’épingle conservés. Une bannière volontairement très petite reste réduite proportionnellement.

Validation : 2 227 tests métier et 115 contrôles UI sur le paquet autonome réussis. Agrandissement du texte/portrait quand leur cadre double, proportions naturelles du portrait, retrait des anciens blocs, conservation des styles/coordonnées, migration de préférences anciennes et lignes de bannière intégralement dans le cadre. Inspection visuelle de la bannière réduite réalisée. Preuves : TestResults/widget-fit-package-ui.json et tests.trx.

Validation finale 1.0.27 : 2 227 tests métier, 115 contrôles UI du paquet autonome et installation/mise à niveau/désinstallation isolées réussis. Vérification visuelle de la bannière réduite : lignes entières, prix et variation côte à côte. Installation personnelle mise à jour et relancée le 02/12/2026, empreinte EXE identique au paquet ; 326 poissons Held et leurs identifiants conservés, sauvegarde préalable privée. Migration réelle : 36 → 32 entrées de disposition, les 32 entrées restantes (coordonnées et styles inclus) sont strictement conservées. Preuves : TestResults/widget-fit-package-ui.json, widget-fit-installer.json, widget-fit-personal-install.json, widget-fit-layout-preserved.json, tests.trx.

## 1.0.28 — Navigation sur une ligne, commandes non réduites (02/12/2026)

L’en-tête est indépendant du redimensionnement du contenu : boutons 26 DIP, libellés 12 DIP, navigation entre la marque et le total inventaire. Les onglets partagent désormais la ligne du titre, dans les trois modes et les pages ; l’ancienne ligne n’occupe plus de place. Si les quatre libellés ne tiennent pas, un menu compact donne les mêmes accès, avec texte de taille normale. La marque se compacte avant les commandes ; la valeur reste devant l’épingle quand la largeur le permet.

ShellViewport devient un conteneur Grid sans mise à l’échelle globale. Seul le contenu redimensionnable adapte ses blocs ; l’échelle d’accueil ne réduit plus les commandes du cadre. Le statut secondaire est masqué à l’accueil. Organiser est retiré de l’accueil ; l’entrée d’édition est dans Paramètres → Apparence. Terminer reste dans la barre d’outils uniquement pendant l’édition. Aucune coordonnée ni style des blocs personnels n’est réécrit.

Composant : OverlayWindow.Header.cs. Validation : 130 contrôles UI du paquet autonome réussis, avec fenêtre 720 × 86, taille rendue des boutons, ordre des éléments d’en-tête, disposition horizontale, menu des quatre pages, édition depuis les paramètres et conservation au redémarrage. 2 227 tests métier réussis. Preuves : TestResults/header-package-ui.json et tests.trx.

Validation finale 1.0.28 : 2 227 tests métier, 130 contrôles UI sur le paquet autonome et installation/mise à niveau/désinstallation isolées réussis. Vérifications : boutons rendus à hauteur normale en 720 × 86, ligne unique dans l’ordre marque/navigation/stock, menu compact des quatre pages, édition depuis les paramètres, retour et reconstruction de fenêtre. Installation personnelle mise à jour et relancée le 02/12/2026, empreinte EXE identique au paquet ; 335 poissons Held et leurs identifiants conservés, sauvegarde préalable privée. Disposition personnalisée strictement inchangée. Preuves : TestResults/header-package-ui.json, header-installer.json, header-personal-install.json, header-layout-preserved.json, tests.trx.

## 1.0.29 — Transparence des fonds uniquement (02/12/2026)

Le réglage « Opacité des fonds » conserve la même valeur et la même clé privée overlay-opacity. Window.Opacity reste à 1 ; seules les brosses Background des surfaces sont clonées avec l’opacité choisie. Textes, images, boutons, cases, listes déroulantes et poignées ne sont pas atténués. Les états visuels normaux (survol, appui, désactivation) restent propres aux commandes.

Aucune ressource partagée n’est rendue transparente : les brosses originales sont conservées par références faibles, afin d’éviter la multiplication de l’opacité lors des changements de thème, modèles de contrôle ou lignes recyclées. Les fonds des blocs personnalisés conservent leur propre alpha, multiplié par l’opacité générale des fonds. Une mise à jour regroupée après chargement, défilement ou sélection couvre les surfaces créées ensuite.

Composant : OverlayWindow.BackgroundOpacity.cs. Validation : 151 contrôles UI sur le paquet autonome et 2 227 tests métier réussis. Niveaux 35/70/100 %, aller-retour, thème, alpha du fond rendu (environ 35 %), bouton rendu opaque (alpha au moins 250/255), nouvelles pages et lignes recyclées vérifiés. Preuves : TestResults/background-opacity-package-ui.json et tests.trx. Aucun changement de données de pêche ni de disposition.

Validation finale 1.0.29 : 2 227 tests métier, 151 contrôles UI sur le paquet autonome et installation/mise à niveau/désinstallation isolées réussis. Fonds rendus transparents, bouton rendu opaque, textes/images/commandes conservés à opacité normale ; thèmes, nouvelles pages et lignes recyclées vérifiés. Version installée et relancée le 02/12/2026, empreinte EXE identique au paquet ; 335 poissons Held et leurs identifiants conservés, sauvegarde préalable privée. Valeur personnelle d’opacité et disposition personnalisée strictement conservées. Preuves : TestResults/background-opacity-package-ui.json, background-opacity-installer.json, background-opacity-personal-install.json, background-opacity-preferences-preserved.json, tests.trx.


## 1.0.30 — Farm et transitions (02/12/2026)
- Compilation Release et publication autonome réussies, version 1.0.30.0.
- 2 254 tests métier réussis, zéro échec/ignoré (`TestResults/tests.trx`). Nouveaux tests : 27 cas exécutés, dont oracle de classement indépendant (32 combinaisons lancers/réussite) et matrice catalogue (16 niveaux × 3 lignes × 2 autorisations FC, plus de 1 000 plans contrôlés). Arithmétique nette, achats, 1–3 étoiles, accès, coûts FC, ligne et exclusion des déblocages individuels vérifiés.
- Cas explicites : frontière expiration Palm, refus sans budget FC, tarifs radeau/bateau/Trout/Pyramide/Palm, visites répétées et visite gratuite déclarée, packs énergie, échecs, grands poissons non valorisés sans renormaliser, faux prix futurs/Shiny, faux gratuit par nom d’objet, horaires/saisons malformés et UTC.
- 161 contrôles UI sur le paquet autonome : succès (`TestResults/farm-motion-package-ui.json`), dont bascules rapides, géométrie finale stable, aucune animation du cadre ni fondu des textes, désactivation des transitions, niveau réactif, application et réouverture des options, date Palm sans prolongation accidentelle. Deux moniteurs parcourus ; petite bannière, paramètres indépendants, opacité des seuls fonds et personnalisation existantes conservés.
- Aperçu Farm inspecté : `TestResults/farm-economics-preview.png`. Détail du calcul repliable, conseils/poissons séparés et alternatives lisibles. Portraits en cache absents du profil isolé : symbole de repli prévu.
- Installateur isolé : installation/mise à niveau, charge utile, exclusion base personnelle, démarrage, désinstallation et préservation de fichier externe réussis (`TestResults/farm-motion-installer.json`).
- Installation personnelle 1.0.30 réalisée, EXE identique au paquet, relancée. 335 poissons conservés avec mêmes identifiants (`TestResults/farm-motion-personal-install.json`), sauvegarde privée `.tools/farm-motion-personal-before.db`.
- Limites : aucune garantie de rentabilité réelle ou par minute, taux de réussite/énergie/visites déclarés, probabilités wiki arrondies, matériel possédé non déduit, tarifs d’accès/énergie vérifiés à cette date mais non actualisés automatiquement. Aucun nouveau benchmark de reconnaissance de captures ni test sur second PC. Audit NuGet en ligne indisponible (NU1900), distinct de ces résultats.


## 1.0.31 — Lisibilité accueil (02/12/2026)
Compilation/publication réussies. 13 tests ciblés OverlayPresentationTests réussis (`TestResults/home-readability-layout.trx`) ; 167 contrôles UI du paquet réussis (`TestResults/home-readability-package-ui.json`), incluant absence du bloc journées et du texte dans Min/Moy/Max., pourcentage de base 15, modes et géométries existants. Capture responsive-custom.png inspectée : historique sans compteur et pourcentage visible. Marché inchangé : compteur conservé dans MarketView/MarketFishView. Installateur isolé validé (`TestResults/home-readability-installer.json`). Installation personnelle 1.0.31 identique au paquet, relancée et 335 poissons conservés (`TestResults/home-readability-personal-install.json`), autres préférences/blocs vérifiés (`TestResults/home-readability-preferences-preserved.json`). Seul history-count est retiré des anciennes dispositions ; aucune capture ni prix modifié. Suite métier complète non répétée pour cette modification d’affichage ; dernière exécution 1.0.30 : 2 254 réussites.


## 1.0.32 — Presets et menus
Compilation Release réussie. 2 263 tests métier passent (9 nouveaux cas de presets : sérialisation des tailles/styles, indépendance de plusieurs dispositions, remplacement par nom, validation, modèles et géométries invalides). Rapport `TestResults/tests.trx`. 192 contrôles UI sur build Release passent (`TestResults/editor-presets-ui.json`) : enregistrement via formulaire avec taille réelle d’accueil, chargement de modèle, restauration d’un preset, styles conservés, disposition précédente, persistance après redémarrage, menu et sous-menu sombres dans les quatre thèmes, commande Afficher fonctionnelle. Captures inspectées `TestResults/editor-blocks-menu.png` et `editor-blocks-submenu.png` : fond sombre, textes clairs et sous-menu lisible ; liste défilante. Même suite de 192 contrôles réussie sur l’EXE autonome publié (`TestResults/editor-presets-package-ui.json`). Installateur isolé validé (`TestResults/editor-presets-installer.json`) : installation/mise à niveau, charge utile, exclusion base personnelle, démarrage/désinstallation et fichier externe préservé. Version 1.0.32 installée et relancée, EXE identique au paquet ; 358 poissons conservés avec mêmes identifiants (`TestResults/editor-presets-personal-install.json`). Disposition actuelle, tailles et préférences conservées (`TestResults/editor-presets-preferences-preserved.json`), sauvegarde privée `.tools/editor-presets-personal-before.db`. Aucun preset de test copié au profil utilisateur. Audit NuGet en ligne indisponible (NU1900), distinct de ces tests.


## 1.0.33 — Cartes colorées (02/12/2026)
Compilation Release et publication autonome réussies. 202 contrôles UI sur le paquet réussis (`TestResults/colored-cards-package-ui.json`), dont couleurs/bindings distincts des trois valeurs historiques, libellés séparés, espèces cyan, transparence des seuls fonds, modes, tailles, presets et redémarrage. Aperçu 300 × 390 inspecté (`TestResults/responsive-visual-cards.png`) : Min rose, Moyenne claire, Max vert, valeurs dorées, cartes structurées sans texte de journées. Installateur isolé validé (`TestResults/colored-cards-installer.json`). Installation personnelle 1.0.33 identique au paquet, relancée et 362 poissons conservés avec mêmes identifiants (`TestResults/colored-cards-personal-install.json`) ; presets enregistrés et disposition précédente identiques ; deux clés actives diffèrent lors de la comparaison après relance : overlay-custom-widgets-v1 et overlay-home-v4-3440x1392-custom. Aucun retour à l’ancienne disposition effectué pour ne pas écraser les ajustements présents. Autres réglages comparés inchangés. Rapport détaillé : `TestResults/colored-cards-preferences-preserved.json`, sauvegarde privée `.tools/colored-cards-personal-before.db`. Aucun changement de calcul, de prix ou de capture ; suite métier non répétée pour cette modification purement visuelle (dernière exécution 1.0.32 : 2 263 réussites).


## 1.0.34 — Navigation et changement d’écran
Cause identifiée : CheckDisplayProfile rechargeait HomeBounds du profil de destination lors d’un déplacement, ce qui remettait une ancienne taille et pouvait transformer un panneau en bannière. Le profil actif est maintenant transporté ; restauration des anciennes géométries conservée au démarrage. FitHome réduit proportionnellement si la fenêtre ne tient pas et limite la position à la zone de travail. Le changement de profil est traité avant le confinement natif. La géométrie d’accueil est également transportée lorsqu’une grande page est ouverte.

51 tests ciblés Overlay réussis (`TestResults/navigation-monitor-layout.trx`), dont quatre cas de taille/ratio et écrans plus petits. 244 contrôles UI Release réussis (`TestResults/navigation-monitor-ui.json`), sur deux moniteurs : formes panneau 320 × 430 et bannière 650 × 120, déplacement dans les deux sens, accueil ou Marché ouvert, géométrie contradictoire de destination injectée, blocs/styles/presets conservés, retour Inventaire → Accueil stable. Menu compact limité exactement aux quatre pages dans l’ordre demandé, style commun et page active ; capture `TestResults/navigation-menu.png` inspectée. Même suite de 244 contrôles réussie sur le paquet autonome final (`TestResults/navigation-monitor-package-ui.json`). Installateur isolé validé (`TestResults/navigation-monitor-installer.json`) : installation/mise à niveau, charge utile, exclusion de base personnelle, démarrage/désinstallation et fichier externe préservé. Version 1.0.34 installée et relancée, EXE identique au paquet ; 382 poissons conservés avec mêmes identifiants, intégralité des Settings identique avant relance (`TestResults/navigation-menu-personal-install.json`). Sauvegarde privée `.tools/navigation-menu-personal-before.db`. Aucun preset de test copié au profil utilisateur. Suite métier complète non répétée : 51 tests ciblés sur les composants Overlay, dernière suite complète 1.0.32 à 2 263 réussites. Les tests UI utilisent les deux moniteurs disponibles ; autres configurations/DPI et second PC non réputés validés.


### Reconstruction du setup de partage 1.0.34
Compilation Inno Setup normale réussie ; version et taille vérifiées, copie versionnée générée. Contrôle des entrées distribuées : assets limité aux quatre JSON publics attendus, absence de bases/captures/préférences personnelles dans la charge utile. Rapport et SHA-256 : TestResults/setup-share-1.0.34.json. Pas de nouveau test métier/UI/installation pour cette reconstruction sans changement de code ; résultats de la livraison 1.0.34 ci-dessus.


## Préparation GitHub Desktop — 03/12/2026

Modification limitée à .gitignore, .gitattributes et documentation ; code applicatif et version 1.0.34 conservés.

### Sauvegarde
Avant les modifications : copie complète du projet, .git inclus, et du profil utilisateur,
13 364 fichiers / 3 829 272 109 octets, empreintes SHA-256 vérifiées fichier par fichier.
La base personnelle a été sauvegardée avec SQLite Backup API et son intégrité vérifiée (ok).
Le manifeste et la copie sont hors dépôt, dans le dossier privé de travail de cette préparation.
Une copie sur le même disque ne protège pas contre une panne de ce disque.

### Compilation
scripts/build.ps1 exécuté : solution Release, SDK local .NET 10.0.404, succès,
zéro erreur et zéro avertissement. L'outil source séparé tools/FishaoCompanion.Bootstrap
a également été compilé en Release : zéro erreur et zéro avertissement, sans exécution.

### Tests
2 267 tests réussis, zéro échec, zéro ignoré. Commande équivalente à scripts/test.ps1,
après chargement de scripts/env.ps1, avec --no-build --no-restore après la compilation :
dotnet test tests/FishaoCompanion.Tests -c Release -m:1 --no-build --no-restore
--logger 'trx;LogFileName=github-preparation-20261203.trx' --results-directory TestResults.
Rapport nouveau : TestResults/github-preparation-20261203.trx ; anciens rapports conservés.
Les tests de stockage et de file de captures emploient des répertoires temporaires isolés.

### Confidentialité et Git
Audit initial : 152 fichiers candidats, aucun secret détecté par les motifs examinés
(clés privées, tokens GitHub/AWS/services, affectations de secrets et noms de fichiers sensibles).
842 blobs examinés parmi 1 116 objets Git : aucun motif de secret détecté.
274 arbres, aucun objet commit ; cinq références internes Codex conservées.
Aucun remote, aucun fichier indexé, HEAD master sans premier commit utilisateur.
La recherche n'est pas une garantie exhaustive. Les guides historiques contiennent
des chemins locaux et des métriques d'inventaire : relecture humaine avant commit.
Guide : docs/GITHUB_DESKTOP.md. Aucun git add, commit, push, init, changement de branche,
renormalisation, réécriture, activation LFS ou publication exécuté.

### Limites et données actives
FISHAO Companion et FishaoGame étaient ouverts dans la session Windows ; la base
personnelle a évolué pendant l'audit (tables métier et, au dernier contrôle, paramètres).
Les réglages étaient identiques au premier contrôle, puis ont aussi évolué pendant que
l'application restait ouverte. Aucun retour arrière ni remplacement de la base.
Le profil actif n'a été ouvert par cette préparation qu'en lecture seule ; les sauvegardes
SQLite écrivent exclusivement dans le dossier privé de travail hors projet.
Ne pas annoncer une identité figée de toutes les données d'une application en cours d'utilisation.
Pas de nouveau test UI, publication, installation, test sur PC vierge ou restauration réelle.
La restauration depuis NuGet sans cache et l'audit exhaustif des vulnérabilités ne sont pas prouvés
par la compilation réussie. Les livraisons existantes n'ont pas été reconstruites.



## Ventes manuelles chez John et vérifications proportionnées — 03/12/2026

Évolution des sources locales seulement ; version installée 1.0.34 conservée. Aucun installateur généré, aucune vente réelle exécutée, aucun commit/push/publication. Détails et limites : [docs/MANUAL_SALES.md](docs/MANUAL_SALES.md).

### Vérification 1 — règle durable de validation ciblée

AGENTS.md modifié : vue et parcours directement affectés, usages représentatifs des composants partagés, tests automatisés pertinents ; contrôles globaux seulement sur risque transversal expliqué et aucune répétition d’un contrôle réussi sans modification/raison concrète. L’ancienne obligation de test a été adaptée pour éviter une contradiction. scripts/test.ps1 accepte désormais -Filter et -LogFileName ; invocation filtrée exécutée ci-dessous. Aucun parcours UI complet lancé pour cette évolution.

### Vérification 2 — détection des ventes manuelles

Avant modification : sauvegarde SQLite en ligne de la base personnelle, ouverte en lecture seule, sous .tools/private-backups/john-sales-20261203-043251 ; PRAGMA integrity_check = ok. Données et paramètres SQLite inclus ; aucune modification du profil réel par les diagnostics.

Commandes finales réellement exécutées :
- scripts/build.ps1 : compilation solution Release réussie, zéro erreur, zéro avertissement.
- scripts/test.ps1 -Filter 'FullyQualifiedName~ManualSaleTests|FullyQualifiedName~StoreTests|FullyQualifiedName~InventorySyncTests' -LogFileName john-sales-final.trx : **86 tests réussis, zéro échec/ignoré**. Rapport TestResults/john-sales-final.trx. Message informatif VSTEST_ARTIFACTS_DIRECTORY absent émis par le SDK de tests ; aucune erreur de test.
- App via SDK local : --manual-sale-checks --report TestResults/john-sale-final.json --reference-sequence --ui --images <les trois références utilisateur> : succès ; **17 contrôles UI ciblés** sur profil neuf isolé .tools/john-sale-ui-*. Rapport et rendu TestResults/john-sale-final.json et john-sale-final.png ; rendu Inventaire inspecté visuellement, texte et commande de correction lisibles.

Tests automatisés : vente complète et partielle (quantité finale 2 ou 1), édition du champ, clic hors Sell, annulation/fermeture, chiffres invalides, absence de preuve/refus implicite, succès d’une autre espèce/variante, retour de focus simulé par invalidation, interruption/contexte/redémarrage, images répétées/double clic, ventes successives, stock insuffisant sans compensation, prix inconnu/dépassement du montant, sauvegarde récupérable, idempotence après réouverture et concurrence, correction avec identifiants conservés, refus de correction après resynchronisation, compatibilité des anciens JSON Sales. Détecteur de boutons : composante orange, décor rejeté, mauvaise ligne et boutons superposés refusés.

Essais sur images : image 1, lignes Blackfin Dartfish ×2 à 12 FB, Blue Striped Grunt ×7 à 6 FB et Clownfish ×1 à 14 FB lues ; image 2, champ final 2 et zone Ok lus ; image 3, message de vente réussie associé exactement à Blackfin Dartfish. Séquence simulée sur ces lectures : deux unités, 24 FB (prix unitaires confirmés par l’utilisateur). Le champ modifié à 1 est couvert par le moteur avec des entrées synthétiques, pas par une nouvelle image utilisateur ni une vente réelle.

Contrôles UI isolés : stock affiché après vente, montant unitaire multiplié par quantité finale, historique de prises conservé, doublon refusé, commande de correction dans Inventaire, confirmation intégrée au même overlay, annulation puis confirmation de cette correction, stock et total accueil restaurés, statistiques visibles actualisées avec montant inconnu puis après correction. Observateur natif installé/désinstallé et son invalidation testée sans envoyer d’entrée au jeu.

Limites : **aucune vente réelle observée avec cette évolution**. Les trois captures recadrées ne prouvent ni les coordonnées du client natif ni les timings physiques. Autres langues, DPI/résolutions, vente Shiny native et séquences très rapides restent non validés. Une preuve absente/ambiguë ou une perte de premier plan conserve le stock ; une resynchronisation peut être nécessaire. Les premiers essais OCR sur image entière étaient incertains : lecture finale corrigée par masques de contraste, boutons orange et recadrages numériques ; aucun stock personnel modifié durant ces essais. Pas de test global ni de réinstallation justifiés par ce périmètre.

Contrôle de confidentialité : aucun fichier suivi correspondant à une base/capture privée/profil navigateur/sauvegarde dans les motifs vérifiés ; rapports, images et profils des diagnostics sous TestResults/.tools, exclus de Git. Les trois images restent des références temporaires privées, non ajoutées aux sources. La vérification par chemins n’est pas un audit exhaustif de secrets.


## Essai réel des ventes — 03/12/2026, reprise en cours

L’utilisateur a autorisé le contrôle du PC pour un test. Préparation avec le skill computer-use, version locale sur copie SQLite privée .tools/john-sale-live-20261203-045622 (32 poissons, baseline.db conservée, integrity_check=ok). Le programme personnel installé n’a pas été remplacé ni son stock modifié par ce test. Fermeture automatique des captures désactivée sur la copie. Le premier lancement restreint ne voyait pas le processus externe ; relancement hors sandbox sur le bureau Windows normal, sans élévation de privilèges du jeu. Tous les clics Sell/Ok ont été effectués par l’utilisateur, aucune vente automatique envoyée.

Essai initial : vente réelle manuelle d’un Blue Striped Grunt, quantité 1 au prix 6 FB. Confirmation native vue ; solde 5 542 -> 5 548 FB. Aucun retrait dans le profil de test : essai échoué, pas de succès de détection annoncé. Essai Clownfish : clic final et quantité 1 lus, mais ligne refusée ; stock conservé. Nouvel essai Blue : clic à Y=243, composante détectée commençant à Y=244 ; sélection refusée, puis quantité devenue illisible sur l’image du clic final. Aucun Sale à ObservationId enregistré dans ces essais.

Défauts trouvés et corrigés :
- Le service ne demandait que en-US, absent du poste : il restait inactif alors que les diagnostics utilisaient le repli existant. Réutilisation de InventoryVisualReader.Engine ; démarrage natif maintenant prouvé par sale-ocr-ready Language=fr-FR.
- La boîte OCR du chiffre étroit 1 déborde son rectangle d’encre : validation du contexte entier Count <chiffres> fish à la place du rectangle trop strict. Lecture native de 1 réussie dans TestResults/john-sale-live-quantity-fixed.json. Ni substitution I/l -> 1 ni nom approché.
- Le bouton au survol devient jaune clair ; l’ancien masque pouvait perdre son bord supérieur ou la composante entière. Masque étendu aux jaunes observables, petite marge de contour proportionnelle (2 % de largeur) ; régression synthétique sur clic près du bord supérieur du bouton éclairci.

Diagnostics privés facultatifs manual-sale-diagnostics=false par défaut : événements de clic/focus, lectures structurées, mots OCR des images au clic et état de l’attente dans SyncLogs. Aucun pixel ni donnée d’autres applications persisté par cette option. Le test active cette clé uniquement sur la copie. --manual-sale-checks --live-frame permet une lecture native passive au premier plan ; aucune entrée émise.

Après les dernières corrections : scripts/build.ps1 réussi, zéro erreur/avertissement ; scripts/test.ps1 -Filter 'FullyQualifiedName~ManualSaleTests|FullyQualifiedName~StoreTests' -LogFileName john-sale-hover.trx : 84 tests réussis, zéro échec/ignoré. Le message informatif VSTEST_ARTIFACTS_DIRECTORY reste sans incidence. Aucune reprise de parcours global UI ; contrôles consacrés au lecteur, au service natif et aux données concernées.

État au présent ajout : nouveau contrôle manuel sans vente demandé (ouvrir le prix Blue, mettre 1, ne pas confirmer). Son résultat et l’enregistrement d’une vente réelle après toutes les corrections ne sont pas encore validés. Les sources locales ont évolué ; l’application personnelle installée reste en 1.0.34 et doit être resynchronisée avec le jeu pour les ventes manuelles effectuées pendant les essais, via sa fonction existante.


## Validation finale fonctionnelle — 1.0.35, 03/12/2026

Avant incrément de version : suite complète scripts/test.ps1 -LogFileName john-sale-full-validation.trx, **2 317 tests réussis**, zéro échec/ignoré (TestResults/john-sale-full-validation.trx). Suite complète justifiée une seule fois par le partage de WriteSale entre ventes manuelles, ventes aux prix wiki et nouveau suivi, ainsi que l’évolution compatible des JSON Sales. Aucun parcours UI global.

Régressions UI/images : **17 contrôles ciblés** et séquence des trois références réussis (TestResults/john-sale-regressions.json). **Huit essais avec Windows OCR fr-FR** sur images synthétiques neuves : 1 normal, 1 avec curseur, 7 avec curseur, 12, prix blancs 6/14, refus de -1 et I (TestResults/john-sale-numeric-fixed.json). Avant correction, ces mêmes essais reproduisaient 1 illisible et 7 lu 71 à cause du curseur : ajout de SaleNumericInk.RemoveCarets, limité aux composantes isolées très fines et hautes. Les chiffres, signes et composantes ambiguës restent inchangés ; trois échelles de masque couvertes par les tests métier.

**Essai manuel réel après toutes ces corrections réussi.** Blue Striped Grunt, quantité proposée 6 dans le jeu, remplacée par 1 par l’utilisateur, puis clic physique Ok. Le service a lu 1 sur l’image de ce clic et deux acquisitions successives de la confirmation native avec espèce/variante cohérentes. Une seule vente de 6 FB enregistrée, ObservationId=4236748d13304b52853790c611cf6f55. Solde du jeu 5 568 -> 5 574 FB. Accueil de test 336 -> 330 FB et Inventaire de test 32 -> 31 poissons, lot Blue 8 -> 7. Le stock local de test était resté à 8 Blue après les essais précédents non enregistrés ; ces essais ne sont pas artificiellement rattrapés. La validation porte sur le retrait exact de cette dernière unité et son montant, pas sur une synchronisation générale du stock.

Comparaison SQLite baseline.db / base de test : mêmes identifiants de captures ; tous les champs historiques préservés ; exactement un Held passé de true à false, espèce 86/Normal ; Attempts identiques ; ventes antérieures identiques et exactement une nouvelle Sale. Affichages natifs de test contrôlés à 330 FB et sept Blue. Maintien de la confirmation sans nouvel événement de vente : aucun doublon. Rapport privé TestResults/john-sale-live-validated.json. Aucun clic Sell/Ok généré par Codex.

Après ces validations, Directory.Build.props et CHANGELOG.md incrémentés ensemble de 1.0.34 à **1.0.35**, conformément à la demande utilisateur. Construction/paquet/installation à vérifier séparément ; aucune publication distante, aucun commit/push/tag. Limites : essai réel représentatif anglais sur le poste actuel, pas de validation exhaustive de toutes espèces, variantes Shiny, langues et DPI. Annulations/focus/quantités invalides/stock insuffisant/successions et récupération couverts par tests automatisés ; cette preuve native ne les transforme pas en essais physiques.


## Paquet, installation et relance 1.0.35 — 03/12/2026

Après la validation fonctionnelle puis incrément de version : scripts/build.ps1 réussi en 1.0.35, zéro erreur. Les avertissements NU1900 concernent exclusivement l’index d’audit NuGet inaccessible ; l’audit de vulnérabilités des dépendances n’est pas annoncé comme réussi. scripts/publish.ps1 a généré le paquet autonome Windows x64, FileVersion=1.0.35.0.

Paquet autonome réellement exécuté (Start-Process -Wait pour attendre correctement l’EXE graphique) : 17 contrôles UI ciblés, huit cas numériques OCR et séquence des trois références réussis ; TestResults/john-sale-package-135.json. Pas de nouvelle suite métier globale après un simple changement de numéro : les 2 317 tests déjà réussis portent sur le même code fonctionnel.

Installateurs normal et TestBuild compilés avec les scripts existants et Inno Setup 6.7.4. scripts/test-installer.ps1 -TestBuild exécuté sur le bureau Windows normal : installation, mise à niveau, empreintes EXE/ressources, absence de base personnelle, démarrage smoke, désinstallation, fichier utilisateur conservé et absence de raccourcis de test tous réussis (TestResults/installer-validation.json). L’invocation initiale dans le bac restreint avait été arrêtée par la garde d’installation existante ; une lecture hors bac a confirmé l’absence de l’identité de test. Aucune clé existante n’a été supprimée pour contourner cette garde.

Application personnelle fermée proprement, sauvegarde SQLite en ligne et integrity_check=ok sous .tools/private-backups/before-1.0.35-20261203-053709. Mise à niveau normale demandée après validations, code installateur=0 ; FileVersion=1.0.35.0 et SHA-256 de l’EXE installé identique à dist/FishaoCompanion.exe. Avant relance, **toutes les tables** identiques à cette sauvegarde (DatabaseMigrations, Fish, Areas, Gear, Prices, PriceCorrections, Sessions, Catches, Attempts, Sales, Settings, Alerts, Notifications, SyncLogs) ; TestResults/john-sale-upgrade-preservation.json.

Après relance : une seule fenêtre Companion personnelle constatée et accueil inspecté. Catches, Attempts, Sessions, Sales, Alerts et Notifications identiques ; **33 réglages d’apparence** overlay/presets identiques, diagnostics privés désactivés et aucune vente rétroactive déclenchée par l’ancienne confirmation encore affichée. Stock personnel conservé à 32 ; TestResults/john-sale-relaunch-preservation.json. Les quatre unités réellement vendues dans le jeu pendant les essais (trois Blue, un Clownfish) ne sont pas artificiellement imputées à la base personnelle ; sa synchronisation avec le jeu reste à faire via la fonction existante.

Livraison locale : dist/FishaoCompanion-Setup-1.0.35-Windows-x64.exe (copie versionnée de l’installateur normal), générique et ZIP conservés ; ancien setup versionné 1.0.34 préservé. Aucun commit, push, tag ni publication distante. Les rapports, masques synthétiques, profils et sauvegardes restent dans TestResults/.tools, exclus de Git. Les limites natives restent celles du poste/client anglais validé ; les cas d’annulation, quantité invalide, interruption, variantes et récupération sont distingués des observations physiques.


## 1.0.36 — vente depuis Inventaire ouvert, 03/12/2026

Sauvegarde SQLite cohérente integrity_check=ok avant modification sous .tools/private-backups/inventory-sale-bug-20261203-055052. Signalement : vente manquée avec Inventaire ouvert. Workspace.Reload levait déjà CurrentSession et la liste s’actualisait ; le premier appui réactivant le jeu était rejeté par IsForegroundGame avant réception du premier plan.

Correctif ciblé : ManualSaleInputGate (Core) conserve uniquement les métadonnées du geste activant, puis autorise une image fraîche au relâchement si jeu au premier plan, fenêtre sous le point, dimensions/DPI et position cohérents. Pas d’image hors premier plan ni reprise d’une ancienne vente. Jeu déjà actif : capture à l’appui, aucun doublon au relâchement. WinEvent suit les fenêtres des événements et déduplique la même transition déjà observée dans le callback souris ; une vraie perte de focus intermédiaire annule toujours.

Compilation scripts/build.ps1 réussie ; NU1900 lié à l’index d’audit NuGet inaccessible, aucun audit de sécurité annoncé. scripts/test.ps1 -Filter 'FullyQualifiedName~ManualSale' -LogFileName inventory-sale-focus.trx : **61 tests réussis**, zéro échec/ignoré. Onze nouveaux tests de geste/focus couvrent activation, jeu déjà actif, notification tardive du même focus, perte/retour, géométrie/DPI, glissement, clic sur overlay, entrée injectée et annulation. Aucun besoin de parcours global : transaction et OCR inchangés.

**20 contrôles UI ciblés** réussis, TestResults/inventory-sale-focus-ui.json. Le chemin ApplyObservedManualSale est partagé avec le callback réel ; une surface factice de test rend l’overlay inactif sans décharger/masquer la liste. Une vente provenant d’un thread de fond rafraîchit l’inventaire avant toute réactivation. Garde de contexte fausse : aucun enregistrement. Surface factice fermée après le contrôle ; aucune nouvelle fenêtre produit.

**Essai manuel réel réussi sur copie privée**, .tools/inventory-sale-live-20261203-055714. L’utilisateur clique Mon inventaire puis directement le prix Sardinella, sans clic intermédiaire. Trace initiale Flags=0, Foreground=false, puis image fraîche de liste lisant stock 10/prix 4 ; attente créée, quantité finale 1 lue au clic Ok et deux confirmations natives successives. Une Sale de 4 FB, ObservationId=ce8bedbd1aac45cea81440a61686ed01, un seul Held modifié (espèce 83/Normal). Stock 15 -> 14 et lot Sardinella 10 -> 9 ; total 169 -> 165 FB. Lecture UI sans réactiver l’overlay confirme Mon inventaire toujours affiché et quantité 9. Identifiants/champs de captures, tentatives et ventes antérieures préservés. Rapport privé TestResults/inventory-sale-live-validated.json. Aucun clic Sell/Ok généré.

Version incrémentée en 1.0.36 après cette validation. Les 2 317 tests globaux de 1.0.35 ne sont pas réannoncés comme exécutés pour ce correctif local ; filtre et parcours directement affectés uniquement. Préparation du paquet/installation à vérifier séparément.


## Livraison du correctif 1.0.36 — 03/12/2026

Reprise de la préparation après interruption : version des sources 1.0.36 conservée et paquet autonome reconstruit par scripts/publish.ps1 avec succès, FileVersion=1.0.36.0. NU1900 reste lié à l’index d’audit NuGet inaccessible ; aucun audit de vulnérabilités réussi annoncé. Le résultat fonctionnel déjà prouvé (61 tests ciblés, 20 contrôles UI et essai réel Sardinella ×1 avec Inventaire ouvert) n’a pas été répété sans modification.

Contrôle de l’artefact final : **20 contrôles UI ciblés sur le paquet autonome réussis**, TestResults/inventory-sale-package-136.json. Ce contrôle inclut l’inventaire visible/inactif et le chemin du service depuis un thread de fond, garde de contexte perdue, annulation/correction intégrée et totaux. Pas de parcours global UI ni de nouvelle suite métier globale.

Installateurs normal et TestBuild générés. scripts/test-installer.ps1 -TestBuild exécuté sur le bureau Windows normal : installation, mise à niveau, payload, exclusion des bases personnelles, démarrage smoke, désinstallation, fichier utilisateur conservé et absence de raccourcis de test tous réussis (TestResults/installer-validation.json, racine privée installer-test-da766275327b453eb2c111ba544299af).

Avant mise à jour personnelle : fermeture propre, sauvegarde SQLite en ligne et integrity_check=ok sous .tools/private-backups/before-1.0.36-20261203-162705. L’état courant à cet instant était un stock personnel de **0**, distinct des stocks plus anciens des essais ; il a été conservé, aucun ancien profil n’a été restauré. Mise à niveau normale réussie, EXE installé 1.0.36.0 identique par SHA-256 à dist/FishaoCompanion.exe.

Avant relance, toutes les tables sont identiques à cette dernière sauvegarde (TestResults/inventory-sale-upgrade-preservation.json). Après relance, Catches, Attempts, Sessions, Sales, Alerts et Notifications identiques et **33 réglages d’apparence préservés**, stock 0 conservé ; une seule fenêtre personnelle Companion constatée et accueil inspecté. Preuve : TestResults/inventory-sale-relaunch-preservation.json. Les ventes faites depuis les premières sauvegardes n’ont pas été annulées ; aucune base de test n’a remplacé le profil personnel.

Installateur local versionné : dist/FishaoCompanion-Setup-1.0.36-Windows-x64.exe ; versions antérieures 1.0.34 et 1.0.35 conservées. Aucun commit, push, tag ni publication distante. Limites : essai réel représentatif sur le poste/client anglais actuel ; les changements de contexte, entrées injectées, glissements, géométries/DPI et pertes/retours de focus sont couverts par tests automatisés, sans prétendre à une validation physique exhaustive de chaque configuration.


## Calendrier / fermeture / Auto-QTE — vérifications ciblées du 03/12/2026

Sources locales modifiées ; version installée 1.0.36 inchangée. Aucun installateur, commit, push ni publication. État de travail antérieur (ventes manuelles et documentation) conservé.

### Sauvegarde et périmètre
Sauvegarde SQLite cohérente en lecture seule sous .tools/private-backups/before-capture-qte-20261203-164120 : integrity_check = ok, comptages identiques sur les 14 tables. File capture-pending copiée. À cet instant, aucun fichier .fcp final dans la copie ; fichiers temporaires préexistants conservés, sans tentative de réparation. Choix personnel catch-auto-close explicitement true observé et non modifié. Pas de restauration ni écriture de profil personnel par ces tests. Aucun fichier personnel/base/capture trouvé parmi les chemins suivis contrôlés ; .tools et TestResults ignorés.

### Calendrier de l’Avent et véritables captures
- Image utilisateur 2102×1015 : ResultPanelVisual.IsCaptureResult = false ; OCR Windows local : plusieurs indices calendrier/cadeaux/jour détectés, exclusion sémantique = true. Le calendrier n’est pas reconnu comme QTE non plus.
- Tests automatisés : bande d’eau continue exigée, cases bleues isolées refusées ; garde indépendante des couleurs du portrait. Preuves textuelles multiples, un mot isolé non suffisant. Quarantaine d’un faux panneau : mêmes octets conservés, autre observation inchangée.
- Anciennes images : contrôle avant mémoire visuelle, demande de confirmation ou enregistrement. Panneau inconnu conservé sans créer de prise. La confirmation d’une fiche véritable à identité incertaine est conservée dans le chemin existant ; tests de mémoire et 45 tests RecognitionTests réussis (titres incertains, tailles facultatives, identité/variante, déduplication et reprise). Validation des captures positives sur cas synthétiques et régressions existantes ; aucune nouvelle fiche réelle enregistrée par la version modifiée pendant ces tests.

### Fermeture décochée par défaut
- Vérifications WPF sur profils isolés : nouveau profil = case false et autoCloseCatch false ; true/false explicites conservés après reconstruction ; null = false. Ouverture/réouverture de la grande page sans changement du choix. Auto-QTE et bouton d’arrêt préservent la fermeture true.
- Les défauts du code étaient déjà false ; aucune migration ne force une désactivation d’un choix true explicite. Case XAML sans valeur true, booléen chargé depuis la même clé que le comportement.

### Auto-QTE : mécanique, simulation et images
- Mécanique vérifiée avant implémentation par inspection en lecture seule du bytecode du client installé, SHA-256 8D36A4A8E5214B6E6349DE68EB649962C4F752643A2CBF09616E358D418EB5A6. Références de méthodes/branches dans docs/CAPTURE_QTE.md. Gauche/A soustrait, droite/D ajoute ; progression centrale et dérive du poisson établies. Aucun code propriétaire ou sprite ajouté aux sources livrables.
- Émetteur simulé : option inactive sans entrée, deux images requises, directions selon la mécanique, anticipation, relâchement avant inversion, disparition, focus, incertitude/NaN, image périmée, déplacement, arrêt explicite et erreur après key-down. Routage simulé : relâchement uniquement vers le jeu d’origine, refus d’un handle remplacé et des nouveaux appuis hors premier plan.
- Image QTE utilisateur 219×121 : détecté à x=14/y=40, largeur de jauge 187, indicateur normalisé 0,446524. Déplacements et échelles 75/100/125/150/200 % réussis sur cette image ; jauge privée des commandes/progression refusée. Image composée dans un cadre 3440×1392 : QTE localisé à x=2314/y=1040, analyse mesurée 8,20 ms sur cet essai. Ce temps ne mesure ni acquisition Windows ni latence effective du jeu.
- Interface : case décochée par défaut et persistance, bouton d’arrêt et callback du raccourci désactivent et enregistrent false. Vue Paramètres rendue et inspectée ; contenu lisible. Fenêtres de test créées avec startServices=false, aucune entrée réelle envoyée. Raccourci enregistré nativement ; frappe physique non simulée. Bac à sable : enregistrement refusé, option correctement rendue indisponible ; contrôles repris hors bac à sable sur profil isolé, sans toucher au jeu.
- Preuve : TestResults/capture-qte-ui.json, Success=true, 32 contrôles ; rendu capture-qte-ui.png. RealGameInputSent=false.
- Limite : WM_KEYDOWN/WM_KEYUP adressés exclusivement au jeu, acceptation réelle par le client AIR et réussite d’une phase encore non validées. Demande d’accord d’essai directionnel sur lancer manuel en attente à ce stade. Aucune entrée directionnelle réelle ni lancer automatique exécuté.

### Commandes et résultats
- scripts/build.ps1 : réussite, 0 erreur, aucun avertissement C# ; 7 avertissements NU1900 (service d’audit NuGet inaccessible). Audit de vulnérabilités non validé.
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte|FullyQualifiedName~CapturePanelEvidence|FullyQualifiedName~CatchPopupAppearance|FullyQualifiedName~CatchCaptureInbox|FullyQualifiedName~CalibratedCatchClosing|FullyQualifiedName~CatchVisualMemory|FullyQualifiedName~StoreTests' -LogFileName capture-qte-targeted.trx : 92/92 réussis.
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishaoCompanion.Tests.RecognitionTests' -LogFileName capture-recognition-regression.trx : 45/45 réussis. Total ciblé 137 tests, aucune suite globale.
- Diagnostic WPF --capture-qte-checks --report TestResults/capture-qte-ui.json --images <deux images utilisateur> : 32/32 contrôles réussis, hors bac à sable pour le raccourci natif. Aucun parcours UI global.
- git diff --check : aucune erreur d’espacement ; avertissements de normalisation LF/CRLF préexistants.

Essais intermédiaires conservés comme limites : une assertion attendait un simple relâchement au centre malgré la vitesse simulée élevée ; elle a été corrigée pour vérifier aussi le freinage opposé et son relâchement. Le premier détecteur QTE était trop strict sur le bord sombre de la jauge : corrigé, puis images réessayées. Une compilation intermédiaire a croisé l’édition de nouveaux tests avant reconstruction du Core ; compilation finale réussie après synchronisation. Les premiers échecs UI étaient dus à RegisterHotKey indisponible dans le bac à sable, pas à une activation forcée ; option restée désactivée.


## QTE : difficulté variable et essai réel autorisé — 03/12/2026

### Adaptation à la difficulté
Précision utilisateur : résistance variable avec la taille/rareté, zone verte plus étroite sur les poissons difficiles ; les directions doivent pouvoir être maintenues. FishingQteVisual mesure désormais les bornes vertes plutôt que d’exiger des transitions jaunes à 20/80 % fixes. FishingQteController vise le milieu mesuré et adapte sa zone neutre/anticipation à la largeur verte ; maintien tant que la correction reste nécessaire. Aucune hypothèse de rareté ou de taille n’est inventée depuis la jauge.

### Vérifications simulées et sur images
- scripts/build.ps1 : réussite, 0 erreur, aucun avertissement C# ; NU1900 inchangé (audit NuGet inaccessible).
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte' -LogFileName qte-adaptive.trx : 18/18 tests réussis, dont rétrécissement de la zone neutre et maintien sans répétitions de key-down ; cas de focus/incertitude/arrêt/routage précédents inclus.
- --capture-qte-checks sur la nouvelle image utilisateur et un profil isolé : 35/35 contrôles réussis, TestResults/qte-adaptive-images.json. Une version en mémoire comprime le gradient vert en conservant les vraies pointes bleues/commandes : détection conservée, rétrécissement mesuré et position du curseur conservée. Ce cas est synthétique, pas une capture de poisson rare réellement observée.
- Image utilisateur : zone verte mesurée environ 33,2 % de la jauge. Déplacements/échelles et paramètres isolés contrôlés, aucune nouvelle entrée au jeu dans ces contrôles statiques.

### Essai réel des directions
Autorisation explicite reçue de l’utilisateur après la proposition d’un essai directionnel sur lancer manuel. Sauvegarde cohérente fraîche .tools/private-backups/before-qte-live-20261203-170719 : SQLite integrity_check ok, comptages identiques entre source et copie, file privée copiée. Le diagnostic utilise un profil neuf, les services de captures/stock/prix ne sont pas démarrés.

Essai --qte-live-check, TestResults/qte-live-1.json et qte-live-summary.json :
- QTE réellement détecté, 42 lectures sur 3 172 ms ; toutes les positions observées dans les bornes vertes mesurées.
- Positions 43,8–58,0 % de la jauge ; zone verte de largeur 33,2 % sur ce cas.
- Quatre commandes key-down et quatre key-up, toutes adressées au même handle du jeu 460186 ; maintiens 62, 125, 563 et 78 ms. Aucun maintien restant dans le journal après arrêt, aucune erreur rapportée. Âge des images au traitement : maximum 31 ms.
- Fin du signal QTE puis vraie fiche de capture observée par CaptureResultRegion/ResultPanelVisual avant sa fermeture. La vue du jeu observée ensuite montre la prise mise à jour par l’ancienne instance installée.
- Aucun lancer, clic de résultat ou autre action de jeu généré par le diagnostic. Aucun nouvel enregistrement de capture par le diagnostic ; l’ancienne instance personnelle reste libre d’enregistrer normalement les prises réelles.
- Diagnostic arrêté et processus terminé. Pas de modification du réglage Auto-QTE du profil personnel, pas d’installation/commit/push/publication.

Ce résultat valide un premier QTE réel avec directions maintenues et capture aboutie. Aucun poisson rare/gros à zone très étroite n’a été identifié comme cas de test. L’arrêt par focus/incertitude et le raccourci ont leurs preuves simulées/UI précédentes ; cet essai réel n’a pas provoqué volontairement une perte de focus ni une frappe physique d’arrêt pendant un maintien. Aucune fiabilité universelle ou réussite garantie sur les QTE difficiles annoncée.


## Livraison 1.0.37 et mise à jour personnelle — 03/12/2026

### Compilation et tests ciblés
scripts/build.ps1 : réussite, 0 erreur, aucun avertissement C# ; NU1900 lié au service d’audit NuGet inaccessible, audit non validé. scripts/test.ps1 avec filtre FishingQte/QteTrials/CapturePanelEvidence/CatchPopupAppearance/CatchCaptureInbox/CalibratedCatchClosing/CatchVisualMemory/StoreTests/RecognitionTests : 169/169 réussis (TestResults/qte-137-release.trx). Le premier essai de l’exclusion « escaped » a révélé que Search.Normalize retire les espaces : comparaison corrigée avant réussite finale ; aucun échec ignoré.

### Images et interface du paquet autonome
37 contrôles réussis, TestResults/qte-137-package-ui.json, RealGameInputSent=false. Nouvelle image utilisateur THE FISH ESCAPED : titre, corps de fuite et contexte canne/ligne reconnus par OCR Windows local ; échec confirmé, aucun résultat de capture ni clic Go to shop/Upgrade line. Jauges synthétiques à environ 4 %, positions extrêmes, échelles et déplacement, panneaux doubles/incomplets, défauts et persistance des options couverts. Les vérifications UI restent limitées aux paramètres concernés.

### Série réelle et objectif de 80 %
Première période de dix minutes : 17 QTE, 16 victoires confirmées + 1 inconnue. Complément de trois QTE : 3 victoires, sans exclusion des 17 premiers résultats ni changement des réglages de pilotage. Bilan : 19/20 = 95 % conservateur ; borne inférieure Wilson bilatérale à 95 % ≈76,4 %. Objectif observé de 80 % dépassé dans ces conditions, pas de garantie générale de 80 %. La nouvelle image d’échec n’a pas été rattachée rétroactivement à l’issue inconnue sans association certaine ; celle-ci reste déjà une non-victoire dans le calcul.
1 784 lectures, largeurs vertes 25,4–33,3 %, 218 appuis et 218 relâchements appariés, maintien maximum 1 922 ms, âge d’image maximum 63 ms. Tous les QTE détectés restent dans le dénominateur. Pas d’automatisation des lancers. Preuves privées : qte-series-20.json, qte-series-completion-3.json, qte-137-winrate.json.

### Arrêt et destinataire des commandes
Perte réelle de premier plan vérifiée dans qte-focus-external-2.json : relâchement du jeu d’origine, aucun appui à l’application nouvellement active ; 14 lectures hors premier plan sans reprise d’entrée. Appui gauche et relâchement appariés à 94 ms sur cet essai. Les premiers contrôles de bascule étaient trop tardifs ou refusés par Windows : non comptés comme preuve de perte de focus. La frappe physique de Ctrl+Alt+F9 a été empêchée par la détection d’entrée utilisateur de l’outil ; pas de validation physique annoncée. Enregistrement natif du raccourci et callback/bouton d’arrêt vérifiés en UI, relâchement réel par arrêt du même chemin vérifié.
Cas de seconde fenêtre : nouveaux appuis refusés en sélection ambiguë, key-up encore acheminable au jeu d’origine identifié ; régression simulée réussie. Le renforcement ne change pas les réglages de pilotage mesurés dans la série.

### Installateur et confidentialité
scripts/publish.ps1 puis build-installer.ps1, dont -TestBuild : réussite. scripts/test-installer.ps1 -TestBuild : installation, mise à niveau, fichiers conformes, démarrage de contrôle, absence de base personnelle, désinstallation et conservation du fichier utilisateur de test réussis (installer-validation.json). Setup normal 1.0.37 produit et conservé sous son nom versionné. Aucune base/capture/sauvegarde privée ajoutée aux fichiers suivis ; .tools et TestResults ignorés. Aucun commit, push ni publication distante.

### Installation personnelle demandée
L’ancienne application a été fermée proprement. Sauvegarde fraîche sous .tools/private-backups/before-install-1.0.37-20261203-174528 : SQLite integrity_check ok, empreintes et comptages des 14 tables identiques source/copie ; file capture-pending copiée. 141 poissons Held et 64 réglages au point de sauvegarde. Aucun état de test ou ancien profil restauré.
Installation silencieuse normale réussie, EXE installé 1.0.37.0 identique par SHA-256 à dist/FishaoCompanion.exe. Vérification avant relance : les 14 tables complètes et les 64 réglages sont strictement identiques à la sauvegarde. Après relance : seules les Settings changent ; uniquement la nouvelle clé fishing-auto-qte passée à true via la case réelle de la page Paramètres, pour l’essai demandé. Données métier et clé catch-auto-close conservées. Retour à l’accueil : présentation personnelle et valeurs observées conservées. Aucun lancer déclenché.
Preuves : qte-137-install-baseline.json, qte-137-install-data-check.json, qte-137-personal-install.log. Les nouveaux profils conservent le défaut Auto-QTE=false ; l’activation concerne uniquement le profil personnel demandé.


## Auto-QTE et entrées manuelles — 1.0.38 livrée le 03/12/2026

### Cause et correction
Le contrôleur conservait Held sans réémettre une direction inchangée. Un key-up manuel reçu par AIR pouvait remettre ce slot à false ; le contrôleur croyait encore le maintenir. WindowQteArrowEmitter.Synchronize rétablit l’état directionnel à chaque lecture fraîche/stable : A/D et sens opposé relâchés, flèche choisie réaffirmée, ou neutralisation au centre. Les autres touches/clics ne sont ni bloqués ni rejoués, le clavier global Windows n’est pas modifié.
Les événements de premier plan redondants sur le jeu sont ignorés. Une perte de contexte pendant l’envoi lève QteContextChangedException, traitée comme suspension récupérable sans décocher le choix ; nouveaux appuis revérifiés immédiatement avant envoi. Une erreur réelle de transport conserve son arrêt avec message. Les boutons appuyés/survolés restent reconnus par plusieurs échantillons de surface.
Les relâchements décidés par le pilotage au centre ne sont pas supprimés. Hors jeu/QTE lisible, aucune resynchronisation nouvelle ; arrêts volontaires par case/bouton/Ctrl+Alt+F9 conservés.

### Vérifications ciblées
- scripts/build.ps1 : réussite, 0 erreur, aucun avertissement C# ; NU1900 lié à l’audit NuGet indisponible demeure.
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte' -LogFileName qte-input-continuity.trx : 40/40 réussis. Reproduction simulée : key-up manuel effaçant la direction du client, appui opposé, état neutre, reprise après course de premier plan, boutons appuyés/survolés et cas de sécurité existants.
- Assertions supplémentaires absence de resynchronisation hors phase/option inactive : 22/22 tests du contrôleur réussis, qte-input-continuity-controller.trx ; inclus dans les mêmes 40 cas, pas 62 tests distincts.
- Paquet autonome --capture-qte-checks --images-only sur les trois images utilisateur : 17/17 contrôles réussis, qte-138-images.json, RealGameInputSent=false. QTE et ses échelles reconnus ; calendrier/échec non assimilés à une capture.
- scripts/publish.ps1, build-installer.ps1 -TestBuild et build-installer.ps1 : réussite. test-installer.ps1 -TestBuild : installation, mise à niveau, fichiers, absence de données personnelles, démarrage de contrôle, désinstallation et fichier utilisateur de test préservé, tous réussis (installer-validation.json).
- Aucun nouveau benchmark réel sous entrées physiques réalisé pour ce correctif. Le 19/20 de 1.0.37 reste historique ; aucun nouveau taux de victoire annoncé. Aucun parcours UI global ou lancer réel déclenché.

### Installation personnelle
L’ancienne application a été fermée proprement. Sauvegarde fraîche .tools/private-backups/before-install-1.0.38-20261203-180509 : integrity_check ok, empreintes/comptages des 14 tables identiques, file privée copiée, 146 poissons Held et 65 réglages conservés. Une sauvegarde de précaution avant le développement avait également été vérifiée.
Installateur personnel exécuté avec succès, EXE installé 1.0.38.0 identique par SHA-256 au paquet validé. Avant relance : les 14 tables et 65 préférences sont identiques à la sauvegarde. Après relance : toutes ces empreintes sont encore identiques, Auto-QTE=true et fermeture indépendante conservée ; overlay personnel inspecté, valeurs et présentation préservées. Preuves privées : qte-138-install-baseline.json, qte-138-install-data-check.json, qte-138-personal-install.log. Aucun ancien profil restauré, commit, push ni publication distante.

## Auto-QTE : réactivité et stabilité — 04/12/2026, évolution locale non installée

### Diagnostic et changements

Lire docs/QTE_RELIABILITY.md pour la mécanique, les hypothèses, les résultats défavorables et les composants concernés. Les anciens journaux donnent une cadence médiane de 62–63 ms et une tentative non confirmée avec jusqu’à 2,41 jauges/seconde ; ils ne contiennent pas les images permettant d’attribuer tous les échecs à la perception. Physique du client vérifiée par lecture locale du fichier : pas de 35 ms, impulsion directe et amortissement de la dérive. Aucun code ni ressource propriétaire livré.

Capture synchrone sur surface GDI réutilisée, recherche complète puis région comprenant les repères du panneau. Origine paire pour conserver la phase du balayage ; timestamps d’acquisition précis et étapes séparées ; aucune file d’images ni OCR active. Thread d’acquisition dédié et minuteur haute résolution, budget total de 16 ms. Premier essai de redécouverte rapide après perte de région, puis cadence inactive de 100 ms si l’incertitude persiste. Prédiction tenant compte de la dérive et des commandes déjà émises ; arrêts et resynchronisation manuelle conservés.

### Compilation

scripts/build.ps1 exécuté après les dernières modifications de code : réussite, 0 erreur, aucun avertissement C#. Sept occurrences de NU1900 : index d’audit NuGet inaccessible ; l’audit de vulnérabilités n’est pas validé. Aucun publish, paquet ou installateur exécuté pour cette évolution.

### Tests ciblés

scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte|FullyQualifiedName~QteClosedLoop|FullyQualifiedName~QteTrials|FullyQualifiedName~QteDecisionReplay' -LogFileName qte-predictive-final.trx : **68/68 réussis**, aucun ignoré. Le succès de la suite n’est pas le taux de réussite des QTE simulés.

Sécurité : aucune entrée option inactive/hors phase, perte de premier plan, image absente/périmée, déplacement de géométrie, changement de cible, reprise après deux lectures fraîches, réinitialisation entre poissons, priorité des arrêts, échéance ne générant que des relâchements, relâchement refusé restant à réessayer. Régressions de saisie manuelle 1.0.38 conservées.

Le test spécifique d’invariance ROI a d’abord échoué pour deux décalages : X/Y/largeur alternaient d’un pixel et inventaient du mouvement. qte-region-phase-before.trx conserve ces deux échecs du prototype. Correction des origines de découpage ; vingt lectures successives exactement identiques à la lecture complète pour chaque cas. Tous inclus dans les 68 tests finaux.

### Rejeux de perception et de décisions

96 images générées : quatre échelles, trois largeurs vertes, huit positions/déplacements ; absence d’indicateur rejetée. TestResults/qte-region-replay-final.json : analyse pleine image médiane **2,201 ms**, P95 7,0882 ms ; ROI médiane **0,0985 ms**, P95 0,3385 ms. Captures/transport exclus de ce microbenchmark. La comparaison antérieure 3,82/0,15 ms reste un résultat intermédiaire, pas la dernière mesure.

TestResults/qte-decision-replay.json : exactement les mêmes 40 lectures à l’ancien et au nouveau contrôleur avec émetteurs factices ; inversions rapides, limites/zone étroite, images manquées, délais variables et successions de QTE. Ce rejeu vérifie la perception/les décisions ; il ne prouve pas une victoire interactive.

### Simulation interactive comparative

5 600 essais sur sept scénarios, deux cadences et deux pilotes, perturbations communes indexées par le temps. Graines 1–40 de mise au point, 41–120 de première validation, 121–200 réservées à la comparaison finale après alignement de la politique de redécouverte sur l’hôte. Modèle de progression/dérive simplifié, pas de rendu réel ou de transport Windows ; cible chromatique assimilée à la zone physique, difficultés déclarées sans relation inventée avec la rareté. Limite artificielle de 30 secondes. Tous les échecs restent dans les résultats.

Dernière cohorte, **560 essais par combinaison** :

| Mesure | Ancien/62 ms | Nouveau/62 ms | Ancien/16 ms | Nouveau/16 ms |
|---|---:|---:|---:|---:|
| Réussites simulées | 174 (31,1 %) | 167 (29,8 %) | 207 (37,0 %) | 213 (38,0 %) |
| Temps en zone, pondéré par durée | 68,95 % | 69,61 % | 69,33 % | 69,86 % |
| Sorties/minute simulée | 29,47 | 26,90 | 30,94 | 30,84 |
| Récupérations/minute simulée | 23,93 | 20,13 | 26,93 | 26,62 |
| Inversions/minute simulée | 62,84 | 48,23 | 110,69 | 61,33 |
| Plus longue excursion | 3 500 ms | 3 605 ms | 4 270 ms | 3 955 ms |

Gain limité du pilote à cadence identique rapide, baisse des inversions par rapport à la seule accélération de l’ancien pilote ; régression à cadence lente explicitement conservée. L’ensemble ne réussit pas tous les QTE du modèle. Zone étroite : **0/80** dans les deux combinaisons extrêmes. Nouveau/16 ms : 347 échecs, dont 315 épuisements, 27 délais artificiels et 5 limites. Aucun de ces taux synthétiques n’est un taux réel ou une preuve de l’objectif utilisateur.

TestResults/qte-closed-loop-final.json conserve tous les essais. tools/analyze-qte-results.py produit qte-closed-loop-final-analysis.json : 1 479 échecs analysés individuellement sur les quatre bras de la dernière cohorte, faits et 24 derniers pas conservés. Une grande dérive ou une image manquée ne prouve pas à elle seule une impossibilité de récupération. Variantes intermédiaires défavorables, modèle initial à 20 ms corrigé et mesures antérieures conservés dans les rapports privés ; aucune installation de ces variantes.

### Capture et cadence natives, commandes factices

Diagnostic App --qte-pipeline-checks --report TestResults/qte-native-pipeline-final.json : **réussi** sur la compilation finale. Fenêtre de test synthétique seulement, quatre échelles, 40 lectures variables puis 40 acquisitions en boucle. Émetteur factice : RealGameInputSent=false, NativeTransportMeasured=false. Aucune fenêtre du jeu activée ou entrée de jeu générée par ces contrôles. Premier lancement arrêté faute de premier plan ; reprises avec la seule fenêtre de test activée réussies, sans masquer le premier rapport.

| Étape médiane | Découverte complète (4 lectures) | ROI (36 lectures) |
|---|---:|---:|
| Capture | 1,7642 ms | 0,3348 ms |
| Analyse | 0,5538 ms | 0,1343 ms |
| Décision/émetteur factice | 0,0024 ms | 0,0064 ms |
| Âge acquisition → décision factice | 2,2314 ms | 0,4684 ms |

Boucle de 40 acquisitions : intervalle médian **16,3691 ms**, maximum 16,5451 ms ; âge médian **0,6265 ms**, maximum 7,9725 ms. Capture 0,3671 ms, analyse 0,2127 ms et décision factice 0,0049 ms en médiane. Minuteur haute résolution disponible. Interruption d’une attente en cours mesurée à **0,3015 ms après la demande d’annulation** ; ce n’est pas une mesure de relâchement consommé par le jeu ni du raccourci réel. Aucun service de jeu ni base personnelle utilisé par ce diagnostic.

### Données, périmètre et validation restante

Sauvegarde fraîche avant modification significative : .tools/private-backups/before-qte-predictive-20261204-023622 ; SQLite Backup API, integrity_check ok, 14 tables comptées, file privée copiée et sources concernées préservées. Les vérifications n’écrivent pas dans le profil personnel. Les fonctions de capture/inventaire/vente, données, préférences et application installée 1.0.38 sont conservées ; les fichiers déjà modifiés avant cette tâche n’ont pas été réinitialisés.

Aucun parcours UI global, lancer de pêche, clic de vente/équipement, test interactif en jeu, installation, commit, push ou publication réalisé. Nouveau transport clavier, délai de présentation du client et réussite interactive encore à mesurer après accord explicite, sur lancers manuels et diagnostic isolé. Le 19/20 de 1.0.37 reste historique. L’objectif de réussir tous les QTE demeure ouvert ; aucune garantie de réussite ni de 80 % universels annoncée.


## Livraison personnelle 1.0.39 — 04/12/2026

### Autorisation et périmètre
L’utilisateur a autorisé les vérifications et l’installation locale sans nouvelle demande de confirmation ; instruction ajoutée à AGENTS.md. Les lancers, ventes et équipements restent manuels. Les résultats de simulation précédents ne sont pas un taux réel et leurs échecs sont conservés.

### Vérifications du paquet final
- scripts/publish.ps1 : paquet autonome 1.0.39.0 créé. Copie explicite de CAPTURE_QTE.md et QTE_RELIABILITY.md ajoutée à la préparation des documents ; nouveau document inclus dans l’installateur. Aucun changement de contrôleur depuis les 68 tests précédents, seule la version de livraison évolue.
- scripts/test.ps1 -Filter 'FullyQualifiedName~FishingQte|FullyQualifiedName~QteClosedLoop|FullyQualifiedName~QteTrials|FullyQualifiedName~QteDecisionReplay' -LogFileName qte-139-final.trx : 68/68 réussis, aucun ignoré, 5 600 essais de modèle dans le test comparatif. NU1900 : audit NuGet toujours indisponible, pas présenté comme validé.
- Paquet autonome --capture-qte-checks --images-only sur les trois références utilisateur : 17/17 contrôles réussis, qte-139-images.json, aucune entrée de jeu.
- scripts/build-installer.ps1 -TestBuild et test-installer.ps1 -TestBuild : validation finale réussie (installer-validation.json). Installation, mise à niveau, empreintes EXE/ressources/document QTE, absence de base personnelle, démarrage isolé, désinstallation et fichier utilisateur de test préservé.
- Premier essai restreint non concluant à cause de l’accès au registre ; relance autorisée hors restriction réussie. Le contrôle renforcé a ensuite repéré l’absence du document dans dist/docs, corrigée dans le script de préparation et le paquet ; rapport intermédiaire qte-139-installer-missing-doc.json conservé. Dernière exécution complète réussie.
- Installateur personnel compilé avec succès ; aucune publication distante, aucun commit/push.

### Observation réelle autorisée
qte-139-live-series.json : diagnostic actif pendant 351,7116 s, arrêté proprement par Ctrl+Alt+F9. 0 QTE rencontré, 0 tentative, 0 victoire, 0 échec, aucune direction émise et aucune erreur. Aucun lancer généré. La présence du jeu sans QTE n’est pas une preuve de réussite interactive ; aucun nouveau taux réel annoncé. L’ancien pilote était désactivé par l’indisponibilité du raccourci réservé au diagnostic ; l’ancienne application conservait les services d’enregistrement des captures. Son choix initial a ensuite été rétabli exactement, sans restaurer une ancienne base.

### Sauvegarde, installation et relance
Une première copie de la file active a rencontré un fichier déjà traité ; elle n’a pas été considérée comme sauvegarde finale. Application fermée normalement puis sauvegarde cohérente vérifiée avant les essais. Nouvelle sauvegarde fraîche juste avant installation : .tools/private-backups/before-install-1.0.39-20261204-034120, SQLite Backup API et integrity_check ok, 14 tables, 67 réglages et 181 fichiers privés copiés avec empreintes vérifiées.

Réglage Auto-QTE temporairement false durant le diagnostic, rétabli à son true d’origine avant installation : qte-139-preference-restoration.json, aucun autre réglage modifié ; 67 valeurs identiques à celles d’avant les essais. Mise à jour personnelle silencieuse réussie, EXE installé 1.0.39.0 identique par SHA-256 au paquet ; document QTE installé identique à sa source.

qte-139-data-before-relaunch.json puis qte-139-data-after-relaunch.json : integrity_check ok, empreintes/comptages des 14 tables et 67 réglages strictement identiques à la sauvegarde fraîche ; Auto-QTE=true. Overlay relancé et accueil inspecté, valeurs et présentation conservées. Aucun parcours UI global, aucune vente/équipement/pêche automatisée. Les limites de docs/QTE_RELIABILITY.md restent applicables, objectif « tous les QTE » non démontré.


## Capture rapide 1.0.40 — bilan du 04/12/2026

### Audit et référence

Détail complet dans [docs/CAPTURE_PERFORMANCE.md](docs/CAPTURE_PERFORMANCE.md). Ancien système déjà séparé de l’OCR, mais 1–4 compressions/réécritures synchrones dans l’acquisition, attente de 40 ms après travail, file d’identifiants non bornée, OCR retardé à +350 ms. GDI ROI 1000×700, allocation de surface/tableau par lecture, OCR Windows original + masque doré, identité espèce/variante/génération, GUID durable, idempotence SQLite. Taille facultative, XP ignorée, confirmations/calendriers/ancien format préservés.

Référence AVANT modification, capture-performance-before.json : 30 rejeux d’une image réelle privée, 10 OCR ; détection moyenne 0,275 ms, copie 0,512 ms, première sauvegarde 8,564 ms, somme des quatre sauvegardes 79,162 ms, prétraitement/OCR 69,899 ms et validation 6,052 ms. Ce n’est pas une mesure de visibilité ni de cadence en jeu. Le profil personnel utilisait 0,1 s, pas le défaut historique 0,3 s. Aucun pourcentage ancien/nouveau en jeu inventé.

### Architecture finale et compilation

Surface GDI réutilisée dans ResultCapture, même ROI ; producteur dédié à période budgétée 16 ms avec minuteur précis. BufferedCatchInbox : clones indépendants, 8 lots / 64 Mio réservés, un writer disque, première sauvegarde puis scellement/finalisation, consommateur réveillé par notification bornée. Seuil durable 256 fichiers / 512 Mio, dépassement borné des lots déjà admis ; aucune éviction. Erreurs disque réessayées, fermeture interdite sans première sauvegarde. OCR réutilisé pour images identiques uniquement au sein du lot. Fermeture normale attend la vidange sans bloquer le dispatcher.

Échap ciblé down/up au seul FishaoGame unique actif, image positive fraîche <100 ms, géométrie/DPI constants, première sauvegarde disponible et une tentative par apparition. Pas de frappe globale ni spam ni touche anticipée pendant le QTE. Fermeture manuelle conservée ; ancien clic calibré sélectionnable. Options/délai/point existants préservés ; délai zéro nouveau. Dossiers privés, format fcp v1 et schéma SQLite inchangés.

scripts/build.ps1 exécuté avec succès ; dernière reconstruction forcée `dotnet build FishaoCompanion.sln -c Release -t:Rebuild --no-restore -m:1` réussie, zéro erreur et zéro avertissement C#. NU1900 : source d’audit NuGet indisponible. Ancien CS4014 de la fermeture asynchrone corrigé. Les deux derniers tests de notification n’étaient pas inclus dans une compilation incrémentale commencée avant leur ajout ; reconstruction forcée puis vérification des noms dans le TRX final.

### Tests automatisés

- capture-performance-targeted.trx : 55/55 réussis.
- capture-performance-regression.trx : première suite complète, 2 421 réussis.
- capture-performance-final-targeted.trx : un nouveau cas synthétique de bandeau incomplet mal défini échoue, 117 autres réussis. Effacement 130 px laissait des repères compatibles avec les offsets autorisés ; fixture corrigée pour section supérieure manquante de 220 px, sans modifier les seuils de production.
- capture-performance-final-targeted-v2.trx : 118/118 réussis.
- capture-performance-final-rebuilt.trx : **2 426/2 426 réussis**, dont SealedPersistenceWakesRecognitionWithoutDiskPolling et IdleRecognitionWaitIsCancelledForShutdown.
- Cas : copies indépendantes après écrasement du buffer et fermeture 0/50/100/150/200/300/500 ms, première sauvegarde avant fin du lot/OCR, absence de réécriture après consommation, deux poissons identiques distincts, mémoire saturée, limite disque et reprise après consommation, taille maximale, sauvegarde temporairement verrouillée, cent observations successives et reprise du format historique, rejet des panneaux tronqués/vides et calendriers.

Les durées courtes testent la conservation APRÈS admission : elles ne prouvent pas la détection d’une popup de 50 ms en jeu. Aucune session de plusieurs heures ni preuve universelle sous forte charge.

### Essais réels autorisés, lancers et QTE manuels

capture-performance-live.json : 121,3456 s, 5 lots admis, 5 envois Échap suivis de 5 absences, 5 prises enregistrées, 0 fichier restant. Détection → envoi moyen 30,767 ms ; intervalle réel des frames 31,218 ms avec Task.Delay(16), origine de la correction de cadence.

Après autorisation explicite renouvelée (« Échap ciblé : lance le second essai »), capture-performance-live-precise.json : 121,4085 s, **9 lots admis, 9 envois, 9 absences, 9 prises enregistrées, 0 restant**. Capture moyenne 1,085 ms (P50 1,001 / P95 1,561 / P99 1,906, 7 437 frames), détection visuelle 0,078 ms. Intervalle TickCount moyen 16,323 ms ; mesure de période descriptive, pas horloge de composition graphique. Prétraitement 17,308 ms, OCR 92,767 ms, validation 4,035 ms, enregistrement/rafraîchissement 79,893 ms ; total moyen 504,131 ms depuis observation. Échantillon de neuf poissons trop petit pour une garantie P95/P99 de fermeture ou de reconnaissance.

**Critère principal :** envoi moyen 20,178 ms après détection (médiane 16,178), mais première absence VISUELLE moyenne **323,111 ms**, étendue 297–359 ms, contre 343,8 ms dans la première cohorte. Baisse descriptive entre itérations nouvelles : 34,4 % pour l’envoi, seulement 6,0 % pour cette mesure d’absence ; aucun essai contrôlé avec l’ancien binaire. **Objectif de réduction de visibilité de 50–67 % non démontré.** Aucun délai exact depuis l’apparition physique ni temps de disponibilité d’un nouveau lancer n’a été mesuré.

Lecture hors ligne du client déjà extrait : canClosedByEsc=true et gestion ESCAPE appelle close ; la chaîne de fermeture aboutit à un TweenMax alpha=0 avec délai de 0,25 s et durée de 0,25 s. Cette animation du client explique de manière cohérente le résiduel observé. Aucune modification du client, ressource ou instruction propriétaire livrée. Pas de spam pour masquer cette limite. Références de méthodes privées et distinction des mesures dans docs/CAPTURE_PERFORMANCE.md.

Deux cohortes : **14/14 observations détectées et admises reconnues/enregistrées**, aucun identifiant répété ni image restante ; ce n’est pas le taux par tous les poissons réels, dont le nombre n’est pas connu. Les commandes ont été adressées à la fenêtre du jeu, sans clavier global ; un contrôle Windows ultérieur a été interrompu et aucune entrée de jeu supplémentaire n’a été effectuée.

### Ressources

Seconde cohorte : CPU processus 10 875 ms / 121,408 s, environ 8,96 % d’un cœur logique ; pic working set 244 514 816 octets (233,2 Mio). Première cohorte : 7 500 ms / 121,346 s, environ 6,18 % d’un cœur ; pic 246 243 328 octets. Cadence différente, poissons et charge non contrôlés, compilation concurrente : pas de conclusion universelle sur CPU. GPU non mesuré. Limite de 64 Mio porte sur les copies admises de la file, pas sur tout le runtime/OCR.

### Données et paramètres

Sauvegardes privées via SQLite Backup API + integrity_check ok, 14 tables et 67 réglages, fichiers privés copiés et vérifiés avant changement/essai. capture-performance-data-final.json : anciennes lignes Fish/Areas/Gear/Prices/PriceCorrections/Catches/Attempts/Sales/Alerts/Notifications intégralement préservées, integrity_check ok ; les 14 identifiants mesurés sont uniques et présents en base. Pas d’autre capture de même espèce/variante dans les trois secondes autour de ces 14 identifiants. Des prises supplémentaires ont continué à apparaître dans le profil en dehors des mesures ; elles n’ont été ni restaurées ni supprimées. Seul player-level-observation diffère de la sauvegarde pendant l’activité de l’ancienne application ; options de fermeture et Auto-QTE non persistées par le diagnostic. Aucun secret/base/capture/sauvegarde ajouté à Git ; contrôle des fichiers déjà suivis sur ces motifs vide.

### Paquet, interface et installation

Publication autonome 1.0.40 construite, rapport technique inclus dans publication et installateur. capture-performance-package-smoke-v2.json : 615 espèces, 1 230 prix de référence, persistance et sauvegarde/restauration sur profil isolé réussies. capture-performance-package-ui-v2.json : huit contrôles réussis, Échap par défaut, zéro enregistré, retour clic/calibrage et retour Échap ; rendu capture-performance-ui-v2.png inspecté, deux cartes lisibles. Exécution du bundle avec DOTNET_BUNDLE_EXTRACT_BASE_DIR privé sous .tools et Start-Process -Wait, rapports Success=true ; premiers lancements directs sans rapport non considérés comme preuve.

Essais de fixture GDI isolée (native, native-v2, native-v3) refusés sur perte de premier plan/activation interrompue : gardes conservées, aucune comparaison de gain GDI ancien/réutilisé publiée. Ancien contrôle UI global interrompu par raccourci QTE indisponible ; vérification capture-only réussie ensuite, pas d’affirmation de contrôle Auto-QTE natif nouveau.

Installateurs normal et TestBuild construits. `scripts/test-installer.ps1 -TestBuild` a refusé le cycle installation/mise à niveau/désinstallation car une identité de test est déjà enregistrée ; aucune entrée existante supprimée ni installation remplacée pour contourner la garde. Ne pas réutiliser un ancien installer-validation.json comme preuve 1.0.40. Installation personnelle et relance par Codex non effectuées après interruption du contrôle Windows. Aucun commit, push ni publication distante.


### Dernière revue de compatibilité
Budget adaptatif à 1–4 images pour préserver les grandes résolutions dans la même borne RAM, avec cas 4200×1000 / trois copies ; limite fcp de 64 000 000 octets préservée. Retour au jeu après confirmation résolu au moment du choix utilisateur. scripts/build.ps1 réussi, zéro erreur/C# ; aucune nouvelle modification de QTE ni nouvel essai de jeu. La suite complète précédente reste à 2 426 réussites ; contrôle ciblé final après cette correction dans capture-performance-last-targeted.trx.

Contrôle final de compatibilité : capture-performance-last-targeted.trx, **121/121 réussis**, incluant le cas de grandes images et les deux tests de notification (noms vérifiés dans le TRX). Aucun échec ; pas de répétition des essais réels après les corrections limitées à la compatibilité des grandes images et au retour de confirmation.

## Acquisition et fermeture — 1.0.41 préparée, 04/12/2026

Rapport détaillé : [docs/CAPTURE_READINESS.md](docs/CAPTURE_READINESS.md). Première image strictement qualifiée scellée, copie indépendante et première sauvegarde FCP sans compression coûteuse ; réveil du producteur, image fraîche/contexte vérifié puis fermeture, sans attendre compression finale/OCR/SQLite. Chemin conservateur pour les images non qualifiées, secours conditionnel borné, compatibilité du format et des observations conservée. Délai/options existants non modifiés par l'essai. Version installée conservée et relancée après les tests.

### Mesures et stratégies

- `capture-transition-rates.json` : étude passive initiale ; plafond de pixels sur disque atteint pendant 120 Hz, statistiques suivantes non utilisées. `capture-transition-rates-metadata.json` : reprise sans pixels écrits, aucune perte de file. Cadences acquises 29,763 / 58,810 / 116,735 / 140,136 / 221,999 Hz pour cibles 30/60/120/144/240 ; 66,29 / 76,77 / 91,44 / 92,87 / 95,50 % de répétitions. Scènes différentes, aucun gain de latence démontré au-delà de 60 Hz. GPU non mesuré.
- `capture-transition-quality-early.json`, `capture-transition-quality-adaptive.json` : nom parfois reconnu environ 100 ms avant le détecteur strict, mais une taille perdue (puis 2 cm sur image suivante) parmi trois apparitions. Seuil précoce écarté et refusé par le diagnostic actif. Pas de « première frame exploitable universelle » démontrée.
- Tentative du binaire archivé 1.0.40 pendant 90 s : aucune fiche observée, aucune conclusion de performance. Mode instrumenté `Legacy140` : `capture-cohort-legacy-assisted.json`, cinq admis/enregistrés, file vide en 117,916 s, Auto-QTE habituel conservé. Son étiquette n'est pas un délai de 140 ms ; référence instrumentée distincte d'un essai réussi du binaire archivé.
- `capture-cohort-matrix.json` : quatre blocs expressément autorisés dans une session de 549,308 s, 12 admis/enregistrés, 3 par bloc ; six Échap (avec/sans confirmation), trois clics calibrés, trois gestes manuels. Les trois clics manuels sont réellement observés ; aucun geste manuel concurrent d'une fermeture automatique. Dernier bloc annoncé tardivement : les temps humains ne mesurent pas un réflexe entraîné. Aucune entrée diagnostique abandonnée, aucune erreur QTE rapportée ; aucun lancer automatisé.
- `capture-cohort-comparison.json` : admission → commande moyenne 36,521 ms référence, 8,883 ms première image/Échap, 67,979 ms confirmation/Échap, 41,253 ms clic ; médianes 33,343 / 5,944 / 68,299 / 40,360 ms. Sauvegarde → relâchement 13,215 / 1,949 / 5,090 / 37,097 ms. Admission → sauvegarde 21,771 / 5,560 / 62,119 / 3,555 ms. En confirmation, il s'agit de la sauvegarde contenant les images requises. Compteur d'admission après copie, distinct du début de capture.
- Apparition estimée avant admission : 131–143 ms en moyenne selon bloc. Visibilité estimée jusqu'au quasi-fond : référence 639,799 ms (5 fins), première image/Échap 631,119 ms (2 fins, une inconnue), confirmation 672,456 ms (3), clic 638,862 ms (3), manuel 3 730,936 ms (3, attente humaine incluse). Pas d'avantage visuel net du clic. Échap conservé pour son transport plus court, clic toujours disponible.
- Réaction après relâchement : environ 263–283 ms ; fondu échantillonné vers quasi-fond environ 198–205 ms. Le client prévoit délai 250 ms puis fondu 250 ms ; les seuils d'opacité coupent la fin. **Disparition complète et prochain lancer NON mesurés directement.** Ne pas appeler ce proxy une disparition complète. Gain descriptif de visibilité première image/référence 1,36 %, pas une comparaison contrôlée ; réduction de 50–67 % et cibles sous 250/200/160/108 ms non démontrées. Gain d'envoi 75,7 % ≠ gain de visibilité.
- 17 admis/enregistrés au total ; une taille inconnue dans le bloc à confirmation supplémentaire. Secours utilisé une fois dans le bloc manuel, taille 2 cm obtenue. Aucune annotation indépendante de toutes les fiches/champs ni dénominateur de tous les poissons pêchés : pas de taux de reconnaissance correcte à 100 % ni de zéro perte universel. Plan 100/1 000/3 000 prises, stratification et bornes binomiales dans le rapport. P95/P99 par poisson non probants avec 3–5 observations ; valeurs descriptives conservées dans JSON.

### Ressources

Matrice avec Auto-QTE : CPU 62 781,25 ms / 549,308 s (11,43 % d'un cœur logique), pic 403 726 336 octets (385,02 Mio). Référence avec QTE : CPU 21 671,875 ms / 117,916 s (18,38 %), pic 399 671 296 octets (381,16 Mio). Scènes, attente et conditions différentes : pas d'attribution causale du gain CPU. File de pixels bornée à 64 Mio, secours compris, distincte du working set global. Acquisition moyenne 1,08–1,17 ms ; analyse instrumentée 0,081–0,105 ms dans les blocs. Première image/Échap, 16 028 lectures : capture P50/P95/P99 0,941/1,753/3,760 ms, validation 0,077/0,127/0,238 ms. Ces queues concernent les lectures, pas les poissons. GPU non mesuré.

### Compilation et tests

- `scripts/build.ps1` final réussi : zéro erreur, aucun avertissement C# ; NU1900 (audit NuGet inaccessible) persiste, aucun audit sécurité réussi revendiqué.
- `scripts/test.ps1 -LogFileName capture-readiness-final-full.trx` : **2 446/2 446 réussis**, aucun ignoré. Suite complète explicitement demandée. Nouveaux cas de qualité, échelle, images coupées, texture, différence RGB/alpha, sauvegarde rapide compatible, nombre durable et secours (annulation/expiration/retard/mauvais identifiant/libération mémoire).
- Un premier essai de qualité a révélé quatre échecs dus au contraste de bord unilatéral ; correction en contraste absolu, puis suite complète réussie. Ne pas effacer l'échec initial ni confondre synthèse et preuve en jeu.
- `scripts/publish.ps1` réussi : bundle autonome **1.0.41.0**, rapport d'acquisition inclus. `capture-readiness-package-smoke.json` Success=true : 615 espèces, 1 230 prix, persistance et sauvegarde/restauration sur profil isolé.
- `capture-readiness-package-ui.json` Success=true : huit contrôles capture réussis (Échap, zéro, clic/calibrage, retour, réouverture). Rendu `capture-readiness-package-ui.png` inspecté : cartes lisibles et options présentes. Auto-QTE indisponible sur ce profil isolé car le raccourci est occupé par l'overlay personnel restauré : attendu, aucun test du QTE réel revendiqué par ce contrôle. Aucun service de jeu ni entrée réelle dans ces contrôles de paquet.

### Préservation, installation et Git

Sauvegarde privée initiale SQLite cohérente : integrity_check ok, 14 tables, 67 réglages, 265 fichiers copiés/vérifiés. `capture-readiness-preservation.json` final : intégrité ok, toutes les anciennes lignes des 13 tables hors Settings intégralement présentes, 17 identifiants mesurés présents exactement une fois, zéro fichier en attente. Seuls `profile` (Level 27 → 28, seul champ changé) et `player-level-observation` ont évolué pendant l'activité de l'ancien overlay. Autres paramètres, calibration et Auto-QTE=true préservés.

EXE installé **1.0.39.0**, SHA-256 `0f9ae7d333b82539e99cd410b6e519a518be0e4630ba713f495b7799e6bfeb81`, inchangé. Overlay installé relancé, fenêtre observée, raccourci du helper libéré avant relance. Aucun installateur exécuté, identité de test existante intacte. Aucune installation personnelle 1.0.41 autorisée/exécutée pour cette demande. Aucun commit/push/publication distante ni opération Git destructive. `git diff --check` sans erreur d'espace ; avertissements de conversion CRLF/LF historiques. Recherche des chemins privés dans les fichiers suivis vide ; TestResults, .tools et dist vérifiés ignorés.


## Inventaire / historique Marché — 1.0.42 préparée, 04/12/2026

### Compilation
`scripts/build.ps1` réussi : 0 erreur, 0 avertissement C#, sept NU1900 car audit NuGet indisponible. Version 1.0.42, installation personnelle conservée. Preuve : `TestResults/inventory-market-release-build.log`.

### Tests de non-régression
Suite complète demandée : 2 461 réussis, 0 échec, 0 ignoré (`inventory-market-full.trx`). Quinze nouveaux cas PriceHistory. Après les derniers ajustements visuels et version : 1 944 tests ciblés réussis (`inventory-market-targeted.trx`, filtre PriceHistoryTests|MarketCatalogueTests|Inventory). Le run complet précède les derniers ajustements de présentation ; logique métier inchangée ensuite. Avertissement de runner VSTEST_ARTIFACTS_DIRECTORY sans échec.

### Interface et navigation
657 assertions WPF réussies (`inventory-market-final-checks.json`), incluant 600 comparaisons Inventaire/Marché. Vrai bouton, normal/Shiny, filtres bloquants, retours successifs, sélection, recherche/tri, périodes, rafraîchissement et états absents/unique/ancien. Quatre thèmes, 720/1100 DIP inspectés visuellement sur captures ; largeurs minimales, défilement horizontal vérifié. DPI réel 96 seulement. Profils synthétiques isolés, services de jeu désactivés ; 600 lots initiaux puis deux cas limites, stock conservé et aucune vente créée.

### Performances
Banc identique 600 lots / 900 poissons / 17 400 prix : construction moyenne 108,15 → 20,96 ms ; ouverture 443,71 → 398,22 ms ; défilement moyen 24,52 → 22,12 ms, maximum 44,03 → 29,88 ms. 8 puis 7 lignes réellement créées sur 600 : virtualisation active. Bench programmatique local, pas une mesure FPS/allocation ni une garantie universelle. Le champ final TotalRows=602 est lu après ajout de deux cas limites ; chronométrages sur 600 avant cet ajout. Référence `inventory-market-before.json`, final `inventory-market-final.json` ; mesures intermédiaires et limites conservées dans le rapport.

### Protection et documentation
Sauvegarde sources et SQLite cohérente vérifiée avant modification (`.tools/inventory-history-backup-20261204-070704`, integrity_check=ok). Aucun changement de schéma ni nouvelle table, un réglage de période dans Settings. Aucun changement de capture/OCR/Auto-QTE ; comparaison des sources avec la sauvegarde confirme le périmètre ciblé. Aucun commit/push/publication ni modification de l’installation personnelle. Rapport détaillé et captures : [docs/INVENTORY_MARKET.md](docs/INVENTORY_MARKET.md).
