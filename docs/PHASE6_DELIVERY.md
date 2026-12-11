> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Rapport de livraison — FISHAO Companion 1.0.58

05/12/2026 — **Prêt avec réserves non bloquantes, pour installation personnelle après autorisation.**
Aucun critère bloquant identifié dans le périmètre exécuté. Aucune installation,
migration ou restauration personnelle ; aucun jeu, nettoyage, commit, push ou publication.

## A. État du projet

Huit destinations dans le même overlay, bannière/poignée/huit cartes et maquette
d'inventaire conservées. Profil, recommandations communes, journal v2, sessions/
finances, FishDex, six objectifs Farm et 25 Guides dans dix catégories validés
avec données synthétiques. Aucun nouveau schéma : v1 = 14 tables, v2 = 26.

Deux corrections produit : recommandations anciennes au retour d'un inventaire
conservé (seuil commun, curseur et péremption recalculés sans Reload), et erreur
locale lisible si les Guides sont absents/invalides, sans effacement des favoris.
Le contrôleur QTE et le chemin critique d'acquisition ne sont pas modifiés.

Quatre anciens scénarios WPF étaient incompatibles avec les phases 3/4 : les
commandes Journal, correction de vente et réinitialisation du filtre sont dans des
sections repliées ; l'ancien menu à cinq entrées a été remplacé par huit cartes.
Les tests déplient les sections et vérifient les huit cartes. Aucune assertion
métier supprimée pour obtenir un succès. Rapports candidats d'échec conservés.

## B. Tests et récupération

- Suite finale : **2 810 découverts/exécutés/réussis, 0 échec, 0 ignoré**.
  Durée VSTest affichée 16 s ; durée de la plage TRX 18.64 s.
  88 tests ciblés initiaux, puis un nouveau test de migration avec écrivain
  concurrent. Suite finale : `TestResults/phase6-full-final.trx`.
- Compilation Release et publication autonome x64 réussies. NU1900 persiste sur
  la restauration restreinte ; xUnit2031 et message VSTEST_ARTIFACTS préexistants
  conservés. Une copie de DLL occupée a nécessité une tentative dans un build
  candidat ; le paquet final est publié sans ce conflit. Aucun nouvel avertissement
  C# dans l'application. L'outil Audit garde son CS8602 préexistant.
- **1 081 assertions WPF** dans les parcours ci-dessous, dont 729 pour Marché,
  avec notamment des assertions répétées par ligne ; ce ne sont pas 1 081 parcours
  utilisateur indépendants. Profils v1/v2 couverts dans les scénarios 4, 5 et 6.

| Scénario | Assertions |
|---|---:|
| phase6 | 73 |
| phase1 | 16 |
| phase2 | 30 |
| phase3 | 36 |
| phase4 | 87 |
| phase5 | 52 |
| sales | 30 |
| fishdex | 28 |
| market | 729 |

- ZIP extrait : **73 assertions WPF supplémentaires**, v1/v2, puis deux nouveaux
  processus de réouverture, persistance, version et sauvegarde. Répertoire courant
  hors sources, EXE autonome et ressources extraites ; aucun runtime de développement requis.
- Migration : comparaison de chaque ligne et valeur des quatorze tables héritées,
  pas seulement des comptages. Seul l'historique de version s'enrichit ; captures,
  identifiants, stock par variante, ventes/montants inconnus, FishDex, prix et
  corrections historiques, sessions et tous les Settings restent identiques.
  Source v1 à empreinte conservée. OpeningBalance représente le Held initial,
  sans nouvelle capture/vente/recette. La destination compte 26 tables.
- Deux arrêts brutaux du processus après DDL/avant commit laissent l'original et
  une copie v1 utilisables. Destination existante et source v2 refusées ; relance
  vers un dossier neuf réussie. Faute transactionnelle, données invalides, source
  incompatible et concurrence sont aussi couvertes dans la suite. Manque d'espace
  simulé, aucun disque rempli. Verrou Store vérifié : l'écrivain concurrent attend
  la migration et son écriture ultérieure reste dans la source, hors snapshot.
- Sauvegardes/restaurations v1 et v2, dont après migration : intégrité/FK,
  manifeste/empreinte, toutes les lignes sauvegardées identiques après restauration,
  **sauf l'époque v2 volontairement renouvelée**. Reprise, refus des fichiers
  invalides/incompatibles, verrous, protection et absence de suppression couverts.
  Les fichiers annexes et anciennes sauvegardes restent dans leur profil source ;
  le migrateur SQLite ne les duplique pas automatiquement.
- **42 copies protégées actuellement relues**, conformes aux empreintes et à
  SQLite/FK. 49 sauvegardes dans le profil personnel lors du dernier relevé, également
  contrôlées sans écriture. Aucun nettoyage ou remplacement.
  Une erreur d'agrégation du rapport Python (comparaison tuple/liste pour le
  résultat `integrity_check`) a été corrigée ; les 42 contrôles ont été réexécutés
  avec leurs empreintes inchangées. Le rapport candidat est conservé.
- Cycle Inno isolé réussi : neuf, réinstallation, transition binaire 1.0.57 →
  1.0.58, profil v1 conservé sans migration silencieuse, migration explicite vers
  v2 puis activation contrôlée, sauvegarde, désinstallation. Données de test et
  fichier non géré conservés, aucun raccourci personnel touché, aucun processus
  de test abandonné. GUID de test unique, anciennes identités préservées ; le Setup
  normal est compilé, jamais exécuté sur l'identité personnelle. EXE/assets/licences
  du test identiques par empreinte à la publication normale.

Les images sont des rendus WPF réels sur données synthétiques, inspectés visuellement.
Les 96/120/144/192 DPI sont hors écran ; aucun changement physique d'écran validé.
Un essai natif supplémentaire via UI Automation a expiré sans interaction validée ;
il n'est pas compté comme réussite. Le contrôle final confirme l'absence de processus
abandonné. Les essais auxiliaires d'initialisation du petit banc externe ont été
corrigés ; seules les mesures du banc vérifié sont reprises.

## C. Performances

Hôte à **16 cœurs logiques**. CPU du processus : 1 000 ms CPU/s = un cœur complet,
soit 6,25 % de la machine. Banc stabilisé identique 1.0.57/1.0.58 sur la même base
synthétique, services/réseau désactivés : 3 s de stabilisation puis 3 fenêtres de
2 s par état. Mesures Dispatcher/layout, pas latence physique à l'écran.

| État final | ms CPU/s moyens | CPU machine moyen | Max fenêtre machine |
|---|---:|---:|---:|
| home | 2.60 | 0.016 % | 0.049 % |
| inventory-first | 5.20 | 0.032 % | 0.049 % |
| inventory-reopen | 0.00 | 0.000 % | 0.000 % |
| market | 0.00 | 0.000 % | 0.000 % |
| fishdex | 2.60 | 0.016 % | 0.049 % |
| farm | 0.00 | 0.000 % | 0.000 % |
| statistics | 0.00 | 0.000 % | 0.000 % |
| settings | 10.38 | 0.065 % | 0.146 % |
| inactive | 0.00 | 0.000 % | 0.000 % |
| minimized | 2.60 | 0.016 % | 0.049 % |
| navigation | 2.60 | 0.016 % | 0.049 % |

Pas de régression significative identifiée sur les pages communes à la référence
1.0.57, dans ces conditions. Les anciennes mesures de phase 0 bis utilisent une
autre quantité de données et une présentation antérieure : pas de comparaison
directe ni de promesse de gain avec elles.

Premier banc court : 1 s de stabilisation + quatre fenêtres de 0,5 s par état
(compact/déplié/Inventaire/Guides/Farm/Statistiques/navigation/minimisé), v1 puis v2
dans le même processus. Des pics de début d'exécution ont atteint ~5,95 % machine
dans Inventaire et ~5,42 % dans Guides sur v1. Ils sont conservés dans le rapport
brut, sans être présentés comme une charge permanente ni une amélioration démontrée.
L'inventaire est recontrôlé ci-dessus. Guides, après 5 s de stabilisation, sur cinq
fenêtres de 1 s dans un petit hôte reprenant les mêmes vues/styles :
**0.019 % machine moyen / 0.095 % maximum fenêtre**.
Aucune attribution certaine de la cause des premiers pics n'est revendiquée.

Mémoire v1 privée : ~84 Mio au premier relevé, 97 Mio stabilisée, 173 Mio après huit
pages, 193 Mio après navigation répétée, 171 Mio au retour. RSS correspondant :
151/166/182/244/232 Mio. Le v2 suit dans le même processus : ses valeurs initiales
ne sont pas un nouveau démarrage à froid. Hausse de caches et retour partiel,
aucune fuite démontrée ou exclue sur cet essai court, pas de test longue durée.

Première fenêtre instrumentée : ~1,23 s **incluant la fabrication de fixture**,
hors chargement initial de processus ; la valeur v2 cumulative n'est pas utilisée
comme temps de démarrage. Ouvertures des huit pages : ~52–239 ms dans le banc court.
Réouvertures : trois répétitions, médiane/max ci-dessous.

| Profil / page | Médiane ms | Maximum ms |
|---|---:|---:|
| v1 / inventory | 53.7 | 98.1 |
| v1 / market | 74.6 | 82.9 |
| v1 / fishdex | 72.4 | 86.9 |
| v1 / farm | 85.4 | 96.2 |
| v1 / statistics | 40.5 | 43.9 |
| v1 / guides | 38.8 | 40.4 |
| v1 / settings | 35.9 | 39.5 |
| v2 / inventory | 96.4 | 98.0 |
| v2 / market | 147.6 | 154.8 |
| v2 / fishdex | 85.3 | 85.4 |
| v2 / farm | 111.7 | 122.0 |
| v2 / statistics | 55.4 | 96.7 |
| v2 / guides | 59.8 | 72.0 |
| v2 / settings | 42.2 | 52.9 |

Changement du seuil (80/90/95/100, 15 mesures) : **22.82 ms moyens,
22.33 ms médians, 32.24 ms maximum**, réflexion et
Dispatcher/layout inclus, aucune nouvelle implémentation métier. La fiche de poisson
et la recherche Guides sont chronométrées dans `package/ui.json`. Ce ne sont pas
des latences de clic physique. Le chemin capture/qualification/durabilité/OCR/file/
déduplication/fermeture est inchangé ; aucune nouvelle projection n'y a été raccordée.

## D. Sécurité et limites

Audit NuGet officiel direct et transitif abouti le 05/12/2026 : **aucune vulnérabilité
connue signalée** sur les quatre projets de la solution. `nuget-audit-network.json`.
NU1900 de la restauration restreinte est conservé comme réserve de ce chemin,
distinct de l'audit réussi. Aucun renouvellement global de dépendances.

Liste blanche exacte du ZIP : 49 fichiers, EXE/assets/docs/licences, toutes les
empreintes vérifiées après extraction. Guides inclus (25/10). Aucune base, WAL/SHM,
sauvegarde, FCP, capture privée, cache, journal personnel, calibration, secret ou
fichier privé de .tools dans la charge utile autorisée. La procédure personnelle
avec chemins locaux reste hors des paquets. Index Git contrôlé : aucun fichier
privé de ces catégories déjà suivi.

**EXE et installateur non signés.** Aucun certificat fabriqué, protection Windows
modifiée ou garantie antivirus annoncée.

OCR : titre recadré reconnu à 100/150/200 %, toujours négatif à 75 % ; ESCAPEDI admis,
ESCAPO rejeté. Fenêtre entière non validée. Fermeture native des échecs non raccordée,
tests simulés seulement. Les 5 600 simulations QTE et leur reproductibilité antérieure
sont réutilisées ; contrôleur/transport de production inchangés, aucun nouveau banc
complet ni taux réel annoncé. Guides : réserves arbre/FC/événements maintenues,
aucune nouvelle recherche exhaustive ou prétention d'exhaustivité.

## E. Migration et retour arrière

Installation réellement identifiée : **1.0.55.0**, registre/exécutable concordants,
processus sans `--data-dir`, profil habituel v1 / 14 tables. Aucune version globale
de Settings : formats versionnés par clés. Une seule racine Fishao personnelle
repérée dans LocalAppData ; des profils arbitraires ailleurs ne sont pas exclus.
L'installation et les 42 copies protégées sont conservées. La base personnelle a
continué d'évoluer pendant la tâche ; aucune immobilité de ses données ni attribution
de chaque écriture extérieure n'est revendiquée, aucune restauration compensatrice.

[Compatibilité v1/v2](COMPATIBILITY_V1_V2.md) ; [mise à niveau et retour arrière](PERSONAL_UPGRADE.md).
Mise à jour des fichiers ≠ migration. Le démarrage et le Setup ne migrent pas.
Migration explicite vers un nouveau dossier, vérification avant activation avec
`--data-dir`. Retour sur l'original v1 et un ancien binaire compatible ; jamais
de rétrogradation v2 en place ni d'écrasement d'une base récente. Archiver les
opérations v2 nouvelles : elles ne seront pas automatiquement présentes dans v1.

## F. Livraison

| Artefact | Octets | SHA-256 |
|---|---:|---|
| `.tools/phase6-release-final-1.0.58/FishaoCompanion.exe` | 172,599,870 | `1ABA0F5B4BB54ACBA1B8CC805D1BF10D21C7DC1B77BFE398725BEEE354B0E0A0` |
| `dist/FishaoCompanion-1.0.58-Windows-x64.zip` | 70,675,519 | `AC4AEC90B1B891884353F5E4FA0611E297CBABB54DB7FD845D01E1E9C6BF8DC3` |
| `dist/FishaoCompanion-Setup-1.0.58-Windows-x64.exe` | 50,610,167 | `A868EE6CFEE8C647CF87C9B8056670CBB5F95E340E56A3420340048CA7F041FE` |

Métadonnées EXE/assembly/en-tête : 1.0.58.0 / v1.0.58. Setup 1.0.58.0,
ZIP et Setup nommés 1.0.58, CHANGELOG cohérent. ProductVersion conserve le suffixe
de révision Git de compilation, qui ne constitue pas un nouveau commit.

[Galerie finale : 20 vues et huit rendus largeur/DPI](../outputs/phase6-1.0.58/index.html).
Pictogrammes de repli identifiés, aucune nouvelle collecte d'images. Preuves privées :
`TestResults/phase6/delivery.json`, `data-tests.json`, `protected-copies.json`,
`installer/results.json`, `zip-verification.json`, `portable/`, `final-package/`,
`extra-bench.json`, `baseline-1.0.57-cpu.json`, `final-1.0.58-cpu.json` et TRX final.

## G. Décision de livraison

**Prêt avec réserves non bloquantes, pour installation personnelle après autorisation.**
Pas de défaut non résolu de perte/corruption, incohérence de migration, doublon,
transaction, restauration, écrasement de profil, installation, fuite de charge utile
ou vulnérabilité significative identifiée dans les contrôles exécutés. Cela reste
une candidate validée sur environnements isolés, sans garantie universelle.

L'autorisation permanente ancienne d'installation automatique est expressément
supplantée par cette demande de phase 6 : **aucune installation personnelle effectuée**.
Les réserves ci-dessus ne sont ni effacées ni transformées en validation réelle de jeu.
