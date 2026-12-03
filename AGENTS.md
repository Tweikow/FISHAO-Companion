# FISHAO Companion

Application Windows personnelle en français pour **fishao.net uniquement**. Le cahier des charges est conservé dans `docs/SPECIFICATION.md`. Lire `AI_INDEX.md` avant toute modification.

## Architecture et technologies
- C# / .NET 10 LTS, WPF, MVVM ; moteur métier indépendant dans Core, SQLite et sources publiques dans Infrastructure, interface dans App, tests xUnit.
- SDK local : `.tools/dotnet/dotnet.exe`. Ne pas versionner `.tools`, bin, obj ni les données personnelles.
- Données utilisateur : `%LOCALAPPDATA%/FishaoCompanion`, horodatages UTC, prix entiers, provenance obligatoire, aucun historique inventé.

## Contraintes permanentes
- Aucun gameplay automatisé, accès mémoire, injection, interception réseau, identifiant ou télémétrie.
- L'utilisateur a rapporté le 30/11/2026 l'accord complet des responsables pour son projet d'overlay indépendant ; lecture visuelle en direct explicitement demandée et calibrée sur son client anglais. Exception explicitement autorisée le même jour : clics de consultation uniquement sur les fiches Fish et les flèches de pagination, à la demande du bouton de synchronisation. Exception supplémentaire demandée le 02/12/2026 : fermeture du résultat de capture au point mémorisé après le délai configuré (0,3 s par défaut) d’apparition, indépendamment de l’OCR/enregistrement ; point initialisé automatiquement une fois ou calibré par le clic utilisateur. Aucun contrôle du titre/nom/taille/XP avant le clic ; routage limité au jeu au premier plan et au point non masqué. Option désactivée par défaut sur les nouveaux profils. Aucune vente, utilisation, équipement ni pêche automatisée. Arrêter la navigation si le jeu perd le premier plan ou si le panneau n'est plus reconnu. Ne pas annoncer une fiabilité universelle sur d'autres langues/résolutions.
- Fonctionnement demandé : captures/inventaire/dernier poisson automatiques, aucun bouton de démarrage ou d'arrêt de session. Les regroupements quotidiens restent internes à la base.
- Interface principale demandée : overlay simple, sans bordure, dernier poisson et valeur observée, inventaire et total, transparence/taille configurables. Outils détaillés secondaires.
- Toutes les interfaces produit doivent rester dans la même fenêtre overlay : vues internes, retour à la pêche, formulaires et confirmations via `Ui.Dialog` / `Ui.Message`. Ne pas réintroduire de fenêtre d'inventaire ou de tableau de bord séparée. Les sélecteurs de fichiers Windows restent natifs.
- Collecte limitée aux pages wiki publiques de www.fishao.net, séquentielle, temporisée, cache et annulation. Conserver les données si la source est invalide.
- Ne jamais annoncer une fonction ou un test comme terminé sans preuve. La maquette n'est pas une source de données.
- Préserver la documentation et les données ; confirmer les opérations destructrices dans l'application.
- Mettre à jour TASKS.md, TEST_REPORT.md et AI_INDEX.md après changement important.

## Commandes
Les scripts `scripts/build.ps1`, `scripts/test.ps1`, `scripts/publish.ps1` sont les points d'entrée. Leur état de vérification est dans TEST_REPORT.md.

- Overlay déplaçable sur tous les écrans. Agrandissement des pages ancré à gauche, vers la droite, contenu dans l'écran choisi après déplacement ; utiliser OverlayDisplay / SetDisplayBounds, jamais le bureau virtuel comme zone d'une page.
- Installateur : `scripts/build-installer.ps1` (Inno Setup local ou `-CompilerPath`), option `-Publish`. Test isolé `scripts/test-installer.ps1` : refuse une installation utilisateur déjà enregistrée. Définition `installer/FishaoCompanion.iss`, ne jamais y inclure les données personnelles.
- Marché : Workspace.UpdateMarket pour les seuls prix ; repli WebView2 invisible via MarketPriceReader si 403. Conserver la liste et ses filtres à l'écran, ne jamais afficher le site automatiquement ni résoudre une vérification humaine. Profil public-browser privé à exclure des livraisons. Tester l'installateur avec -TestBuild si l'identité normale est déjà installée.
- Inventaire : InventoryRecognition.Analyze croise titre et description principale, sans forcer le nom le plus proche. Une confirmation utilisateur peut être mémorisée par empreintes du titre et de la vignette avec variante, indépendamment de la quantité ; aucun alias OCR seul. Les essais et confirmations restent dans la même fenêtre.

- Illustrations demandées : seuls les PNG publics liés au wiki et identifiants du manifeste assets/fish-images.json ; téléchargement séquentiel temporisé, cache privé fish-portraits exclu des livraisons. Ne pas redistribuer les sprites ni inventer une apparence Shiny.

- Captures (02/12/2026) : identité par espèce/variante et génération du panneau, jamais par taille ni XP. Taille facultative si OCR illisible ; XP visuelle ignorée. Nouvelle demande utilisateur : sauvegarder les images d’abord dans la file privée capture-pending, fermer au point mémorisé après le délai configurable (0,3 s par défaut), puis terminer l’identification. Aucun titre/croix à revérifier après calibration. Identifiant d’observation stable pour reprendre la file sans doublon. Le calibrage observe seulement le clic utilisateur dans une fiche du jeu.

- Apparence : ShellViewport est un Grid : ne jamais mettre à l’échelle l’en-tête avec le contenu ; échelle d’accueil indépendante des grandes pages, portrait séparé, thèmes sombres ; mode bannière sans minimum de confort imposé (borne technique 1 DIP), géométrie indépendante des tailles de pages. Sauvegarder la taille cible après annulation des animations, avant de changer de page. Zone se réinitialise par un repère UTC privé sans supprimer de capture ni modifier Aujourd’hui.

- Dispositions 1.0.26 : OverlayPresentation fournit les défauts selon la zone logique du moniteur ; géométries overlay-home-v4 et overlay-page-v4 par profil. OverlayDashboard conserve 32 blocs/champs normalisés et styles en JSON privé. Ne jamais modifier les poissons pour une préférence d’apparence. Les paramètres restent une grande page indépendante du mode.

- 1.0.27 : personnalisation avec Viewbox extensible dans les deux sens, proportions conservées. Blocs actions/recommendation/button-correct/button-tools retirés, y compris au chargement d’anciennes préférences ; préserver les autres coordonnées/styles. Bannière : typographie renforcée, statut secondaire masqué pour libérer la hauteur.

- 1.0.28 : onglets intégrés à l’en-tête, polices/hauteurs de commandes constantes ; menu compact si les libellés ne tiennent pas. Organiser seulement dans les paramètres ; Terminer seulement pendant l’édition. Préserver les préférences et géométries existantes.

- Opacité 1.0.29 : Window.Opacity doit rester à 1 ; cloner uniquement les brosses de fond avec leur alpha d’origine. Ne jamais modifier les ressources partagées ni l’opacité des conteneurs/descendants. Exclure boutons, ComboBox, images et poignées ; éviter la double atténuation des brosses héritées par les modèles/lignes recyclées.

- Farm 1.0.30 : classement net/100 lancers par défaut, achats de lots neufs (stock de matériel non déduit), FB/FC séparés et budget FC ; ligne inconnue = 40 cm. Cibles valorisées seulement si max ≤ moyenne canne/ligne, sans renormaliser. Accès payants/Palm daté et énergie dans FarmCosts, hypothèses joueur dans FarmBudget ; ne pas inventer taux de réussite ni temps par lancer. Transitions : jamais animer les dimensions natives, le zoom ou l’opacité du texte ; translation du seul contenu 4 DIP/140 ms, option overlay-motion et préférence Windows.

- Accueil 1.0.31 : journées observées uniquement dans Marché ; ne pas réintroduire history-count dans les 31 blocs personnalisables, ni dans le bloc history. Migrer uniquement ce bloc, préserver les autres styles/positions. Pourcentage du bloc prix 15, bannière 16, champ indépendant 20.

- Presets 1.0.32 : OverlayLayoutPreset/OverlayLayoutPresets dans Core, OverlayWindow.Presets + OverlayDashboard.Presets pour menus/formulaire intégrés. Capturer la taille d’accueil même lorsque le formulaire l’agrandit ; préserver position/moniteur lors du chargement, sauver la disposition précédente, ne pas modifier le stock. Styles explicites ContextMenu/MenuItem dans App.xaml, y compris Popup des sous-menus.

- Visuel 1.0.33 : historique d’accueil en colonnes Minimum rose/rouge, Moyenne claire, Maximum vert, liées aux champs existants ; compteurs d’espèces cyan. Conserver couleurs personnalisées explicites, disposition/presets, calculs et données. Contour discret seulement pour les cartes avec fond activé ; ne pas remettre les journées observées hors Marché.

- Navigation 1.0.34 : menu compact uniquement Accueil/Inventaire/Marché/Farm, dans cet ordre. Utiliser les styles communs ContextMenu/MenuItem, sans style local qui efface le template ; page active marquée. Garder les autres commandes dans l’en-tête.

- Écrans 1.0.34 : CheckDisplayProfile transporte la géométrie active quand un profil d’écran change ; ne pas recharger HomeBounds de destination pendant le déplacement. Démarrage : restauration habituelle. FitHome réduit proportionnellement si nécessaire ; traiter le changement de profil avant ConstrainToDisplay pour préserver le ratio. Conserver aussi la géométrie d’accueil pendant le déplacement d’une grande page.


## Protection Git et travail Codex — 03/12/2026
- Préserver code, fonctionnalités, données, paramètres et documentation existants ; changements ciblés uniquement.
- Lire AI_INDEX.md puis les seuls documents utiles ; code actuel = source de vérité.
- Vérifier une sauvegarde cohérente des données importantes avant modification significative.
- Après modification importante : scripts/build.ps1 et scripts/test.ps1 ; documenter les preuves et limites, sans annoncer un test non exécuté.
- Ne jamais ajouter de secret, profil local, base personnelle, capture OCR privée ou sauvegarde à Git, même privé. Contrôler aussi les fichiers déjà suivis.
- Les ressources publiques assets/, tests/ et le code tools/ doivent rester reconstructibles ; .tools/ contient les dépendances restaurables.
- Aucun commit automatique ni push sans autorisation explicite. Aucun dépôt distant, publication, déplacement, suppression, réécriture historique ou opération destructive sans autorisation explicite.
- Ne pas réinitialiser Git, toucher aux références internes Codex ou activer Git LFS sans accord.
- Documenter les décisions importantes dans les documents concernés, TASKS.md, TEST_REPORT.md et AI_INDEX.md.
- Procédure et stratégie de versions : [docs/GITHUB_DESKTOP.md](docs/GITHUB_DESKTOP.md).
