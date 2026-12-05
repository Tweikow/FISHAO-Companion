using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;

public sealed partial class Store
{
    public sealed record BackupEntry(string File,string Name,DateTimeOffset Utc,string Reason,long Bytes,string Version,int? Schema,string Integrity,bool Protected);
    public sealed record RetentionPreviewPolicy(int KeepCount=14,int MinAgeDays=30,DateTimeOffset? PreviewConsentUtc=null);
    private string BackupKey(string path)=>"backup-metadata/"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Path.GetFullPath(path).ToUpperInvariant())));
    private sealed record BackupMetadata(string Reason,string Version,DateTimeOffset Utc,bool Protected=true);
    private void RegisterBackup(string path,DatabaseVerification verified,string reason)
    {
        using var c=Open();if(!IsJournal(c))return;
        Execute(c,null,"INSERT INTO BackupArtifacts VALUES($id,$file,'local',$utc,$reason,$app,$schema,$bytes,$hash,'Valid',$utc,1,'[\"SQLite\"]')",("$id",Guid.NewGuid().ToString("N")),("$file",Path.GetRelativePath(Root,path)),("$utc",DateTimeOffset.UtcNow.ToString("O")),("$reason",reason),("$app",typeof(Store).Assembly.GetName().Version!.ToString()),("$schema",verified.SchemaVersion),("$bytes",verified.Bytes),("$hash",verified.Sha256));
    }
    public string CreateManualBackup(){using var operation=EnterProfile();string path=Backup(reason:"Sauvegarde manuelle");Set(BackupKey(path),new BackupMetadata("Sauvegarde manuelle",typeof(Store).Assembly.GetName().Version!.ToString(),DateTimeOffset.UtcNow));return path;}
    public BackupEntry[] BackupHistory()
    {
        using var operation=EnterProfile();string directory=Path.Combine(Root,"backups");if(!Directory.Exists(directory))return [];
        var registered=new Dictionary<string,BackupMetadata>(StringComparer.OrdinalIgnoreCase);
        using(var c=Open())if(IsJournal(c)){using var q=c.CreateCommand();q.CommandText="SELECT RelativeFile,Reason,AppVersion,CreatedUtc,Protected FROM BackupArtifacts";using var r=q.ExecuteReader();while(r.Read())registered[Path.GetFullPath(Path.Combine(Root,r.GetString(0)))]=new(r.GetString(1),r.GetString(2),DateTimeOffset.Parse(r.GetString(3)),r.GetInt32(4)==1);}
        return Directory.EnumerateFiles(directory,"*.db").Select(path=>{
            var file=new FileInfo(path);var info=Get<BackupMetadata?>(BackupKey(path),null)??registered.GetValueOrDefault(Path.GetFullPath(path));DatabaseVerification? verification=null;try{if(File.Exists(path+".verification.json"))verification=JsonSerializer.Deserialize<DatabaseVerification>(File.ReadAllText(path+".verification.json"),Json);}catch(IOException){}catch(JsonException){}
            // A manifest is a record of the previous verification, never a new integrity check.
            return new BackupEntry(path,file.Name,info?.Utc??new DateTimeOffset(file.CreationTimeUtc),info?.Reason??"Motif non renseigné",file.Length,info?.Version??"Non renseignée",verification?.SchemaVersion,verification==null?"Non vérifiée":"Vérifiée à la création",info?.Protected??true);
        }).OrderByDescending(x=>x.Utc).ThenBy(x=>x.Name).ToArray();
    }
    public void ProtectBackup(string path,bool protect)
    {
        using var operation=EnterProfile();var entry=BackupHistory().SingleOrDefault(x=>Path.GetFullPath(x.File).Equals(Path.GetFullPath(path),StringComparison.OrdinalIgnoreCase))??throw new InvalidOperationException("Sauvegarde hors de l’historique local.");
        Set(BackupKey(path),new BackupMetadata(entry.Reason,entry.Version,entry.Utc,protect));
        using var c=Open();if(IsJournal(c))Execute(c,null,"UPDATE BackupArtifacts SET Protected=$protected WHERE RelativeFile=$file",("$protected",protect?1:0),("$file",Path.GetRelativePath(Root,path)));
    }
    public BackupEntry[] PreviewBackupRetention(RetentionPreviewPolicy policy,DateTimeOffset? now=null)
    {
        if(policy.KeepCount is <1 or >365||policy.MinAgeDays<1)throw new InvalidDataException("Conserver 1 à 365 sauvegardes et au moins un jour d’âge.");
        var entries=BackupHistory();var keep=entries.Take(policy.KeepCount).Select(x=>x.File).ToHashSet(StringComparer.OrdinalIgnoreCase);var cutoff=(now??DateTimeOffset.UtcNow).AddDays(-policy.MinAgeDays);
        return entries.Where(x=>!x.Protected&&!keep.Contains(x.File)&&x.Utc<cutoff&&x.Integrity!="Non vérifiée").ToArray();
    }
    public void SaveRetentionPreviewPolicy(RetentionPreviewPolicy policy)
    {
        _=PreviewBackupRetention(policy);Set("backup-retention-preview-policy",policy);
        // Consent covers this preview policy only. No deletion executor is enabled.
        using var operation=EnterProfile();using var c=Open();if(IsJournal(c))Execute(c,null,"INSERT INTO BackupRetentionPolicy(ProfileKey,Enabled,KeepCount,MinAgeDays,ConsentUtc) VALUES('local',0,$count,$age,$consent) ON CONFLICT(ProfileKey) DO UPDATE SET Enabled=0,KeepCount=excluded.KeepCount,MinAgeDays=excluded.MinAgeDays,ConsentUtc=excluded.ConsentUtc",("$count",policy.KeepCount),("$age",policy.MinAgeDays),("$consent",policy.PreviewConsentUtc?.ToUniversalTime().ToString("O")));
    }
}
