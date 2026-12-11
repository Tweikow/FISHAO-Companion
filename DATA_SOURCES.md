> Mise à jour 1.0.78 (préparée) : voir [Farm et boosts](docs/FARM_BOOSTS.md). Les descriptions antérieures du classement et de la vente sont historiques.

# Sources et collecte — vérification du 30 novembre 2026

Complément du même jour : les 24 liens publics de filtre de zones `/wiki/fish?area=...`, présents dans le sélecteur de la page officielle, ont été collectés séquentiellement avec 1,5 seconde d'espacement. Fusion par identifiant officiel : **615 espèces détaillées**. Le HTML public du marché contient aussi la carte numérique complète de prix dans son contenu d'hydratation : elle est parsée sans exécuter de script, donnant **1 230 prix**. Aucune API privée ni ressource du client n'est utilisée. Les 100 lignes initiales des tables ne limitent donc plus le référentiel livré.

La ressource JavaScript publique explicitement liée par la page du wiki a été lue pour vérifier les paramètres publics `q` et `area` ; aucune exécution ni décompilation du client Windows. Les prix restent observés le 30/11/2026 UTC ; la date économique serveur et le renouvellement ne sont pas inventés.

Sources effectivement consultées :

- https://www.fishao.net/rules — version affichée 04/11/2026, client officiel uniquement, interdiction des outils lisant/modifiant le jeu et de l'automatisation. Aucune autorisation explicite d'OCR ou d'overlay trouvée.
- https://www.fishao.net/robots.txt — `User-agent: *`, `Disallow:` vide à la consultation. Cela permet la collecte publique selon ce fichier ; cela ne constitue ni une licence d'images ni une permission d'intégration au jeu.
- https://www.fishao.net/wiki/fish — 615 espèces annoncées, 100 lignes dans le HTML initial.
- https://www.fishao.net/wiki/market — 100 lignes dans la table initiale ; prix normaux et Shiny et variation normale publiés. Seule la table publique est importée.
- https://www.fishao.net/wiki/areas — 24 zones, conditions affichées conservées.
- https://www.fishao.net/wiki/gear — 52 appâts, 28 autres équipements/boosters dans les tables publiques.
- https://www.fishao.net/wiki/guides/fish-market — niveau 3, fermeture dimanche, prix quotidiens, Rick moins cher ; aucun tarif Rick chiffré inventé.
- https://www.fishao.net/wiki/guides/fishing-basics — énergie, consommation d'appâts, usure des cannes et rôle des radars.
- https://www.fishao.net/wiki/guides/rarity-and-luck — conditions et rareté, sans probabilités numériques déduites des étoiles.

Le seed conserve ces observations récupérées le 30/11/2026 vers 15:05 UTC. L'heure de renouvellement et le fuseau économique du serveur ne sont pas établis : les journées sont groupées par date d'observation UTC et explicitement étiquetées ainsi.

Aucune API publique documentée n'a été établie dans les pages consultées. Ce n'est pas une preuve d'absence d'API. Aucun endpoint privé, protégé ou du client n'est interrogé. Pas de mélange avec d'autres serveurs. Pas d'illustrations de poissons redistribuées faute de licence vérifiée.

Complément de conformité : le 30/11/2026, l'utilisateur a rapporté explicitement l'accord des responsables pour son projet d'overlay indépendant. L'overlay est activé sur la base de cette information utilisateur ; il ne s'agit pas d'une permission que nous attribuons au texte public du règlement. L'OCR en direct n'est pas activé faute de calibration et de validation sur images du véritable client.

Collecte : déclenchement manuel, verrou de concurrence, 1,5 seconde entre pages, cache 6 heures, ETag/Last-Modified si présents, 3 essais maximum avec backoff/Retry-After, arrêt si attente demandée >30 secondes, réponse limitée à 4 Mo, annulation. Toute restriction Disallow non vide arrête conservativement la synchronisation. Redirections refusées. Le cache ne change pas la date de récupération du contenu lorsqu'il est réutilisé.

En cas de changement HTML, erreur ou donnée invalide, l'intégration transactionnelle ne supprime pas les données valides. Une erreur de source est affichée et journalisée. Le catalogue exhaustif, les pages individuelles, missions et événements ne sont pas collectés automatiquement dans cette version.

Marché revérifié : pages publiques /wiki/market, /wiki/fish/20, /wiki/guides/fish-market et /wiki/guides/rarity-and-luck. Marché quotidien et rareté relative documentés ; aucun historique antérieur ni taux de capture chiffré trouvé. Le guide de rareté mentionne 47 espèces avec un multiplicateur, extrait des attributs title de la liste publique déjà conservée, sans appel au client. Les requêtes directes du 30/11 ont renvoyé 403 ; aucune protection contournée. Les prix existants gardent leur timestamp d’origine du 30/11/2026 15:05 UTC.

### Images publiques à la demande (1.0.9)
À la demande de l'utilisateur, affichage local des illustrations PNG explicitement liées par les pages publiques du wiki : exemple https://www.fishao.net/wiki/fish/17 et https://www.fishao.net/images/fish/17.png, vérifiés le 01/12/2026 (HTTP 200 image/png). Les 615 identifiants du manifeste ont été recoupés avec les liens d'images des pages publiques de filtres de zones conservées le 30/11/2026. Images récupérées à la demande et gardées uniquement dans le profil privé, non redistribuées avec le setup ; droits FISHAO conservés. Le manifeste ne contient que les identifiants, aucune image ni donnée utilisateur.

## Farm du jour et cannes — 1.0.17, 01/12/2026

Nouvel onglet Farm après Marché, dans la même fenêtre. Classement des lieux documentés pour les poissons normaux 1–3 étoiles acceptant Dough ; détail des prix, probabilités publiées et contributions pondérées. Option disponibles maintenant (horaires/saisons UTC), filtre de niveau d’accès, fiche et historique par double-clic. La sélection du lieu reste conservée lors des rechargements de prix.

FarmRanking calcule somme(prix normal × probabilité Dough sans potion), sans renormaliser le sous-ensemble. Les bassins/lieux spéciaux restent séparés : les poissons sans lieu particulier ne sont pas ajoutés arbitrairement aux bassins spéciaux. Ce classement compare la contribution documentée des cibles ; il ne mesure ni les échecs, ni les coûts, ni la cadence, ni les 4–5 étoiles. Les prix non vérifiés dans le cycle courant sont explicitement provisoires. Le mode journée inclut des horaires qui peuvent ne pas coïncider.

Canne conseillée : gratuite ou en boutique, puissance au moins égale à la taille maximale des cibles, prix Fishcoins puis Fishbucks minimal. Niveau, utilisations et fil au moins égal à cette taille affichés. Heuristique de confort fondée sur la moyenne puissance/longueur du fil décrite par le wiki ; aucune restriction universelle de canne par zone, aucun achat/équipement automatique.

MarketSchedule fixe le cycle à 01 h Europe/Paris (instruction utilisateur), gère heure d’été/hiver et rattrapage au lancement. Vérification chaque minute, nouvelle collecte seulement si nécessaire ; délai de reprise 15 min après échec, immédiatement levé au changement de cycle. Actualisation manuelle forcée des prix, sans affichage du site. Les nouvelles observations publiques utilisent ce cycle comme date économique, timestamp UTC conservé ; ancien historique inchangé.

Données numériques publiques dans assets/farm-odds.json : 82 espèces, 117 probabilités, 29 lieux et 16 cannes, provenance/date conservées. Pas de sprite ni donnée personnelle. Les taux ont été relevés séquentiellement sur les fiches publiques, avec 1,5 s de temporisation ; horaires, saisons, lieux et caractéristiques des cannes proviennent du module statique explicitement lié par le wiki. Aucun accès au client de jeu. Source : /wiki/guides/fishing-basics, /wiki/gear et /wiki/fish/{id}. Les probabilités restent un instantané au 01/12 ; seul le prix est renouvelé automatiquement.

## Étoile de niveau, épingle et Farm net — 1.0.18, 02/12/2026

Le niveau actuel et la progression en pourcentage sont lus dans l’étoile et la barre du HUD du client anglais au premier plan, sans attendre un level-up. Deux rendus OCR de l’étoile, repère de couleur dorée et voisinage du pourcentage ; trois observations concordantes pendant au moins deux secondes avant application. Aucune lecture hors premier plan ni action de jeu. Absence, conflit ou pause longue réinitialisent la stabilisation. Workspace.RecordObservedLevel synchronise le niveau actuel, même après un réglage manuel erroné, et efface les anciens compteurs XP d’un autre niveau. Aucun seuil d’XP n’est fabriqué ; correction manuelle facultative dans Paramètres > Mon joueur. Lecture validée sur l’extrait utilisateur 17 / 75 % et sur HUD réel 17 / 99 % (TestResults/star-image.json et star-live.json).

Raccourci traversant Ctrl+Alt+F9 supprimé. Épingle à gauche des paramètres pour activer/désactiver ; elle reste le seul contrôle de l’overlay recevant les clics pendant le mode traversant. Windows applique WS_EX_TRANSPARENT à une fenêtre entière : NativeRecoveryPin fournit uniquement ce bouton dans une petite surface native possédée, sans activation et exclue d’Alt+Tab, superposée à l’épingle. Aucune page ni fenêtre produit supplémentaire. Position suivie en pixels/DPI, masquage/minimisation/fermeture liés au cadre. Pas d’entrée vers le jeu pour tester. Ctrl+Alt+F8 et récupération par l’icône de notification conservés.

Farm utilise automatiquement le niveau observé. Meilleur appât par défaut, choix explicite de Dough ou d’autres appâts, choix conservé au rechargement. Comparateur FarmPlanner de valeur normale 1–3 ★ pondérée par probabilités publiques, après achats d’appâts et cannes : nombre entier de paquets nécessaires pour un horizon de 100 lancers par défaut, paramétrable. Matériel neuf, reliquat et stock déjà détenu non déduits. Par défaut : aucune dépense FC ; option explicite pour les inclure, coûts FB/FC séparés sans conversion. Gain net FB prioritaire puis dépense FC minimale. Cannes au niveau requis seulement ; fil réglable, confort selon moyenne puissance/longueur. Fil inconnu : conseil conditionnel au fil affiché. Ni cadence ni taux d’échec mesurés : aucune promesse de FB/h.

Données publiques : assets/farm-plans.json, 303 espèces 1–3 ★, 904 probabilités par lieu/appât, 52 appâts et 16 cannes. 221 fiches supplémentaires lues séquentiellement à 1,5 s d’intervalle, cache des 82 premières conservé ; pas d’accès au client ni API privée. Sources : fiches /wiki/fish/{id}, /wiki/gear, /wiki/guides/fishing-basics et /wiki/guides/fishing-line. Les champs horaires/saisons/lieux viennent du module statique public lié par le wiki. Instants de compilation et provenance conservés. Prix actualisés séparément chaque cycle à 01 h Europe/Paris.

Le classement par défaut exclut les tournois (accès temporaire/coût d’entrée non renseignés), les accès spéciaux non confirmés, et 33 poissons aux fossiles/boissons spécifiques non confirmés. Bassins distincts, probabilités invalides ou prix inconnus non valorisés. Recommandations conditionnelles aux informations disponibles ; aucune capture ni vente automatique.


## Coûts Farm vérifiés le 02/12/2026 — 1.0.30
Sources primaires : https://www.fishao.net/wiki/guides/trips-and-characters (Palm 50 FC/30 jours, radeau 1 FC/10 min, bateau 5 FC/15 min, Trout Farm 3 FC/60 min, pyramide première visite gratuite puis 5 FC/5 min) ; https://www.fishao.net/wiki/guides/fishing-basics (packs énergie 5/35 FB, 15/100, 30/185, 60/340, 100/525 ; moyenne canne/ligne comme difficulté, pas comme interdiction). Constantes dans FarmCosts, prix/cannes/appâts et probabilités dans farm-plans.json. Pas de fréquence de réussite ou de lancers/minute inventée ; hypothèses déclarées par le joueur. Les prix de vente continuent de venir du marché public observé.

## Guides — revue du 05/12/2026
Les pages publiques de guides et missions ont été consultées pour les synthèses originales de assets/guides.json. Références et divergences : docs/GUIDE_SOURCES.md. Les anciennes dates de collecte des catalogues et prix ne sont pas renouvelées.


## Suivi 1.0.78 — 10 décembre 2026
1.0.77 installée et validée en jeu : 17/17 (six navigation, six fiabilité, cinq non-régression). Guppy reconnu et dépassé, deux scans complets successifs, pagination, espèces/quantités, mémoire, validation et annulation correctes ; captures, fermeture, Auto-QTE, fluidité et suppression des ventes/échecs confirmées. Red Bellied Pacu non retesté. Nombre de tests .NET de 1.0.77 non communiqué. 1.0.78 préparée : appâts gratuits/FB prioritaires à catégorie/efficacité identiques ; alternative FC explicite si admissible ; cannes inchangées. Cases Luck II, radar bleu et Magic Watch, simulation déclarative et couverture réglable ; pas d’activation, achat ni renouvellement automatique. Compilation, tests .NET et validation en jeu de 1.0.78 restent à faire.
