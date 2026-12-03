using System.IO;
using System.Text.Json;
using FishaoCompanion.Infrastructure;
using Microsoft.Web.WebView2.Core;

namespace FishaoCompanion.App;

// Standard WebView2 controller kept invisible. Read only the public page DOM;
// never solve challenges, change the UA, extract cookies or access private APIs.
internal static class MarketPriceReader
{
    internal static async Task<int> Read(Workspace model,nint owner,CancellationToken cancellation=default)
    {
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        timeout.CancelAfter(TimeSpan.FromSeconds(35));
        CoreWebView2Controller? controller=null;
        try{
            var environment=await CoreWebView2Environment.CreateAsync(userDataFolder:Path.Combine(model.Store.Root,"public-browser"));
            timeout.Token.ThrowIfCancellationRequested();
            controller=await environment.CreateCoreWebView2ControllerAsync(owner);
            controller.IsVisible=false;controller.Bounds=new System.Drawing.Rectangle(0,0,1,1);
            timeout.Token.ThrowIfCancellationRequested();
            var browser=controller.CoreWebView2;
            browser.Settings.AreDevToolsEnabled=false;
            browser.Settings.IsPasswordAutosaveEnabled=false;
            browser.Settings.IsGeneralAutofillEnabled=false;
            browser.PermissionRequested+=(_,e)=>e.State=CoreWebView2PermissionState.Deny;
            browser.DownloadStarting+=(_,e)=>e.Cancel=true;
            browser.NewWindowRequested+=(_,e)=>e.Handled=true;
            var navigated=new TaskCompletionSource<bool>();
            browser.NavigationStarting+=(_,e)=>{if(!MarketPublicPage.IsMarketUrl(e.Uri)){e.Cancel=true;navigated.TrySetException(new InvalidDataException("Le site demande une navigation supplémentaire. Prix conservés."));}};
            browser.NavigationCompleted+=(_,e)=>{if(e.IsSuccess)navigated.TrySetResult(true);else navigated.TrySetException(new InvalidDataException("Le site ne fournit pas les prix actuellement. Prix conservés."));};
            var observed=DateTimeOffset.UtcNow;
            browser.Navigate(MarketPublicPage.Url);
            await navigated.Task.WaitAsync(timeout.Token);
            for(int attempt=0;attempt<5;attempt++){
                timeout.Token.ThrowIfCancellationRequested();
                string html=JsonSerializer.Deserialize<string>(await browser.ExecuteScriptAsync("document.documentElement.outerHTML"))??"";
                timeout.Token.ThrowIfCancellationRequested();
                // A challenge is never answered or hidden behind a false success message.
                if(html.Contains("cf-chl-",StringComparison.OrdinalIgnoreCase)||html.Contains("Verify you are human",StringComparison.OrdinalIgnoreCase)||html.Contains("Just a moment",StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Fishao.net demande une vérification manuelle. Vos prix sont conservés.");
                try{
                    var bundle=MarketPublicPage.Parse(html,browser.Source,observed,model.Fish);
                    timeout.Token.ThrowIfCancellationRequested();
                    model.Store.Import(bundle);model.Store.Set("market-sync-success",DateTimeOffset.UtcNow);model.Reload();
                    return bundle.Prices.Length;
                }catch(InvalidDataException)when(attempt<4){await Task.Delay(500,timeout.Token);}
            }
            throw new InvalidDataException("Tous les prix ne sont pas disponibles. Vos relevés sont conservés.");
        }catch(OperationCanceledException)when(!cancellation.IsCancellationRequested){throw new TimeoutException("L’actualisation prend trop de temps. Vos prix sont conservés ; réessayez plus tard.");}
        finally{controller?.Close();}
    }
}
