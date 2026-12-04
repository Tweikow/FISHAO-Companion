namespace FishaoCompanion.Core;

public record SalePointerContext(nint Window,int Width,int Height,double Dpi);

// Select one pre-action sample per physical click. An activating press cannot
// capture an inactive game; its release may supply a fresh foreground sample.
public sealed class ManualSaleInputGate(nint initialForeground)
{
    private sealed record Activation(SalePointerContext Context,double X,double Y);
    private Activation? activation;
    private nint foreground=initialForeground;
    private long epoch;
    public long Epoch=>Interlocked.Read(ref epoch);
    public void ObserveForeground(nint window)
    {
        if(Interlocked.Exchange(ref foreground,window)==window)return;
        Interlocked.Increment(ref epoch);
        if(activation is {} pending&&window!=pending.Context.Window)activation=null;
    }
    public void Invalidate(){activation=null;Interlocked.Increment(ref epoch);}
    public bool Press(SalePointerContext context,nint windowAtPoint,double x,double y,bool injected)
    {
        activation=null;
        if(injected||context.Window==0||windowAtPoint!=context.Window)return false;
        if(foreground==context.Window)return true;
        activation=new(context,x,y);return false;
    }
    public bool Release(SalePointerContext context,nint windowAtPoint,double x,double y,bool injected)
    {
        var pending=activation;activation=null;
        double tolerance=Math.Max(4,context.Dpi/96*4);
        return !injected&&pending!=null&&context==pending.Context&&windowAtPoint==context.Window&&foreground==context.Window&&Math.Abs(x-pending.X)<=tolerance&&Math.Abs(y-pending.Y)<=tolerance;
    }
}
