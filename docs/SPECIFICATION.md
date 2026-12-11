> Document de référence antérieur à la consolidation du 10/12/2026. Ses états de version, décisions, autorisations, fonctionnalités supprimées et résultats historiques ne sont pas des consignes actuelles. Voir [PROJECT_STATUS.md](../PROJECT_STATUS.md), [DECISIONS.md](../DECISIONS.md) et [BUG_TRACKER.md](../BUG_TRACKER.md).

# FISHAO COMPANION — APPLICATION WINDOWS INTELLIGENTE

## 1. Mission principale

Tu es un ingénieur logiciel senior spécialisé en C#, .NET, WPF, Win32, SQLite, reconnaissance optique de caractères, traitement d'images, analyse statistique, UX/UI et développement d'applications Windows.

Ta mission est de concevoir, développer, tester et compiler une application complète appelée **FISHAO Companion**.

Cette application est un assistant personnel destiné à améliorer mon expérience de jeu, optimiser mes sessions de pêche, maximiser mes bénéfices, faciliter ma progression et centraliser les connaissances disponibles sur FISHAO.

### Informations définitives sur mon environnement

- Jeu : FISHAO.
- Serveur : exclusivement https://www.fishao.net/
- Client : client Windows officiel au format EXE.
- Plateforme cible : Windows x64.
- Langue de l'application : français.
- Détection souhaitée : reconnaissance visuelle et OCR des captures, sous réserve d'autorisation.
- Interface : overlay Windows indépendant superposable au jeu.
- Stockage : base SQLite locale persistante.
- Fonctionnement : sans abonnement supplémentaire ni API d'intelligence artificielle payante.
- Livrable final : `FishaoCompanion.exe`.

Ne me demande pas à nouveau sur quel serveur je joue ni quel client j'utilise. Ces informations sont définitives.

Je veux une application réellement fonctionnelle, pas une maquette, un prototype incomplet ou une simple explication technique.

---

## 2. Méthode de travail obligatoire

Tu dois agir comme un développeur autonome responsable de la livraison d'un produit complet.

Commence par :

1. Inspecter le dossier de travail.
2. Identifier les fichiers et projets existants.
3. Vérifier le système d'exploitation.
4. Vérifier les SDK et outils de compilation disponibles.
5. Analyser les sources publiques officielles de FISHAO.net.
6. Vérifier les règles du jeu et les restrictions relatives aux logiciels tiers.
7. Identifier les contraintes de collecte de données.
8. Définir l'architecture logicielle.
9. Créer un fichier `AGENTS.md` contenant les contraintes permanentes du projet.
10. Créer un fichier `PLAN.md` contenant les étapes d'implémentation.
11. Créer un fichier `TASKS.md` contenant la liste des tâches et leur état réel.

Ensuite, développe réellement l'application dans le dossier de travail.

Ne t'arrête pas après avoir produit le plan.

Ne te contente pas de générer des extraits de code dans la conversation.

Crée les fichiers, installe les dépendances nécessaires, exécute les commandes autorisées, compile le projet, lance les tests et corrige les erreurs.

Après chaque étape importante :

- Vérifie la compilation.
- Exécute les tests concernés.
- Documente les problèmes.
- Actualise `TASKS.md`.
- Préserve les fonctionnalités déjà opérationnelles.

Si une information est inconnue, ne l'invente pas.

Si une décision essentielle nécessite ma validation, pose une question précise et continue les autres tâches indépendantes.

---

## 3. Conformité au règlement

Source obligatoire :

https://www.fishao.net/rules

Cette application doit rester un assistant indépendant.

Ne développe aucun système permettant de :

- Pêcher automatiquement.
- Lancer automatiquement la canne.
- Jouer automatiquement au mini-jeu de pêche.
- Déplacer le personnage.
- Vendre automatiquement les poissons.
- Simuler des clics ou des touches destinés au jeu.
- Lire ou modifier la mémoire du processus.
- Injecter du code ou des DLL.
- Décompiler ou modifier le client.
- Intercepter le trafic réseau du jeu.
- Exploiter des API privées non autorisées.
- Contourner un système anti-triche.
- Contourner une limitation d'accès.
- Collecter des identifiants de connexion.

Toutes les actions dans FISHAO doivent être réalisées manuellement par le joueur.

Les fonctionnalités OCR et overlay doivent être isolées derrière une configuration de conformité.

Le règlement ne doit pas être interprété comme une autorisation implicite de l'OCR ou de l'overlay.

Si leur autorisation explicite n'est pas établie :

- Conserve ces modules désactivés pour leur utilisation en jeu.
- Permets de développer et tester l'OCR sur des images de test ou des captures fournies manuellement et autorisées.
- Fournis un mode application indépendante avec saisie manuelle.
- Documente précisément les autorisations restant à obtenir.

Ne cherche jamais à masquer l'existence de l'application au jeu ou à un éventuel système anti-triche.

---

## 4. Stack technique recommandée

Utilise une architecture native Windows, performante et maintenable.

Technologies privilégiées :

- C#.
- Dernière version LTS stable de .NET compatible avec l'environnement.
- WPF.
- MVVM.
- CommunityToolkit.Mvvm.
- Microsoft.Extensions.DependencyInjection.
- Microsoft.Extensions.Hosting.
- Microsoft.Extensions.Logging.
- SQLite.
- Microsoft.Data.Sqlite ou Entity Framework Core SQLite.
- HttpClient.
- AngleSharp pour les pages HTML autorisées.
- System.Text.Json.
- LiveCharts2 pour les graphiques.
- Windows.Graphics.Capture pour la capture visuelle autorisée.
- OpenCvSharp pour le traitement d'images.
- Tesseract OCR ou Windows OCR selon les résultats des tests.
- xUnit pour les tests automatisés.
- Serilog ou une solution équivalente pour les journaux.

Vérifie les licences et la compatibilité des versions.

N'ajoute pas de dépendance inutile.

Si plusieurs technologies sont possibles pour l'OCR, réalise un benchmark sur des images représentatives avant de sélectionner la meilleure.

L'application doit fonctionner localement sans serveur distant obligatoire.

Ne rends pas Python, Node.js, Docker ou Visual Studio obligatoires pour l'utilisateur final.

---

## 5. Architecture de la solution

Organise le projet selon une architecture modulaire.

Structure recommandée :

```text
FishaoCompanion/
├── AGENTS.md
├── README.md
├── PLAN.md
├── TASKS.md
├── ARCHITECTURE.md
├── DATA_SOURCES.md
├── KNOWN_LIMITATIONS.md
├── FishaoCompanion.sln
├── src/
│   ├── FishaoCompanion.App/
│   ├── FishaoCompanion.Domain/
│   ├── FishaoCompanion.Application/
│   ├── FishaoCompanion.Infrastructure/
│   ├── FishaoCompanion.Data/
│   ├── FishaoCompanion.Wiki/
│   ├── FishaoCompanion.Market/
│   ├── FishaoCompanion.Analytics/
│   ├── FishaoCompanion.Optimizer/
│   ├── FishaoCompanion.Ocr/
│   └── FishaoCompanion.Overlay/
├── tests/
├── assets/
├── scripts/
├── docs/
└── dist/
```

Adapte cette structure si nécessaire pour éviter une fragmentation excessive.

Respecte les principes de séparation des responsabilités.

Les modules métier ne doivent pas dépendre directement de l'interface WPF.

Les fournisseurs de données doivent pouvoir être remplacés sans modifier le moteur statistique.

Le module OCR doit pouvoir être totalement désactivé sans affecter le fonctionnement du reste de l'application.

---

## 6. Sources de données officielles

Utilise exclusivement les informations compatibles avec FISHAO.net.

Sources initiales :

https://www.fishao.net/

https://www.fishao.net/wiki

https://www.fishao.net/wiki/fish

https://www.fishao.net/wiki/market

https://www.fishao.net/wiki/areas

https://www.fishao.net/wiki/gear

https://www.fishao.net/wiki/missions

https://www.fishao.net/wiki/guides

https://www.fishao.net/wiki/guides/fishing-basics

https://www.fishao.net/wiki/guides/fish-market

https://www.fishao.net/wiki/guides/rarity-and-luck

https://www.fishao.net/wiki/guides/fishing-line

https://www.fishao.net/wiki/guides/tournaments

https://www.fishao.net/wiki/guides/trips-and-characters

https://www.fishao.net/rules

Découvre les autres pages pertinentes en suivant les liens publics officiels.

Identifie notamment les pages relatives :

- Aux poissons individuels.
- Aux zones individuelles.
- Aux catégories d'appâts.
- Aux équipements.
- Aux boosters.
- Aux niveaux.
- Aux boissons de Palm Island.
- Aux collections.
- Aux missions.
- Aux tournois.
- Aux activités annexes.
- Aux personnages.
- Aux arbres à argent.
- À la reproduction.
- Aux événements.
- Aux mises à jour.

Ne mélange jamais les données de FISHAO.net avec celles de FISHAO.eu, FISHAO.fun ou d'anciennes versions du jeu.

Vérifie l'existence d'API publiques documentées.

Si aucune API publique n'est disponible, utilise uniquement les méthodes de collecte de pages publiques autorisées.

Ne tente pas d'accéder à des endpoints privés ou protégés.

---

## 7. Collecteur intelligent des données

Développe un système de synchronisation robuste.

Fonctionnalités :

- Collecte initiale des données.
- Synchronisation différentielle.
- Découverte des nouvelles espèces.
- Mise à jour des poissons existants.
- Détection des modifications du wiki.
- Détection des changements de structure HTML.
- Cache HTTP local.
- Gestion des erreurs réseau.
- Respect de Retry-After.
- Temporisation entre les requêtes.
- Backoff exponentiel.
- Limitation du nombre de requêtes simultanées.
- Utilisation des mécanismes de validation de cache disponibles.
- Annulation des tâches.
- Journalisation.

Chaque import doit être validé avant d'être intégré à la base principale.

Si une page est inaccessible ou change de structure :

- Ne supprime pas les anciennes données valides.
- Signale la source comme temporairement indisponible.
- Conserve la dernière synchronisation réussie.
- Fournis une erreur compréhensible.
- Évite les requêtes répétitives.

Ne déclenche pas une synchronisation complète à chaque ouverture d'une fiche poisson.

Ne développe pas un crawler agressif.

Si la collecte automatisée n'est pas autorisée, prévois un import manuel de données structurées.

---

## 8. Base de données SQLite

Crée une base de données relationnelle persistante avec migrations versionnées.

Entités recommandées :

### Référentiel du jeu

- FishSpecies
- FishAliases
- FishVariants
- FishLocations
- FishAvailabilityRules
- FishSpecialConditions
- FishBaitCategories
- BaitCategories
- Baits
- Locations
- LocationUnlockRequirements
- SubLocations
- Rods
- FishingLines
- Radars
- Boosters
- Quests
- QuestRequirements
- QuestRewards
- Events
- Tournaments
- Characters
- GameMechanics

### Marché

- MarketSnapshots
- MarketPrices
- MarketPriceCorrections
- MarketCalendar
- PriceAlerts
- MarketSyncHistory

### Joueur

- PlayerProfiles
- PlayerUnlockedLocations
- PlayerEquipment
- PlayerInventory
- PlayerCollections
- PlayerQuestProgress
- PlayerFavorites
- PlayerGoals
- PlayerSettings

### Statistiques

- FishingSessions
- FishingAttempts
- FishingBites
- FishingCatches
- FishingFailures
- FishingCosts
- FishingSales
- FishingStrategies
- StrategyStatistics

### Reconnaissance visuelle

- OcrProfiles
- OcrRegions
- OcrRecognitionEvents
- OcrCorrections
- OcrCalibrationSettings

### Technique

- DataSources
- DataProvenance
- SyncLogs
- AppSettings
- DatabaseMigrations

Crée des index pertinents pour les recherches et les agrégations.

Utilise des identifiants stables pour les poissons.

Ne repose pas uniquement sur les noms traduits pour identifier une espèce.

Prévois des contraintes d'intégrité et de déduplication.

Stocke les prix en unités entières lorsque la monnaie du jeu l'exige.

Stocke les horodatages techniques en UTC.

Conserve séparément la date économique du serveur.

Les paramètres, historiques et profils doivent persister après fermeture de l'application.

Répertoire de stockage recommandé :

`%LOCALAPPDATA%\FishaoCompanion\`

Prévois des sauvegardes automatiques avec rétention configurable.

Les migrations ne doivent jamais détruire silencieusement les données personnelles.

---

## 9. FishDex intelligent

Crée un catalogue exhaustif des poissons réellement présents sur FISHAO.net.

Pour chaque espèce, affiche les informations disponibles et vérifiées :

- Nom officiel.
- Nom français si disponible.
- Nom anglais.
- Autres noms localisés.
- Nom scientifique lorsque disponible.
- Illustration autorisée.
- Rareté.
- Nombre d'étoiles.
- Taille minimale.
- Taille maximale.
- Expérience.
- Variante Shiny.
- Prix normal actuel.
- Prix Shiny actuel.
- Historique des prix.
- Zones de pêche.
- Sous-zones.
- Types d'eau lorsqu'ils sont documentés.
- Appâts compatibles.
- Catégories d'appâts.
- Horaires.
- Saisons.
- Conditions spéciales.
- Prérequis.
- Statut de disponibilité actuel.
- Statut dans ma collection.
- Nombre de captures personnelles.
- Record personnel de taille.
- Dernière capture.
- Sources.

Le FishDex doit disposer :

- D'une recherche instantanée.
- D'une recherche tolérant les fautes de frappe.
- De filtres combinables.
- De favoris.
- D'un tri par prix.
- D'un tri par rareté.
- D'un tri par rentabilité estimée.
- D'un tri par disponibilité.
- D'un filtre poissons non capturés.
- D'un filtre poissons accessibles à mon niveau.
- D'un filtre poissons bientôt indisponibles.
- D'un filtre par appât.
- D'un filtre par zone.

Un poisson ne doit jamais être considéré comme disponible simplement parce qu'il est présent dans une zone.

Vérifie également toutes ses autres conditions de capture connues.

Utilise un statut inconnu lorsque certaines conditions ne peuvent pas être évaluées.

---

## 10. Marché en temps réel

Source principale :

https://www.fishao.net/wiki/market

Développe un module complet de suivi du marché.

Importe les prix normaux et Shiny publiés.

Conserve également les variations fournies par la source.

Les prix du marché changent quotidiennement.

L'application doit récupérer la dernière publication disponible sans effectuer de requêtes inutiles.

Détermine si possible l'heure réelle de renouvellement du marché à partir de sources autorisées.

Ne suppose pas qu'elle correspond automatiquement à minuit dans le fuseau horaire local.

Prends en compte les règles connues :

- Marché accessible à partir du niveau 3.
- Fermeture le dimanche.
- Prix quotidiens.
- Différence entre prix normaux et Shiny.
- Vente groupée auprès de Rick à un tarif inférieur au marché, selon les conditions réellement documentées.

Pour chaque poisson, affiche :

- Prix actuel.
- Prix précédent.
- Variation journalière.
- Minimum historique observé.
- Maximum historique observé.
- Moyenne.
- Médiane.
- Écart-type.
- Percentile empirique.
- Position dans l'intervalle historique.
- Moyennes mobiles.
- Nombre d'observations.
- Date de début de l'historique.
- Dernière observation.
- Âge des données.
- Niveau de confiance.

Ne déduis pas un prix historique exact à partir d'un pourcentage arrondi.

Si une estimation est calculée à partir d'une variation, stocke-la séparément et identifie-la clairement comme estimation.

N'utilise pas ces estimations comme des observations historiques exactes.

---

## 11. Historique des prix

L'historique doit être une fonctionnalité centrale.

Crée un système conservant les prix observés quotidiennement.

Si une source historique publique, fiable et autorisée existe, importe les anciennes données.

Sinon, commence la collecte à partir du premier jour d'utilisation.

Ne fabrique aucune donnée antérieure.

Prévois une distinction entre :

- Record historique absolu vérifié.
- Maximum historique observé par l'application.
- Minimum historique observé par l'application.
- Fourchette théorique officielle, si elle existe.
- Valeurs estimées.

Ne mélange pas ces catégories.

Ne calcule pas un prétendu record absolu à partir de quelques jours de collecte.

Affiche les périodes suivantes :

- 7 jours.
- 14 jours.
- 30 jours.
- 90 jours.
- 180 jours.
- 365 jours.
- Depuis le début de la collecte.

Les journées manquantes doivent être visibles sur le graphique.

Ne réalise pas d'interpolation présentée comme une donnée réelle.

Permets l'import et l'export des historiques en CSV et JSON.

Prévois un système de fusion de plusieurs historiques avec validation et déduplication.

---

## 12. Assistant de vente

Développe un moteur d'analyse capable de recommander le meilleur moment pour vendre un poisson selon les données disponibles.

Recommandations possibles :

- Excellente opportunité de vente.
- Bonne opportunité de vente.
- Prix normal.
- Prix historiquement faible.
- Conservation envisageable.
- Marché fermé.
- Données insuffisantes.

Utilise notamment :

- Le percentile empirique.
- Le prix actuel.
- La médiane.
- La moyenne.
- L'écart avec le maximum observé.
- L'écart avec le minimum observé.
- La taille de l'échantillon.
- Les contraintes de stockage.
- Mon besoin éventuel de liquidités.
- La valeur totale des poissons détenus.

Prévois des seuils configurables.

Valeurs initiales indicatives :

- Moins de 7 observations : historique insuffisant.
- Entre 7 et 29 observations : confiance limitée.
- À partir de 30 observations : analyse historique plus exploitable.
- Percentile supérieur ou égal à 85 : opportunité de vente élevée.
- Percentile inférieur ou égal à 25 : prix relativement faible.

Ces seuils sont des paramètres heuristiques et non des règles officielles.

Ne promets jamais une hausse future du prix.

Affiche la raison précise de chaque recommandation.

Exemple de présentation :

« Ce poisson se vend actuellement plus cher que lors de 90 % des journées enregistrées. Analyse fondée sur 42 observations. »

---

## 13. Optimiseur de pêche avancé

Ce module doit identifier les stratégies de pêche les plus intéressantes pour mon profil.

Il doit croiser :

- Les prix actuels.
- Les zones débloquées.
- Les horaires.
- Les saisons.
- Les catégories d'appâts.
- Les appâts précis.
- Les coûts.
- Les équipements.
- Les probabilités connues.
- Les statistiques personnelles.
- Les chances de réussite.
- Les boosters.
- Les conditions particulières.
- Mes objectifs de progression.

### Objectifs disponibles

- Maximum de Fishbucks par lancer.
- Maximum de Fishbucks par heure.
- Maximum de Fishbucks par énergie.
- Maximum d'expérience par lancer.
- Maximum d'expérience par heure.
- Maximum d'expérience par énergie.
- Capture d'un poisson précis.
- Capture de poissons rares.
- Recherche de poissons Shiny.
- Complétion du FishDex.
- Achèvement d'une mission.
- Pêche à faible coût.
- Pêche avec les appâts déjà disponibles.
- Progression vers la prochaine zone.
- Recherche de poissons saisonniers avant leur indisponibilité.

### Calcul du revenu espéré

Pour une combinaison zone/appât/équipement/conditions :

Revenu espéré par lancer = somme des probabilités de capture de chaque résultat multipliées par sa valeur.

Inclus les tentatives sans capture et les échecs lorsque les données disponibles permettent de les estimer.

Distingue les variantes normales et Shiny.

### Calcul du coût par lancer

Prends en compte, lorsque pertinent :

- Coût de l'appât.
- Usure de la canne.
- Coût marginal de l'énergie.
- Coût amorti des boosters.
- Coût amorti des radars.
- Frais d'accès.
- Frais de déplacement.

### Calcul du bénéfice

Bénéfice net par lancer = revenu espéré par lancer - coût marginal par lancer.

Bénéfice net par heure = bénéfice net par lancer × nombre estimé de lancers par heure - coûts fixes imputables à la session.

Ne compte jamais deux fois les mêmes dépenses.

Ne mélange pas automatiquement les Fishbucks et les Fishcoins.

Traite séparément les devises lorsqu'aucun taux de conversion pertinent n'est établi.

Prévois une valorisation manuelle optionnelle des ressources non monétaires.

### Gestion des probabilités

Ne transforme jamais arbitrairement les étoiles d'un poisson en pourcentage de capture.

Si les probabilités officielles sont disponibles, utilise-les.

Sinon, utilise des observations personnelles suffisamment nombreuses.

Si les données sont insuffisantes, affiche un classement qualitatif plutôt qu'un faux calcul précis.

Un poisson très cher n'est pas nécessairement le poisson le plus rentable.

Une zone contenant de nombreuses espèces chères n'est pas nécessairement plus rentable qu'une zone économique.

Les recommandations doivent tenir compte des dépenses et des probabilités.

### Présentation des résultats

Affiche les meilleures stratégies sous forme de tableau comparatif :

- Rang.
- Zone.
- Sous-zone.
- Appât.
- Poissons intéressants.
- Conditions requises.
- Bénéfice estimé par lancer.
- Bénéfice estimé par heure.
- Bénéfice estimé par énergie.
- XP estimée.
- Coût de la stratégie.
- Niveau de confiance.
- Nombre de tentatives observées.
- Explication du classement.

Permets de comparer plusieurs stratégies côte à côte.

---

## 14. Modélisation spécifique des mécaniques FISHAO.net

Vérifie les informations suivantes dans les sources officielles avant implémentation.

### Énergie

- Un lancer classique consomme une énergie.
- L'énergie naturelle se régénère jusqu'à 20.
- Certaines récompenses permettent de dépasser cette limite.
- Les lancers en tournoi peuvent obéir à des règles différentes.

Distingue :

- Énergie naturelle gratuite.
- Énergie achetée.
- Énergie obtenue par récompense.
- Énergie disponible.
- Temps de régénération, uniquement s'il est vérifié.

### Appâts

Distingue :

- Appât précis.
- Catégorie d'appât.
- Prix d'achat.
- Méthode d'obtention.
- Quantité disponible.
- Compatibilités avec les poissons.

Prends en compte les appâts gratuits et les échanges auprès des personnages lorsqu'ils sont documentés.

Ne considère pas les ressources gratuites comme instantanément illimitées.

### Cannes et lignes

Modélise :

- Puissance.
- Longueur.
- Durabilité.
- Nombre d'utilisations.
- Prix.
- Coût par utilisation.
- Conditions d'achat.
- Effet sur la difficulté des captures.

La canne et la ligne influencent les conditions de réussite du mini-jeu.

Ne leur attribue pas une modification des probabilités de morsure sans preuve.

### Radars et spots

Modélise les radars et leur durée.

Distingue :

- Influence sur le temps d'attente.
- Influence éventuelle sur le nombre de touches.
- Influence sur la composition des espèces.

Ne suppose pas qu'un meilleur spot augmente la probabilité d'une espèce particulière si les règles officielles indiquent le contraire.

### Boosters

Intègre les boosters documentés :

- Magic Watch.
- Luck Potion.
- Experience Booster.
- Shiny Potion.
- Power Booster.

Stocke leurs prix, effets, durées et conditions.

Ne suppose pas que tous les boosters se cumulent.

### Autres mécaniques

Intègre progressivement les systèmes documentés :

- Zones secrètes.
- Tournois.
- Palm Island.
- Boissons aux fruits.
- Lucky Raft.
- Collections.
- Reproduction.
- Arbres à argent.
- Missions.
- Personnages et échanges.
- Activités annexes.

Toute mécanique doit être associée à sa source et à sa date de vérification.

---

## 15. OCR et reconnaissance visuelle

Le module OCR est souhaité, mais son utilisation en direct doit être explicitement autorisée par les responsables du serveur.

L'architecture doit permettre de le tester indépendamment du jeu.

N'utilise que des images visibles par le joueur, fournies ou capturées de manière autorisée.

### Informations à reconnaître

Par ordre de priorité :

1. Nom du poisson venant d'être capturé.
2. Taille.
3. Rareté.
4. Variante normale ou Shiny.
5. Expérience affichée.
6. Zone actuelle.
7. Appât sélectionné.
8. Niveau.
9. Énergie restante.
10. Équipement visible.
11. Boosters visibles.
12. Inventaire visible.

Ne suppose pas que toutes ces informations sont constamment affichées.

Distingue les informations observées, anciennes, saisies manuellement et inconnues.

### Pipeline OCR

Développe un pipeline modulaire comprenant :

1. Acquisition autorisée d'une image.
2. Identification de la région d'intérêt.
3. Vérification de la présence du panneau attendu.
4. Recadrage.
5. Redimensionnement.
6. Correction de contraste.
7. Réduction du bruit.
8. Prétraitement adapté à la police du jeu.
9. OCR.
10. Normalisation du texte.
11. Recherche de correspondance dans le FishDex.
12. Validation des informations numériques.
13. Calcul d'un score de confiance.
14. Détection des doublons.
15. Confirmation ou enregistrement.
16. Actualisation du tableau de bord.

### Reconnaissance des noms

Utilise le référentiel des poissons pour améliorer la fiabilité.

Prends en compte :

- Les noms officiels.
- Les variantes linguistiques.
- Les erreurs OCR courantes.
- Les espaces.
- Les accents.
- Les caractères similaires.
- Les noms proches.

Utilise des méthodes de distance textuelle adaptées.

Ne sélectionne pas automatiquement le premier résultat approximatif.

Si plusieurs poissons correspondent de manière ambiguë, demande une confirmation manuelle.

Le score de confiance ne doit pas être présenté comme une probabilité statistiquement calibrée s'il ne l'est pas.

### Reconnaissance des tailles

Détecte les unités et les valeurs numériques.

Vérifie leur cohérence avec les caractéristiques connues du poisson.

Si la taille semble anormale, ne la corrige pas silencieusement.

Demande une validation ou conserve l'information comme incertaine.

### Reconnaissance des variantes

Distingue normal et Shiny à partir des éléments visuels ou textuels réellement présents.

Ne suppose pas qu'une simple couleur particulière suffit toujours.

Si la variante est inconnue, utilise un statut non déterminé.

### Reconnaissance des icônes

Lorsque les ressources sont disponibles légalement, ajoute une reconnaissance par modèles visuels pour :

- Les appâts.
- Les étoiles.
- Les boosters.
- Les indicateurs d'énergie.
- Les éléments d'interface.

Ne télécharge pas d'assets privés du client.

---

## 16. Calibration de la reconnaissance visuelle

Crée un véritable assistant de calibration.

L'utilisateur doit pouvoir :

- Sélectionner une image de référence.
- Définir la région du panneau de capture.
- Définir la région du nom.
- Définir la région de la taille.
- Définir la région de la rareté.
- Définir les autres régions disponibles.
- Prévisualiser les images traitées.
- Tester plusieurs modes de prétraitement.
- Tester la reconnaissance.
- Corriger le résultat.
- Enregistrer un profil.

Utilise des coordonnées relatives à la zone cliente plutôt que des coordonnées absolues du bureau lorsque pertinent.

Gère :

- Plusieurs résolutions.
- Redimensionnement de la fenêtre.
- Mise à l'échelle Windows.
- Plusieurs écrans.
- Différentes langues du jeu.
- Changements de l'interface.

Ne fixe pas arbitrairement les coordonnées du panneau de capture.

Si tu ne disposes pas d'images représentatives du véritable client, demande-moi des captures d'écran lorsque cette étape devient nécessaire.

Continue à développer les autres modules sans attendre.

L'application doit rester fonctionnelle même si aucune calibration n'a été effectuée.

---

## 17. Détection des événements et anti-doublons

Ne crée pas une nouvelle capture simplement parce que le même panneau reste visible à l'écran.

Développe une machine à états pour distinguer :

- Aucun panneau détecté.
- Apparition d'un panneau.
- Panneau stable.
- Résultat reconnu.
- Résultat enregistré.
- Disparition du panneau.
- Nouvel événement.

Associe les événements à une session.

Utilise une empreinte visuelle lorsque pertinent.

Gère correctement le cas où deux poissons identiques de même taille sont capturés successivement.

Ne repose pas uniquement sur le nom et la taille pour supprimer les doublons.

Prévois :

- Correction manuelle.
- Annulation.
- Historique des corrections.
- Journal de reconnaissance.
- Validation humaine pour les cas incertains.

Ne déduis pas automatiquement le nombre total de lancers à partir du nombre de captures réussies.

Les échecs et les tentatives sans capture doivent disposer d'une méthode de saisie ou d'observation distincte.

---

## 18. Apprentissage statistique personnel

L'assistant doit devenir progressivement plus pertinent avec mes données.

Pour chaque tentative ou capture, stocke selon disponibilité :

- Horodatage.
- Session.
- Zone.
- Sous-zone.
- Appât.
- Canne.
- Ligne.
- Boosters.
- Radar.
- Poisson.
- Variante.
- Taille.
- Résultat de la tentative.
- Énergie consommée.
- Durée d'attente.
- Durée du mini-jeu.
- Valeur marchande.
- Coût.
- Expérience.

Calcule :

- Taux de réussite.
- Taux de capture par espèce.
- Fréquence des poissons par zone.
- Fréquence des poissons par appât.
- Temps moyen entre les touches.
- Temps moyen de capture.
- Bénéfice moyen par lancer.
- Bénéfice par énergie.
- Expérience par lancer.
- Performance par combinaison de paramètres.

Utilise des méthodes statistiques explicables.

Prévois des intervalles d'incertitude lorsque les observations le permettent.

Évite de conclure qu'une stratégie est excellente à partir de quelques captures chanceuses.

Ne fusionne pas aveuglément des sessions réalisées avec des conditions différentes.

Segmente les observations lorsque la zone, l'appât, les boosters ou les disponibilités saisonnières changent.

En cas de modification documentée de l'équilibrage du jeu, permets de distinguer les observations antérieures et postérieures.

---

## 19. Overlay Windows

Développe une fenêtre WPF indépendante.

Elle ne doit pas être intégrée au processus FISHAO.

Elle ne doit pas modifier le rendu interne du jeu.

Utilise des API Windows documentées.

Fonctionnalités :

- Toujours au premier plan.
- Fenêtre sans bordure.
- Transparence.
- Opacité réglable.
- Déplacement.
- Redimensionnement.
- Position persistante.
- Mode interactif.
- Mode click-through.
- Affichage compact.
- Affichage détaillé.
- Affichage réduit.
- Raccourcis globaux.
- Gestion multi-écran.
- Gestion DPI.
- Association manuelle à une fenêtre.
- Masquage facultatif lorsque le jeu perd le focus.

Ne prétends pas connaître le nom exact du processus du client FISHAO.

Permets de sélectionner la fenêtre cible parmi les fenêtres visibles, si cette fonctionnalité est autorisée.

Ne lis pas la mémoire du processus.

Ne réalise pas de hook interne au jeu.

Utilise des mécanismes standards tels que RegisterHotKey et les propriétés de fenêtre documentées lorsque adaptés.

Le mode click-through doit toujours pouvoir être désactivé depuis un raccourci global ou l'icône de notification.

Prévois une solution de récupération si la fenêtre devient inaccessible.

L'overlay doit fonctionner en mode fenêtré et, lorsque Windows le permet, en plein écran sans bordure.

Ne garantis pas sa compatibilité avec le plein écran exclusif.

Si l'utilisation de l'overlay pendant le jeu n'est pas autorisée, conserve un mode fenêtre classique indépendant.

---

## 20. Modes d'affichage

### Mode compact

Affiche uniquement :

- Dernier poisson.
- Prix actuel.
- Minimum historique.
- Maximum historique.
- Recommandation de vente.
- Zone actuelle renseignée ou reconnue.
- Appât actuel renseigné ou reconnu.
- Valeur de la session.
- Bénéfice estimé.
- Statut de synchronisation.

### Mode détaillé

Affiche l'ensemble des modules.

### Mode mini

Affiche uniquement :

- Prix du dernier poisson.
- Recommandation.
- Valeur totale de la session.

### Mode poisson ciblé

Affiche :

- Poisson recherché.
- Zone.
- Sous-zone.
- Appâts.
- Conditions horaires.
- Conditions saisonnières.
- Prérequis.
- Disponibilité.
- Nombre de tentatives personnelles.
- Nombre de captures personnelles.

### Mode optimisation

Affiche :

- Meilleure stratégie accessible.
- Zone.
- Appât.
- Coût.
- Bénéfice estimé.
- Niveau de confiance.

### Mode marché

Affiche :

- Meilleures opportunités de vente.
- Poissons favoris.
- Plus fortes variations.
- Valeur de l'inventaire.
- Statut d'ouverture.

---

## 21. Raccourcis globaux

Propose initialement des combinaisons modifiables :

- Ctrl + Alt + F8 : afficher ou masquer.
- Ctrl + Alt + F9 : activer ou désactiver le click-through.
- Ctrl + Alt + F10 : FishDex.
- Ctrl + Alt + F11 : marché.
- Ctrl + Alt + F12 : optimiseur.

Ajoute un raccourci personnalisable pour l'affichage du dernier poisson reconnu.

Tous les raccourcis doivent pouvoir être désactivés.

Vérifie les conflits d'enregistrement.

Ne transmets aucune entrée automatisée au client du jeu.

---

## 22. Tableau de bord

Crée un tableau de bord personnalisable comprenant :

- Profil joueur.
- Niveau.
- Progression.
- Énergie connue.
- Statut du marché.
- Dernière synchronisation.
- Dernière capture.
- Valeur de la dernière capture.
- Meilleures opportunités de pêche.
- Meilleures opportunités de vente.
- Poissons saisonniers bientôt indisponibles.
- Poissons rares accessibles.
- Missions prioritaires.
- Objectifs de collection.
- Statistiques de session.
- Valeur brute.
- Dépenses estimées.
- Bénéfice estimé.
- Revenus réellement encaissés.
- Notifications.

Les widgets doivent pouvoir être activés, désactivés et réorganisés.

Utilise des indicateurs de fraîcheur pour les informations susceptibles d'avoir changé.

---

## 23. Inventaire intelligent

Développe un inventaire personnel local.

Pour chaque poisson :

- Espèce.
- Variante.
- Quantité.
- Prix actuel.
- Valeur totale.
- Minimum historique observé.
- Maximum historique observé.
- Recommandation.
- Date d'acquisition.
- Statut de vérification.

L'inventaire peut être actualisé par les captures reconnues et validées.

Permets de corriger les quantités manuellement.

Ne suppose pas qu'une capture enregistrée reste forcément présente dans l'inventaire du jeu.

Gère les sorties manuelles :

- Vente.
- Échange.
- Autre utilisation documentée.
- Correction.

Crée un simulateur de vente :

- Vente totale.
- Vente des poissons sélectionnés.
- Vente des meilleures opportunités.
- Comparaison avec Rick lorsque le tarif est vérifié.

Ne réalise aucune vente réelle dans FISHAO.

---

## 24. Assistant de progression

Crée un moteur de recommandations personnalisées.

Le profil joueur doit permettre de renseigner :

- Niveau.
- Expérience.
- Zones débloquées.
- Quêtes.
- Équipements.
- Appâts.
- Budget en Fishbucks.
- Budget en Fishcoins.
- Objectifs.
- Collections.

Propose ensuite :

- Prochaines zones accessibles.
- Conditions de déblocage.
- Meilleures missions disponibles.
- Missions réalisables simultanément.
- Poissons utiles pour plusieurs objectifs.
- Équipements intéressants.
- Appâts économiques.
- Méthodes d'obtention de ressources.
- Poissons manquants accessibles.
- Poissons manquants bientôt indisponibles.
- Activités annexes rentables lorsque vérifiables.

Crée un plan de progression dynamique.

Distingue les conditions de niveau des autres conditions de déblocage.

Par exemple, une zone peut nécessiter la capture d'un poisson précis plutôt qu'un niveau particulier.

Ne recommande pas une zone inaccessible simplement parce qu'elle est théoriquement rentable.

---

## 25. Guide des zones

Crée une fiche détaillée pour chaque zone.

Informations :

- Nom.
- Illustration autorisée.
- Niveau nécessaire.
- Conditions de déblocage.
- Sous-zones.
- Poissons disponibles.
- Conditions de capture.
- Appâts compatibles.
- Personnages.
- Services.
- Missions.
- Activités.
- Coûts.
- Horaires.
- Poissons non découverts.
- Prix actuels.
- Statistiques personnelles.
- Rentabilité estimée.

Ajoute un comparateur de zones.

Permets de visualiser les espèces accessibles avec un appât sélectionné.

Permets également de sélectionner une espèce pour afficher immédiatement toutes ses zones et ses conditions.

---

## 26. Assistant d'appâts

Développe une page spécifique aux appâts.

Pour chaque appât :

- Nom.
- Catégorie.
- Prix.
- Méthodes d'obtention.
- Quantité personnelle.
- Poissons compatibles.
- Zones intéressantes.
- Poissons manquants accessibles.
- Rentabilité estimée.
- Coût par tentative.
- Statistiques personnelles.

Ajoute un outil de comparaison.

Exemple :

« Avec ces 100 unités d'appât et ton niveau actuel, voici les stratégies compatibles, leurs coûts et leurs résultats estimés. »

Permets d'optimiser une session selon les appâts déjà détenus.

N'assimile pas systématiquement le prix d'achat initial d'un appât à son coût d'opportunité.

---

## 27. Assistant d'équipements

Crée un module regroupant :

- Cannes.
- Lignes.
- Radars.
- Boosters.
- Autres équipements officiels documentés.

Pour chaque équipement, affiche :

- Prix.
- Caractéristiques.
- Durabilité.
- Conditions d'obtention.
- Effets connus.
- Coût par utilisation.
- Avantages.
- Limites.
- Utilité selon le profil.

Crée un simulateur permettant de comparer une amélioration d'équipement à l'équipement actuel.

Lorsque les données le permettent, estime le nombre de lancers nécessaires pour compenser le coût d'une amélioration.

Ne garantis pas un retour sur investissement si les gains ne sont pas mesurables.

---

## 28. Calendrier intelligent

Développe un calendrier des disponibilités.

Affiche :

- Poissons actuellement disponibles.
- Poissons disponibles aujourd'hui.
- Poissons disponibles à certaines heures.
- Poissons saisonniers.
- Poissons bientôt indisponibles.
- Poissons revenant prochainement.
- Ouverture du marché.
- Événements documentés.
- Tournois documentés.

Gère correctement :

- Fuseau horaire du serveur.
- Heure d'été et heure d'hiver si pertinentes.
- Intervalles traversant minuit.
- Saisons traversant le changement d'année.
- Dates manquantes.
- Règles spéciales.

Ne suppose pas que le fuseau horaire du serveur correspond à celui du PC.

Si le fuseau horaire du serveur n'est pas établi, indique cette limitation et permets une configuration manuelle.

---

## 29. Alertes intelligentes

Crée un système configurable d'alertes.

Types :

- Poisson favori disponible.
- Prix supérieur à un seuil.
- Prix inférieur à un seuil.
- Nouveau maximum observé.
- Nouveau minimum observé.
- Variation importante.
- Opportunité de vente.
- Fin prochaine d'une saison.
- Disponibilité d'un poisson recherché.
- Objectif personnel atteint.
- Ouverture du marché.
- Synchronisation échouée.

Ajoute une déduplication des notifications.

Ne répète pas la même alerte à chaque rafraîchissement.

Les alertes doivent être locales.

Le lancement automatique de l'application avec Windows doit rester facultatif et nécessiter l'accord de l'utilisateur.

---

## 30. Simulateur de session

Crée un simulateur interactif.

Paramètres modifiables :

- Zone.
- Appât.
- Canne.
- Ligne.
- Booster.
- Radar.
- Nombre de lancers.
- Nombre d'énergies.
- Durée.
- Budget.
- Taux de réussite estimé.
- Probabilités disponibles.
- Prix du marché.
- Coût de l'énergie.
- Objectif.

Résultats :

- Revenu brut attendu.
- Coûts.
- Bénéfice net.
- Bénéfice horaire.
- Bénéfice par énergie.
- Expérience attendue.
- Seuil de rentabilité.
- Nombre estimé de captures.
- Incertitude.
- Hypothèses utilisées.

Permets de comparer plusieurs scénarios.

Identifie clairement les paramètres renseignés manuellement.

Si les distributions sont suffisamment documentées, envisage une simulation Monte-Carlo avec résultats reproductibles.

Ne génère pas une distribution fictive pour donner une impression de précision.

---

## 31. Statistiques personnelles

Crée des graphiques et classements :

- Nombre de poissons capturés.
- Nombre de lancers enregistrés.
- Taux de réussite.
- Captures par heure.
- Captures par zone.
- Captures par appât.
- Espèces les plus fréquentes.
- Espèces les plus rentables.
- Revenus réellement encaissés.
- Valeur marchande des captures.
- Dépenses.
- Bénéfices.
- Expérience.
- Records de taille.
- Shiny capturés.
- Progression du FishDex.

Filtres :

- Session actuelle.
- Aujourd'hui.
- 7 jours.
- 30 jours.
- Période personnalisée.
- Tout l'historique.

Distingue toujours :

- Valeur théorique des poissons capturés.
- Revenus effectivement encaissés.
- Bénéfices estimés.
- Bénéfices réalisés.

Permets l'export des statistiques.

---

## 32. Assistant de questions sur le jeu

Développe un moteur de recherche permettant de poser des questions simples en français.

Exemples :

- Où trouver le Golden Arowana ?
- Quels poissons puis-je pêcher avec des worms ?
- Quel poisson est actuellement le plus cher ?
- Quel appât utiliser dans cette zone ?
- Quels poissons me manquent à Laketown ?
- Quels poissons vont bientôt disparaître ?
- Quelle zone débloquer ensuite ?
- Quels poissons sont intéressants à vendre aujourd'hui ?
- Comment obtenir de l'énergie gratuitement ?
- Comment améliorer ma ligne ?
- Où trouver les poissons nécessaires à cette mission ?

Utilise un moteur de recherche local combinant :

- Recherche textuelle.
- Synonymes.
- Correspondances avec les entités de la base.
- Requêtes structurées.
- Modèles de questions.
- Réponses explicables.

Ne rends pas une API de modèle de langage obligatoire.

Les réponses doivent provenir du référentiel local et des sources officielles.

Affiche les sources utilisées.

Si la réponse n'est pas disponible, indique-le.

Ne prétends pas disposer d'une IA conversationnelle complète si le système repose sur des règles et des recherches structurées.

---

## 33. Interface graphique premium

Je veux une interface moderne adaptée au gaming, visuellement cohérente et agréable.

Direction artistique :

- Thème sombre.
- Fond bleu nuit.
- Surfaces anthracite.
- Accents cyan.
- Texte principal blanc cassé.
- Texte secondaire gris bleuté.
- Couleur dorée pour les Fishbucks.
- Vert pour les hausses.
- Rouge pour les baisses.
- Orange pour les avertissements.
- Bordures discrètes.
- Coins légèrement arrondis.
- Icônes vectorielles.
- Animations légères.
- Graphiques modernes.

Évite :

- Les interfaces WPF par défaut non personnalisées.
- Les boutons disproportionnés.
- Les couleurs excessives.
- Les effets visuels coûteux.
- Les tableaux illisibles.
- Les informations trop serrées.
- Les fenêtres inutilement volumineuses.

Navigation principale :

1. Tableau de bord.
2. Marché.
3. FishDex.
4. Optimiseur.
5. Zones.
6. Appâts.
7. Équipements.
8. Inventaire.
9. Progression.
10. Calendrier.
11. Statistiques.
12. Assistant.
13. Alertes.
14. Paramètres.

Dans les modes compacts, utilise une navigation simplifiée.

Prévois une recherche globale.

Tous les boutons visibles doivent être fonctionnels.

Les fonctionnalités non disponibles doivent être désactivées avec une explication.

Ne crée pas de faux widgets affichant des valeurs fictives dans la version de production.

---

## 34. Confidentialité et stockage

Toutes les données personnelles doivent rester sur mon ordinateur par défaut.

Ne collecte pas :

- Mots de passe.
- Identifiants de connexion.
- Conversations privées.
- Informations personnelles des autres joueurs.
- Données d'autres applications.
- Informations sans rapport avec FISHAO.

Ne stocke pas les captures d'écran par défaut.

Si un mode diagnostic permet leur sauvegarde :

- Demande une activation explicite.
- Limite les régions enregistrées.
- Prévois une suppression simple.
- Applique une durée de conservation configurable.

Aucune télémétrie distante ne doit être activée sans consentement.

Ne transmets pas les données OCR à un service externe.

---

## 35. Performances

L'application doit être suffisamment légère pour fonctionner en parallèle du jeu.

Optimise :

- Consommation CPU.
- Mémoire.
- Fréquence de rafraîchissement.
- OCR.
- Requêtes SQLite.
- Cache d'images.
- Collections WPF.
- Graphiques.
- Synchronisation HTTP.

Utilise :

- Traitements asynchrones.
- Annulation des tâches.
- Virtualisation des listes.
- Requêtes SQL indexées.
- Chargement différé.
- Cache.
- Réutilisation des ressources.
- Libération correcte des images et handles Windows.

L'OCR ne doit pas analyser inutilement l'intégralité de l'écran à haute fréquence.

Lorsqu'il est autorisé, limite-le aux régions nécessaires.

Suspends les traitements coûteux lorsque le module est désactivé.

Mesure les performances réelles.

Objectifs indicatifs à valider sur une machine Windows :

- CPU faible au repos.
- Interface réactive.
- Aucun blocage perceptible lors des synchronisations.
- Consommation mémoire maîtrisée.
- Aucun processus orphelin après fermeture.

Ne présente pas ces objectifs comme atteints sans mesures.

---

## 36. Fonctionnement hors connexion

L'application doit rester utilisable lorsque le wiki est indisponible.

Fonctionnalités hors connexion :

- Consultation du FishDex précédemment importé.
- Historique des prix.
- Statistiques personnelles.
- Inventaire.
- Guides précédemment enregistrés.
- Simulateur.
- Paramètres.
- Saisie manuelle des captures.
- Analyse des données historiques.

Indique clairement que les prix affichés ne sont plus nécessairement actuels.

Ne présente jamais un cache ancien comme une synchronisation réussie du jour.

---

## 37. Paramètres

Crée une interface de configuration complète.

Sections :

- Général.
- Apparence.
- Overlay.
- Raccourcis.
- Marché.
- Synchronisation.
- OCR.
- Calibration.
- Profil joueur.
- Optimisation.
- Notifications.
- Confidentialité.
- Stockage.
- Sauvegardes.
- Diagnostic.
- Sources de données.

Prévois :

- Réinitialisation sélective.
- Export des paramètres.
- Import des paramètres.
- Restauration des paramètres par défaut.
- Sauvegarde de la base.
- Restauration de la base.

Une réinitialisation de l'interface ne doit pas supprimer les historiques personnels.

Les opérations destructrices doivent nécessiter une confirmation explicite.

---

## 38. Tests automatisés

Crée une suite de tests couvrant au minimum :

### Collecte

- Import des poissons.
- Import des zones.
- Import des appâts.
- Import des prix.
- Détection des données invalides.
- Gestion des pages indisponibles.
- Détection des changements HTML.
- Déduplication.
- Gestion des erreurs HTTP.
- Conservation des anciennes données.

### Base de données

- Migrations.
- Contraintes.
- Persistance.
- Sauvegarde.
- Restauration.
- Import.
- Export.
- Corrections.

### Marché

- Minimum.
- Maximum.
- Médiane.
- Moyenne.
- Percentile.
- Moyennes mobiles.
- Variation journalière.
- Données manquantes.
- Variantes Shiny.
- Prix constants.
- Échantillons insuffisants.

### Optimiseur

- Coût par lancer.
- Coût des équipements.
- Coût de l'énergie.
- Coût des boosters.
- Bénéfice net.
- Espérance de revenu.
- Gestion des échecs.
- Zones verrouillées.
- Appâts incompatibles.
- Conditions saisonnières.
- Horaires.
- Devises distinctes.
- Prévention des doubles comptabilisations.

### OCR

- Reconnaissance sur images autorisées.
- Noms proches.
- Erreurs de caractères.
- Variantes linguistiques.
- Tailles.
- Reconnaissance ambiguë.
- Faible confiance.
- Déduplication des panneaux persistants.
- Captures identiques successives.
- Changement de résolution.
- Correction manuelle.

### Interface

- Paramètres persistants.
- Navigation.
- Raccourcis.
- Overlay indépendant.
- Click-through.
- Récupération du contrôle.
- Position de fenêtre.
- Multi-écran.
- DPI.
- Fermeture propre.

Les tests nécessitant le véritable client ou une interaction Windows doivent être documentés séparément si l'environnement ne permet pas de les exécuter.

Ne déclare pas un test manuel réussi s'il n'a pas été effectué.

---

## 39. Critères d'acceptation fonctionnels

Scénario 1 :

Je lance l'application pour la première fois. Elle initialise la base, présente les sources et importe les données autorisées ou propose une méthode d'import manuelle.

Scénario 2 :

Je recherche un poisson. Sa fiche affiche ses caractéristiques, ses zones, ses appâts et son prix lorsqu'ils sont connus.

Scénario 3 :

Je synchronise le marché plusieurs fois. Aucun prix journalier n'est dupliqué.

Scénario 4 :

Je relance l'application plusieurs jours plus tard. Les anciennes observations sont conservées.

Scénario 5 :

J'enregistre une capture manuellement ou via un OCR autorisé. L'application actualise mes statistiques et affiche la valeur du poisson.

Scénario 6 :

Je sélectionne mon niveau et mes zones débloquées. L'optimiseur exclut les stratégies inaccessibles.

Scénario 7 :

Je change mon objectif de Fishbucks vers expérience. Le classement s'adapte.

Scénario 8 :

Le wiki est indisponible. L'application continue à fonctionner avec les données précédemment enregistrées.

Scénario 9 :

J'active un overlay autorisé en click-through. Je peux reprendre le contrôle via le raccourci global.

Scénario 10 :

Je ferme et relance l'application. Mes captures, historiques et paramètres sont conservés.

Scénario 11 :

Une reconnaissance OCR ambiguë apparaît. L'application demande une validation au lieu d'enregistrer un poisson incorrect.

Scénario 12 :

Le règlement ne permet pas un module. Celui-ci reste désactivé et les autres fonctionnalités continuent à fonctionner.

---

## 40. Compilation Windows

Produis un véritable exécutable Windows x64.

Utilise une publication Release autonome.

Commande indicative à adapter :

```powershell
dotnet publish src/FishaoCompanion.App/FishaoCompanion.App.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:PublishTrimmed=false `
  -o dist
```

Vérifie notamment :

- Compatibilité WPF.
- Dépendances natives.
- SQLite.
- Bibliothèques OCR.
- Modèles linguistiques.
- Ressources graphiques.
- Fichiers de configuration.
- Runtime .NET.

Le livrable principal attendu est :

`dist/FishaoCompanion.exe`

Privilégie un EXE unique lorsque cela est techniquement fiable.

Si certains composants OCR nécessitent des fichiers externes, distribue-les dans un dossier portable correctement structuré.

Ne sacrifie pas la stabilité pour obtenir artificiellement un fichier unique.

Fournis également :

`dist/FishaoCompanion-Windows-x64.zip`

Crée un script de compilation :

`scripts/build.ps1`

Crée un script de tests :

`scripts/test.ps1`

Crée un script de publication :

`scripts/publish.ps1`

Les scripts doivent pouvoir être relancés sans détruire les données utilisateur.

L'utilisateur final ne doit pas avoir besoin d'installer un SDK .NET si la publication autonome fonctionne correctement.

Ne nécessite pas de privilèges administrateur sans raison technique.

---

## 41. Documentation

Fournis les fichiers suivants :

- AGENTS.md
- README.md
- PLAN.md
- TASKS.md
- ARCHITECTURE.md
- DATA_SOURCES.md
- DATABASE.md
- OCR_GUIDE.md
- OVERLAY_GUIDE.md
- USER_GUIDE.md
- SECURITY.md
- TEST_REPORT.md
- KNOWN_LIMITATIONS.md
- CHANGELOG.md
- THIRD_PARTY_LICENSES.md

Le README doit expliquer :

- Installation.
- Premier lancement.
- Synchronisation.
- Configuration.
- Utilisation du FishDex.
- Utilisation du marché.
- Utilisation de l'optimiseur.
- Gestion des captures.
- Calibration OCR.
- Overlay.
- Sauvegarde.
- Restauration.
- Dépannage.
- Compilation.

Ajoute les liens officiels et les limitations de chaque source.

Documente les autorisations nécessaires pour utiliser les fonctionnalités concernées.

---

## 42. Ordre de développement

### Phase 1 — Fondations

- Analyse.
- Architecture.
- Règlement.
- Projet .NET.
- Base SQLite.
- Tests initiaux.

### Phase 2 — Données

- Fournisseurs.
- Collecte autorisée.
- Import.
- Cache.
- FishDex.
- Zones.
- Appâts.
- Équipements.

### Phase 3 — Marché

- Prix.
- Historique.
- Graphiques.
- Statistiques.
- Recommandations de vente.

### Phase 4 — Optimisation

- Moteur de disponibilité.
- Conditions de capture.
- Coûts.
- Rentabilité.
- Comparateur de stratégies.

### Phase 5 — Profil personnel

- Inventaire.
- Sessions.
- Captures.
- Progression.
- Collections.
- Missions.

### Phase 6 — Interface

- Design complet.
- Navigation.
- Tableau de bord.
- Modes compacts.
- Paramètres.

### Phase 7 — Reconnaissance visuelle

- Calibration.
- OCR sur images de test autorisées.
- Correspondance des poissons.
- Validation.
- Déduplication.
- Intégration conditionnelle.

### Phase 8 — Overlay

- Fenêtre indépendante.
- Transparence.
- Raccourcis.
- Click-through.
- Gestion multi-écran.
- Conformité.

### Phase 9 — Fonctions avancées

- Alertes.
- Calendrier.
- Simulateur.
- Assistant de questions.
- Analyse personnelle.

### Phase 10 — Livraison

- Tests.
- Corrections.
- Optimisations.
- Documentation.
- Compilation.
- Publication.
- Vérification des livrables.

Priorise une version fonctionnelle de bout en bout avant d'ajouter toutes les fonctionnalités secondaires.

---

## 43. Exigences de qualité non négociables

Ne livre pas :

- Des boutons sans action.
- Des données fictives en production.
- Des recommandations sans justification.
- Un historique inventé.
- Des probabilités arbitraires.
- Un OCR présenté comme fiable sans tests.
- Des fonctionnalités essentielles uniquement présentes sous forme de TODO.
- Des secrets dans le code.
- Des dépendances inutilisées.
- Des exceptions silencieusement ignorées.
- Une interface bloquée par des appels réseau.
- Une application incapable de conserver ses données.
- Un fichier EXE factice.
- Un faux rapport de tests.

Chaque fonctionnalité doit être classée comme :

- Implémentée et testée.
- Implémentée mais validation manuelle nécessaire.
- Partiellement implémentée.
- Non implémentée.
- Bloquée par une restriction technique.
- Bloquée par une restriction de conformité.

---

## 44. Rapport final

Lorsque le développement est terminé, fournis un rapport contenant :

1. Résumé de l'application.
2. Architecture réellement implémentée.
3. Fonctionnalités opérationnelles.
4. Fonctionnalités non opérationnelles.
5. Sources effectivement utilisées.
6. Nombre de poissons importés.
7. Nombre de zones importées.
8. Nombre d'appâts importés.
9. Nombre de prix importés.
10. Couverture historique réelle.
11. Résultats des tests.
12. Performances mesurées.
13. Résultats des tests OCR.
14. État de conformité.
15. Limitations connues.
16. Instructions de lancement.
17. Chemin exact de l'exécutable.
18. Chemin exact de l'archive portable.
19. Instructions de reconstruction.

Si l'environnement de développement ne permet pas de compiler ou d'exécuter WPF sous Windows, indique précisément ce qui a été fait et ce qui reste à vérifier.

Ne prétends jamais qu'un fichier existe sans l'avoir vérifié.

Ne prétends jamais avoir validé l'overlay sur le véritable client sans l'avoir réellement testé.

## Instruction finale

Commence immédiatement par analyser l'environnement de travail, vérifier les sources officielles et créer les fondations du projet.

Développe réellement l'application.

Poursuis les étapes de manière méthodique.

Corrige les erreurs rencontrées.

Préserve les données.

Ne t'arrête pas à une simple proposition d'architecture.

Mon objectif final est de disposer d'une application Windows personnelle, ergonomique, performante et intelligente, centralisant un maximum d'informations fiables sur FISHAO.net et m'aidant à progresser efficacement, sans automatiser le gameplay.

Le livrable attendu est un véritable fichier FishaoCompanion.exe utilisable sur mon ordinateur Windows, accompagné de tous les éléments nécessaires à son fonctionnement.

## Évolution explicitement demandée le 03/12/2026
Exception à l’interdiction initiale de jouer au mini-jeu : Auto-QTE optionnel, désactivé par défaut, limité aux directions pendant un QTE visuellement reconnu au premier plan. Aucun lancer ou enchaînement automatique, vente ou équipement. Mécanique à vérifier avant implémentation, arrêts et relâchement systématiques, commande d’arrêt rapide ; tests avec émetteur simulé avant tout essai réel autorisé. Voir CAPTURE_QTE.md. Le cahier initial est conservé comme historique.
