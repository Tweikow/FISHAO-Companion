# Sécurité et confidentialité

Lecture visuelle automatique maintenant active sur demande explicite de l'utilisateur : uniquement une région de la fenêtre cliente identifiée de FISHAO, au premier plan et non minimisée. Pas de capture du bureau, pas de mémoire du jeu ni de trafic. Images traitées en mémoire, jamais conservées par défaut, OCR local. Pause automatique hors du jeu. Les captures et leur signature de déduplication sont persistées transactionnellement ; les données ambigües ne sont pas enregistrées.

Cette mise à jour remplace les mentions initiales ci-dessous relatives à un OCR exclusivement manuel et non actif. L'accord des responsables reste celui rapporté par l'utilisateur ; aucune autorisation publique nouvelle n'est attribuée au règlement.

- Données personnelles locales, pas de compte, pas de télémétrie ni d'API d'IA.
- Aucune mémoire du jeu lue, aucun paquet intercepté, aucun clic/touche de gameplay envoyé au client, aucune injection.
- Accès HTTP limité aux pages publiques autorisées de www.fishao.net ; HTTPS, redirections refusées, limites de taille, délais et annulation.
- Imports validés et transactionnels, SQL paramétré, exports et sauvegardes choisis par l'utilisateur.
- Confirmation explicite avant restauration, remplacement des paramètres et sortie d'inventaire. Sauvegarde préventive pour les imports et restaurations.
- OCR uniquement sur fichier image choisi, traitement local, aucune copie de capture sauvegardée par défaut.
- Overlay indépendant autorisé sur la base de l'accord des responsables rapporté par l'utilisateur. L'OCR en direct reste non activé, sans calibration validée.
- Mode traversant refusé sans raccourci F9 ni icône de récupération. Au démarrage, le panneau est toujours interactif. Les raccourcis utilisent RegisterHotKey ; aucun hook interne ; exception de consultation décrite ci-dessous.
- SQLite et exports non chiffrés : protégés par le compte Windows et les permissions du dossier. Sauvegardes/extractions manuelles à protéger par l'utilisateur.
- L'EXE n'est pas signé numériquement. Aucun mécanisme de mise à jour distante automatique.

Les dépendances initialement signalées par NuGet ont été remplacées par AngleSharp 1.11.0, Microsoft.Data.Sqlite 10.0.15 et SQLitePCLRaw.bundle_e_sqlite3 3.0.5. Voir le rapport de tests pour l'état de l'audit exécuté, qui dépend de l'accès réseau.

Exception autorisée explicitement par l’utilisateur le 30/11/2026 : le bouton d’inventaire peut cliquer uniquement les fiches Fish et les flèches de pagination du panneau reconnu au premier plan. Contrôles avant chaque clic, arrêt si masqué/non reconnu/hors premier plan. Aucune vente, utilisation, équipement ni pêche automatisée. Les anciens paragraphes sur l’absence totale d’entrées doivent être lus avec cette exception.


## Exception directionnelle du QTE — 03/12/2026
L’utilisateur autorise explicitement les seules directions du mini-jeu de pêche, sur option désactivée par défaut. Cette exception s’ajoute à la navigation d’inventaire et à la fermeture de résultat déjà autorisées ; les paragraphes antérieurs ne l’interdisent pas. Aucun lancer, vente, équipement, mémoire, injection de code ou interception réseau. Messages clavier adressés au jeu identifié uniquement ; relâchement vers ce même jeu, arrêt sur incertitude/premier plan/erreur et Ctrl+Alt+F9. Les images privées de la file de captures sont durables ; une exclusion du calendrier les met en quarantaine sans supprimer de données historiques. Voir docs/CAPTURE_QTE.md.
