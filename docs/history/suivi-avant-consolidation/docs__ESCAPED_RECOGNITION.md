> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Échecs de pêche — correctif ciblé 1.0.59, 06/12/2026

> Archive historique : depuis la version 1.0.75, la détection et la fermeture automatiques des poissons échappés ainsi que leurs commandes de diagnostic sont retirées. Les captures réussies et les anciennes données sont conservées.


## Diagnostic

L’ancien observateur réutilisait ResultPanelVisual et CatchCloseVisual, conçus pour la géométrie des captures réussies, puis calculait une bande OCR à partir de cette géométrie. Sur les deux panneaux fournis à taille native, les coins crème sont positifs mais la croix n’est pas trouvée : l’OCR de production n’est donc pas lancé. Un OCR global de l’image ne démontrait pas le fonctionnement de ce chemin. Aucun événement historique personnel n’a été supposé ou ajouté rétroactivement.

Indépendamment de ce défaut, aucun appel de production à EscapedResultGate.TryEscape n’est raccordé à un émetteur natif. L’enregistrement dans Attempts ne ferme pas la fenêtre. La persistance de la fenêtre n’est donc pas, à elle seule, une preuve de défaut OCR.

## Correctif et limites

EscapedPanelVisual localise un dialogue compact par plages crème, proportions et croix brune sur badge clair. L’OCR existant analyse cette région et exige le titre canonique complet ainsi qu’une explication connue : compétences de pêche, ou poisson trop fort et autre canne. Le texte des boutons n’est jamais une commande. Aucun nom approché ni mot FISH seul ne suffit. Position et dimensions sont déduites de l’image, sans coordonnées écran fixes.

L’observateur conserve son unique worker, au plus deux offres par seconde, les images déjà acquises, les gardes de premier plan/géométrie et les deux lectures. Le candidat géométrique reste distinct de la qualification OCR, pour qu’une lecture incertaine du texte ne réarme pas à elle seule un panneau persistant. Le chemin positif des captures et le contrôleur QTE ne changent pas. Aucun nouveau balayage dans la branche des captures réussies ; aucune mesure de latence physique en jeu effectuée.

## Validation séparée

- **Images réelles** : les deux variantes fournies sont reconnues à 100 %, avec titre lu par la passe existante « THE FISH ESCAPEDI » (I terminal déjà admis). Les mêmes images déplacées dans un canevas plus grand passent. Les panneaux ne sont pas classés comme captures réussies.
- **Échelles** : variante canne positive à 75/100/150/200 % ; variante compétences positive à 100/200 %, rejetée à 75/150 % faute de titre OCR complet. Ces échecs restent visibles dans le rapport privé ; aucune robustesse universelle annoncée.
- **Enregistrement isolé** : les lectures réelles positives alimentent la porte puis Store sur profils synthétiques v1/v2 ; un échec accepté, second enregistrement du même identifiant refusé, aucune capture, vente ou preuve FishDex ajoutée. Les tests existants vérifient également revenu nul, coûts et énergie inconnus.
- **Fermeture simulée** : deux lectures distinctes, contexte identifié, preuve fraîche et autorisation explicite ; un seul appel au délégué simulé, répétition refusée. Tests de perte de focus/géométrie, capture/menu concurrents, preuve périmée, fenêtre persistante et réarmement après deux absences. Aucun Échap réel émis, aucune disparition réelle du panneau démontrée.
- **Négatifs** : titres de capture/menu, texte explicatif absent, crème sans croix, titre recadré seul et tableau de pixels invalide rejetés. Aucun nouveau corpus photographique exhaustif des autres menus : risque résiduel documenté, pas de garantie générale.

Preuves privées : `.tools/escaped159-private/` (rejeux OCR/logs), TRX ciblé et complet dans TestResults. Diagnostic reproductible sans services : `--escaped-checks --report <json> --images <canne.png> <competences.png>`. Il ne lance pas l’overlay personnel et n’en lit pas les données.

## Livraison et intégration future

Candidate 1.0.59 préparée séparément de la 1.0.59 visuelle déjà installée, afin de conserver les paquets existants. Aucune installation personnelle ou migration personnelle effectuée dans cette intervention ; aucune autre interface modifiée. Les profils, calibrations, préférences et sauvegardes personnels ne sont pas ouverts en écriture.

Une intégration native ultérieure exige une autorisation explicite de déploiement, une résolution du jeu unique au premier plan, une nouvelle preuve visuelle fraîche indépendante de l’OCR ancien, des gardes de géométrie/contexte/menu/QTE, un seul down/up Échap dirigé par apparition et un constat séparé de disparition. Échec d’émission ou incertitude : arrêt, jamais de répétition automatique. La durée OCR ne doit pas servir de date d’acquisition d’une preuve fraîche. Aucun lancer, bouton SHOP/INVENTORY, vente ou équipement automatisé.

Validation finale : compilation réussie ; **2 818 tests complets réussis, aucun échec/ignoré**. Le rejeu natif, déplacé, persistance et émission simulée a aussi été exécuté sur l’EXE autonome publié (`package-replay.json`). ZIP extrait : 49 fichiers autorisés, empreintes toutes identiques, aucun profil/image privée. Setup compilé, non exécuté. NU1900 lors de la compilation : aucun nouvel audit NuGet revendiqué.

Paquets distincts : `dist/escaped-recognition-1.0.59/FishaoCompanion-1.0.59-Windows-x64.zip` et `FishaoCompanion-Setup-Windows-x64.exe` dans le même dossier. Empreintes complètes privées : `.tools/escaped159-private/delivery.json`. Les paquets précédents et l’installation personnelle restent inchangés.
