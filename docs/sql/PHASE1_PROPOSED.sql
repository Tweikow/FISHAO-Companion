-- DESIGN ONLY. Not wired to Store.Migrate; never execute on a personal profile.
-- Execute after backing up and verifying schema v1, in one exclusive migration transaction.
-- Existing Fish/Areas/Gear/Prices/PriceCorrections/Sessions/Catches/Attempts/Sales/
-- Settings/Alerts/Notifications/SyncLogs/DatabaseMigrations are retained unchanged.
CREATE TABLE EvidenceSources(
 Id TEXT PRIMARY KEY NOT NULL,
 Kind TEXT NOT NULL CHECK(Kind IN ('Visual','Manual','Sync','Import','System')),
 RecordedUtc TEXT NOT NULL,
 Reference TEXT NOT NULL,
 PayloadJson TEXT NOT NULL CHECK(json_valid(PayloadJson)),
 UNIQUE(Kind,Reference)
);
-- One-to-one extension of the existing Sessions, not a second session identity.
CREATE TABLE SessionDetails(
 SessionId TEXT PRIMARY KEY NOT NULL REFERENCES Sessions(Id),
 Kind TEXT NOT NULL CHECK(Kind IN ('Observed','Manual','LegacyDaily','InventoryImport')),
 StartUtc TEXT NOT NULL,
 EndUtc TEXT,
 ActiveSeconds REAL CHECK(ActiveSeconds IS NULL OR ActiveSeconds>=0),
 DurationQuality TEXT NOT NULL CHECK(DurationQuality IN ('Unknown','Estimated','Observed','Declared')),
 EvidenceId TEXT REFERENCES EvidenceSources(Id),
 CHECK(EndUtc IS NULL OR EndUtc>=StartUtc),
 CHECK(DurationQuality<>'Unknown' OR ActiveSeconds IS NULL)
);
CREATE INDEX IX_SessionDetails_Time ON SessionDetails(StartUtc,EndUtc);
CREATE TABLE BackupArtifacts(
 Id TEXT PRIMARY KEY NOT NULL,
 RelativeFile TEXT NOT NULL UNIQUE,
 ProfileKey TEXT NOT NULL,
 CreatedUtc TEXT NOT NULL,
 Reason TEXT NOT NULL,
 AppVersion TEXT NOT NULL,
 SchemaVersion INTEGER NOT NULL CHECK(SchemaVersion>=1),
 Bytes INTEGER NOT NULL CHECK(Bytes>=0),
 Sha256 TEXT NOT NULL CHECK(length(Sha256)=64),
 Integrity TEXT NOT NULL CHECK(Integrity IN ('Unverified','Valid','Invalid')),
 VerifiedUtc TEXT,
 Protected INTEGER NOT NULL DEFAULT 1 CHECK(Protected IN (0,1)),
 IncludesJson TEXT NOT NULL CHECK(json_valid(IncludesJson)),
 CHECK(Integrity<>'Valid' OR VerifiedUtc IS NOT NULL)
);
CREATE INDEX IX_BackupArtifacts_ProfileTime ON BackupArtifacts(ProfileKey,CreatedUtc);
CREATE TABLE BackupRetentionPolicy(
 ProfileKey TEXT PRIMARY KEY NOT NULL,
 Enabled INTEGER NOT NULL DEFAULT 0 CHECK(Enabled IN (0,1)),
 KeepCount INTEGER NOT NULL DEFAULT 14 CHECK(KeepCount BETWEEN 1 AND 365),
 MinAgeDays INTEGER NOT NULL DEFAULT 30 CHECK(MinAgeDays>=1),
 DiskWarningBytes INTEGER NOT NULL DEFAULT 1073741824 CHECK(DiskWarningBytes>0),
 ConsentUtc TEXT,
 RuleVersion INTEGER NOT NULL DEFAULT 1 CHECK(RuleVersion>=1),
 CHECK(Enabled=0 OR ConsentUtc IS NOT NULL)
);
CREATE TABLE BusinessEvents(
 Id TEXT PRIMARY KEY NOT NULL,
 IdempotencyKey TEXT NOT NULL UNIQUE,
 Kind TEXT NOT NULL CHECK(Kind IN ('Catch','Sale','Sync','Removal','Compensation','Expense','Income','OpeningBalance')),
 EffectiveUtc TEXT NOT NULL,
 RecordedUtc TEXT NOT NULL,
 EvidenceId TEXT NOT NULL REFERENCES EvidenceSources(Id),
 SessionId TEXT REFERENCES Sessions(Id),
 LegacyCatchId TEXT REFERENCES Catches(Id),
 LegacySaleId TEXT REFERENCES Sales(Id),
 SaleObservationId TEXT,
 CHECK(Kind NOT IN ('Sync','OpeningBalance','Removal','Compensation') OR (LegacyCatchId IS NULL AND LegacySaleId IS NULL)),
 CHECK(SaleObservationId IS NULL OR Kind='Sale')
);
CREATE INDEX IX_BusinessEvents_Time ON BusinessEvents(EffectiveUtc,Id);
CREATE INDEX IX_BusinessEvents_Session ON BusinessEvents(SessionId,EffectiveUtc);
CREATE TRIGGER BusinessEventsImmutableUpdate BEFORE UPDATE ON BusinessEvents BEGIN
 SELECT RAISE(ABORT,'Append a new event');
END;
CREATE TRIGGER BusinessEventsImmutableDelete BEFORE DELETE ON BusinessEvents BEGIN
 SELECT RAISE(ABORT,'Append a new event');
END;
CREATE UNIQUE INDEX UX_BusinessEvents_Catch ON BusinessEvents(LegacyCatchId) WHERE Kind='Catch';
CREATE UNIQUE INDEX UX_BusinessEvents_Sale ON BusinessEvents(LegacySaleId) WHERE Kind='Sale';
CREATE UNIQUE INDEX UX_BusinessEvents_Observation ON BusinessEvents(SaleObservationId) WHERE SaleObservationId IS NOT NULL;
CREATE TABLE InventoryRevision(
 Id INTEGER PRIMARY KEY CHECK(Id=1),
 Revision INTEGER NOT NULL CHECK(Revision>=0),
 Epoch TEXT NOT NULL DEFAULT (lower(hex(randomblob(16)))) CHECK(length(Epoch)>0)
);
INSERT INTO InventoryRevision(Id,Revision) VALUES(1,0);
CREATE TABLE SyncOperations(
 Id TEXT PRIMARY KEY NOT NULL,
 EventId TEXT UNIQUE REFERENCES BusinessEvents(Id),
 ObservedUtc TEXT NOT NULL,
 Coverage TEXT NOT NULL CHECK(Coverage IN ('Complete','Partial')),
 ExpectedPages INTEGER NOT NULL CHECK(ExpectedPages BETWEEN 1 AND 100),
 Status TEXT NOT NULL CHECK(Status IN ('Draft','Validated','Applied','Compensated','Rejected')),
 BasisRevision INTEGER NOT NULL CHECK(BasisRevision>=0),
 BasisEpoch TEXT NOT NULL CHECK(length(BasisEpoch)>0),
 BackupId TEXT REFERENCES BackupArtifacts(Id),
 CHECK(Status NOT IN ('Applied','Compensated') OR (EventId IS NOT NULL AND BackupId IS NOT NULL))
);
CREATE INDEX IX_SyncOperations_Time ON SyncOperations(ObservedUtc,Id);
CREATE TRIGGER SyncStartsAsDraft BEFORE INSERT ON SyncOperations
WHEN NEW.Status NOT IN ('Draft','Rejected') BEGIN
 SELECT RAISE(ABORT,'Synchronization must start as a draft');
END;
CREATE TRIGGER SyncStateTransition BEFORE UPDATE OF Status ON SyncOperations
WHEN OLD.Status<>NEW.Status BEGIN
 SELECT CASE WHEN NOT ((OLD.Status='Draft' AND NEW.Status IN ('Validated','Rejected'))
 OR (OLD.Status='Validated' AND NEW.Status IN ('Applied','Rejected'))
 OR (OLD.Status='Applied' AND NEW.Status='Compensated'))
 THEN RAISE(ABORT,'Invalid synchronization transition') END;
END;
CREATE TABLE SyncPages(
 OperationId TEXT NOT NULL REFERENCES SyncOperations(Id),
 PageNo INTEGER NOT NULL CHECK(PageNo BETWEEN 1 AND 100),
 ObservedUtc TEXT NOT NULL,
 Verified INTEGER NOT NULL CHECK(Verified IN (0,1)),
 EvidenceId TEXT NOT NULL REFERENCES EvidenceSources(Id),
 PRIMARY KEY(OperationId,PageNo)
);
CREATE TABLE SyncObservations(
 OperationId TEXT NOT NULL,
 PageNo INTEGER NOT NULL,
 FishId TEXT NOT NULL REFERENCES Fish(Id),
 Variant TEXT NOT NULL CHECK(Variant IN ('Normal','Shiny')),
 Quantity INTEGER NOT NULL CHECK(Quantity BETWEEN 0 AND 100000),
 PRIMARY KEY(OperationId,FishId,Variant),
 FOREIGN KEY(OperationId,PageNo) REFERENCES SyncPages(OperationId,PageNo)
);
CREATE TABLE StockMovements(
 Id TEXT PRIMARY KEY NOT NULL,
 EventId TEXT NOT NULL REFERENCES BusinessEvents(Id),
 FishId TEXT NOT NULL REFERENCES Fish(Id),
 Variant TEXT NOT NULL CHECK(Variant IN ('Normal','Shiny')),
 Delta INTEGER NOT NULL CHECK(Delta<>0 AND Delta BETWEEN -100000 AND 100000),
 CompensatesId TEXT UNIQUE REFERENCES StockMovements(Id),
 UNIQUE(EventId,FishId,Variant)
);
CREATE INDEX IX_StockMovements_Fish ON StockMovements(FishId,Variant,EventId);
CREATE TRIGGER StockEventGuard BEFORE INSERT ON StockMovements BEGIN
 SELECT CASE WHEN NOT EXISTS(SELECT 1 FROM BusinessEvents e WHERE e.Id=NEW.EventId AND
 ((e.Kind IN ('Catch','OpeningBalance') AND NEW.Delta>0 AND NEW.CompensatesId IS NULL)
 OR (e.Kind IN ('Sale','Removal') AND NEW.Delta<0 AND NEW.CompensatesId IS NULL)
 OR (e.Kind='Sync' AND NEW.CompensatesId IS NULL)
 OR (e.Kind='Compensation' AND NEW.CompensatesId IS NOT NULL)))
 THEN RAISE(ABORT,'Stock movement disagrees with event') END;
END;
CREATE TRIGGER StockCompensationGuard BEFORE INSERT ON StockMovements
WHEN NEW.CompensatesId IS NOT NULL BEGIN
 SELECT CASE WHEN NOT EXISTS(
  SELECT 1 FROM StockMovements old JOIN BusinessEvents e ON e.Id=NEW.EventId
  WHERE old.Id=NEW.CompensatesId AND old.FishId=NEW.FishId AND old.Variant=NEW.Variant
  AND NEW.Delta=-old.Delta AND e.Kind='Compensation'
 ) THEN RAISE(ABORT,'Invalid compensation') END;
END;
CREATE TRIGGER StockMovementsImmutableUpdate BEFORE UPDATE ON StockMovements BEGIN
 SELECT RAISE(ABORT,'Append a compensation');
END;
CREATE TRIGGER StockMovementsImmutableDelete BEFORE DELETE ON StockMovements BEGIN
 SELECT RAISE(ABORT,'Append a compensation');
END;
CREATE TABLE FinancialTransactions(
 Id TEXT PRIMARY KEY NOT NULL,
 EventId TEXT NOT NULL REFERENCES BusinessEvents(Id),
 LineKey TEXT NOT NULL,
 Currency TEXT NOT NULL CHECK(Currency IN ('FB','FC')),
 Direction TEXT NOT NULL CHECK(Direction IN ('In','Out')),
 Category TEXT NOT NULL CHECK(Category IN ('Sale','Reward','Bait','Rod','Energy','Access','Other','Compensation')),
 Amount INTEGER CHECK(Amount IS NULL OR Amount>=0),
 AmountQuality TEXT NOT NULL CHECK(AmountQuality IN ('Known','Unknown')),
 ReversesId TEXT UNIQUE REFERENCES FinancialTransactions(Id),
 UNIQUE(EventId,LineKey),
 CHECK((AmountQuality='Unknown' AND Amount IS NULL) OR (AmountQuality='Known' AND Amount IS NOT NULL))
);
CREATE INDEX IX_FinancialTransactions_Event ON FinancialTransactions(EventId,Currency);
CREATE TABLE FinancialAllocations(
 TransactionId TEXT NOT NULL REFERENCES FinancialTransactions(Id),
 SessionId TEXT NOT NULL REFERENCES Sessions(Id),
 Amount INTEGER NOT NULL CHECK(Amount>=0),
 PRIMARY KEY(TransactionId,SessionId)
);
CREATE TRIGGER AllocationInsertGuard BEFORE INSERT ON FinancialAllocations BEGIN
 SELECT CASE WHEN NOT EXISTS(SELECT 1 FROM FinancialTransactions f WHERE f.Id=NEW.TransactionId
 AND f.AmountQuality='Known' AND NEW.Amount+COALESCE((SELECT SUM(a.Amount) FROM FinancialAllocations a WHERE a.TransactionId=f.Id),0)<=f.Amount)
 THEN RAISE(ABORT,'Allocation exceeds known amount') END;
END;
CREATE TRIGGER AllocationUpdateGuard BEFORE UPDATE ON FinancialAllocations BEGIN
 SELECT CASE WHEN NOT EXISTS(SELECT 1 FROM FinancialTransactions f WHERE f.Id=NEW.TransactionId
 AND f.AmountQuality='Known' AND NEW.Amount+COALESCE((SELECT SUM(a.Amount) FROM FinancialAllocations a WHERE a.TransactionId=f.Id AND NOT(a.TransactionId=OLD.TransactionId AND a.SessionId=OLD.SessionId)),0)<=f.Amount)
 THEN RAISE(ABORT,'Allocation exceeds known amount') END;
END;
CREATE TRIGGER FinanceNoSyncIncome BEFORE INSERT ON FinancialTransactions BEGIN
 SELECT CASE WHEN (SELECT Kind FROM BusinessEvents WHERE Id=NEW.EventId) IN ('Sync','OpeningBalance','Removal','Catch')
 THEN RAISE(ABORT,'Stock or valuation is not cash flow') END;
 SELECT CASE WHEN NEW.ReversesId IS NOT NULL AND NOT EXISTS(
  SELECT 1 FROM FinancialTransactions old JOIN BusinessEvents e ON e.Id=NEW.EventId
  WHERE old.Id=NEW.ReversesId AND e.Kind='Compensation' AND old.Currency=NEW.Currency
  AND old.Direction<>NEW.Direction AND old.Amount IS NEW.Amount AND old.AmountQuality=NEW.AmountQuality
 ) THEN RAISE(ABORT,'Invalid financial compensation') END;
END;
CREATE TRIGGER FinancialImmutableUpdate BEFORE UPDATE ON FinancialTransactions BEGIN
 SELECT RAISE(ABORT,'Append a financial compensation');
END;
CREATE TRIGGER FinancialImmutableDelete BEFORE DELETE ON FinancialTransactions BEGIN
 SELECT RAISE(ABORT,'Append a financial compensation');
END;
CREATE TRIGGER CompleteSyncGuard BEFORE UPDATE OF Status ON SyncOperations
WHEN NEW.Status='Applied' BEGIN
 SELECT CASE WHEN NOT EXISTS(SELECT 1 FROM BusinessEvents WHERE Id=NEW.EventId AND Kind='Sync')
 THEN RAISE(ABORT,'Synchronization event required') END;
 SELECT CASE WHEN (SELECT Integrity FROM BackupArtifacts WHERE Id=NEW.BackupId) IS NOT 'Valid'
 THEN RAISE(ABORT,'Verified backup required') END;
 SELECT CASE WHEN NEW.Coverage='Complete' AND (
  (SELECT COUNT(*) FROM SyncPages WHERE OperationId=NEW.Id AND Verified=1)<>NEW.ExpectedPages
  OR EXISTS(SELECT 1 FROM SyncPages WHERE OperationId=NEW.Id AND (Verified<>1 OR PageNo>NEW.ExpectedPages))
 ) THEN RAISE(ABORT,'Incomplete page coverage') END;
 SELECT CASE WHEN NEW.BasisRevision<>(SELECT Revision FROM InventoryRevision WHERE Id=1)
 OR NEW.BasisEpoch<>(SELECT Epoch FROM InventoryRevision WHERE Id=1)
 THEN RAISE(ABORT,'Stale inventory revision') END;
END;
-- Application invariants still required: effective UTC normalization, state machine,
-- no absence inferred from partial coverage, atomic Catches.Held/projection changes,
-- monotonic inventory revision for EVERY writer, allocation totals <= known amount,
-- no duplicated legacy+new financial aggregates, schema compatibility gate BEFORE writes.
-- No historical transactions/backfill and no version marker are inserted by this proposal.
