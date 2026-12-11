> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Consolidation des échecs — candidate 1.0.60, 06/12/2026

> Archive historique : depuis la version 1.0.75, la détection et la fermeture automatiques des poissons échappés ainsi que leurs commandes de diagnostic sont retirées. Les captures réussies et les anciennes données sont conservées.


## Périmètre et version

Cette candidate remplace la candidate de reconnaissance 1.0.59, tout en conservant la fiche Inventaire structurée livrée dans la 1.0.59 visuelle. Les anciens paquets sont des archives, pas de nouvelles livraisons concurrentes. Aucune installation personnelle : l’EXE personnel reste en 1.0.59. Aucun commit, push, publication distante, suppression de sauvegarde ou migration personnelle.

EscapedPanelVisual, les critères OCR et les deux explications restent inchangés. Les limites acceptées sont conservées : variante canne positive à 75/100/150/200 % ; variante compétences positive à 100/200 %, rejetée à 75/150 %. L’étude OCR n’a pas été répétée. Voir [le rapport de reconnaissance](ESCAPED_RECOGNITION.md).

## Diagnostics réellement raccordés

La vue Diagnostics existante et son export d’états comprennent sept lignes supplémentaires : panneau détecté, titre reconnu, explication reconnue, échec enregistré, échec déjà enregistré, demande de fermeture simulée et fermeture native indisponible.

Les trois premières lignes décrivent la dernière lecture passive dans un contexte valide, datée dans le détail ; elles ne certifient pas l’image actuellement à l’écran. Le titre et l’explication sont évalués séparément par le même OCR, sans nouvelle passe. Les retours de Store sont datés indépendamment : « enregistré » signifie qu’un nouvel échec a été écrit ; « déjà enregistré » signifie que Store a refusé le même identifiant. Le filtrage visuel d’un panneau persistant n’est pas présenté comme un nouveau retour de la base. Sans preuve depuis le démarrage, l’état reste « Non vérifié ». Une erreur de persistance n’est pas assimilée à un doublon.

Le diagnostic est une seule photographie en mémoire, remplacée lors des observations, sans historique de texte OCR, identifiant de fenêtre, écriture Settings, journal de sondage ni nouvelle table. L’ouverture et l’actualisation de la vue ne lancent ni capture, ni OCR, ni commande de jeu. Le retour effectif de la transaction existante alimente l’état d’enregistrement.

La demande simulée reste « Non demandée » en production ; seule la validation isolée peut la marquer « Simulation uniquement ». La fermeture native demeure « Indisponible ». Ni l’enregistrement ni l’acceptation d’une commande simulée ne prouvent la disparition réelle du panneau.

## Possibilités officielles de fermeture

Vérification publique ciblée le 06/12/2026 sur **fishao.net**, domaine de ce projet : [page officielle des règles](https://www.fishao.net/rules), datée du 04/11/2026, et [site du jeu](https://www.fishao.net/). Les règles, section 4, exigent les actions manuelles et interdisent scripts, macros, auto-clics et répétiteurs de touches. La section 3 interdit notamment les clients modifiés et outils d’injection ou de manipulation du trafic. Ces règles ne documentent aucune exception pour fermer automatiquement un panneau de résultat.

Aucune API, option ou exception officielle applicable à cette fermeture n’a été établie dans les pages consultées et la recherche limitée au domaine. Ce constat est limité à ces sources publiques ; l’accord général des responsables rapporté antérieurement par l’utilisateur ne précise pas ici un mécanisme officiel de fermeture. Les règles d’autres serveurs FISHAO ne sont pas transposées à fishao.net.

En conséquence, aucun transport natif ajouté. Le test utilise uniquement le délégué simulé déjà disponible. Un futur raccordement nécessiterait d’abord un mécanisme ou une exception explicite et applicable, puis l’autorisation de déploiement, et les gardes documentées de fraîcheur réelle, contexte, géométrie, premier plan et unicité de demande. Aucun message envoyé au staff dans cette intervention. Le contrôleur Auto-QTE de production et les autres automatisations existantes restent inchangés conformément au périmètre demandé.

## Vérification ciblée et livraison

Les preuves globales acceptées de la candidate de reconnaissance restent les **2 818 tests** et les rejeux précédents ; aucun nouveau banc de performance ou audit général. Pour la consolidation : compilation, tests ciblés existants, parcours WPF isolé limité à la fiche Inventaire et aux nouveaux diagnostics, puis vérification des paquets locaux et de leurs empreintes. Détails définitifs dans TEST_REPORT.md et preuves privées `.tools/escaped160-private/`.

La comparaison des sources confirme que la fiche Inventaire moderne, EscapedPanelVisual, LiveCatchMonitor et les fichiers QTE sauvegardés au début de la consolidation sont identiques. Le rendu synthétique de la nouvelle candidate vérifie les champs structurés, l’absence des paragraphes supprimés, le graphique unique et le défilement compact. Aucune ancienne interface réintroduite.

ZIP et Setup 1.0.60 restent locaux ; Setup préparé, non exécuté. L’installateur ne devient pas une autorisation d’installation. Les profils personnels, calibrations, préférences et sauvegardes ne sont pas ouverts en écriture par ces contrôles.

## Consolidation complémentaire — 1.0.61, 06/12/2026

La demande actuelle porte sur les décisions techniques et autorisations du propriétaire. La section historique sur les règles publiques ci-dessus ne constitue pas un prérequis technique de cette livraison. Aucun nouvel examen de règlement effectué.

Cause : reconnaissance déjà corrigée en 1.0.59, diagnostics seuls ajoutés en 1.0.60, transport natif absent. GameVisualCapture identifie FishaoGame et acquiert les images ; LiveCatchMonitor réutilise ResultPanelVisual pour les réussites et son mécanisme de fermeture après sauvegarde. EscapedResultObserver exploite les images disponibles dans un worker borné (2 offres/s), EscapedPanelVisual localise les dialogues, puis le même lecteur OCR exige titre ET explication. Store.RecordEscapedResult persiste Attempts de façon transactionnelle et idempotente. Aucun schéma modifié.

Modifications : EscapedResultGate.TryEscapeAfterDelay ajoute une entrée de simulation avec délai fourni, défaut 300 ms, zéro accepté, délai négatif refusé ; nouvelle preuve fraîche et contexte concordant requis par TryEscape. Observe invalide désormais la demande dès une lecture invalide, tout en conservant le verrou anti-doublon jusqu'à deux absences. EscapedResultObserver.Offer lance son worker sans jeton Task.Run : son finally libère busy même si l'annulation arrive avant exécution. Le jeton reste contrôlé dans le corps. App.EscapedConsolidationChecks vérifie la version 1.0.61.

La variante canne contient deux boutons ; la variante compétences est plus basse, sans boutons. Aucun bouton exigé ou déclenché. Aucun seuil OCR élargi : les imperfections déjà admises (ponctuation et I terminal) restent acceptées, les autres lectures incomplètes sont rejetées.

Vérifications exécutées : compilation officielle zéro erreur (7 NU1900 audit réseau indisponible) ; 58 tests ciblés Phase3/EscapedPanel/CatchClose, zéro échec/ignoré. Douze cas ajoutés : délais zéro/défaut/personnalisé/négatif et refus absence/focus/géométrie/périmé/désactivé/capture/menu. Tests existants : répétition, deux apparitions, alternance réussite/échec, titre incompatible, explication incompatible, menu crème, coûts inconnus, stock/FishDex/revenus et Attempts v1/v2. Rejeu privé des deux images : natif et déplacé positifs, titre seul négatif ; voir replay.json pour les huit échelles. Contrôle WPF isolé réussi (ui.json), sans services ni entrée de jeu. Aucun test de transport natif ou de disparition réelle.

Pas de nouveau benchmark : worker borné conservé, chemin positif des captures, BufferedCatchInbox, capture-pending, Auto-QTE, calibration et interface produit inchangés. Le délai simulé ne constitue pas une mesure de visibilité. La preuve OCR de production reste datée après traitement : avant tout raccordement natif il faut transporter l'instant réel d'acquisition, revalider une image fraîche indépendante (<100 ms), le jeu unique actif, la géométrie, le QTE/menu et l'option, puis observer séparément la disparition. Le worker à 2 Hz et deux lectures ne garantit pas une fermeture physique à 300 ms.

Transport natif absent. Il reste à obtenir l'autorisation explicite du propriétaire pour son raccordement et ses essais en jeu, puis l'installation personnelle. Aucun de ces actes réalisé. Installation visuelle 1.0.59 et profil v2 conservés. Sources sauvegardées dans .tools/escaped161-private ; rapports privés non distribués. Candidate 1.0.61 locale séparée, aucun commit/push.

Livraison locale vérifiée : publication autonome 1.0.61, ZIP extrait 51 fichiers autorisés avec SHA-256 conformes, EXE extrait : 21 contrôles WPF réussis. Setup compilé, non exécuté ; manifeste dist/escaped-consolidation-1.0.61/SHA256.json. Installation personnelle non modifiée. Autorisation utilisateur ultérieure : tests directs en jeu utiles à la détection via contrôle PC ; aucun essai réel effectué dans cette livraison, aucune extension à des lancers automatiques ni installation.

