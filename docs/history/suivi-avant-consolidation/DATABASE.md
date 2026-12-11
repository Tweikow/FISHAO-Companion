> ARCHIVE HISTORIQUE — ne pas utiliser comme instructions actives. État antérieur à la consolidation du 10/12/2026.

# Base locale


**État 1.0.71 :** détection et déclaration des ventes supprimées. Les prix et conseils restent informatifs ; synchroniser le stock après une vente dans le jeu. Les anciennes transactions sont conservées. Les instructions et rapports antérieurs relatifs à la surveillance des ventes sont uniquement historiques. Voir [Journal du stock](docs/STOCK_HISTORY.md).

## Ventes manuelles observées — 03/12/2026

[Parcours et protection](docs/STOCK_HISTORY.md). Store.ManualSales partage WriteSale avec les ventes existantes et écrit stock/Sales/marqueur Settings atomiquement après BackupDatabase. Stock insuffisant : aucun retrait. Sale ajoute les champs JSON compatibles RevenueKnown=true et ObservationId=null ; aucun changement de schéma relationnel. Prix illisible : revenu non établi (RevenueKnown=false), exclu des totaux connus. john-last-sale et john-last-sale-snapshot permettent une correction intégrée ; marqueurs john-sale-* conservés après correction, restauration du même stock seulement si aucune synchronisation ne l’a remplacé.

Retrait d'inventaire : `RemoveInventory` passe Held à false en transaction pour tout le lot, sans effacer Catches/Attempts ni créer de Sales. La liste d'identifiants `inventory-last-removal` est écrite dans la même transaction. `UndoInventoryRemoval` restaure uniquement ce lot, vérifie qu'aucune vente n'existe et retire la clé d'annulation. Les identifiants invalides provoquent un rollback complet. Aucun changement de schéma requis.

Mise à jour automatique : `Catch.Origin` distingue `Manual` et `Ocr`. `Attempt.CostKnown` et `EnergyKnown` empêchent de considérer les champs non observés comme des coûts/énergies nuls vérifiés. Les nouveaux champs JSON ont des valeurs par défaut compatibles avec les anciens enregistrements. La clé `ocr-last-panel` et la capture sont écrites dans une seule transaction. Les groupes `auto-AAAA-MM-JJ` sont internes ; aucune session ne doit être démarrée manuellement. Révision de seed 2 fusionnée avec sauvegarde préventive, sans suppression des données existantes.

Emplacement : `%LOCALAPPDATA%/FishaoCompanion/companion.db`. Mode de développement isolé : `--data-dir chemin`.

Migration v1, table `DatabaseMigrations`. Tables : Fish, Areas, Gear, Prices, PriceCorrections, Sessions, Catches, Attempts, Sales, Settings, Alerts, Notifications, SyncLogs. Colonnes principales relationnelles, données secondaires dans JSON typé.

Contraintes : identifiants uniques, références espèces/sessions/captures, prix entiers positifs ou nuls, variante Normal/Shiny pour le marché, clé journalière `(FishId, Variant, Day)`, une sortie par capture. Index sur journées, espèces capturées et sessions. Foreign keys et busy_timeout activés à chaque connexion ; connexions courtes sans pooling.

Chaque import est validé avant transaction. Les corrections de prix conservent ancien et nouveau JSON. Une observation plus ancienne ne remplace pas une observation plus récente pour la même clé. Les variations publiées sont stockées séparément et ne servent pas à inventer un historique.

Horodatages techniques UTC. `Day` est la journée d'observation UTC pour la collecte publique actuelle ; `DateBasis` indique que la date économique serveur n'a pas été vérifiée. Aucune observation estimée n'est ajoutée.

Captures : registre déclaré, une ligne par poisson, lien explicite avec une tentative ; échecs séparés ; sorties transactionnelles et revenus déclarés séparés des valeurs à la capture.

Sauvegarde via API SQLite BackupDatabase. Restauration : intégrité, version et présence des tables vérifiées, sauvegarde préventive puis remplacement. La fusion d'exports personnels JSON et l'édition historique détaillée des captures restent à développer.

## Stock importé depuis l’inventaire visible
Pas de changement de schéma SQLite. `InventorySnapshot` contient Id, ObservedUtc et toutes les pages/quantités/variantes. Application transactionnelle : ancien stock Held=false, nouvelles lignes Catches Origin=InventorySnapshot et Session fermée dédiée, sans Attempt, XP, taille, prix à la capture ni vente inventée. Settings inventory-snapshot et inventory-snapshot-id conservent la provenance ; inventory-last-removal est invalidé. Sauvegarde SQLite préalable. Une lecture plus ancienne ou une nouvelle prise postérieure à la lecture empêche le remplacement. Workspace.Catches exclut ces lignes ; Workspace.Inventory lit tous les Held.

Fish.RarityMultiplier facultatif dans le JSON du poisson, issu uniquement d’une mention explicite de la liste publique. Pas de nouvelle table, pas de probabilité de capture fabriquée. Les historiques existants restent Prices, clés poisson/variante/date ; min/max et courbes dérivés à la lecture.

Ventes wiki 1.0.14 : le JSON Sale peut contenir PriceSource et PriceObservedUtc facultatifs. Pas de nouvelle colonne SQL ni migration ; les ventes anciennes ont ces champs à null. Les ventes calculées sont écrites atomiquement et enregistrent séparément le prix de chaque poisson, avec contrôles de stock et du relevé de prix confirmé.
