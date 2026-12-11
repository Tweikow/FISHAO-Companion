using System.Runtime.InteropServices;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

internal sealed record InventoryNameQuestion(CapturedPixels Frame,InventoryScreen Screen,InventoryLayout Layout,int Slot,string Reason="",InventoryStack[]? AlreadyRead=null);

// The sole game-input exception: observed Fish cards and inventory page arrows only.
internal sealed class InventoryGameSync
{
    private readonly Fish[] fish;
    private readonly CancellationToken token;
    private readonly Action<string> progress;
    private readonly Windows.Media.Ocr.OcrEngine engine=InventoryVisualReader.Engine();
    private readonly InventoryVisualConfirmation[] memory;
    private readonly List<InventoryVisualConfirmation> learned=new();
    public InventoryVisualConfirmation[] Learned=>learned.ToArray();
    private nint game;
    private bool focusSettled;
    private (CapturedPixels Frame,InventoryScreen Screen,InventoryLayout Layout)? cached;
    public long ElapsedMs { get; private set; }
    public int ReadCount { get; private set; }
    private readonly Func<InventoryNameQuestion,Task<InventoryStack?>>? resolve;
    private async Task<CapturedPixels> WaitForFrame()
    {
        token.ThrowIfCancellationRequested();
        if(focusSettled&&GameVisualCapture.IsForegroundGame(game)){
            var ready=GameVisualCapture.CaptureResultRegion(game);if(ready!=null)return ready;
        }
        focusSettled=false;cached=null;
        var gate=new GameForegroundGate();var watch=System.Diagnostics.Stopwatch.StartNew();long lastNotice=-1;bool notified=false;
        while(true){
            token.ThrowIfCancellationRequested();
            game=GameVisualCapture.FindGame();
            bool foreground=GameVisualCapture.IsForegroundGame(game);var state=gate.Observe(foreground,watch.Elapsed);
            if(state==ForegroundReadState.TimedOut)throw new InvalidOperationException("Le jeu n’a pas repris le premier plan pendant 30 secondes. Relancez la synchronisation lorsque Fish est affiché. L’inventaire local est conservé.");
            if(state==ForegroundReadState.Ready){
                var frame=GameVisualCapture.CaptureResultRegion(game);
                if(frame!=null){focusSettled=true;if(notified)progress("Lecture reprise · consultation de l’inventaire…");return frame;}
                gate.Observe(false,watch.Elapsed); // Focus can change between the check and capture.
            }
            if(!foreground&&(long)watch.Elapsed.TotalSeconds!=lastNotice){notified=true;lastNotice=(long)watch.Elapsed.TotalSeconds;progress($"Lecture en attente · cliquez dans le jeu, onglet Fish. Reprise automatique · {Math.Max(1,30-lastNotice)} s restantes.");}
            await Task.Delay(100,token);
        }
    }
    public InventoryGameSync(Fish[] fish,CancellationToken token,Action<string> progress,Func<InventoryNameQuestion,Task<InventoryStack?>>? resolve=null,InventoryVisualConfirmation[]? memory=null){this.fish=fish;this.token=token;this.progress=progress;this.resolve=resolve;this.memory=memory??[];}
    private async Task<(CapturedPixels Frame,InventoryScreen Screen,InventoryLayout Layout)> Read(bool thorough=false)
    {
        for(int attempt=0;;attempt++){
            token.ThrowIfCancellationRequested();
            var frame=await WaitForFrame();
            var anchors=attempt==0&&cached is { } prior&&InventoryVisualReader.SamePanel(prior.Frame,frame,prior.Layout)?InventoryVisualReader.Anchors(prior.Screen,prior.Layout):null;
            try{
                var words=await InventoryVisualReader.Words(engine,frame,thorough||attempt>0,anchors);ReadCount++;
                var (screen,layout)=InventoryVisualReader.Parse(frame,words,fish);
                token.ThrowIfCancellationRequested();cached=(frame,screen,layout);return(frame,screen,layout);
            }catch(InvalidOperationException ex)when(attempt<5){
                cached=null; // Never retry with the structural OCR that just failed.
                progress($"Nouvelle lecture du panneau ({attempt+1}/5) · {ex.Message}");
                // Restoring or resizing the client can briefly expose a partially drawn panel.
                // Retry observation only; no input is allowed until all panel guards pass again.
                await Task.Delay(180,token);
            }
        }
    }
    public async Task<InventorySnapshot> Scan(Action<InventorySnapshot>? pageVerified=null)
    {
        learned.Clear();
        progress("Ouvrez Fish dans le jeu et cliquez dans sa fenêtre. Lecture en attente pendant 30 secondes…");
        var watch=System.Diagnostics.Stopwatch.StartNew();
        var initial=await Read();int total=initial.Screen.TotalPages;
        var current=initial;
        while(current.Screen.Page>1){int old=current.Screen.Page;await Navigate(current.Screen,null,false);current=await Read();if(current.Screen.Page!=old-1)throw new InvalidOperationException("La page précédente n’a pas été confirmée.");}
        var pages=new List<InventoryPage>();
        for(int page=1;page<=total;page++){
            current=await Read();if(current.Screen.Page!=page||current.Screen.TotalPages!=total)throw new InvalidOperationException("La pagination a changé pendant la lecture.");
            int slots=current.Screen.Slots;var rows=new List<InventoryStack>();
            for(int slot=0;slot<slots;slot++){
                progress($"Lecture et vérification · page {page}/{total} · fiche {slot+1}/{slots}. Gardez le jeu au premier plan.");
                await Navigate(current.Screen,slot,null);
                var gate=new InventoryReadingGate(3);InventoryStack? accepted=null;
                int stableSelection=0;
                var previous=rows.Concat(pages.SelectMany(p=>p.Stacks)).ToArray();
                for(int attempt=0;attempt<8;attempt++){
                    if(attempt==4){progress($"Relecture renforcée · page {page}/{total}, fiche {slot+1}…");await Navigate(current.Screen,slot,null);stableSelection=0;gate=new(3);}
                    current=await Read(thorough:attempt>=2);
                    if(current.Screen.Page!=page||current.Screen.TotalPages!=total||current.Screen.Slots!=slots)throw new InvalidOperationException("La page ou la grille a changé. Aucun changement local.");
                    if(current.Screen.SelectedSlot!=slot){gate=new(3);stableSelection=0;await Task.Delay(80,token);continue;}
                    var screen=current.Screen;
                    stableSelection++;
                    // Keep the three-frame gate for both strict OCR and safe memory.
                    var selected=InventoryRecognition.StrictStack(screen.Headers??[],screen.Descriptions??[],fish,screen.Variant,screen.Quantity);
                    if(selected==null&&memory.Length>0){
                        try{selected=InventorySafeMemory.Recall(memory,InventoryVisualKey.Positions(current.Frame,current.Layout),screen.Headers??[],screen.Descriptions??[],fish,screen.Variant,screen.Quantity);}
                        catch(InvalidOperationException){/* Unreadable fingerprint: require OCR or manual confirmation. */}
                    }
                    if(gate.Observe(selected)){accepted=selected;break;}
                    await Task.Delay(35,token);
                }
                // Do not skip a physical slot or merge two stacks on uncertain OCR.
                bool duplicate=accepted!=null&&InventoryScanRecovery.IsDuplicate(accepted,previous);
                if((accepted==null||duplicate)&&resolve!=null&&current.Screen.SelectedSlot==slot&&stableSelection>=2){
                    string reason=duplicate?"Espèce et variante déjà lues : vérifiez cette fiche sans modifier les précédentes.":
                        current.Screen.Quantity==null?"Quantité illisible : recopiez la quantité visible dans le jeu.":"Lectures non concordantes : vérifiez le nom, la variante et la quantité.";
                    progress($"Confirmation requise · page {page}/{total}, fiche {slot+1} : {reason}");
                    var choice=await resolve(new(current.Frame,current.Screen,current.Layout,slot,reason,previous));token.ThrowIfCancellationRequested();
                    if(choice==null)throw new OperationCanceledException("Confirmation annulée.");
                    if(!InventoryScanRecovery.IsValid(choice,previous,fish))throw new InvalidOperationException($"Page {page}/{total}, fiche {slot+1} : confirmation invalide ou doublon. Stock conservé.");
                    accepted=choice;
                    // Only the identity is learned, never the entered quantity. Existing final review
                    // and unchanged-stock check still gate persistence of these confirmations.
                    try{
                        var key=InventoryVisualKey.From(current.Frame,current.Layout);
                        learned.Add(new(choice.FishId,choice.Variant,key.Thumbnail,key.Title,DateTimeOffset.UtcNow));
                    }catch(InvalidOperationException){/* No usable fingerprint; do not memorize. */}
                }
                if(accepted==null||!InventoryScanRecovery.IsValid(accepted,previous,fish)){
                    string reason=stableSelection<2?"La sélection de la fiche n’a pas été confirmée sur deux images.":duplicate?"Espèce et variante déjà lues.":"Lecture encore incertaine après plusieurs essais.";
                    throw new InvalidOperationException($"Page {page}/{total}, fiche {slot+1} : {reason} {current.Screen.Issue} L’inventaire local est conservé.");
                }
                rows.Add(accepted);
            }
            pages.Add(new(page,total,rows.ToArray()));
            pageVerified?.Invoke(new InventorySnapshot(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,pages.ToArray()));
            if(page<total){await Navigate(current.Screen,null,true);current=await Read();if(current.Screen.Page!=page+1)throw new InvalidOperationException("La page suivante n’a pas été confirmée.");}
        }
        var observed=new InventorySnapshot(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,pages.ToArray());
        observed.Validate(fish);ElapsedMs=watch.ElapsedMilliseconds;return observed;
    }
    private async Task Navigate(InventoryScreen screen,int? slot,bool? next)
    {
        while(true){
        token.ThrowIfCancellationRequested();
        // Revalidate immediately before every input. Never click outside the observed Fish panel.
        var frame=await WaitForFrame();
        (CapturedPixels Frame,InventoryScreen Screen,InventoryLayout Layout) fresh;
        if(cached is { } prior&&InventoryVisualReader.SamePanel(prior.Frame,frame,prior.Layout)){
            try{
                var parsed=InventoryVisualReader.Parse(frame,prior.Screen.Words,fish);
                fresh=(frame,parsed.Screen,parsed.Layout);
            }catch(InvalidOperationException){
                cached=null;
                fresh=await Read(thorough:true);
            }
        }else fresh=await Read();
        if(fresh.Screen.Page!=screen.Page||fresh.Screen.TotalPages!=screen.TotalPages)
            throw new InvalidOperationException("La page a changé pendant la pause. Relancez la lecture ; inventaire local conservé.");
        if(slot is int index&&(index<0||index>=fresh.Screen.Slots))throw new InvalidOperationException("Fiche absente.");
        if(slot==null&&(next==true&&fresh.Screen.Page>=fresh.Screen.TotalPages||next==false&&fresh.Screen.Page<=1))throw new InvalidOperationException("La flèche n’est pas utilisable sur cette page.");
        var point=slot is int card?fresh.Layout.Card(card):fresh.Layout.Arrow(next??throw new InvalidOperationException());
        var location=new Point{X=point.X+fresh.Frame.ClientX,Y=point.Y+fresh.Frame.ClientY};
        if(!GameVisualCapture.IsForegroundGame(game))continue;
        if(!ClientToScreen(game,ref location)||GetAncestor(WindowFromPoint(location),2)!=game)
            throw new InvalidOperationException("Un panneau masque l’inventaire. Déplacez l’overlay et recommencez.");
        if(!SetCursorPos(location.X,location.Y))throw new InvalidOperationException("Navigation de consultation indisponible.");
        if(!GameVisualCapture.IsForegroundGame(game))continue;
        token.ThrowIfCancellationRequested();
        if(GetAncestor(WindowFromPoint(location),2)!=game)throw new InvalidOperationException("L’inventaire est masqué : navigation arrêtée.");
        if(!GameVisualCapture.IsForegroundGame(game))continue;
        var inputs=new[]{new Input{Type=0,Mouse=new MouseInput{Flags=2}},new Input{Type=0,Mouse=new MouseInput{Flags=4}}};
        if(SendInput(2,inputs,Marshal.SizeOf<Input>())!=2)throw new InvalidOperationException("Clic de consultation non envoyé.");
        await Task.Delay(180,token);
        return;
        }
    }
    [StructLayout(LayoutKind.Sequential)]private struct Point{public int X,Y;}
    [StructLayout(LayoutKind.Sequential)]private struct MouseInput{public int X,Y;public uint Data,Flags,Time;public nuint Extra;}
    [StructLayout(LayoutKind.Explicit)]private struct Input{[FieldOffset(0)]public uint Type;[FieldOffset(8)]public MouseInput Mouse;}
    [DllImport("user32.dll")]private static extern bool ClientToScreen(nint window,ref Point point);
    [DllImport("user32.dll")]private static extern nint WindowFromPoint(Point point);
    [DllImport("user32.dll")]private static extern nint GetAncestor(nint window,uint flags);
    [DllImport("user32.dll")]private static extern bool SetCursorPos(int x,int y);
    [DllImport("user32.dll")]private static extern uint SendInput(uint count,Input[] input,int size);
}
