# Guide utilisateur

## Guides — 1.0.57

La carte Guides ouvre dix catégories et 25 articles hors connexion. Rechercher un terme, ouvrir une catégorie ou filtrer ses favoris. L’étoile d’un article mémorise son identifiant ; Retour revient à la liste. Les sources et dates se trouvent en bas de l’article. Les encadrés exploitent vos données disponibles, sans vente ni achat automatique. Les liens internes ouvrent les pages du même overlay ; une source externe n’est ouverte que sur demande explicite. Les règles publiées et informations inconnues sont distinguées ; aucune encyclopédie exhaustive n’est revendiquée.

## Inventaire, Profil et diagnostics — 1.0.56

Ouvrir Inventaire depuis sa carte sous la bannière. Le bouton **Synchroniser**, en haut à droite, réutilise la lecture des fiches du jeu ; progression et annulation restent disponibles. La liste propose Tous, Normal, Shiny et À vendre. Les cartes supérieures résument tout le stock, indépendamment de la recherche. Les colonnes permettent le tri ; la barre horizontale donne accès aux détails à petite largeur. Les options de sélection et les actions métier sont regroupées dans leurs sections dépliables.

À vendre est une aide informative : seuil 95 % par défaut, réglable de 80 à 100 %, au moins trois jours distincts de relevés et un prix observé depuis six heures maximum. Les prix de Normal et Shiny sont séparés. Le maximum est celui des relevés disponibles ; il ne garantit aucun prix futur. Les valorisations restent des estimations. Le bouton de graphique ouvre une seule fiche à la fois, sans créer de fenêtre séparée. Changer de filtre retire les sélections masquées des actions groupées.

La carte Profil ouvre le tableau de bord personnel, les collections Normal/Shiny et les mêmes recommandations. Les détails historiques et financiers restent dépliables. Un temps actif inconnu ne produit aucun taux horaire inventé. Paramètres contient les états datés, un contrôle SQLite à la demande et le diagnostic local anonymisé ; son contenu exact est présenté avant l’enregistrement. Aucun rapport n’est envoyé automatiquement.

## Protection des données — 1.0.52

Le nettoyage automatique des sauvegardes reste suspendu. Une sauvegarde SQLite est vérifiée avant publication, mais ne contient pas les fichiers privés annexes ; l’export des paramètres reste partiel. La restauration exige le mode maintenance (`--maintenance`), sans services de jeu et sans opération en attente. Lire le guide « Protection des données », livré dans `docs/DATA_SAFETY.md`. Conserver le manifeste de vérification et les fichiers de récupération en cas d’erreur.

## Ventes manuelles chez John — 1.0.35, 03/12/2026

Le Companion peut observer vos ventes dans le client anglais : cliquez vous-même sur le prix, modifiez si besoin la quantité puis confirmez. La quantité finale est lue lors de votre clic sur Ok. Le stock est retiré seulement après lecture cohérente de la confirmation de vente ou de la baisse de quantité. Le montant utilise le prix unitaire visible, dont le sens a été confirmé par l’utilisateur.

Gardez le jeu au premier plan et les messages lisibles. Une détection ambiguë ou interrompue conserve le stock ; vérifiez ou utilisez la synchronisation d’inventaire. Dans Inventaire, « Corriger la dernière vente détectée » restaure les poissons dans le Companion après confirmation, sans intervenir dans le jeu. Une resynchronisation ultérieure du stock bloque cette correction pour éviter les doublons.

Le prix illisible reste inconnu et rend les revenus statistiques partiels. L’historique des captures est conservé. [Détails et limites](docs/MANUAL_SALES.md). Fonction disponible à partir de la version 1.0.35. Une vente manuelle réelle a été validée sur le poste actuel après les contrôles automatisés. Les ventes effectuées avant cette version nécessitent une synchronisation du stock ; elles ne sont pas reconstituées automatiquement.

## Une seule interface overlay

Les barres de défilement utilisent le même thème : fines, sombres, arrondies, avec curseur cyan au survol. La molette et le glissement du curseur restent disponibles dans les listes et les pages longues.

L'inventaire, les réglages et tous les outils s'ouvrent maintenant **dans l'overlay**, sans fenêtre d'application séparée. « Retour » remonte d'un écran ; « Pêche » revient directement au dernier poisson et aux informations utiles en jeu. Le panneau s'élargit temporairement pour les tableaux et retrouve sa taille compacte au retour. Les formulaires et confirmations restent également à l'intérieur. Transparence, déplacement et premier plan sont communs à tous les écrans. Seuls les choix de fichiers utilisent les fenêtres standard de Windows.

## Inventaire en tableau

« Gérer mes poissons » ouvre toutes les entrées encore conservées : nom, variante, taille, valeur observée et date. Cocher les lignes à retirer, puis « Supprimer la sélection ». La recherche filtre les lignes ; « Tout sélectionner » coche les lignes visibles, « Tout désélectionner » retire toutes les coches. Le compteur indique le nombre sélectionné, y compris les lignes masquées par un filtre.

« Vider l'inventaire » retire toutes les entrées conservées, même masquées par la recherche, après confirmation. Cela ne supprime pas l'historique et ne crée pas de vente. « Annuler le dernier retrait » restaure le dernier lot, y compris après redémarrage. Une sauvegarde est créée avant retrait. « Déclarer une vente » reste disponible lorsqu'un seul poisson est coché ; renseigner le revenu réellement reçu.

La détection est accélérée : un panneau acquis en mémoire peut être traité après sa fermeture et un nom vérifié n'attend plus une deuxième image. Il n'est plus demandé de maintenir systématiquement le panneau deux secondes ; une fermeture avant toute acquisition peut néanmoins rester indétectable.

## Utilisation normale automatique

1. Ouvrir **FISHAO Companion** depuis le raccourci du Bureau.
2. Revenir au jeu et pêcher normalement. Rien à démarrer dans l'overlay.
3. Dès qu’une image lisible du panneau est acquise et validée : le poisson est ajouté à l'inventaire et devient le dernier poisson affiché, avec sa taille et la valeur du wiki.
4. L'overlay se met en veille lorsque le jeu n'est pas au premier plan. Les réglages de taille/transparence restent facultatifs ; aucun lancement de session n'est nécessaire.

L'inventaire commence avec les captures observées par l'assistant et les entrées déjà enregistrées. Les ventes ne sont pas exécutées ni automatiquement retirées du registre. « Corriger / ajouter » sert uniquement de secours.

Les étapes suivantes concernent les outils avancés et le mode de saisie de secours, pas le fonctionnement normal.

1. Extraire l'archive entière et lancer FishaoCompanion.exe.
   L'overlay principal s'ouvre directement. Déplacer par son en-tête, redimensionner par le coin inférieur droit ; ⚙ personnalise transparence, premier plan et cartes. Ctrl+Alt+F8 affiche/masque, l’épingle à côté des paramètres bascule le mode traversant. L'icône de notification récupère le contrôle.
2. Renseigner niveau et accès dans Progression ; garder le fuseau serveur vide s'il est inconnu.
3. Consulter FishDex et Marché ; vérifier la date d'observation, les sources et les champs inconnus.
4. « Ajouter un poisson » : rechercher l'espèce, indiquer Shiny et la taille si connue, puis valider. Les détails de pêche sont repliés pour simplifier la saisie. Une session est créée si nécessaire. Pour XP/durée et échecs, utiliser les outils détaillés. Aucun poisson n'est détecté automatiquement en direct dans cette version.
5. Les captures alimentent l'inventaire déclaré. Après une vente ou utilisation dans le jeu, déclarer la sortie et le revenu réellement reçu.
6. Consulter Statistiques et Optimiseur. Les classements portent sur les observations saisies ; les conditions d'équipement et de saison ne sont pas segmentées. Ne pas interpréter un petit échantillon comme une prédiction.
7. Utiliser le simulateur pour comparer vos propres hypothèses, sans convertir automatiquement Fishcoins et Fishbucks.
8. Créer des seuils de prix dans Alertes ; les notifications apparaissent localement lorsque les règles sont évaluées, sans suivi lorsque l'application est fermée.
9. Paramètres propose synchronisation, import/export, OCR manuel et sauvegarde/restauration. Fermer puis relancer conserve le registre et les préférences.

L'assistant est une recherche structurée locale et sourcée. Il répond « indisponible » lorsqu'une information manque. Le calendrier affiche la règle hebdomadaire du marché ; les saisons et événements non importés ne sont pas inventés.

L'application est indépendante : toutes les actions de pêche et de vente restent manuelles dans le jeu. Aucun identifiant de connexion n'est demandé.

## Aligner l’inventaire sur celui du jeu
Dans l’overlay : « Gérer mes poissons » → « Synchroniser avec le jeu ». Ouvrez auparavant l’inventaire du jeu sur Fish, puis cliquez dans le jeu dans les 30 secondes. Laissez-le au premier plan et ne déplacez pas la fenêtre pendant la lecture. Déplacez l’overlay s’il masque les fiches.

Le lecteur consulte les poissons et toutes les pages deux fois. Il ne vend, n’équipe, n’utilise et ne pêche rien. Il affiche ensuite un récapitulatif à confirmer. Une seule page remplace aussi le stock entier ; une lecture partielle ne remplace rien. « Annuler la lecture » interrompt l’opération sans modifier le registre.

Les tailles absentes de l’inventaire du jeu restent « — ». Les lignes importées sont datées « Observé », pas « Pêché ». Le total utilise les derniers prix du wiki et reste partiel si un prix manque. Le dernier poisson et les statistiques de pêche conservent uniquement les véritables captures enregistrées. Les futures prises continuent à s’ajouter automatiquement. Après une vente ou une modification dans le jeu, relancez la synchronisation.

Le lecteur est calibré sur le client anglais actuel ; lecture d’une fiche et du compteur validée, parcours complet et client multipage encore à vérifier. Un inventaire vide non reconnu ne sera pas effacé automatiquement : utilisez le bouton de vidage avec confirmation.

Synchronisation et retour au jeu : le bouton reste grisé pendant la lecture, c’est normal. Cliquez dans le jeu sur Fish. Si le premier plan change temporairement, la lecture attend votre retour (décompte de 30 secondes) puis reprend. Aucun clic n’est envoyé pendant cette pause. « Annuler la lecture » reste utilisable ; si le délai expire, relancez le bouton. Deux lectures complètes sont toujours exigées avant remplacement.

Marché : bouton « Marché » sous l’inventaire de l’accueil. Choisissez une zone et/ou un appât, recherchez un poisson, choisissez Normal/Shiny et un ordre de tri. Cliquez une ligne pour sa fiche et son graphique ; « Retour au marché » retrouve vos filtres. Min/max portent sur tous les relevés enregistrés ; leurs dates et leur nombre sont affichés. Un point unique signifie une seule journée, pas un historique antérieur. Les taux de capture non publiés restent inconnus. « Actualiser les prix » conserve vos données lorsque le site ne répond pas.

## Actualiser les prix — version 1.0.2
Cliquez sur « Actualiser les prix » dans le Marché. La liste reste affichée pendant la lecture en arrière-plan. Les prix actuels, min/max de l'historique enregistré et graphiques des fiches se mettent à jour après validation de tous les prix. Les filtres sont conservés. Le site Fishao.net ne s'affiche pas et aucune fenêtre de navigateur ne s'ouvre.

Si le site exige une vérification manuelle, si la connexion échoue ou si la page est incomplète, un message apparaît dans le Marché et les derniers prix sont conservés. Aucun historique antérieur aux observations réelles n'est inventé.

Le lecteur utilise le runtime Microsoft Edge WebView2, déjà présent sur ce PC. Sur une machine où il manque, l'actualisation le signale ; l'inventaire et les prix locaux restent accessibles. Runtime Microsoft : https://developer.microsoft.com/microsoft-edge/webview2/ .


## Trier les poissons — version 1.0.3
Cliquez sur l'en-tête Poisson, Prix actuel, Zone, Appâts, Min. relevé ou Max. relevé pour trier. Un second clic sur le même en-tête inverse l'ordre ; la flèche indique le sens. Le menu de tri suit votre choix. Les filtres restent utilisables et l'ordre est conservé après consultation d'une fiche. Les valeurs de prix inconnues restent à la fin. Pour les poissons ayant plusieurs zones ou appâts, le tri alphabétique utilise le libellé complet affiché dans l'infobulle.

Sur l'accueil, la variation en pourcentage est plus grande : rouge pour une baisse, vert pour une hausse, gris pour zéro.

## Lecture de l'inventaire — version 1.0.4
Le scan croise le titre et la description de chaque fiche et relit automatiquement les noms difficiles avec plusieurs rendus agrandis. Les comparaisons avec d'autres espèces dans le texte ne sont pas prises pour une autre identité.

Si une fiche reste illisible, sa photo réelle apparaît dans une confirmation de l'overlay. Choisissez son nom parmi les suggestions ou recherchez-le, puis cliquez sur « Confirmer et continuer ». La lecture reprend sans recommencer les fiches précédentes. Annuler conserve votre inventaire actuel. À la fin, les deux passages doivent être cohérents et le remplacement de l'inventaire doit toujours être confirmé. Les quantités ou variantes illisibles ne sont pas inventées.

## Déplacer l'overlay — version 1.0.5
Glissez la barre supérieure pour déplacer le Companion vers un autre écran. En ouvrant le Marché ou l'inventaire, il s'agrandit vers la droite. Si la place manque, sa position est ajustée pour rester sur l'écran choisi. Le retour à la pêche reste sur l'écran où vous avez déplacé la fenêtre. Le mode traversant doit être désactivé pour déplacer la fenêtre ; l’épingle permet de retrouver le mode interactif.

## Éviter les confirmations répétées — version 1.0.5
Une nouvelle confirmation de nom est retenue pour la même fiche visuelle, même si sa quantité change. Le titre et la vignette doivent correspondre tous les deux ; aucune association fondée uniquement sur un nom mal lu n'est apprise. Si vous avez choisi un mauvais poisson, utilisez « Oublier les noms confirmés » dans l'inventaire : vos poissons et historiques restent conservés. Les anciennes confirmations n'ayant pas été enregistrées, une confirmation peut encore être nécessaire une première fois après cette mise à jour.

La confirmation indique désormais explicitement un échec de reconnaissance automatique. « Détails de la lecture » expose le texte OCR du titre et la raison du refus, sans affirmer que le nom soit illisible humainement. Les nouvelles confirmations sont retenues ; une ancienne confirmation sans empreintes ne peut pas être récupérée rétroactivement.

### Synchronisation accélérée (1.0.6)
Cliquez sur « Synchroniser avec le jeu », puis laissez Fish visible au premier plan. Chaque fiche est lue et revérifiée immédiatement avant de passer à la suivante. Mesuré à environ 7,5 secondes sur 13 espèces réparties sur deux pages ; plus de pages ou une lecture difficile peuvent allonger le délai. Vérifiez le récapitulatif avant de remplacer le stock local.

### Inventaire par lots (1.0.7)
Une ligne regroupe tous les poissons d'une même espèce et variante. « Qté » indique leur nombre, « Prix unitaire » le dernier prix observé et « Valeur totale » le total du lot. Le « % marché » reprend la variation publiée : verte si positive, rouge si négative ; — si inconnue. Ce repère ne prédit pas les prix futurs. Survolez la ligne pour les détails des tailles et la dernière observation ; * indique des tailles partiellement connues.
Une case sélectionne tout le lot. Pour déclarer une vente déjà réalisée dans le jeu, sélectionnez une ligne puis indiquez la quantité vendue et le montant total reçu. La suppression retire le lot sélectionné du registre après confirmation.

### Accueil compact (1.0.9)
Les boutons Inventaire et Marché sont en haut. Le montant doré à droite est la valeur globale des poissons conservés aux derniers prix observés ; ≥ indique un total partiel si des prix manquent. Survolez-le pour le nombre de poissons. Le dernier poisson utilise l'illustration de son espèce, chargée depuis le wiki en arrière-plan puis gardée localement pour les affichages hors connexion. Une image momentanément indisponible ne bloque pas la reconnaissance ou l'inventaire.

### Images dans le marché (1.0.10)
Chaque ligne du marché montre l'illustration de l'espèce. Cliquez sur le poisson pour ouvrir sa fiche avec une image plus grande, ses informations et son historique de prix. Les images se chargent progressivement pour les lignes visibles puis restent en cache local. Sous la taille du dernier poisson, « Possédé : x » indique combien de poissons de cette espèce et variante se trouvent dans votre inventaire.

### Espace utile (1.0.11)
L'accueil réduit sa hauteur lorsqu'un espace vide reste sous Corriger / ajouter et Outils ; les petites tailles gardent le défilement. Dans l'inventaire, le tableau utilise la place libérée en bas. Pour revenir à l'accueil, utilisez Retour ou Pêche en haut de la vue.

### Barre d'action (1.0.12)
Utilisez les grands boutons Pêche, Inventaire et Marché en haut de l'overlay. Le bouton actif est mis en évidence. Pêche revient au dernier poisson et au panneau compact. Inventaire et Marché s'ouvrent au même format par défaut, adapté à votre écran ; ils restent redimensionnables. Retour remonte à la vue précédente.

### Navigation et valeur des prises (1.0.13)
Les boutons Accueil, Inventaire et Marché sont alignés avec le statut de détection. « Valeur des prises » additionne les prix enregistrés au moment des captures d'aujourd'hui, même si les poissons ont été vendus ou retirés ensuite. Ce n'est pas un bénéfice ni un revenu encaissé. La valeur globale de l'inventaire reste affichée en haut à droite aux derniers prix observés. ≥ indique un total partiel quand des prix de capture manquent ; survolez le montant pour le détail.

### Vente calculée et tri conservé (1.0.14)
Cochez les lots vendus, puis cliquez sur Vendre la sélection. Le Companion calcule quantité × dernier prix wiki pour chaque espèce/variante et présente le total : Confirmer la vente ou Annuler. Tous les poissons des lots sélectionnés sont concernés. La confirmation met à jour le registre Companion ; elle ne vend pas les poissons dans le jeu. Si un prix manque, actualisez le marché.
Cliquez sur une colonne d'inventaire pour trier : ▲ croissant, ▼ décroissant. Le choix reste mémorisé lorsque vous revenez du jeu, actualisez ou rouvrez l'inventaire. Les boutons de navigation restent compacts et alignés à droite sur les vues larges.

### Poissons de quête (1.0.15)
Le scan ignore les annotations entre parenthèses dans le titre des poissons, pour toutes les espèces. Exemple : LARGEMOUTH BASS (Herb) est enregistré sous Largemouth Bass. La quantité reste celle affichée dans le jeu ; le nom du PNJ ne devient pas une espèce différente.

### Sélection des lignes (1.0.16)
Cliquez n'importe où sur une ligne pour la sélectionner. Maj + clic sélectionne la plage jusqu'à une autre ligne ; Ctrl + clic ajoute ou retire une ligne. Un clic sans Maj/Ctrl sur une autre ligne remplace la sélection. Les cases reflètent la sélection et les boutons de vente/suppression utilisent tous les poissons des lignes sélectionnées. Les boutons Tout sélectionner et Tout désélectionner restent disponibles.

## Où pêcher avec Dough ?
Ouvrez Farm après Marché. La carte du haut indique le lieu ayant le meilleur potentiel estimé pour les poissons 1–3 étoiles. Choisissez un autre lieu à gauche pour voir les poissons, leurs prix, leurs chances et la canne conseillée avec le fil et le niveau nécessaires au conseil. Double-cliquez sur un poisson pour sa fiche et son graphique.

Cochez « Poissons disponibles maintenant » pour tenir compte des horaires et saisons du wiki ; limitez le niveau d’accès si besoin. Le renouvellement des prix est prévu à 01 h, heure française, et rattrapé au lancement. Le bouton Actualiser vérifie les prix sans ouvrir le site. Un avertissement signale les prix anciens. Le potentiel est une estimation brute limitée aux cibles, pas un revenu garanti par heure. Le détail du calcul et du conseil de canne est dépliable en bas.

## Niveau automatique et Farm (1.0.18)
Laissez le jeu au premier plan avec l’étoile visible : le niveau actuel et le pourcentage d’XP sont relus automatiquement. Farm exclut les zones au-dessus de votre niveau, sans liste de niveaux à choisir. Le bloc joueur a été retiré des paramètres ; le niveau continue à être lu automatiquement, sans seuil d’XP inventé.

Dans Farm, « Meilleur appât » compare les appâts disponibles avec leurs coûts. Sélectionnez Dough pour rester uniquement à la pâte. Le net tient compte d’achats de lots complets d’appâts et de cannes pour 100 lancers, matériel neuf ; vous pouvez ajuster le nombre de lancers, le niveau du fil et autoriser les FC dans « Affiner les coûts ». Les FC sont affichés séparément. Le matériel déjà possédé n’est pas soustrait et les échecs, l’énergie et la cadence ne sont pas estimés. Les gains sont donc indicatifs, pas une promesse horaire.

L’épingle à côté des paramètres remplace le raccourci traversant. Cliquez pour laisser les clics passer à travers l’overlay ; cliquez à nouveau sur cette même épingle pour reprendre. L’épingle reste cliquable. Les autres contrôles du panneau sont traversants.

## Farm : lecture rapide (1.0.19)
L’encadré gauche réunit la meilleure zone, l’appât, la canne conseillée, le Niveau de Ligne minimum, le gain et les poissons estimés, puis le coût prévu. L’encadré droit liste les poissons de cette même recommandation avec image, étoiles, prix et chance. Double-cliquez sur un poisson pour sa fiche et son graphique.

« Appât à comparer » permet de garder Meilleur appât ou de choisir Dough et les autres appâts. « Options » regroupe votre ligne actuelle, le nombre de lancers et le budget FC. Les informations de calcul se trouvent dans les infobulles. « Actualiser les prix » recalcule les deux encadrés ensemble. Les estimations restent limitées aux poissons 1–3 étoiles et ne garantissent pas un revenu par heure.

## Paramètres et fermeture des captures — 1.0.20

⚙ ouvre deux cartes dans l’overlay : Apparence (opacité, taille de l’accueil, premier plan) et Pendant la pêche (fermeture de la fiche, historique du prix, captures du jour). Le bloc niveau du joueur est retiré. L’épingle reste l’accès au mode traversant. Les outils avancés et sauvegardes restent accessibles en bas.

« Fermer la fiche après détection » est activé par défaut. Après l’enregistrement réussi, la croix et le titre de la même fiche sont vérifiés sur une image fraîche du jeu, sans seconde lecture OCR. Les coordonnées sont converties depuis la zone cliente vers l’écran courant. Une fiche inconnue, un changement de panneau, un masquage de la croix ou la perte du premier plan empêchent le clic. La fermeture ne déclenche pas la pêche suivante.

Farm démarre avec Prix ▼ en l’absence de choix de tri mémorisé. Cliquer sur un en-tête change le tri ; le choix est conservé.

### Reconnaissance et fermeture — 1.0.21
Le nom reconnu suffit ; la taille et l’XP ne servent pas à identifier deux prises. Une taille illisible reste inconnue, l’XP visuelle est ignorée. La disparition puis la réapparition de la fiche permettent de compter une nouvelle prise du même poisson. Après affichage dans le Companion, la fermeture est envoyée immédiatement si le jeu est au premier plan et la croix accessible. Une interruption temporaire peut être retentée sur cette même fiche, sans ajouter un doublon.

Si le nom reste inconnu, la même page de choix que pour l’inventaire s’ouvre avec l’image du poisson. Recherchez son nom, vérifiez Normal/Shiny puis confirmez. Votre choix est mémorisé visuellement pour les prochaines lectures correspondantes, indépendamment de la taille et de l’XP. « Ignorer cette prise » n’ajoute rien. Le bouton « Oublier les noms confirmés » de l’inventaire permet d’effacer ces choix après confirmation.

## Fermeture à 0,3 seconde et calibrage — 1.0.23

La fiche est photographiée puis fermée automatiquement après 0,3 seconde, sans attendre la lecture du poisson. L’identification continue sur l’image conservée. Si elle reste incertaine, choisissez le poisson dans l’écran de confirmation habituel. Une analyse en attente ne fait plus disparaître les prises suivantes de la file.

Dans Paramètres > Pendant la pêche, `Calibrer` se trouve à côté de `Fermer la fiche après détection`. Cliquez sur ce bouton, pêchez si nécessaire, puis cliquez normalement sur la croix de la fiche dans le jeu. Le point est mémorisé ; la fermeture automatique reprend pour les fiches suivantes. Le point suit la fenêtre du jeu et son DPI. Si la disposition interne du jeu change, le bouton permet de le définir à nouveau. Le bouton devient `Annuler` pendant le calibrage et conserve l’ancien point si vous annulez.

Les captures non résolues sont gardées dans le profil local privé et reprises au lancement. Elles ne sont ni envoyées ni incluses dans l’installateur. « Ignorer cette prise » retire seulement cette capture en attente, sans modifier l’inventaire existant.

## 1.0.24 — Zone, bannière et apparence (02/12/2026)

- Accueil : carte Zone au-dessus d’Aujourd’hui, mêmes compteurs (captures, valeur aux prix connus lors des prises, espèces). Remise à zéro indépendante par ↺, date UTC conservée ; historique, stock et Aujourd’hui préservés. Une prise ancienne traitée tardivement reste hors de la nouvelle Zone.
- Apparence : panneau ou bannière horizontale déplaçable et redimensionnable, retour depuis les pages dans la même disposition ; géométries séparées. La bannière montre dernier poisson, taille/variante, quantité possédée, prix/variation, Zone, Aujourd’hui et total inventaire, avec accès Inventaire et Farm.
- Échelle globale 60–150 % incluant textes et commandes, portrait 50–160 %, quatre thèmes sombres (Océan, Nuit, Forêt, Ardoise). Réglages privés conservés. Les pages restent dans le moniteur courant.
- Une seule poignée native dans le coin extérieur ; poignée interne non fonctionnelle retirée. Survol animé des boutons, fondu de navigation et transitions de largeur/hauteur de 180 ms ; glissement manuel libre.
- Fermeture : délai ajustable 0,1–5 s (défaut 0,3 s), appliqué à l’horloge de fermeture indépendante de l’OCR. Désactivée par défaut pour un profil nouveau ; choix existants conservés. La calibration est inchangée.

Composants : OverlayWindow.Appearance.cs, OverlayWindow.AppearanceChecks.cs, OverlayStatistics.cs ; adaptation de WindowGeometry avec minima spécifiques à la bannière. Validation : 2 214 tests métier et 100 contrôles UI réussis (TestResults/tests.trx, appearance-ui.json), inspection des captures panneau/bannière/thèmes ; ne pas assimiler les échelles calculées à une validation sur tous les matériels/DPI.

## Bannière 1.0.25

Les boutons Inventaire, Marché et Farm sont maintenant alignés en haut, au-dessus des informations. Réduisez la bannière par le coin extérieur : aucune taille minimale de confort n’est imposée par le companion ; Windows conserve ses contraintes techniques. Le contenu diminue proportionnellement dans une très petite bannière.

Les pages s’ouvrent à leur taille normale et conservent leurs dimensions après redimensionnement. Accueil restaure exactement la taille de bannière mémorisée, y compris après un redémarrage. Les données de pêche et préférences restent conservées.

## Disposition personnalisée — 1.0.26

Dans Paramètres → Apparence → Disposition, choisissez Personnalisé puis « Organiser les blocs ». Glissez un bloc et tirez son coin pour le redimensionner. Le clic droit « Dimensions et style » règle position, taille, police, couleur, fond, alignement et texte. Les positions et dimensions sont relatives à la fenêtre : elles suivent son redimensionnement. Le texte diminue pour rester dans chaque bloc.

« Blocs » permet de montrer/masquer les informations complètes ou les champs individuels, d’ouvrir leurs propriétés et de ramener un bloc hors cadre. Les superpositions et l’ordre avant/arrière sont autorisés. « Terminer » verrouille les blocs pour utiliser normalement les boutons. La disposition est conservée au redémarrage. Réinitialiser demande confirmation et ne touche pas aux poissons. L’en-tête conserve l’accès à l’épingle, aux paramètres et à la fermeture.

Les défauts s’adaptent au moniteur courant ; les tailles choisies restent mémorisées par résolution logique et disposition. L’accueil est plus compact ; paramètres, inventaire, marché et Farm gardent une grande page indépendante du mode et de l’échelle de l’accueil. La bannière montre la valeur d’inventaire à gauche de l’épingle.

### Ajustement aux cadres — 1.0.27

En mode Personnalisé, tirer le coin d’un bloc agrandit ou réduit aussi son texte ou son image, en conservant les proportions. Les boutons Corriger / ajouter et Outils ainsi que le bloc Données insuffisantes sont retirés de l’accueil et de l’éditeur. Les autres blocs personnalisés conservent leurs positions et styles. Les outils avancés restent accessibles dans les paramètres. La bannière utilise des caractères plus grands et moins d’espace secondaire.

### En-tête compact — 1.0.28

Accueil, Inventaire, Marché et Farm sont regroupés sur la ligne du titre, avant le total d’inventaire. Réduire la hauteur ne réduit plus les boutons. Si la largeur manque, « Menu » donne accès aux mêmes pages et aux paramètres. Pour organiser les blocs, ouvrez Paramètres → Apparence → Organiser les blocs ; le bouton ne figure plus sur l’accueil. Pendant l’édition, Terminer se trouve avec Blocs et Réinitialiser. Les dimensions et dispositions restent mémorisées.

### Opacité des fonds — 1.0.29

Dans Paramètres → Apparence, « Opacité des fonds » modifie uniquement la transparence des fonds de l’overlay et de ses panneaux. Les textes, boutons et images gardent leur visibilité normale. Le réglage est conservé au redémarrage ; les thèmes et dispositions personnalisées sont compatibles.


## Farm et transitions — 1.0.30 (02/12/2026)

Classement par gain net attendu pour 100 lancers par défaut. Achats de lots complets d’appâts et de cannes déduits ; un matériel achetable peut être conseillé, son prix est inclus. Le stock déjà possédé n’est pas déduit. Les FC restent une dépense séparée et ne sont jamais convertis en FB ; budget FC explicite dans Options.

Options Farm : ligne réelle (sinon hypothèse prudente niveau 1, 40 cm), taux de réussite supposé, énergie déjà disponible et achat éventuel de l’énergie manquante, budget FC, accès spéciaux confirmés, dernier jour du pass Palm Island, nombre de visites et première visite gratuite de la pyramide. Un pass Palm actif ne coûte plus rien dans la projection ; sinon achat de 50 FC/30 jours, uniquement si les FC sont autorisés et l’accès confirmé. Radeau 1 FC/10 min, bateau 5 FC/15 min, Trout Farm 3 FC/60 min, pyramide 5 FC/5 min sauf visite gratuite déclarée. Le nombre de visites est saisi par le joueur : aucune durée pour 100 lancers n’est inventée.

Les poissons 1–3 étoiles valorisés ont une taille maximale couverte par la moyenne puissance de canne/longueur de ligne. C’est une règle prudente de confort, pas une interdiction du jeu ; les espèces plus grandes restent possibles mais ne sont pas valorisées. Les probabilités restantes ne sont pas renormalisées. Poissons à déblocage individuel non confirmé exclus, bassins distincts conservés. Prix futurs, Shiny et prix manquants exclus du classement courant. Horaires UTC et saisons appliqués. La vue suit les prix/niveau/options et vérifie chaque seconde les changements de minute et l’expiration du pass ; les lignes du tableau ne sont pas remplacées si elles sont inchangées.

Le bénéfice n’est pas garanti : taux de réussite hypothétique, bonus non modélisés, attente/régénération non estimées, probabilités wiki arrondies. Le seuil de réussite d’équilibre concerne seulement les FB ; il ne rembourse pas les FC. L’énergie achetée est calculée au meilleur assemblage de packs entiers publiés, surplus autorisé.

Transitions : cadre natif placé directement à sa géométrie finale, sans interpolation de taille, rebond, zoom ni fondu des textes. Léger déplacement vertical du seul contenu (4 DIP, 140 ms, décélération), annulé proprement lors d’un changement rapide. Désactivation possible par « Transitions douces » et respect de la préférence d’animation Windows. En-tête et opacité des commandes restent stables.

Sources publiques vérifiées le 02/12/2026 :
- https://www.fishao.net/wiki/guides/fishing-basics
- https://www.fishao.net/wiki/guides/trips-and-characters
- https://www.fishao.net/wiki/guides/fishing-line
- https://www.fishao.net/wiki/gear


## Accueil 1.0.31
Le nombre de journées de prix observées est réservé au Marché et aux fiches de marché. Il est retiré de Min./Moy./Max. et des blocs personnalisables de l’accueil ; les autres dimensions/styles sont conservés. Le pourcentage de variation est agrandi : 15 au lieu de 11 dans le bloc Prix (panneau/personnalisé), 16 au lieu de 13 en bannière, 20 au lieu de 18 pour le champ indépendant. Les couleurs et valeurs du marché restent inchangées.


## Presets de l’éditeur — 1.0.32
Dans Paramètres → Organiser les blocs, le menu « Presets » permet d’enregistrer la disposition sous un nom, puis de la charger, remplacer ou supprimer. Plusieurs dispositions indépendantes peuvent être conservées (par exemple « Mon panneau » et « Ma bannière »). Deux modèles de départ sont disponibles : Panneau et Bannière. Ils restent dans le mode Personnalisé et sont entièrement modifiables.

Chaque preset contient la taille de l’overlay en DIP, les positions/dimensions/visibilités des blocs, couleurs, fonds, polices, alignements, couches et échelles de texte, ainsi que l’échelle de l’accueil et la taille du portrait. L’opacité globale et le thème restent les préférences communes. Le chargement conserve le moniteur et la position courante, adapte seulement la taille à sa zone de travail, et conserve l’éditeur ouvert. La disposition précédente est sauvegardée avant tout chargement ; « Revenir à la disposition précédente » permet de la retrouver, y compris après redémarrage. Les modifications suivantes n’écrasent pas un preset enregistré : réenregistrer/remplacer explicitement pour le mettre à jour. Remplacement et suppression demandent confirmation dans l’overlay.

Stockage privé : overlay-custom-presets-v1 et overlay-custom-preset-previous-v1 dans Settings ; aucune modification des captures, prix ou inventaire. La disposition courante et les géométries existantes sont conservées lors de la mise à niveau. Les menus Blocs/Presets et leurs sous-menus utilisent les couleurs sombres du thème, textes clairs et survol lisible ; liste déroulante si trop longue. La barre d’édition revient à la ligne sur une petite largeur.


## Présentation colorée — 1.0.33
L’accueil retrouve un historique présenté en trois colonnes : Minimum rose/rouge, Moyenne claire, Maximum vert. Les valeurs gardent leurs bindings et se mettent à jour sans recréer la disposition. Les gains sont dorés, le nombre d’espèces cyan et les libellés secondaires atténués. Les cartes Prix/Historique/Zone/Aujourd’hui ont des coins arrondis et un contour discret lorsque leur fond est activé. Les fonds restent réglables et seuls les fonds sont affectés par l’opacité. Positions, tailles, couleurs personnalisées et presets enregistrés sont conservés ; aucune modification des calculs ni du stock. Les journées observées restent uniquement dans le Marché.


## Navigation compacte — 1.0.34
Le menu de l’en-tête contient uniquement Accueil, Inventaire, Marché et Farm. Il utilise les mêmes fonds sombres, coins arrondis et survols que les menus de l’overlay ; la page actuelle est indiquée par un accent de thème et une coche. Le total d’inventaire et les commandes de fenêtre restent dans l’en-tête. Aucun changement de disposition, preset ou calcul.


### Changement d’écran — 1.0.34
Le déplacement vers un autre moniteur conserve la présentation active : mode, blocs, positions normalisées, styles et taille logique. Une ancienne géométrie enregistrée pour l’écran d’arrivée ne remplace plus cette présentation. Si la fenêtre ne tient pas dans la zone de travail, sa taille est réduite proportionnellement et sa position ramenée dans l’écran. La taille obtenue est conservée ; les presets permettent de retrouver une autre taille explicitement. Les géométries enregistrées restent utilisées au démarrage ou lors d’un choix de mode. Un déplacement pendant qu’Inventaire/Marché/Farm est ouvert transporte aussi la géométrie d’accueil, pour la retrouver au retour.


### Vente en gardant l’inventaire ouvert — 1.0.36

La page Inventaire peut rester affichée pendant vos ventes. Le clic sur un prix est également observé lorsqu’il réactive le jeu depuis le Companion ; la liste et ses totaux se mettent à jour après confirmation visuelle, sans devoir fermer ou réactiver l’overlay. Les pertes de premier plan pendant une vente déjà engagée l’annulent toujours par sécurité.


## Auto-QTE de pêche (évolution locale)
Paramètres → Pendant la pêche → Auto-QTE de pêche, décoché par défaut. Assistance limitée aux directions du mini-jeu reconnu, dans le jeu au premier plan. Arrêter avec le bouton des paramètres ou Ctrl+Alt+F9 ; cet arrêt décoche et mémorise le réglage. L’option est indisponible si le raccourci d’arrêt est déjà utilisé. Les lancers et autres actions restent manuels. La fermeture de fiche garde son réglage indépendant et ses choix existants. Premier essai réel réussi sur le client actuel ; la largeur verte est mesurée et les touches sont maintenues au besoin. Les poissons rares/gros très difficiles restent à valider séparément. Voir docs/CAPTURE_QTE.md.


### Version 1.0.37 et objectif de réussite
Auto-QTE reste décoché sur un nouveau profil. Il vise le centre de la zone verte mesurée et maintient les directions au besoin. Validation réelle : 19 captures confirmées sur 20 QTE détectés, soit 95 % en comptage conservateur (une issue non confirmée comptée comme non-victoire). Ce résultat dépasse l’objectif observé de 80 % dans les conditions testées, sans garantie pour tous les poissons, cannes ou lignes. Les zones très étroites ont aussi des tests synthétiques distincts. « THE FISH ESCAPED! » avec son texte cohérent confirme un échec ; aucun clic Go to shop/Upgrade line n’est automatisé.


### Continuité des commandes — 1.0.38
Les appuis et relâchements manuels ordinaires ne désactivent plus le pilotage. Pendant le QTE reconnu au premier plan, le Companion rétablit sa direction à chaque lecture valide, y compris si une touche manuelle a modifié l’état du jeu. Les relâchements calculés au centre restent normaux. Le bouton Arrêter et Ctrl+Alt+F9 restent des arrêts volontaires ; hors jeu au premier plan ou sans QTE lisible, aucune direction n’est envoyée.


## Fermer la fiche au plus tôt — 1.0.40
Dans Paramètres → Pendant la pêche, activer « Fermer la fiche après détection », choisir « Touche Échap · rapide » puis un délai de 0 s. L’application sauvegarde d’abord une image indépendante ; l’identification et l’enregistrement continuent après fermeture. Échap est adressé seulement au jeu actif. Aucun lancer ni spam de touches. Le clic calibré reste sélectionnable et la fermeture manuelle reste possible. Les anciens délais explicites sont conservés : les réduire à zéro pour utiliser le mode le plus rapide. En cas de file saturée, garder la fiche ouverte comme indiqué ; ne pas supposer qu’une image non admise a été conservée.


Le délai de 0 s n’annule pas l’animation du jeu : les essais ont envoyé Échap vers 20 ms après détection, alors que les repères de la fiche ont disparu vers 323 ms en moyenne. Ne pas confondre envoi de la commande et disparition visuelle.


## Historique dans l’inventaire (1.0.42)
Choisissez une période commune sous la recherche : 7, 30, 90 jours ou tout l’historique. La colonne Évolution montre les relevés disponibles et la variation entre les extrémités de cette période ; son en-tête permet de trier. Le `% marché` demeure le pourcentage publié par Fishao.net. Survolez la miniature pour les statistiques, dates et limites. Un seul relevé ou aucun relevé n’est jamais présenté comme une stabilité. Les interruptions correspondent aux journées absentes.

Le bouton ▥ à droite ouvre la fiche Marché du poisson et de sa variante. Retour ramène à la liste Marché sélectionnée puis à l’inventaire. Les prix sont ceux du même historique local ; actualisez-les depuis Marché. Dans une fenêtre étroite, faites défiler le tableau horizontalement pour atteindre les colonnes de droite.


## Marché compact et fiches poissons (1.0.43)
La liste montre la variante choisie, le prix observé, son pourcentage publié, une miniature d’historique, la quantité actuellement possédée et sa valeur estimée. Le choix de période concerne les miniatures ; les filtres rapides permettent de voir les poissons possédés/non possédés et les hausses/baisses publiées. Les zones, appâts et extrêmes sur tout l’historique restent accessibles avec « Détails de pêche » ; les tris correspondants sont conservés.

La fiche met le prix actuel en évidence. Changer sa période actualise le graphique, les statistiques, la position du prix et l’évolution théorique de la valeur du stock à quantité actuelle constante. Cette estimation n’est pas un bénéfice réalisé. La variation publiée et l’écart entre les deux dernières journées observées peuvent avoir des bases différentes. Un historique absent, unique ou constant ne donne pas un indicateur de position artificiel.

« Voir dans mon inventaire » ouvre et sélectionne le poisson et sa variante exacts. « Afficher tout l’inventaire » supprime le filtre ciblé ; une nouvelle recherche le supprime également. Si vous ne possédez pas cette variante, la fiche le précise et désactive le bouton. Les captures suivies sont un historique local partiel, distinct du stock.

## Nouveautés 1.0.44 — Marché, Inventaire et Farm
Le pourcentage sous le prix d’une fiche est celui publié par le Marché ; le graphique calcule séparément la variation de la période. Lieux, appâts et taille documentée sont regroupés sous le nom.

L’Inventaire ajoute Minimum, Moyenne et Maximum selon sa période sélectionnée. La couleur du prix indique son niveau entre les extrêmes observés, du rouge au vert via l’or. Un historique unique ou constant reste neutre. Survolez Évolution pour la carte graphique ; le bouton ▥ conserve l’accès à la fiche exacte.

« Ventes à vérifier » réunit les ventes dont le clic Ok et la quantité ont été lus mais dont la réussite n’a pas été confirmée. Confirmez seulement une vente réellement terminée : cela retire le stock du Companion, sans action dans le jeu. Écarter conserve le stock. Sans poisson/quantité sûrs, le dernier signalement indique de synchroniser l’inventaire. Aucun retrait automatique au redémarrage.

Dans Farm, cochez indépendamment 1–5 étoiles. Toutes sélectionne les cinq ; Réinitialiser revient à 1–3. Le net principal ne valorise que vos cibles et déduit les dépenses de tous les lancers. Détail du calcul sépare les autres captures possibles et le net potentiel si elles étaient valorisées. Les probabilités restent réelles pour le modèle, sans transformation en 100 %. Exemple : 0,024 % et 1 000 lancers donnent 0,24 capture attendue, jamais une garantie. Les achats sont estimés en lots neufs ; FC séparés et réussite supposée modifiable dans Options.

Cette version est préparée sans installation automatique selon la demande du 04/12/2026. Rapport : docs/MARKET_INVENTORY_FARM.md.

Mise à jour du 04/12/2026 : sur nouvelle demande, la 1.0.44 a été installée et relancée après tests, sauvegarde fraîche et contrôle de conservation. La mention de préparation sans installation ci-dessus décrit l’étape initiale.

## FishDex — collection personnelle (1.0.45)

Ouvrez FishDex entre Marché et Farm. Les totaux représentent la collection historique, indépendamment du stock actuel ; vendre ou vider l'inventaire ne retire pas les déblocages. Cliquez sur une zone pour ouvrir ses poissons. Recherche, rareté, état de collection et accès se combinent ; Effacer les filtres retrouve tout le catalogue.

Cochez Normal ou Shiny depuis une ligne ou une fiche Marché pour déclarer une ancienne prise. Décocher corrige cette déclaration sans modifier le stock ni créer une vente. Une capture confirmée reste cochée et protégée ; son infobulle précise la source. Si une déclaration manuelle coexistait, le menu contextuel permet de la retirer sans toucher à la capture. Les liens Marché/FishDex sélectionnent exactement le poisson et la variante en neutralisant les filtres bloquants.

Les captures validées alimentent automatiquement la collection après leur reconnaissance habituelle. Les imports historiques restent indiqués comme tels, sans date de première pêche inventée. La case Notifications de découverte active ou désactive le message discret dans l'overlay. Les sauvegardes de base conservent aussi le FishDex. L'historique local peut être incomplet : complétez-le manuellement si nécessaire.

### Notification FishDex sous l’overlay — 1.0.46

Une découverte apparaît pendant cinq secondes dans une carte compacte sous le bord inférieur de l’overlay. Elle reprend son fond et sa bordure, avec du cyan pour Normal et de l’or pour Shiny. Elle suit les déplacements, n’intercepte aucun clic et ne prend pas le focus. Elle ne modifie pas la taille de l’overlay. S’il n’y a pas assez de place sous l’overlay, elle reste masquée pour ne pas recouvrir son contenu. L’option Notifications de découverte du FishDex reste disponible.

### Filtres de collection et de variante — FishDex 1.0.48

Choisissez d’abord Tous, Débloqués ou Manquants, puis Toutes, Normal ou Shiny dans les deux groupes de boutons. Manquants + Normal ne montre que les variantes Normal à pêcher ; une Shiny manquante ne maintient plus une espèce Normal déjà débloquée dans cette sélection. Manquants + Toutes garde les espèces dont au moins une variante disponible manque ; Débloqués + Toutes garde celles dont au moins une variante disponible est débloquée. Une Shiny inexistante ou non documentée ne compte jamais comme manquante.

La variante choisie détermine les colonnes affichées et les compteurs/progressions des zones. Les zones sans résultat disparaissent. Global décrit toujours l’ensemble du FishDex ; Sélection indique la progression de la variante dans la portée recherche/rareté/zones choisies, avant le filtre de collection. Les lignes en dessous indiquent les résultats correspondants, sans compter plusieurs fois la même espèce ou variante présente dans plusieurs zones.

Un déblocage depuis FishDex, Market ou une capture validée actualise les résultats et les compteurs sans réinitialiser ces filtres. Les zones développées/repliées sont conservées et le défilement reste autant que possible ancré sur un élément survivant. Une navigation ciblée depuis une fiche Market neutralise explicitement les filtres bloquants pour montrer le poisson et sa variante ; les boutons permettent ensuite de revenir à une sélection générale. Les filtres ne changent aucune preuve ni quantité.

## Ventes à vérifier — 1.0.51

Dans Inventaire → Ventes à vérifier, consultez la quantité finale observée, la variante, le prix connu/inconnu, le texte reconnu et les images privées disponibles. Corrigez au besoin poisson, variante et quantité d’après la vente réellement effectuée, puis confirmez. Changer de poisson ou de variante rend le revenu inconnu. Une même détection conserve son identifiant et ne peut pas retirer une deuxième fois le stock. Écarter conserve le stock.

Une confirmation qui donne seulement un nom ne prouve pas la quantité vendue. Si la ligne ou la quantité finale n’a pas été lue, utilisez la synchronisation d’inventaire existante. Les ventes et les clics restent manuels. Les images des seules détections non résolues sont privées et leur archive est bornée ; leur absence ne valide pas une vente.

## Journal, synchronisations et sauvegardes — 1.0.53
Depuis Inventaire, « Journal et synchronisations » ouvre les mouvements et leurs filtres. Un montant inconnu reste inconnu ; une synchronisation ne produit aucun revenu. Le journal transactionnel nécessite une copie v2 créée explicitement : aucun profil v1 n’est migré au démarrage. Sur copie v2, une lecture complète vérifiée est rapprochée automatiquement ; les lectures partielles ne remettent jamais les poissons absents à zéro. L’annulation ajoute un mouvement inverse et conserve l’historique.
Dans Paramètres, « Gérer les sauvegardes » affiche l’historique local, crée une sauvegarde vérifiée et gère la protection individuelle. Les règles de rétention produisent un aperçu uniquement : aucune suppression automatique. Les fichiers annexes ne sont pas inclus dans une sauvegarde SQLite.
Dans « Ventes à vérifier », les suggestions OCR servent à choisir une espèce ; elles ne valident pas la vente. Vérifiez la variante, la quantité et les preuves avant confirmation.

## Statistiques — 1.0.54
L’onglet Statistiques apparaît dans l’en-tête des pages internes ; il est également accessible depuis le menu compact et les paramètres. La bannière garde son apparence. Sept sections regroupent les sessions, comparaisons, zones/appâts, raretés, finances et découvertes FishDex. Les filtres personnalisés utilisent des dates locales au format yyyy-MM-dd, début inclus et fin exclue. Les graphiques regroupent les jours UTC.
Sur copie v2, les sessions commencent à l’activité validée et se terminent après l’inactivité configurée. Le temps entre deux captures n’est pas compté comme actif. La section Sessions permet démarrage/fin manuels, correction, intervalles déclarés/estimés, fusion et séparation. Ctrl + clic sélectionne plusieurs sessions à comparer ; les sessions remplacées restent consultables.
Dans Finances, saisissez revenus/dépenses avec monnaie FB ou FC, montant entier (vide si inconnu), catégorie, session facultative et description. Une correction financière conserve l’original et ajoute une contre-écriture ; elle ne change pas le stock. Les montants et allocations inconnus restent signalés. Valeur du stock et marge estimée ne sont pas des gains réalisés. Aucun paiement Farm n’est enregistré automatiquement.
Les écritures de sessions et finances nécessitent une copie v2 explicite. Les profils v1 restent consultables et ne sont pas migrés automatiquement.

## Accueil et Farm — 1.0.55
La petite poignée centrale affiche les huit cartes sous votre bannière personnalisée. Retour normal garde le déploiement ; « Retour à la pêche » replie. Profil et Guides restent des destinations futures. La navigation défile si l’espace manque ; les anciennes géométries restent indépendantes.
Farm propose six objectifs, les raretés multiples et les comparaisons avec vos observations. Sans durée fiable, le taux horaire reste indisponible ; une cadence saisie est une simulation. L’objectif Shiny montre les variantes manquantes compatibles et les prix Shiny documentés, sans inventer de chances ou rentabilité. Les FC restent séparés.
Les résultats THE FISH ESCAPED suffisamment confirmés peuvent être enregistrés comme échecs observés, sans poisson, revenu ni coût supposé. Paramètres permet de désactiver cette observation. Leur taux concerne les résultats observés, pas un taux global garanti. La fermeture automatique de ces échecs n’est pas déployée sur le jeu réel.
