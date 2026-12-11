> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Phase 6 — consolidation et livraison candidate 1.0.58

## Périmètre et état

Validation transversale finale sur profils synthétiques v1/v2. Aucune installation,
migration ou restauration personnelle ; aucun jeu, changement du contrôleur QTE,
nettoyage, commit, push ou publication distante. Les modifications préexistantes
ont été conservées ; copies ciblées dans `.tools/phase6-before`.

La version personnelle a été identifiée en lecture seule : **1.0.55.0**, profil
`%LOCALAPPDATA%/FishaoCompanion`, schéma **v1 / 14 tables**. Une seule racine de
profil correspondant au nom Fishao a été trouvée dans LocalAppData ; ce contrôle
n'exclut pas un profil personnalisé ailleurs. Les paramètres n'ont pas de version
globale unique : leurs clés de format sont versionnées individuellement.

## Corrections constatées

- Reproduction WPF : retour vers un inventaire conservé après changement du seuil
  dans une autre vue => recommandations anciennes. Relecture du seuil au Loaded,
  mise à jour du curseur et recalcul sur le même snapshot, sans Reload. Horloge de
  fraîcheur indépendante, historique complet conservé pour chaque recalcul.
- Catalogue Guides absent/invalide : erreur maintenant limitée à la page avec un
  message lisible, favoris conservés. Catalogue complet normal inchangé (25/10).
- Banc d'installation : identité de test configurable, répertoire distinct et
  fermeture d'applications désactivée pour ce paquet de test. L'installateur
  normal ne déclenche toujours aucune migration de profil.

## Preuves et limites

Les résultats définitifs figurent dans `TEST_REPORT.md` et
`TestResults/phase6/delivery.json`. Les fichiers contenant des chemins, inventaires
ou empreintes personnelles restent dans les répertoires privés ignorés.

Le comparatif de migration porte sur chaque ligne des quatorze tables héritées,
identifiants et valeurs compris. Seule DatabaseMigrations reçoit sa ligne v2 ;
les douze structures ajoutées donnent 26 tables. OpeningBalance décrit le stock
Held par espèce/variante, sans nouvelle capture/vente/recette. La restauration v2
renouvelle intentionnellement l'époque. Les interruptions sont provoquées sur des
processus de test, jamais par panne matérielle ou remplissage du disque.

Les 42 copies protégées antérieures ont été relues, comparées au manifeste et
contrôlées SQLite/FK ; aucune duplication massive ni réparation. Les sauvegardes
du dossier personnel actif sont distinctes de ces copies protégées.

Galerie : `outputs/phase6-1.0.58/index.html`. Rendus WPF synthétiques, pictogrammes
de repli identifiés ; aucun téléchargement d'illustration. DPI 96/120/144/192 :
rendu hors écran et calculs, pas changement physique des écrans.

Les performances isolées sont mesurées sans réseau ni services de jeu. CPU exprimé
par cœur puis normalisé par le nombre de cœurs logiques ; mémoire privée, RSS et
tas managé distincts. Courtes fenêtres et charge de l'hôte limitent l'interprétation.
Une augmentation de cache n'est pas assimilée à une fuite ; aucune performance en
jeu n'est démontrée.

Réserves OCR phase 4 maintenues : titre recadré reconnu à 100/150/200 %, échec à
75 %, ESCAPEDI admis et ESCAPO rejeté. Fenêtre entière non validée. Fermeture
d'échecs seulement simulée, transport natif non raccordé. Les 5 600 simulations
QTE et leur reproductibilité sont réutilisées, aucun nouveau banc complet.

Sources Guides : vérification ciblée de la présence des réserves arbre/FC/
événements ; aucune nouvelle collecte exhaustive ni promesse d'encyclopédie.

## Mise à niveau future

Voir [procédure personnelle](PERSONAL_UPGRADE.md) et
[compatibilité v1/v2](COMPATIBILITY_V1_V2.md). Une autorisation future est nécessaire
avant toute intervention personnelle. Le retour arrière préserve le profil v1
et les opérations v2 nouvelles, sans conversion v2 vers v1 ni remplacement
automatique d'une base récente.
