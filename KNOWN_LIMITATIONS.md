# Limites connues — version initiale

Mise à jour de l'interface : tous les écrans produit et confirmations sont intégrés à la fenêtre overlay. Les fenêtres natives de choix de fichiers et les erreurs de démarrage avant création du panneau restent système. L'interface unifiée a été vérifiée sur ce PC (20 scénarios WPF, contrôle visuel inventaire/retour) ; DPI variés et autres configurations d'écran restent à valider.

Cette livraison ne couvre pas tout le cahier des charges de 44 sections.

- Catalogue complété : 615 espèces détaillées et 615 espèces avec prix normal/Shiny. Les horaires, saisons et conditions spéciales restent incomplets.
- Historique réel initial : une seule journée. Aucune recommandation robuste avant accumulation d'observations.
- Fuseau serveur et heure de renouvellement non vérifiés. Journées groupées par observation UTC, non par date économique certaine.
- Conditions horaires, saisons et règles spéciales des fiches non collectées : disponibilité inconnue, pas de faux statut « disponible ».
- Optimisation descriptive zone/appât, sans modèle probabiliste officiel ni segmentation équipement/boosters/saison ; XP inconnue conservée comme inconnue. Pas d'optimisation avancée de missions/collections.
- Profil, budgets et notes disponibles ; suivi structuré complet des missions, collections, événements, reproduction, arbres et activités non implémenté.
- Calendrier hebdomadaire du marché seulement, pas de calendrier saisonnier exhaustif.
- Inventaire individuel et sorties disponibles ; correction complète/annulation des captures et fusion des exports personnels non implémentées. Une sauvegarde SQLite permet une restauration complète.
- Overlay principal : transparence, dimensions et visibilité des cartes configurables. Ordre des cartes non réorganisable, thème unique ; modes spécialisés poisson ciblé/optimisation non livrés.
- Alertes de seuil locales seulement, sans notification système ni surveillance après fermeture ; suppression/édition des règles non livrée.
- OCR automatique calibré sur le panneau anglais réel : Bluegill 15 cm validé, anti-doublon vérifié sur quatre lectures. Les langues, Shiny et configurations d'affichage supplémentaires restent à valider. Panneau lisible et jeu au premier plan nécessaires ; une image vérifiée ou deux lectures pour une correspondance approximative. Pas de promesse de détection si le panneau est fermé trop vite, tronqué ou masqué.
- Overlay sans bordure, premier plan, mode traversant, icône de récupération et raccourcis fixes Ctrl+Alt+F8/F9 implémentés. Le dernier poisson et l'inventaire sont désormais alimentés automatiquement par les captures observées. Les poissons antérieurs au lancement et les ventes ne sont pas récupérés par lecture d'inventaire complète.
- Pas d'illustrations de poissons redistribuées : droits non établis.
- Tests multi-écran, DPI variés, plein écran, persistance sur longue durée et performances en parallèle d'une session prolongée non effectués.
- Les comparaisons et graphiques portent uniquement sur les observations réellement importées/saisies. La marge estimée est partielle si des prix manquent.

Les boutons indisponibles dans l'interface sont désactivés avec explication. Les fonctions avancées absentes ne sont pas présentées comme opérationnelles.

Synchronisation Fish : lecture d’une fiche et du compteur validée sur ce client ; parcours complet par bouton, client réellement multipage, variantes Shiny et DPI/langues différents non validés. Lecture ambiguë/vide : stock conservé. Les tailles individuelles ne figurent pas dans les fiches agrégées du jeu et restent inconnues après import. Le total est calculé sur les derniers prix wiki, pas un prix de vente garanti.

Marché : une seule journée de prix réels actuellement disponible. Les min/max indiquent des extrêmes observés, pas des records historiques exhaustifs du serveur. Aucun taux de capture chiffré n’a été trouvé dans le wiki public ; les multiplicateurs de rareté ne sont pas convertis en pourcentages. Horaires, saisons et XP absents du catalogue local restent signalés comme inconnus ; lien vers chaque fiche officielle. Les mises à jour du site peuvent être momentanément refusées (403) : conservation des relevés.

Farm 1.0.17 : classement limité aux 1–3 étoiles Dough et aux lieux explicitement documentés. Les probabilités arrondies, horaires, saisons et cannes sont un instantané public au 01/12/2026. Aucune mesure de cadence, d’échecs ou de coûts. Pas de déduction du niveau ni de l’équipement possédé : filtre et prérequis affichés. Une canne conseillée est une heuristique de confort avec un fil adapté, pas une obligation du jeu. L’actualisation à 01 h nécessite l’application ouverte ; sinon rattrapage au lancement, sous réserve d’accès à la source.

1.0.18 : lecture de l’étoile calibrée sur le client anglais fourni, limitée au jeu au premier plan et à un HUD visible. Trois observations ne constituent pas une garantie OCR universelle. Farm reste limité aux 1–3 étoiles, aux chances et accès documentés ; coûts de matériel neuf par lots, pas de déduction du stock déjà possédé, pas de calcul mesuré de cadence/échecs/énergie. FC non convertis en FB. Tournois et déblocages spécifiques non confirmés exclus. Le bouton de récupération utilise un petit HWND possédé uniquement pour rester cliquable malgré WS_EX_TRANSPARENT ; toutes les pages restent dans l’overlay.


## Farm 1.0.30
Le classement est une projection nette sur les poissons 1–3 étoiles, aux probabilités publiques arrondies. Taux de réussite déclaré, aucune performance par minute promise. Stock de matériel existant non déduit (lots neufs). Les poissons de taille maximale au-dessus de la moyenne canne/ligne ne sont pas valorisés : choix prudent, pas impossibilité du jeu. Déblocages individuels de poissons non confirmés exclus. Nombre de voyages et énergie disponibles déclarés, pas observés. Pass Palm actif déclaré par date ; accès spéciaux confirmés dans Options. Bonus de chance/puissance, variation de temps et stock de matériel restant non modélisés. Les tarifs d’accès/énergie sont ceux vérifiés le 02/12/2026 et ne sont pas resynchronisés automatiquement.
