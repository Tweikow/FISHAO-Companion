using System.Runtime.InteropServices;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

internal sealed record InventoryNameQuestion(CapturedPixels Frame,InventoryScreen Screen,InventoryLayout Layout,int Slot);

// The sole game-input exception: observed Fish cards and inventory page arrows only.
internal sealed class InventoryGameSync
{
    private readonly Fish[] fish;
    private readonly CancellationToken token;
    private readonly Action<string> progress;
    private readonly Windows.Media.Ocr.OcrEngine engine=InventoryVisualReader.Engine();
    private nint game;
    private bool focusSettled;
    private (CapturedPixels Frame,InventoryScreen Screen,InventoryLayout Layout)? cached;
    public long ElapsedMs { get; private set; }
    public int ReadCount { get; private set; }
    private readonly Func<InventoryNameQuestion,Task<Fish?>>? resolve;
    private readonly Store? visualStore;
    private InventoryVisualConfirmation[] visualMemory;
    private readonly Dictionary<(int Page,int Slot),(Fish Fish,int Quantity,Variant Variant,string Image)> confirmed=[];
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
    public InventoryGameSync(Fish[] fish,CancellationToken token,Action<string> progress,Func<InventoryNameQuestion,Task<Fish?>>? resolve=null,Store? visualStore=null){this.fish=fish;this.token=token;this.progress=progress;this.resolve=resolve;this.visualStore=visualStore;visualMemory=visualStore?.Get("inventory-confirmed-visuals-v1",Array.Empty<InventoryVisualConfirmation>())??[];}
    private async Task<(CapturedPixels Frame,InventoryScreen Screen,InventoryLayout Layout)> Read(bool thorough=false)
    {
        for(int attempt=0;;attempt++){
            token.ThrowIfCancellationRequested();
            var frame=await WaitForFrame();
            var anchors=cached is { } prior&&InventoryVisualReader.SamePanel(prior.Frame,frame,prior.Layout)?InventoryVisualReader.Anchors(prior.Screen,prior.Layout):null;
            var words=await InventoryVisualReader.Words(engine,frame,thorough,anchors);ReadCount++;
            try{
                var (screen,layout)=InventoryVisualReader.Parse(frame,words,fish);
                token.ThrowIfCancellationRequested();cached=(frame,screen,layout);return(frame,screen,layout);
            }catch(InvalidOperationException)when(attempt<5){
                // Restoring or resizing the client can briefly expose a partially drawn panel.
                // Retry observation only; no input is allowed until all panel guards pass again.
                await Task.Delay(180,token);
            }
        }
    }
    public async Task<InventorySnapshot> Scan(Action<InventorySnapshot>? pageVerified=null)
    {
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
                var gate=new InventoryReadingGate();InventoryStack? accepted=null;
                var evidence=new Queue<(string[] Headers,string[] Descriptions)>();int? lastQuantity=null;int stableQuantity=0;Variant lastVariant=Variant.Normal;
                for(int attempt=0;attempt<8;attempt++){
                    if(attempt==4){progress($"Relecture renforcée · page {page}/{total}, fiche {slot+1}…");await Navigate(current.Screen,slot,null);evidence.Clear();gate=new();}
                    current=await Read(thorough:attempt>=2);
                    if(current.Screen.Page!=page||current.Screen.TotalPages!=total||current.Screen.Slots!=slots)throw new InvalidOperationException("La page ou la grille a changé. Aucun changement local.");
                    if(current.Screen.SelectedSlot!=slot){gate=new();evidence.Clear();stableQuantity=0;await Task.Delay(80,token);continue;}
                    var screen=current.Screen;
                    if(screen.Quantity!=lastQuantity||screen.Variant!=lastVariant){evidence.Clear();stableQuantity=0;}
                    lastQuantity=screen.Quantity;lastVariant=screen.Variant;if(lastQuantity.HasValue)stableQuantity++;
                    if(screen.Identity?.Conflict==true)evidence.Clear();
                    else evidence.Enqueue((screen.Headers??[],screen.Descriptions??[]));
                    while(evidence.Count>3)evidence.Dequeue();
                    var identity=screen.Identity?.Conflict==true?screen.Identity:InventoryRecognition.Analyze(evidence.SelectMany(e=>e.Headers),evidence.SelectMany(e=>e.Descriptions),fish);
                    var selected=identity?.Fish is Fish found&&screen.Quantity is int amount?new InventoryStack(found.Id,screen.Variant,amount):null;
                    if(selected==null&&visualMemory.Length>0&&screen.Quantity is int rememberedQuantity){
                        var remembered=InventoryVisualMemory.ResolvePositions(visualMemory,InventoryVisualKey.Positions(current.Frame,current.Layout),screen.Variant,fish);
                        if(remembered!=null)selected=new(remembered.Id,screen.Variant,rememberedQuantity);
                    }
                    // An explicit choice remains valid during immediate verification only while
                    // the same thumbnail, page/slot, quantity and variant are unchanged.
                    if(screen.Quantity is int q&&confirmed.TryGetValue((page,slot),out var prior)&&q==prior.Quantity&&screen.Variant==prior.Variant&&Fingerprint(current.Frame,current.Layout)==prior.Image)
                        selected=new(prior.Fish.Id,prior.Variant,q);
                    if(gate.Observe(selected)){accepted=selected;break;}
                    await Task.Delay(35,token);
                }
                if(accepted==null&&resolve!=null&&current.Screen.SelectedSlot==slot&&stableQuantity>=2&&current.Screen.Quantity is int quantity){
                    progress($"Une fiche à confirmer · page {page}/{total}, fiche {slot+1}. La lecture reprendra ensuite.");
                    var choice=await resolve(new(current.Frame,current.Screen,current.Layout,slot));token.ThrowIfCancellationRequested();
                    if(choice==null)throw new OperationCanceledException("Confirmation annulée.");
                    if(!fish.Any(f=>f.Id==choice.Id))throw new InvalidOperationException("Poisson hors catalogue.");
                    confirmed[(page,slot)]=(choice,quantity,current.Screen.Variant,Fingerprint(current.Frame,current.Layout));
                    var visualKey=InventoryVisualKey.From(current.Frame,current.Layout);
                    visualMemory=visualMemory.Where(c=>c.Thumbnail!=visualKey.Thumbnail||c.Title!=visualKey.Title||c.Variant!=current.Screen.Variant).Append(new(choice.Id,current.Screen.Variant,visualKey.Thumbnail,visualKey.Title,DateTimeOffset.UtcNow)).TakeLast(2048).ToArray();
                    visualStore?.Set("inventory-confirmed-visuals-v1",visualMemory);
                    accepted=new(choice.Id,current.Screen.Variant,quantity);
                }
                if(accepted==null)throw new InvalidOperationException($"Page {page}/{total}, fiche {slot+1} : lecture encore incertaine après plusieurs essais. {current.Screen.Issue} L’inventaire local est conservé.");
                rows.Add(accepted);
            }
            pages.Add(new(page,total,rows.ToArray()));
            pageVerified?.Invoke(new InventorySnapshot(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,pages.ToArray()));
            if(page<total){await Navigate(current.Screen,null,true);current=await Read();if(current.Screen.Page!=page+1)throw new InvalidOperationException("La page suivante n’a pas été confirmée.");}
        }
        var observed=new InventorySnapshot(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,pages.ToArray());
        observed.Validate(fish);ElapsedMs=watch.ElapsedMilliseconds;return observed;
    }
    private static string Fingerprint(CapturedPixels frame,InventoryLayout layout)
    {
        int x=(int)(layout.X-195*layout.Scale),y=(int)(layout.Y+62*layout.Scale),size=(int)(60*layout.Scale);
        var pixels=new List<byte>();
        for(int row=0;row<size;row+=2)for(int col=0;col<size;col+=2){
            int px=x+col,py=y+row;if(px<0||py<0||px>=frame.Width||py>=frame.Height)throw new InvalidOperationException("Vignette hors image.");
            int p=(py*frame.Width+px)*4;pixels.Add((byte)(frame.Bgra[p]>>4));pixels.Add((byte)(frame.Bgra[p+1]>>4));pixels.Add((byte)(frame.Bgra[p+2]>>4));
        }
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels.ToArray()));
    }
    private async Task Navigate(InventoryScreen screen,int? slot,bool? next)
    {
        while(true){
        token.ThrowIfCancellationRequested();
        // Revalidate immediately before every input. Never click outside the observed Fish panel.
        var frame=await WaitForFrame();
        var fresh=cached is { } prior&&InventoryVisualReader.SamePanel(prior.Frame,frame,prior.Layout)
            ?(Frame:frame,Screen:InventoryVisualReader.Parse(frame,prior.Screen.Words,fish).Screen,Layout:prior.Layout)
            :await Read();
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
        await Task.Delay(65,token);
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
