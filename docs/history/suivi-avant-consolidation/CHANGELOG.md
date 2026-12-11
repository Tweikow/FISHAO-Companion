> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Journal


**État 1.0.71 :** détection et déclaration des ventes supprimées. Les prix et conseils restent informatifs ; synchroniser le stock après une vente dans le jeu. Les anciennes transactions sont conservées. Les instructions et rapports antérieurs relatifs à la surveillance des ventes sont uniquement historiques. Voir [Journal du stock](docs/STOCK_HISTORY.md).

## 1.0.60 — Consolidation ciblée des échecs (06/12/2026)
- Conserve la fiche visuelle 1.0.59 et la reconnaissance des deux variantes d’échec.
- Diagnostics distincts : panneau, titre, explication, enregistrement/doublon, demande simulée et fermeture native indisponible. État borné en mémoire, sans sondage ni journal répétitif.
- Candidate locale seulement ; aucun transport natif ajouté. Règles publiques et limites dans docs/ESCAPED_CONSOLIDATION.md.


## 1.0.59 — Candidate de reconnaissance des échecs (06/12/2026)
- Localisation dédiée des panneaux compacts et OCR exigeant titre complet et explication connue.
- Rejeux des deux variantes utilisateur, enregistrement isolé et fermeture simulée séparés. Aucun transport natif ni changement du contrôleur QTE.
- Candidate préparée séparément de la livraison visuelle 1.0.59 existante ; voir docs/ESCAPED_RECOGNITION.md.


## 1.0.59 — Fiche d’inventaire allégée (05/12/2026)
- Fiche détaillée organisée selon la maquette : identité, prix, minimum/moyenne/maximum, écart, valeur du stock et historique graphique.
- Paragraphes techniques et répétitions gris/jaunes retirés ; montants et recommandations issus des mêmes données et calculs existants. Aucun changement de stock ou de schéma.
- Correctif visuel ciblé, distinct du paquet 1.0.58 validé ; preuves et mise à jour personnelle dans TEST_REPORT.md.

## 1.0.58 — Consolidation finale (05/12/2026)
- Recommandations de vente recalculées au retour dans l'inventaire et à péremption, seuil et curseur communs conservés.
- Catalogue Guides absent/invalide signalé dans la page sans interrompre l'overlay ni effacer les favoris.
- Validation transversale v1/v2, migrations et restaurations sur profils isolés, cycle installateur à identité unique et ZIP autonome. Aucun schéma supplémentaire, changement QTE ou déploiement personnel.
- Procédure de mise à niveau et retour arrière préparée ; résultats et réserves dans docs/PHASE6.md et TEST_REPORT.md.

## 1.0.57 — Guides (05/12/2026)
- Dix catégories et 25 articles locaux sourcés ; recherche, favoris et lecture intégrée.
- Données dynamiques communes, catalogues existants et navigation contextuelle ; aucun nouveau moteur, schéma ou service permanent. Préparation locale sans installation personnelle.

## 1.0.56 — phase 4, préparation locale (05/12/2026)
- Inventaire compact virtualisé, quatre onglets, seuil de vente 80–100 %, cartes globales et détails historiques à la demande ; synchronisation en haut à droite conservée.
- Profil intégré, FishDex séparé Normal/Shiny, diagnostics datés et export local anonymisé avec aperçu. Version automatique dans l’en-tête.
- Simulateur hors ligne : métriques temporelles et reproductibilité ; contrôleur QTE inchangé. Aucun jeu ni installation personnelle. Rapport : docs/PHASE4.md.

## 1.0.52 — protection et consolidation, préparation locale (05/12/2026)
- Sauvegardes SQLite vérifiées avant publication : fichier temporaire unique, intégrité, FK, schéma/JSON et empreinte ; nettoyage automatique suspendu.
- Restauration coordonnée en maintenance, sauvegarde de sécurité, remplacement contrôlé, blocage après interruption et récupération explicite ; bases incompatibles refusées avant écriture.
- Derniers prix indexés après Reload et reconstructions redondantes de l’Inventaire évitées ; historique de retour borné à seize vues. Bannière et géométries conservées.
- Profilage et validation sur copies uniquement ; schéma v1 conservé. Aucun changement de capture, fermeture ou contrôleur QTE, aucune installation personnelle.
- Guide : docs/DATA_SAFETY.md ; résultats et limites : docs/PHASE0BIS_CONSOLIDATION.md et TEST_REPORT.md.

## Non livré — audit phase 0 du 05/12/2026
- Nettoyage automatique des sauvegardes suspendu dans les sources ; l’ancien nombre conservé ne constitue pas un consentement, interface explicite.
- Audit du projet, références mesurées sur copies, tests de sauvegarde et proposition SQLite sans migration ; bannière conservée, Profil prévu séparément.
- 2 658 tests réussis, DDL proposé contrôlé sur copie ; défaut FK de restauration reproduit et limites documentées dans docs/PHASE0_AUDIT.md. Aucun paquet ni installation personnelle.

## 1.0.51 — ventes et étude QTE (04/12/2026)
- Confirmations de vente spatialement isolées, suffixes/pluriels conservateurs, noms multilignes et lectures contrastées réutilisées ; image du clic fermant la confirmation prise en compte.
- Ventes à vérifier : texte reconnu, images privées bornées, correction explicite espèce/variante/quantité avec le même identifiant transactionnel.
- Étude QTE reproductible ajoutée aux tests ; candidat avec hystérésis non déployé, contrôleur actuel conservé. Fermeture des prises et schéma SQLite inchangés.
- Paquet préparé sans installation personnelle ; preuves et limites : docs/SALES_QTE_STABILITY.md et TEST_REPORT.md.

## 1.0.48 — filtres Normal et Shiny du FishDex (04/12/2026)
- Collection Tous / Débloqués / Manquants et variante Toutes / Normal / Shiny combinables par boutons segmentés.
- Colonnes, progression et manquants de zone adaptés à la variante ; progression globale clairement séparée, variantes indisponibles exclues.
- Résultats actualisés après validation/capture, zones vides masquées, filtres et état développé/replié conservés ; liste observable et ancrage du défilement.
- Aucun changement des preuves, de SQLite, de l’OCR, de la capture ou de l’Auto-QTE. Paquet préparé sans installation automatique.

## 1.0.47 — bassins Club area dans le Marché (04/12/2026)
- Deux filtres distincts : Club area (Fresh water pond) et Club area (Salt water pond), en conservant Club area pour l’ensemble.
- Appartenance exacte aux bassins, recherche/appâts et variantes Normal/Shiny combinables ; aucun changement des prix ou quantités.

## 1.0.46 — Notification FishDex sous l’overlay (04/12/2026)
- Carte de découverte compacte sous le bord inférieur de l’overlay, avec espacement de 8 DIP ; ne masque plus les poissons ni les compteurs.
- Fond, bordure et typographie cohérents avec l’overlay ; Normal cyan, Shiny or, nom distinct du titre et de la variante.
- Surface native possédée, traversante et sans activation ; suit déplacement/masquage sans agrandir l’overlay ni modifier les géométries enregistrées. Masquée s’il manque de la place sous l’overlay.
- Durée et option de notifications conservées ; aucun changement de collection, de capture ou d’Auto-QTE.

## 1.0.45 — FishDex (04/12/2026, préparation sans installation)
- Collection Normal/Shiny persistante indépendante du stock ; initialisation depuis les seules preuves personnelles fiables, sans migration SQLite.
- Onglet FishDex par zones/sous-zones, compteurs dynamiques, recherche/filtres/tris, portraits et derniers déblocages.
- Déclarations manuelles synchronisées avec les fiches Marché ; conservation des captures confirmées et navigation par identifiant/variante.
- Déblocages après validation des captures existantes, notifications discrètes désactivables ; acquisition, fermeture et Auto-QTE préservés.
- Sauvegarde/restauration SQLite et export personnel incluent la collection. Détails et limites : docs/FISHDEX.md.


## 1.0.44 — Marché, Inventaire, ventes et Farm — 04 décembre 2026
- Pourcentage officiel sous le prix, informations de pêche compactes et non dupliquées.
- Inventaire : min/moy/max de période triables, portraits, dégradé de niveau historique et infobulles structurées construites au survol.
- Ventes : tolérance aux images temporairement incertaines, limites indépendantes des lignes, désaccord de prix laissé inconnu, nombres groupés stricts et revue manuelle durable/idempotente.
- Farm : sélection réelle 1–5 étoiles, probabilités de 615 espèces, net ciblé distinct du potentiel des autres captures et coûts de tous les lancers conservés.
- Aucun schéma SQLite modifié. Auto-QTE/capture préservés. Paquet initialement préparé sans installation, puis installation personnelle et relance effectuées sur nouvelle demande après nouveaux contrôles, cycle isolé et sauvegarde fraîche ; fiabilité réelle des ventes encore à mesurer. Rapport : docs/MARKET_INVENTORY_FARM.md.


## 1.0.43 — Marché compact et fiches financières — 04 décembre 2026
- Liste cohérente avec l’Inventaire : lignes 43 DIP, sparklines, variante, variation publiée, quantité possédée et valeur estimée du stock.
- Fiche compacte : prix principal, statistiques de période synchronisées, position factuelle, stock par variante et retour ciblé vers l’Inventaire.
- Filtres rapides et tris supplémentaires ; lieux/appâts et relevés conservés dans les détails. Cache de présentation borné, aucun schéma SQLite modifié.
- Rapport : docs/MARKET_ERGONOMICS.md. Version installée localement après validation du paquet et sauvegarde ; données et réglages préservés. Autorisation permanente de mise à jour locale dès qu’une version est prête et vérifiée, enregistrée dans AGENTS.md.

## 1.0.42 — Historique des prix dans l’inventaire — 04 décembre 2026
- Sparklines légères, périodes globales 7/30/90 jours/tout, infobulles et tri par variation de période ; prix et pourcentage publiés conservés.
- Accès direct à la fiche Marché par identifiant et variante ; filtres bloquants neutralisés, navigation dans le même overlay.
- Indexation groupée des historiques, virtualisation/recyclage, aucune migration ni requête réseau par ligne.
- Rapport : docs/INVENTORY_MARKET.md ; preuves et limites : TEST_REPORT.md. Version installée localement à la demande après validation du paquet et sauvegarde ; données et réglages préservés.

## 1.0.41 — Première image sauvegardée et fermeture — 04 décembre 2026
- Validation visuelle légère, première image qualifiée scellée et écriture initiale rapide compatible ; fermeture après sauvegarde sans attendre OCR, compression finale ou images supplémentaires systématiques.
- Secours conditionnel de même génération, budget mémoire partagé et confirmations RGB distinctes pour le diagnostic ; cadence 60 Hz conservée.
- Comparaisons réelles Échap/clic/manuel et rapport docs/CAPTURE_READINESS.md : 17 admis enregistrés, une taille inconnue ; animation du client toujours dominante, disparition complète non mesurée directement.
- 2 446 tests complets réussis ; version locale préparée, installation personnelle conservée.

## 1.0.40 — Capture rapide et fermeture Échap — 04 décembre 2026
- Acquisition GDI réutilisée et cadencée précisément ; images copiées en mémoire bornée puis sauvegardées sur un worker indépendant.
- Fermeture Échap ciblée après sauvegarde, sans attendre la reconnaissance ; ancien clic calibré sélectionnable et délai réglable jusqu’à 0 s.
- Lots scellés, notifications bornées et garde contre réécriture après traitement ; paramètres et schéma de données conservés.
- Audit, mesures réelles, tests et limites : docs/CAPTURE_PERFORMANCE.md et dernière section TEST_REPORT.md.

## 1.0.39 — Suivi et pilotage Auto-QTE — 04 décembre 2026

- Capture limitée au panneau après découverte, surface GDI réutilisée et grille stable pour éviter le faux déplacement d’un pixel.
- Cadence Windows précise ; mesure séparée de la capture, de l’analyse et de l’émission, images traitées sans file d’attente.
- Estimation du mouvement et anticipation des effets de la dérive et des commandes ; corrections et relâchements bornés, reprise après perte de suivi, arrêts et saisie manuelle préservés.
- 68 tests ciblés, 17 contrôles d’images et installateur isolé validés ; mise à jour personnelle installée après sauvegarde. Aucun nouveau taux réel : aucun QTE rencontré durant l’observation autorisée. Échecs et limites dans docs/QTE_RELIABILITY.md et TEST_REPORT.md.

## 1.0.38 — Auto-QTE et entrées manuelles — 03 décembre 2026

- Resynchronisation des directions à chaque lecture valide : un appui/relâchement manuel ne laisse plus le contrôleur désynchronisé du client.
- Événements de premier plan redondants ignorés ; courses de focus suspendues puis reprises sans désactiver le choix.
- Détection des boutons au survol/enfoncés ; arrêts volontaires et hors QTE/premier plan conservés.
- 40 tests ciblés réussis ; validations et limites détaillées dans TEST_REPORT.md.


## 1.0.37 — Auto-QTE, calendrier et fermeture — 03 décembre 2026

- Auto-QTE optionnel, désactivé sur les nouveaux profils : largeur verte mesurée, corrections vers son milieu, directions maintenues au besoin. Arrêt sur incertitude/premier plan, touche Ctrl+Alt+F9 et bouton intégré ; aucun lancer, équipement ou vente automatique.
- Calendrier de l’Avent exclu par indices cohérents et bande d’eau continue exigée pour les captures. Anciennes fausses détections mises à l’écart sans effacement, panneaux inconnus conservés sans confirmation de poisson.
- Fermeture : absence de valeur ou null = false, choix explicites et réglage indépendant préservés.
- Validation et taux de réussite observé : dernière section de TEST_REPORT.md. L’objectif de 80 % est mesuré sur une série déclarée, sans garantie universelle sur chaque poisson/matériel.


## 1.0.36 — Vente avec inventaire ouvert — 03 décembre 2026

- Le premier clic sur un prix peut désormais réactiver le jeu depuis l’inventaire du Companion : une image fraîche est lue au relâchement, uniquement après acquisition du premier plan, sans générer d’entrée.
- Un clic dans le jeu déjà actif reste lu à l’appui, une seule fois ; changements de contexte, glissements, entrées injectées et anciennes ventes interrompues restent refusés.
- Le même chemin d’enregistrement met immédiatement à jour l’inventaire visible quand l’overlay est inactif.
- Validation ciblée : 61 tests métier, 20 contrôles UI et essai réel d’une Sardinella ×1 à 4 FB avec inventaire ouvert (stock 10 -> 9), historique et autres poissons conservés.

## 1.0.35 — Ventes manuelles chez John — 03 décembre 2026

- Observation passive des clics du joueur, lecture de la quantité finale avant Ok et confirmation visuelle de réussite avant retrait exact par espèce/variante. Aucun clic de vente généré.
- Prix unitaires confirmés par l’utilisateur, montants inconnus explicites, écriture transactionnelle et protection contre les doublons après relance. Captures historiques conservées.
- Correction intégrée de la dernière vente détectée ; inventaire, accueil et statistiques visibles actualisés immédiatement.
- Lecteur OCR Windows partagé avec l’inventaire (repli fr-FR testé), chiffre 1 étroit, curseur de saisie isolé et boutons jaunes au survol pris en compte.
- Vérifications proportionnées à la modification dans AGENTS.md ; scripts/test.ps1 accepte un filtre.
- Validation fonctionnelle avant incrément : 2 317 tests métier, 17 contrôles UI ciblés, huit essais numériques avec Windows OCR et trois images de référence. Une vente manuelle réelle de Blue Striped Grunt ×1 à 6 FB enregistrée une seule fois après confirmation native ; profil de test uniquement, historique et autres poissons conservés. Limites et preuves dans TEST_REPORT.md.

## Overlay unifié — 30 novembre 2026

- Scrollbars verticales/horizontales fines et sombres, curseur arrondi gris bleuté et interaction cyan, thème commun à tous les écrans.

- Inventaire et outils convertis en vues internes ; suppression de leurs fenêtres produit séparées.
- Navigation Retour/Pêche dans le cadre unique, agrandissement temporaire et restauration du format compact.
- Formulaires et confirmations intégrés, y compris confirmations imbriquées ; sélecteurs de fichiers Windows conservés.
- Transparence, premier plan, déplacement et raccourcis partagés entre toutes les interfaces.
- Test WPF de navigation : fenêtre unique, formulaires/confirmations intégrés, géométrie et transparence préservées. Inventaire et retour compact également vérifiés visuellement sur copie isolée.

## Détection rapide et inventaire visuel — 30 novembre 2026

- Acquisition séparée de l'OCR, délai nominal 80 ms et file de quatre images en mémoire ; conservation des panneaux brefs.
- Validation sur la première image pour les noms vérifiés, maintien des contrôles d'ambiguïté et anti-doublon.
- Correction des noms Bream/Brearn et comparaison des titres issus des prétraitements.
- Inventaire en tableau avec cases, recherche, sélections, tailles, valeurs et dates.
- Retrait multiple / vidage confirmés, sauvegarde et annulation du dernier lot ; captures historiques préservées sans revenus fictifs.
- 97 tests réussis ; interface et sélection vérifiées sur copie isolée, Bream 35 cm / 21 XP reconnu sur le client.

## Mise à jour automatique — 30 novembre 2026

- Observation locale du panneau « CAUGHT! », prétraitement de la police dorée, validation espèce/taille et enregistrement automatique.
- Anti-doublon par état de panneau, lectures stables et persistance transactionnelle de la signature.
- Suppression des commandes de session dans l'overlay ; compteurs quotidiens automatiques.
- Catalogue complété depuis les 24 filtres publics de zones : 615 espèces, 1 230 prix publiés dans le HTML, sans exécution de scripts.
- Actualisation automatique des prix, conservation hors connexion, fusion du nouveau référentiel avec sauvegarde.
- Raccourci FISHAO Companion créé sur le Bureau ; une seule instance par registre.
- 85 tests automatisés réussis ; Bluegill 15 cm reconnu sur le client réel, un seul événement pour quatre lectures du panneau.

## 1.0 — 30 novembre 2026

- Recentrage demandé par l'utilisateur : overlay principal sans bordure, premier plan, transparence/taille, cartes configurables, dernier poisson et valeur, inventaire déclaré et total. Outils complets accessibles à la demande.
- Accord des responsables rapporté explicitement par l'utilisateur : activation de l'overlay indépendant ; distinction maintenue avec l'OCR en direct non calibré.
- Raccourcis Ctrl+Alt+F8/F9, mode traversant et icône de récupération ; refus du mode traversant sans mécanisme de récupération disponible.

- Création de l'application WPF, SQLite, collecteur, import/export, catalogue, marché, registre personnel, statistiques, simulateur et recherche locale.
- Imports officiels initiaux sans historique fictif.
- OCR sur fichier manuel et verrouillage des intégrations en jeu.
- Correction du démarrage : les appâts homonymes utilisent désormais l'identifiant public de leur image, pas uniquement leur nom. Ajout d'un test d'intégration du seed livré.
- Correction de la fermeture : sauvegarde des dimensions avant destruction de la fenêtre, avec normalisation des valeurs NaN/Infinity ; tests de régression.
- Correction du fond de fenêtre principal et de l'affichage des objets dans les listes déroulantes.
- Mise à jour des dépendances signalées par le premier audit NuGet.

## 1.0.1 — 01/12/2026
Captures renforcées pour les traits OCR ajoutés aux noms et le déplacement du panneau fenêtré/maximisé. Actualisation du marché dédiée ; en cas de 403, lecture visible de la page publique dans le même overlay, puis retour avec les derniers prix. Tests : 169 cas automatisés, 30 scénarios UI, panneau réel Common Nase et 1 230 prix réels depuis le lecteur intégré. Nouveau setup disponible dans dist/FishaoCompanion-Setup-Windows-x64.exe.

## 1.0.2 — Actualisation du Marché
Le bouton met à jour les prix en arrière-plan, tout en conservant la liste et ses filtres à l'écran. Les fiches ouvertes rafraîchissent le prix actuel, les min/max et le graphique de l'historique enregistré. La page du site ne s'affiche plus. Les erreurs ou vérifications requises sont signalées sans altérer les anciens relevés.

## 1.0.3 — Lisibilité et tri
Variation agrandie à 18 px semi-gras, négative rouge et positive verte. Tri au clic sur les colonnes nom, prix actuel, zone, appâts et min/max, avec second clic pour inverser et menu synchronisé. Ordre conservé après filtre, actualisation et retour de fiche.

## 1.0.4 — Inventaire
Noms vérifiés par croisement du titre, de la description et de rendus OCR agrandis. Relectures ciblées, gestion des titres tronqués et des descriptions comparatives. En dernier recours, confirmation de la fiche dans l'overlay puis poursuite de la lecture déjà commencée. Deux passages complets et confirmation finale avant remplacement ; aucun historique de capture supprimé.

## 1.0.5
Déplacement de l'overlay entre écrans, ouverture des pages vers la droite et retour compact sur l'écran choisi. Confirmation d'inventaire retenue par empreintes du titre et de la vignette, indépendantes de la quantité ; réinitialisation dédiée. Lecture du titre tronqué ANCHOVY lorsque ce mot final est unique et confirmé par deux rendus.

## 1.0.6 — 2026-12-01
- Synchronisation de l'inventaire en un parcours, double lecture immédiate par fiche.
- Cache des seuls repères du panneau contrôlé par pixels, lectures des noms/quantités toujours fraîches ; attente de focus uniquement au début et à la reprise.
- Réduction mesurée de 57,3 s à 7,4–7,5 s sur deux pages, 13 espèces / 240 poissons identiques au relevé initial.

## 1.0.7 — 2026-12-01
- Inventaire regroupé par espèce/variante, quantité, prix unitaire et total du lot.
- Variation publiée du marché affichée en couleur dans chaque ligne.
- Sélections et retraits par lot ; déclaration d'une quantité vendue avec revenu total et écriture atomique.

## Correctif du fond de l'inventaire — 1.0.8, 01/12/2026
Le RowStyle local ajouté en 1.0.7 pour les infobulles empêchait le fond des lignes de reprendre le thème sombre du DataGrid. Il est supprimé ; les infobulles sont maintenant liées dans LoadingRow, sans modifier le style des lignes. Couleurs communes RowBackground #1C2937 et AlternatingRowBackground #202F3E conservées, texte clair et pourcentages colorés.
Validation : compilation réussie ; 42 scénarios interface réussis (TestResults/inventory-theme-ui.json), dont contrôle des propriétés Background/Foreground de lignes réellement créées par WPF, en plus du regroupement et des pourcentages. Aucun changement de données ou de logique métier.

## Accueil simplifié et portraits — 1.0.9, 01/12/2026

Suppression de l'annotation fishao.net et de la carte Mon inventaire de l'accueil. Les boutons Inventaire et Marché sont dans l'en-tête au-dessus du séparateur ; la valeur globale (dernier prix connu × quantité, total partiel indiqué ≥) est en haut à droite avec quantité en infobulle. L'ancienne préférence de masquage de la carte n'agit plus sur ce total permanent. Raccourcis désactivés pendant les confirmations intégrées. Les statistiques du jour et options existantes restent disponibles.

FishPortraitCache charge uniquement les PNG publics /images/fish/{id}.png liés aux pages du wiki, pour les 615 identifiants vérifiés dans assets/fish-images.json. Cache privé sous %LOCALAPPDATA%/FishaoCompanion/fish-portraits ; aucun sprite redistribué. Requêtes séquentielles, intervalle 1,5 s, annulation, timeout 10 s, échecs temporisés, limites de taille/dimensions ; image en cache disponible hors connexion. Le nom/variante n'est jamais reconnu à partir de cette image. Les marges transparentes sont retirées uniquement à l'affichage pour agrandir le poisson dans la vignette. Illustration de l'espèce ; aucune variante graphique Shiny distincte n'est inventée. Sans image disponible, repère neutre, jamais la vignette précédente.

Correctif intégré de fermeture : une source d'annulation libérée est remise à null pour éviter ObjectDisposedException après changement de portrait. Test d'interface effectué jusqu'à la sortie du processus, sans alerte. Mode technique --overlay-preview sur profil isolé : aucune acquisition OCR ni mise à jour des prix.

## Images du marché et quantité possédée — 1.0.10, 01/12/2026

MarketView affiche une vignette par poisson dans la colonne Poisson ; MarketFishView affiche le portrait en grand à côté du nom et de la rareté. FishPortraitView charge seulement les contrôles réellement visibles, annule au déchargement/recyclage et efface immédiatement l'ancienne image si l'identité change. Cache réseau privé FishPortraitCache partagé avec l'accueil ; cache mémoire borné à 128 images décodées, PNG locaux réutilisés, aucun téléchargement global du catalogue, aucune image ajoutée au setup. Images de l'espèce ; Normal/Shiny ne prétendent pas avoir des dessins distincts. Filtres, tri et graphique inchangés.

Accueil : ligne « Possédé : x » sous la taille du dernier poisson, calculée sur le stock conservé de la même espèce ET variante. Mise à jour à chaque rechargement du stock (captures, synchronisation, retrait ou vente déclarée).

Validation : 47 scénarios UI réussis, sortie de processus 0 après fermeture (TestResults/market-images-ui.json). Tests de la vignette réelle WPF depuis le cache, portrait agrandi de la fiche, recyclage sans ancienne image, filtre/tri conservés et quantité possédée 12 normaux distincte des 3 Shiny. Les cinq tests métier existants de cache d'images restent inchangés ; aucune modification d'Infrastructure/Core sur cette version.

## Espacement et inventaire étendu — 1.0.11, 01/12/2026

Inventaire : suppression du bouton inférieur Retour à la pêche et du paragraphe au-dessus ; les boutons Retour/Pêche supérieurs restent disponibles. Le tableau conserve sa ligne Grid Star et récupère toute la hauteur libérée, avec sélection et actions groupées en bas.

Accueil : portrait porté de 88 × 78 à 104 × 90 DIP ; libellé Dernier poisson et valeur globale partagent la même ligne immédiatement sous le séparateur. Le libellé disparaît sur les pages secondaires, le total reste à droite. QueueHomeFit / TrimHomeWhitespace réduisent uniquement la hauteur excédentaire de l'accueil après mise en page, sans changer largeur ou position, sans agir sur les pages détaillées ou pendant un déplacement ; les petites tailles continuent de défiler. Hauteur minimale et zone de travail du moniteur respectées.

Validation : 49 scénarios interface réussis (TestResults/compact-layout-ui.json), sortie du processus 0 : tableau étendu jusqu'au pied de page, actions inférieures simplifiées, alignement vertical du titre et total, portrait agrandi, suppression de 120 DIP d'espace ajouté en test, préférences de petite taille et retours entre vues, moniteurs et thèmes. Aperçu visuel sur copie du profil : Stone Loach, ligne titre/total alignée et bas de l'accueil compact. Aucune modification Core/Infrastructure ou du stock.

## Barre d'action et format commun — 1.0.12, 01/12/2026

Les vues Inventaire et Marché utilisent les mêmes constantes CatalogueWidth=1000 et CatalogueHeight=900 DIP, toujours limitées à la zone de travail du moniteur courant. La navigation globale devient une barre pleine largeur à trois boutons égaux : Pêche, Inventaire, Marché ; hauteur 40 DIP, texte 14 semi-gras, vue active cyan/vert. L'ancien bouton Pêche à droite du titre des pages est retiré ; Retour reste disponible. Les trois boutons sont désactivés pendant les confirmations intégrées. Le retour Pêche restaure le panneau compact.

Validation : 50 scénarios UI réussis, sortie de processus 0 (TestResults/action-bar-ui.json). Contrôle de dimensions identiques depuis l'accueil, retour par le nouveau bouton Pêche, ordre/hauteur/largeur utilisables de la barre à 350, 440 et 1000 DIP, confirmations, transparence, images, inventaire et géométrie multi-écran conservés. Aucun changement de données ou de logique métier.

## Navigation compacte et valeur des prises — 1.0.13, 01/12/2026

Les trois boutons sont réduits à 30 DIP de hauteur (texte 12) et alignés verticalement sur la même ligne que l'indicateur En veille / Auto actif. Ordre : Accueil, Inventaire, Marché ; Accueil remplace le libellé Pêche sans changer sa fonction. Taille Inventaire/Marché commune 1000 × 900 conservée, repérage de la vue active et blocage pendant les confirmations inchangés.

« Valeur connue » devient « Valeur des prises » avec unité FB et infobulle : somme brute des ValueAtCatch des captures enregistrées aujourd'hui en date locale, y compris les poissons vendus ou retirés. Ce montant n'est ni la valeur actuelle du stock, ni le revenu réellement encaissé, ni un bénéfice. Captures importées par synchronisation exclues de l'historique, comme auparavant. Si des captures n'ont pas de prix enregistré, le total est préfixé ≥ et l'infobulle indique le nombre de prises manquantes. La présentation du nombre se réduit si nécessaire pour rester dans sa colonne.

Validation : 50 scénarios UI réussis, sortie du processus 0 (TestResults/compact-nav-ui.json), dont alignement boutons/statut et mesure du texte sans troncature à 350, 440 et 1000 DIP, retour Accueil, calcul/explication du total brut et maintien des dimensions catalogue. Aucun changement de stockage ou de logique des valeurs enregistrées.

## Navigation fixe, vente calculée et tri persistant — 1.0.14, 01/12/2026

CompactNavigationBar mesure 292 DIP au maximum, conserve les boutons compacts de l'accueil et s'aligne à droite sur les pages Inventaire/Marché. Réduction uniquement si la largeur disponible l'impose sur une petite fenêtre. Les vues de catalogue conservent le format commun 1000 × 900.

Inventaire : « Vendre la sélection » fonctionne sur tous les lots sélectionnés. Une seule confirmation intégrée et centrée présente quantités, prix unitaires wiki et total, avec uniquement Confirmer la vente / Annuler ; aucun champ de quantité ou de revenu. La sélection représente tous les poissons des lots cochés. Sans prix connu, le bouton est désactivé avec explication. Store.DisposeInventoryAtPrices vérifie dans une transaction que chaque poisson est encore conservé et que les prix confirmés correspondent aux derniers relevés enregistrés ; aucun retrait partiel si une vérification échoue. Chaque vente conserve son prix unitaire propre (Normal/Shiny distincts), la source et la date d'observation. Sale.PriceSource et PriceObservedUtc sont facultatifs, anciens enregistrements JSON compatibles, schéma SQL inchangé. Le montant reste fondé sur le dernier prix observé, pas sur une lecture de reçu ni une vente effectuée automatiquement dans le jeu.

Tri de l'inventaire : colonne et sens mémorisés dans le profil (inventory-sort), réappliqués lors d'un rechargement, filtre, bascule de focus ou réouverture de la vue. Flèches textuelles ▲/▼ visibles dans l'en-tête actif ; nouveau clic inverse le sens. Tri numérique sur prix, quantité et pourcentage.

Validation interface : 53 scénarios réussis avec sortie de processus 0 (TestResults/auto-sale-ui.json), dont largeur identique des boutons sur les vues larges, calcul/confirmation/annulation de vente sur profil isolé, absence de champs, stock inchangé après annulation, tri maintenu après rechargement et changement de vue, flèches dans les deux sens. Tests métier de ventes wiki : prix par poisson, provenance, distinction Normal/Shiny, retour arrière transactionnel, prix corrigés, doublons et compatibilité des anciennes ventes.

## Annotations de quête entre parenthèses — 1.0.15, 01/12/2026

InventoryRecognition.WithoutParentheticalAnnotations retire les contenus entre parenthèses des seuls titres d'inventaire avant normalisation du nom. Règle générale pour les 615 espèces, sans liste de PNJ ni alias appris : groupes multiples, imbriqués, en début/milieu/fin de titre et parenthèses Unicode pleine chasse. Une parenthèse ouvrante dont la fermeture manque à l'OCR masque le reste de l'annotation. Les descriptions, zones, catalogue, quantités et données utilisateur ne sont pas modifiés. Le nettoyage est aussi appliqué avant détection de la mention Shiny : un PNJ nommé (Shiny) ne transforme pas un poisson normal, une vraie mention hors parenthèses reste reconnue. Contradictions titre/description et double lecture par fiche conservées.

Validation : 2 074 tests métier réussis, zéro échec (TestResults/quest-names.trx) ; test d'annotations sur chaque espèce du catalogue, cas LARGEMOUTH BASS (Herb), annotations multiples/imbriquées, ouverture incomplète et contradictions. 53 scénarios UI réussis, sortie de processus 0 (quest-name-ui.json) : espèce/quantité/variante inchangées avec (Herb), (Bluegill) ou (Shiny).

Lecture réelle sans navigation ni remplacement du stock : panneau LARGEMOUTH BASS (Herb), nom canonique FishId=18, Normal, quantité=5, aucune ambiguïté ; titre OCR LARGEM@UTH BASS corroboré par sa description (TestResults/quest-name-live.json, privé). Ne pas assimiler ce contrôle d'une fiche à un parcours complet de l'inventaire.

## Sélection des lignes d'inventaire — 1.0.16, 01/12/2026

L'inventaire utilise la sélection native WPF DataGrid Extended / FullRow : clic simple = une ligne, Maj + clic = plage de lignes, Ctrl + clic = ajout/retrait individuel. Un clic simple sur une autre ligne remplace la sélection précédente. Les cases sont des indicateurs visuels en lecture seule et ne capturent plus les clics ; cliquer sur cette zone sélectionne la ligne. Les actions Vendre la sélection et Supprimer la sélection utilisent exactement les lignes sélectionnées.

Synchronisation protégée contre les boucles entre SelectedItems et InventoryItem.IsSelected, y compris les boutons Tout sélectionner/Tout désélectionner. Le rechargement, le filtre et le tri restaurent la sélection visible sans effacer les indicateurs métier pendant le remplacement de la source. Une sélection utilisateur explicite repart des lignes réellement sélectionnées et efface les anciennes sélections masquées.

Validation : 54 scénarios UI réussis, sortie de processus 0 (TestResults/row-selection-ui.json), dont sélection d'un lot normal de 12, ajout du lot Shiny de 3, 15 poissons pour les actions, conservation des deux lignes après actualisation, remplacement par la seule ligne Shiny (3), puis désélection complète. Tri, ventes multi-lots et annulation, thème sombre, annotations de quête, images et géométrie restent vérifiés. Aucun changement de Core/Infrastructure ou du stockage.

## Paramètres, fermeture du résultat et tri Farm — 1.0.20, 02/12/2026

- Paramètres : deux cartes Apparence/Pendant la pêche dans l’overlay, sans bloc joueur, disposition étroite empilée. Opacité, taille, premier plan, historique, captures du jour et fermeture ; lien discret vers les outils avancés.
- Captures : fermeture activée par défaut, après succès de l’enregistrement uniquement. Croix repérée dans les pixels, relecture du même poisson et nouvelle validation avant conversion des coordonnées clientes vers l’écran. Refus si hors premier plan, masqué, périmé, ambigu ou annulé. Échec de clic séparé de l’enregistrement pour éviter les doublons.
- Farm : Prix ▼ par défaut sans préférence préalable ; choix du joueur conservé.
- Vérification : compilation réussie ; 2 153 tests métier réussis, dont huit cas visuels nouveaux. 71 scénarios UI isolés réussis (`TestResults/settings-close-ui.json`). Fermeture réelle réussie sur Sardinella : une seule capture de test enregistrée, panneau absent après clic (`TestResults/catch-close-live.json`). Données personnelles non utilisées par ces essais.
- Limites : autres écrans/DPI couverts par les cas synthétiques et la conversion native, sans validation réelle de chaque configuration. Le cadrage OCR existant reste limité à la région centrale. Audit des vulnérabilités NuGet indisponible (NU1900), compilation et tests réussis.

Livraison 1.0.21 installée le 02/12/2026 : empreinte de l’EXE installé identique à la publication, version 1.0.21.0. Sauvegarde privée juste avant la mise à niveau ; les 279 poissons Held et tous leurs identifiants sont conservés (`TestResults/catch-confirm-stock-check.json`). Les 73 contrôles UI du paquet passent à l’ouverture puis après réouverture du même profil (`catch-confirm-package-ui.json`, `catch-confirm-package-reopen-ui.json`). Installateur validé en installation/mise à niveau/désinstallation isolées, fichiers conformes, aucune base personnelle incluse (`installer-validation.json`). Les associations inconnues sont vérifiées par tests de mémoire visuelle et dialogues isolés ; la fermeture native réelle est validée séparément sur Blue Striped Grunt, un seul enregistrement de test, environ 307 ms entre sauvegarde et clic. Aucun benchmark de toutes les langues/DPI/illustrations n’est revendiqué. Les NU1900 concernent le service d’audit NuGet indisponible ; compilation et tests réussis.

Livraison 1.0.23 installée et relancée le 02/12/2026 : EXE installé identique par SHA-256 à la publication, version 1.0.23.0. Sauvegarde privée juste avant installation ; les 399 poissons Held et tous leurs identifiants sont conservés (`timed-close-stock-check.json`). Les 2 206 tests métier et 76 contrôles UI du paquet final passent. Installateur validé en installation/mise à niveau/désinstallation isolées, fichiers conformes et données personnelles exclues (`installer-validation.json`). Les versions intermédiaires 1.0.22 et les premiers essais 1.0.23 n’ont pas été installés sur le profil personnel. La validation du geste physique de calibrage par l’utilisateur reste distincte des tests d’installation/annulation de son observateur et des tests de géométrie.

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


## Non publié — préparation Git locale, 03/12/2026
- Règles .gitignore précisées, .gitattributes ajouté et procédure GitHub Desktop documentée.
- Instructions Codex renforcées ; version 1.0.34 et comportement applicatif conservés.
- Aucun commit, push, dépôt distant ou nouveau paquet de livraison créé.


## 1.0.49 — Niveau du joueur vérifié à l’ouverture de Farm (04/12/2026)

- Vérification asynchrone bornée du bandeau du jeu à chaque ouverture/retour de Farm, y compris quand l’overlay est actif et laisse la région visible ; lecteur OCR existant agrandi à droite.
- Consensus frais, refus des baisses/sauts suspects et annulation des lectures obsolètes ; conservation du profil en cas d’échec et statut compact explicite.
- Recommandations intégralement recalculées avec le niveau confirmé ; options/raretés conservées, aucune actualisation réseau supplémentaire. Détails et limites : docs/FARM_LEVEL.md.
- Paquet préparé uniquement ; installation personnelle, Auto-QTE, capture du poisson et schéma SQLite préservés.

## 1.0.50 — Farm privilégie les billets (04/12/2026)

Les appâts et cannes achetables dans les deux monnaies sont chiffrés en Fishbucks, même si les achats Fishcoins sont autorisés. Les FC restent possibles pour les achats sans prix FB et les accès payants, selon les budgets existants. L’option FC précise cette priorité dans son infobulle. Calcul du net et classement cohérents avec les coûts FB retenus ; aucun achat en jeu généré.

## 1.0.53 — phase 1 sur copies isolées
Journal transactionnel et annulations compensatoires pour profils v2, migrateur explicite sur copie avec solde initial, synchronisation complète/partielle et historique. Journal intégré à l’Inventaire, suggestions OCR dans la revue des ventes, gestion et protection des sauvegardes avec aperçu de rétention sans suppression. Aucun profil existant migré automatiquement ; bannière et Auto-QTE conservés.

## 1.0.54 — Statistiques, sessions et finances
Onglet interne Statistiques avec sept sections et filtres, historique/comparaison de sessions, correction/fusion/séparation tracées. Sessions v2 démarrées sur activité de pêche validée et clôture par inactivité ; temps actif inconnu sans preuve, distinct des durées déclarées et estimées. Comptabilité FB/FC manuelle et observée, allocations et contre-écritures, sans doublage des anciennes Sales et des lots. Graphiques WPF et projections réutilisables. Aucune migration automatique, installation personnelle ou modification de la bannière.

## 1.0.55 — Farm, accueil et échecs
Six objectifs Farm avec comparaisons personnelles, complétion Normal/Shiny distincte et probabilités manquantes explicites. Nouvelle navigation par huit cartes sous la bannière personnalisée, poignée centrale et états persistés séparément. Échecs THE FISH ESCAPED observés passivement et enregistrés sans stock/revenu ; fermeture ciblée validée en simulation uniquement, non déployée sur le jeu. Aucun profil personnel migré ou installé.

## 1.0.61 — 06/12/2026
- Consolidation ciblée des échecs : délai configurable en simulation, invalidation immédiate d'une demande incertaine, libération du worker même après annulation précoce. Transport natif absent ; pas d'installation personnelle.

