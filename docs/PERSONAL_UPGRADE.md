> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# Mise à niveau personnelle — livraison réalisée

> Archive historique : depuis la 1.0.71 le module de vente est retiré. Les anciens parcours et tests de reconnaissance des ventes ne sont plus applicables. Voir [Journal du stock](STOCK_HISTORY.md).

## Exécution autorisée des 05–06/12/2026

La demande explicite ultérieure a autorisé fermeture, sauvegarde complète, installation et migration dans un dossier distinct. Livraison réalisée : **1.0.55 → 1.0.58**, puis **1.0.59** pour la fiche Inventaire selon la maquette fournie pendant les contrôles. Les paquets 1.0.58 de référence sont conservés sans modification.

Profil actif : nouveau dossier `%LOCALAPPDATA%/FishaoCompanion-v2-<date>` (chemin exact dans le rapport privé). Le raccourci Bureau `FISHAO Companion.lnk` vise l’EXE installé avec `--data-dir` vers ce dossier. Sans cet argument, l’EXE utilise toujours l’ancien dossier v1. Aucun autostart Companion supplémentaire identifié ; ne pas lancer simultanément les deux profils.

Avant activation : sauvegarde SQLite v1 vérifiée et profil complet archivé, comparaison de toutes les lignes historiques, stock par identité/variante et réglages. Captures, ventes et stock conservés (quantités dans le rapport privé) ; OpeningBalance distinct, sans revenu fabriqué. Annexes nécessaires copiées avec empreintes ; dix références d’images de cinq ventes en revue adaptées vers des fichiers identiques dans v2. Original v1 et anciennes sauvegardes laissés intacts, 42 copies protégées conservées. Huit pages contrôlées en maintenance ; sauvegarde initiale v2 puis sauvegarde finale 1.0.59 vérifiées. Overlay relancé en mode normal, paramètres/calibrations/géométries conservés.

Archives privées : `.tools/personal-upgrade-20261205-222756/` contient `profile-v1`, `installation-1.0.55`, `shortcut-before-2.lnk`, `verified-v1.db`, `installation-1.0.58-before-visual-patch` et `v2-before-visual-patch.db`. Rapport et empreintes détaillés : `TestResults/personal-1.0.58/report.md`. Ne pas distribuer ces fichiers. Aucun écrasement par restauration, suppression de sauvegarde ou action de jeu pendant cette livraison.

Le retour arrière ci-dessous reste applicable : fermer normalement, archiver l’état v2 et ses annexes, puis revenir à l’ancienne installation compatible avec **le profil v1 original** et son raccourci archivé. Ne jamais pointer 1.0.55 sur v2 ni écraser l’un des profils.

## Procédure initiale conservée — état avant exécution

Procédure préparée le 05/12/2026 ; les mentions d’attente ci-dessous décrivent la phase 6 avant l’autorisation ultérieure.
État réellement lu : EXE 1.0.55.0 dans
`C:\Users\remyd\AppData\Local\Programs\FishaoCompanion`, profil
`C:\Users\remyd\AppData\Local\FishaoCompanion`, SQLite v1 / 14 tables.
Empreinte EXE : `DB423DA5D52276732521AB9FC4735645FDF514BA3C7B7DE6D875F2455339BD98`.
Au relevé initial, 43 sauvegardes actives et les 42 copies d'audit protégées étaient présentes.
Les nombres évoluent si l'application personnelle continue de fonctionner.

1. Obtenir l'autorisation explicite de mise à jour et, séparément, de migration.
   Relire le rapport de livraison et ses réserves, vérifier version/empreintes du
   paquet. Refaire le relevé version/schéma/profil ; ne pas supposer cet état figé.
2. À cette autorisation seulement, fermer normalement le Companion. Vérifier la
   vidange de la file et l'absence de processus, verrou ou opération de maintenance
   en attente. Ne supprimer aucun marqueur pour forcer le démarrage.
3. Créer une sauvegarde cohérente fraîche et vérifier intégrité, FK, schéma et
   empreinte. Conserver son manifeste. Archiver aussi l'exécutable précédent et
   tout le profil, notamment capture-pending, sale-review, rejected-panels,
   réglages externes et caches nécessaires. SQLite seule n'est pas tout le profil.
   Conserver l'ensemble original sans renommage/suppression automatique.
4. Installer les **fichiers applicatifs** 1.0.58 seulement. L'installateur ne migre
   pas les données. Un démarrage sur le profil v1 conserve v1 et ses limites.
   Fermer de nouveau normalement avant une migration explicitement autorisée.
5. Pour activer v2, choisir un dossier nouveau distinct du profil original, par
   exemple `C:\Users\remyd\AppData\Local\FishaoCompanion-v2-<date>`. Depuis un
   répertoire de travail isolé inscriptible, lancer le migrateur existant :

   ```powershell
   & '<EXE 1.0.58 vérifié>' --phase1-migrate-copy --snapshot '<sauvegarde v1 vérifiée.db>' --target-profile '<nouveau dossier v2>' --report '<rapport privé.json>'
   ```

   Cette commande conserve sa source de travail et `pre-migration-v1.db`. Elle ne
   sélectionne pas automatiquement le nouveau profil au prochain démarrage.
   Destination existante/échec : tout conserver, analyser le rapport puis choisir
   une nouvelle destination. Ne pas réutiliser un dossier partiellement migré.
6. Vérifier la destination **avant activation** : 26 tables, historique de schéma
   [1,2], intégrité/FK, mêmes identifiants/valeurs des captures, ventes, prix,
   historiques, sessions et Settings. Comparer les stocks par FishId/Variant,
   FishDex Normal/Shiny, favoris, paramètres, calibrations et géométries. Seuls
   les ajouts v2 documentés sont attendus. OpeningBalance n'est pas une capture.
   Les montants, tailles et durées inconnus restent inconnus.
7. Préserver séparément les fichiers externes du profil ; le migrateur SQLite ne
   les copie pas. Éviter de traiter les mêmes files privées simultanément depuis
   deux profils. Ouvrir la destination avec `--maintenance --data-dir '<v2>'` pour
   contrôle inactif. Créer/vérifier une sauvegarde après migration.
8. **Activation sensible** : après validation et autorisation, utiliser un
   raccourci explicite de 1.0.58 avec `--data-dir '<v2>'`. Sans cet argument,
   l'application ouvre toujours son profil LocalAppData habituel v1. Ne pas lancer
   simultanément les deux profils avec des services de jeu ; ne jamais pointer
   une ancienne version incompatible vers v2.
9. Après lancement autorisé : contrôler la version affichée, le chemin du profil,
   le schéma, stock par identité/variante, FishDex, ventes/sessions/finances,
   favoris, calibrations, géométries et options. Vérifier la persistance après une
   fermeture propre. Toute validation en jeu relève d'une autorisation distincte.

## Retour arrière

Fermer proprement la candidate et archiver **aussi** l'état v2 actuel avec ses
annexes et opérations nouvelles. Conserver les deux profils et tous les rapports.
Revenir à l'exécutable précédent compatible et à **son profil v1 original** par un
raccourci explicitement vérifié. Ne jamais rétrograder v2 en place, restaurer v1
sur v2, supprimer des données nouvelles ou effacer une sauvegarde pour simplifier.
Les opérations réalisées uniquement après migration restent dans v2 : elles ne
réapparaîtront pas automatiquement dans v1. Une réconciliation ultérieure exige
une analyse explicite ; aucune reconstruction approximative n'est autorisée.

Les étapes 3–9 manipulent des données ou chemins sensibles. Elles restent en
attente ; cette phase 6 n'autorise ni leur exécution personnelle ni une opération
irréversible. Les logiciels anciens qui ignorent les gardes actuelles ne peuvent
pas être protégés rétroactivement : leur accès à v2 doit être évité par le choix
de profil et de raccourci.
