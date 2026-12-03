using System.Text.Json;
using System.Text.Json.Serialization;
using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;

public sealed class Store
{
    public static readonly JsonSerializerOptions Json = new() { WriteIndented = true, PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } };
    public string Root { get; }
    public string DatabasePath => Path.Combine(Root, "companion.db");
    public Store(string root) { Root = root; Directory.CreateDirectory(root); Migrate(); }
    private SqliteConnection Open() { var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = DatabasePath, ForeignKeys = true, Pooling = false }.ToString()); c.Open(); using var cmd = c.CreateCommand(); cmd.CommandText = "PRAGMA busy_timeout=5000;"; cmd.ExecuteNonQuery(); return c; }
    private void Migrate()
    {
        using var c = Open(); using var tx = c.BeginTransaction(); using var cmd = c.CreateCommand(); cmd.Transaction = tx;
        cmd.CommandText = """
        CREATE TABLE IF NOT EXISTS DatabaseMigrations(Version INTEGER PRIMARY KEY, AppliedUtc TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Fish(Id TEXT PRIMARY KEY, Name TEXT NOT NULL, Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Areas(Id TEXT PRIMARY KEY, Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Gear(Id TEXT PRIMARY KEY, Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Prices(FishId TEXT NOT NULL REFERENCES Fish(Id), Variant TEXT NOT NULL CHECK(Variant IN ('Normal','Shiny')), Day TEXT NOT NULL, Value INTEGER NOT NULL CHECK(Value>=0), Json TEXT NOT NULL, PRIMARY KEY(FishId,Variant,Day));
        CREATE TABLE IF NOT EXISTS PriceCorrections(Id INTEGER PRIMARY KEY, FishId TEXT NOT NULL, Day TEXT NOT NULL, OldJson TEXT NOT NULL, NewJson TEXT NOT NULL, Utc TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Sessions(Id TEXT PRIMARY KEY, Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Catches(Id TEXT PRIMARY KEY, SessionId TEXT NOT NULL REFERENCES Sessions(Id), FishId TEXT NOT NULL REFERENCES Fish(Id), Held INTEGER NOT NULL, Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Attempts(Id TEXT PRIMARY KEY, SessionId TEXT NOT NULL REFERENCES Sessions(Id), CatchId TEXT UNIQUE REFERENCES Catches(Id), Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Sales(Id TEXT PRIMARY KEY, CatchId TEXT NOT NULL UNIQUE REFERENCES Catches(Id), Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Settings(Key TEXT PRIMARY KEY, Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Alerts(Id TEXT PRIMARY KEY, Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS Notifications(Id TEXT PRIMARY KEY, Json TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS SyncLogs(Id INTEGER PRIMARY KEY, Utc TEXT NOT NULL, Status TEXT NOT NULL, Message TEXT NOT NULL);
        CREATE INDEX IF NOT EXISTS IX_Prices_Day ON Prices(Day);
        CREATE INDEX IF NOT EXISTS IX_Catches_Session ON Catches(SessionId);
        CREATE INDEX IF NOT EXISTS IX_Catches_Fish ON Catches(FishId);
        INSERT OR IGNORE INTO DatabaseMigrations VALUES(1,strftime('%Y-%m-%dT%H:%M:%fZ','now'));
        """;
        cmd.ExecuteNonQuery(); tx.Commit();
    }
    private static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Json);
    public T[] Read<T>(string table)
    {
        if (!new[] { "Fish", "Areas", "Gear", "Prices", "Sessions", "Catches", "Attempts", "Sales", "Alerts", "Notifications" }.Contains(table)) throw new ArgumentException("Table invalide.");
        using var c = Open(); using var cmd = c.CreateCommand(); cmd.CommandText = $"SELECT Json FROM {table}"; using var reader = cmd.ExecuteReader(); var result = new List<T>();
        while (reader.Read()) result.Add(JsonSerializer.Deserialize<T>(reader.GetString(0), Json) ?? throw new InvalidDataException("Donnée locale illisible.")); return result.ToArray();
    }
    public bool CatchExists(string id){using var c=Open();using var cmd=c.CreateCommand();cmd.CommandText="SELECT 1 FROM Catches WHERE Id=$id LIMIT 1";cmd.Parameters.AddWithValue("$id",id);return cmd.ExecuteScalar()!=null;}
    private static void Execute(SqliteConnection c, SqliteTransaction? tx, string sql, params (string, object?)[] values)
    {
        using var cmd = c.CreateCommand(); cmd.Transaction = tx; cmd.CommandText = sql; foreach (var (name, value) in values) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value); cmd.ExecuteNonQuery();
    }
    public void Import(DataBundle bundle)
    {
        Validate(bundle);
        using var c = Open(); using var tx = c.BeginTransaction();
        foreach (var f in bundle.Fish) Execute(c, tx, "INSERT INTO Fish VALUES($id,$name,$json) ON CONFLICT(Id) DO UPDATE SET Name=excluded.Name, Json=excluded.Json", ("$id", f.Id), ("$name", f.Name), ("$json", Serialize(f)));
        foreach (var a in bundle.Areas) Execute(c, tx, "INSERT INTO Areas VALUES($id,$json) ON CONFLICT(Id) DO UPDATE SET Json=excluded.Json", ("$id", a.Id), ("$json", Serialize(a)));
        foreach (var g in bundle.Gear) Execute(c, tx, "INSERT INTO Gear VALUES($id,$json) ON CONFLICT(Id) DO UPDATE SET Json=excluded.Json", ("$id", g.Id), ("$json", Serialize(g)));
        foreach (var p in bundle.Prices) {
            using var old = c.CreateCommand(); old.Transaction = tx; old.CommandText = "SELECT Json FROM Prices WHERE FishId=$f AND Variant=$v AND Day=$d";
            old.Parameters.AddWithValue("$f",p.FishId); old.Parameters.AddWithValue("$v",p.Variant.ToString()); old.Parameters.AddWithValue("$d",p.Day.ToString("yyyy-MM-dd"));
            var previous = old.ExecuteScalar() as string;
            if (previous != null) {
                var previousPrice = JsonSerializer.Deserialize<Price>(previous,Json)!;
                if (p.ObservedUtc < previousPrice.ObservedUtc) continue; // old imports cannot overwrite a newer correction
                if (previousPrice.Value != p.Value) Execute(c,tx,"INSERT INTO PriceCorrections(FishId,Day,OldJson,NewJson,Utc) VALUES($f,$d,$o,$n,$u)",("$f",p.FishId),("$d",p.Day.ToString("yyyy-MM-dd")),("$o",previous),("$n",Serialize(p)),("$u",DateTimeOffset.UtcNow.ToString("O")));
            }
            Execute(c, tx, "INSERT INTO Prices VALUES($f,$v,$d,$val,$json) ON CONFLICT(FishId,Variant,Day) DO UPDATE SET Value=excluded.Value,Json=excluded.Json", ("$f", p.FishId), ("$v", p.Variant.ToString()), ("$d", p.Day.ToString("yyyy-MM-dd")), ("$val", p.Value), ("$json", Serialize(p)));
        }
        tx.Commit();
    }
    public void Validate(DataBundle b)
    {
        if (b.Version != 1 || b.Fish is null || b.Areas is null || b.Gear is null || b.Prices is null) throw new InvalidDataException("Format d'import non pris en charge.");
        if (b.Fish.Length > 10000 || b.Prices.Length > 2000000) throw new InvalidDataException("Import trop volumineux.");
        var ids = Read<Fish>("Fish").Select(f => f.Id).Concat(b.Fish.Select(f => f.Id)).ToHashSet();
        static bool Source(string source) => Uri.TryCreate(source,UriKind.Absolute,out var u) && u.Scheme == "https" && u.Host == "www.fishao.net" && u.AbsolutePath.StartsWith("/wiki",StringComparison.Ordinal);
        if (b.Fish.Any(f => string.IsNullOrWhiteSpace(f.Id) || string.IsNullOrWhiteSpace(f.Name) || f.Stars is < 1 or > 5 || f.Areas is null || f.Baits is null || f.MinCm < 0 || f.MaxCm < f.MinCm || f.RarityMultiplier is < 2 or > 10000 || !Source(f.Source))) throw new InvalidDataException("Poisson invalide ou source étrangère à FISHAO.net.");
        if (b.Areas.Any(a=>string.IsNullOrWhiteSpace(a.Id)||string.IsNullOrWhiteSpace(a.Name)||a.Level<0||!Source(a.Source)) || b.Gear.Any(g=>string.IsNullOrWhiteSpace(g.Id)||!Source(g.Source))) throw new InvalidDataException("Zone ou équipement invalide.");
        if (b.Fish.Select(f=>f.Id).Distinct().Count()!=b.Fish.Length || b.Areas.Select(a=>a.Id).Distinct().Count()!=b.Areas.Length || b.Gear.Select(g=>g.Id).Distinct().Count()!=b.Gear.Length) throw new InvalidDataException("Identifiants dupliqués dans l'import.");
        if (b.Prices.Any(p => p.Value < 0 || !ids.Contains(p.FishId) || p.Variant == Variant.Unknown || p.Day > DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)) || !Source(p.Source) || p.ObservedUtc > DateTimeOffset.UtcNow.AddDays(1))) throw new InvalidDataException("Prix invalide, futur ou espèce inconnue.");
        if (b.Prices.Select(p=>(p.FishId,p.Variant,p.Day)).Distinct().Count()!=b.Prices.Length) throw new InvalidDataException("Prix journaliers dupliqués dans l'import.");
    }
    public T Get<T>(string key, T fallback) { using var c = Open(); using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT Json FROM Settings WHERE Key=$k"; cmd.Parameters.AddWithValue("$k",key); return cmd.ExecuteScalar() is string text ? JsonSerializer.Deserialize<T>(text,Json)! : fallback; }
    public void Set<T>(string key, T value) { using var c = Open(); Execute(c,null,"INSERT INTO Settings VALUES($k,$j) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$k",key),("$j",Serialize(value))); }
    public void SaveSession(Session session) { using var c = Open(); Execute(c,null,"INSERT INTO Sessions VALUES($id,$j) ON CONFLICT(Id) DO UPDATE SET Json=excluded.Json",("$id",session.Id),("$j",Serialize(session))); }
    public void AddCatch(Catch item, Attempt attempt,string? recognizedSignature=null)
    {
        if (item.SizeCm <= 0 || item.Cost < 0 || item.Xp < 0 || attempt.CatchId != item.Id || !attempt.Success || attempt.SessionId != item.SessionId) throw new InvalidDataException("Capture invalide.");
        using var c = Open(); using var tx = c.BeginTransaction();
        Execute(c,tx,"INSERT INTO Catches VALUES($id,$s,$f,$h,$j)",("$id",item.Id),("$s",item.SessionId),("$f",item.FishId),("$h",item.Held?1:0),("$j",Serialize(item)));
        InsertAttempt(c,tx,attempt);
        if(recognizedSignature!=null)Execute(c,tx,"INSERT INTO Settings VALUES($k,$j) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$k","ocr-last-panel"),("$j",Serialize(recognizedSignature)));
        tx.Commit();
    }
    private static void InsertAttempt(SqliteConnection c,SqliteTransaction? tx,Attempt a) {
        if(a.Cost<0||a.Energy<0||a.Seconds<0||!double.IsFinite(a.Seconds)) throw new InvalidDataException("Tentative invalide.");
        Execute(c,tx,"INSERT INTO Attempts VALUES($id,$s,$catch,$j)",("$id",a.Id),("$s",a.SessionId),("$catch",a.CatchId),("$j",Serialize(a)));
    }
    public void AddFailure(Attempt a) { if(a.Success||a.CatchId!=null) throw new InvalidDataException("Un échec ne peut pas référencer une capture."); using var c = Open(); InsertAttempt(c,null,a); }
    public void DisposeCatch(string catchId,long revenue,string kind)=>DisposeInventory([catchId],revenue,kind);
    public void DisposeInventory(IEnumerable<string> catchIds,long revenue,string kind)
    {
        if(revenue<0)throw new InvalidDataException("Revenu négatif.");
        var ids=catchIds.Distinct().ToArray();if(ids.Length==0)throw new InvalidDataException("Aucun poisson sélectionné.");
        using var c=Open();using var tx=c.BeginTransaction();
        // Split the actual batch revenue exactly, including the integer remainder. Atomic on failure.
        for(int index=0;index<ids.Length;index++){
            using var cmd=c.CreateCommand();cmd.Transaction=tx;cmd.CommandText="SELECT Json FROM Catches WHERE Id=$id AND Held=1";cmd.Parameters.AddWithValue("$id",ids[index]);
            if(cmd.ExecuteScalar() is not string json)throw new InvalidOperationException("Poisson déjà sorti de l'inventaire.");
            var item=JsonSerializer.Deserialize<Catch>(json,Json)! with{Held=false};
            Execute(c,tx,"UPDATE Catches SET Held=0,Json=$j WHERE Id=$id",("$j",Serialize(item)),("$id",item.Id));
            var sale=new Sale(Guid.NewGuid().ToString(),item.Id,revenue/ids.Length+(index<revenue%ids.Length?1:0),DateTimeOffset.UtcNow,kind);
            Execute(c,tx,"INSERT INTO Sales VALUES($id,$c,$j)",("$id",sale.Id),("$c",sale.CatchId),("$j",Serialize(sale)));
        }
        tx.Commit();
    }
    public long DisposeInventoryAtPrices(IEnumerable<(string CatchId,Price Price)> quoted)
    {
        var rows=quoted.ToArray();
        if(rows.Length==0||rows.Select(r=>r.CatchId).Distinct().Count()!=rows.Length||rows.Any(r=>r.Price==null))throw new InvalidDataException("Sélection de vente invalide.");
        long total=rows.Sum(r=>r.Price.Value);
        using var c=Open();using var tx=c.BeginTransaction();var checkedPrices=new Dictionary<(string,Variant),Price>();
        foreach(var row in rows){
            using var cmd=c.CreateCommand();cmd.Transaction=tx;cmd.CommandText="SELECT Json FROM Catches WHERE Id=$id AND Held=1";cmd.Parameters.AddWithValue("$id",row.CatchId);
            if(cmd.ExecuteScalar() is not string json)throw new InvalidOperationException("L’inventaire a changé. Actualisez la sélection.");
            var item=JsonSerializer.Deserialize<Catch>(json,Json)!;
            if(row.Price.FishId!=item.FishId||row.Price.Variant!=item.Variant)throw new InvalidDataException("Le prix ne correspond pas au poisson sélectionné.");
            var key=(item.FishId,item.Variant);
            if(!checkedPrices.TryGetValue(key,out var current)){
                using var priceCommand=c.CreateCommand();priceCommand.Transaction=tx;priceCommand.CommandText="SELECT Json FROM Prices WHERE FishId=$f AND Variant=$v ORDER BY Day DESC LIMIT 1";
                priceCommand.Parameters.AddWithValue("$f",item.FishId);priceCommand.Parameters.AddWithValue("$v",item.Variant.ToString());
                current=priceCommand.ExecuteScalar() is string priceJson?JsonSerializer.Deserialize<Price>(priceJson,Json)!:throw new InvalidOperationException("Prix wiki indisponible. Actualisez les prix.");checkedPrices[key]=current;
            }
            if(current!=row.Price)throw new InvalidOperationException("Les prix ont changé. Vérifiez le nouveau total avant de confirmer.");
            Execute(c,tx,"UPDATE Catches SET Held=0,Json=$j WHERE Id=$id",("$j",Serialize(item with{Held=false})),("$id",item.Id));
            var sale=new Sale(Guid.NewGuid().ToString(),item.Id,row.Price.Value,DateTimeOffset.UtcNow,"Vente déclarée au prix wiki",row.Price.Source,row.Price.ObservedUtc);
            Execute(c,tx,"INSERT INTO Sales VALUES($id,$c,$j)",("$id",sale.Id),("$c",sale.CatchId),("$j",Serialize(sale)));
        }
        tx.Commit();return total;
    }
    public int RemoveInventory(IEnumerable<string> catchIds)
    {
        var ids=catchIds.Distinct().ToArray();if(ids.Length==0)return 0;
        using var c=Open();using var tx=c.BeginTransaction();
        foreach(var id in ids){
            using var cmd=c.CreateCommand();cmd.Transaction=tx;cmd.CommandText="SELECT Json FROM Catches WHERE Id=$id AND Held=1";cmd.Parameters.AddWithValue("$id",id);
            if(cmd.ExecuteScalar() is not string json)throw new InvalidOperationException("L'inventaire a changé. Actualisez la liste avant de réessayer.");
            var item=JsonSerializer.Deserialize<Catch>(json,Json)! with{Held=false};
            Execute(c,tx,"UPDATE Catches SET Held=0,Json=$j WHERE Id=$id",("$j",Serialize(item)),("$id",id));
        }
        Execute(c,tx,"INSERT INTO Settings VALUES('inventory-last-removal',$j) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$j",Serialize(ids)));
        tx.Commit();return ids.Length;
    }
    public void ReplaceInventory(InventorySnapshot snapshot)
    {
        var rows=snapshot.Validate(Read<Fish>("Fish"));
        if(Get("inventory-snapshot-id","")==snapshot.Id)return;
        var previous=Get<InventorySnapshot?>("inventory-snapshot",null);
        if(previous!=null&&snapshot.ObservedUtc<previous.ObservedUtc)throw new InvalidOperationException("Une lecture plus récente de l’inventaire est déjà enregistrée.");
        Backup();
        using var c=Open();using var tx=c.BeginTransaction();
        // Preserve capture history, attempts and declared sales. Imported stock is not a catch event.
        var held=new List<Catch>();
        using(var cmd=c.CreateCommand()){cmd.Transaction=tx;cmd.CommandText="SELECT Json FROM Catches WHERE Held=1";using var reader=cmd.ExecuteReader();while(reader.Read())held.Add(JsonSerializer.Deserialize<Catch>(reader.GetString(0),Json)!);}
        if(held.Any(item=>item.Origin!=InventorySnapshot.Origin&&item.Utc>snapshot.ObservedUtc))throw new InvalidOperationException("Un nouveau poisson a été pêché depuis la lecture. Synchronisez à nouveau pour le conserver.");
        foreach(var item in held)Execute(c,tx,"UPDATE Catches SET Held=0,Json=$j WHERE Id=$id",("$j",Serialize(item with{Held=false})),("$id",item.Id));
        var session=new Session("inventory-"+snapshot.Id,snapshot.ObservedUtc,snapshot.ObservedUtc);
        Execute(c,tx,"INSERT INTO Sessions VALUES($id,$j)",("$id",session.Id),("$j",Serialize(session)));
        foreach(var row in rows)for(int i=0;i<row.Quantity;i++){
            var item=new Catch(Guid.NewGuid().ToString(),session.Id,row.FishId,row.Variant,null,"Non observée","Non observé",snapshot.ObservedUtc,null,0,null,Origin:InventorySnapshot.Origin);
            Execute(c,tx,"INSERT INTO Catches VALUES($id,$s,$f,1,$j)",("$id",item.Id),("$s",session.Id),("$f",item.FishId),("$j",Serialize(item)));
        }
        Execute(c,tx,"DELETE FROM Settings WHERE Key='inventory-last-removal'");
        foreach(var (key,json) in new[]{("inventory-snapshot-id",Serialize(snapshot.Id)),("inventory-snapshot",Serialize(snapshot))})Execute(c,tx,"INSERT INTO Settings VALUES($k,$j) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$k",key),("$j",json));
        tx.Commit();
    }
    public int UndoInventoryRemoval()
    {
        using var c=Open();using var tx=c.BeginTransaction();using var last=c.CreateCommand();last.Transaction=tx;last.CommandText="SELECT Json FROM Settings WHERE Key='inventory-last-removal'";
        if(last.ExecuteScalar() is not string data)return 0;
        var ids=JsonSerializer.Deserialize<string[]>(data,Json)!;
        foreach(var id in ids){
            using var cmd=c.CreateCommand();cmd.Transaction=tx;cmd.CommandText="SELECT Json FROM Catches WHERE Id=$id AND Held=0 AND NOT EXISTS(SELECT 1 FROM Sales WHERE CatchId=$id)";cmd.Parameters.AddWithValue("$id",id);
            if(cmd.ExecuteScalar() is not string json)throw new InvalidOperationException("Ce retrait ne peut plus être annulé car le registre a changé.");
            var item=JsonSerializer.Deserialize<Catch>(json,Json)! with{Held=true};Execute(c,tx,"UPDATE Catches SET Held=1,Json=$j WHERE Id=$id",("$j",Serialize(item)),("$id",id));
        }
        Execute(c,tx,"DELETE FROM Settings WHERE Key='inventory-last-removal'");tx.Commit();return ids.Length;
    }
    public DataBundle Export() => new(1,Read<Fish>("Fish"),Read<Area>("Areas"),Read<Gear>("Gear"),Read<Price>("Prices"));
    public PersonalData ExportPersonal() => new(Read<Catch>("Catches"),Read<Attempt>("Attempts"),Read<Session>("Sessions"),Read<Sale>("Sales"),Get("profile",new Profile()),Read<AlertRule>("Alerts"));
    public void SaveAlert(AlertRule alert) { if(alert.Threshold<0 || alert.Variant==Variant.Unknown)throw new InvalidDataException("Alerte invalide."); using var c=Open(); Execute(c,null,"INSERT INTO Alerts VALUES($id,$j)",("$id",alert.Id),("$j",Serialize(alert))); }
    public bool Notify(Notification n) { using var c=Open(); using var cmd=c.CreateCommand(); cmd.CommandText="INSERT OR IGNORE INTO Notifications VALUES($id,$j)";cmd.Parameters.AddWithValue("$id",n.Key);cmd.Parameters.AddWithValue("$j",Serialize(n));return cmd.ExecuteNonQuery()>0; }
    public void Log(string status,string message) { using var c=Open();Execute(c,null,"INSERT INTO SyncLogs(Utc,Status,Message) VALUES($u,$s,$m)",("$u",DateTimeOffset.UtcNow.ToString("O")),("$s",status),("$m",message)); }
    public string Backup(string? destination=null)
    {
        destination??=Path.Combine(Root,"backups",$"companion-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}.db");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(destination))!);
        if(Path.GetFullPath(destination).Equals(Path.GetFullPath(DatabasePath),StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Choisissez un autre fichier que la base active.");
        using var source=Open();using var target=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=destination,Pooling=false}.ToString());target.Open();source.BackupDatabase(target);return destination;
    }
    public void RetainBackups(int count=14) { foreach(var f in new DirectoryInfo(Path.Combine(Root,"backups")).GetFiles("companion-*.db").OrderByDescending(f=>f.LastWriteTimeUtc).Skip(Math.Clamp(count,1,365))) f.Delete(); }
    public void Restore(string path)
    {
        if(Path.GetFullPath(path).Equals(Path.GetFullPath(DatabasePath),StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("La base choisie est déjà active.");
        using(var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Mode=SqliteOpenMode.ReadOnly,Pooling=false}.ToString())) {
            c.Open();using var check=c.CreateCommand();check.CommandText="PRAGMA integrity_check";if((string?)check.ExecuteScalar()!="ok")throw new InvalidDataException("Sauvegarde corrompue.");
            check.CommandText="SELECT MAX(Version) FROM DatabaseMigrations";if(Convert.ToInt32(check.ExecuteScalar())!=1)throw new InvalidDataException("Version de sauvegarde incompatible.");
            foreach(var table in new[]{"Fish","Areas","Gear","Prices","Catches","Sessions","Sales","Attempts","Settings","Alerts","Notifications"}){check.CommandText=$"SELECT COUNT(*) FROM {table}";check.ExecuteScalar();}
        }
        Backup();File.Copy(path,DatabasePath,true);Migrate();
    }
}
