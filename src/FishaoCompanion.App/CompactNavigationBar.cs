using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Controls;

namespace FishaoCompanion.App;

// Prefer the compact home width, rather than filling wide catalogue pages.
public sealed class CompactNavigationBar:UniformGrid
{
    protected override Size MeasureOverride(Size availableSize)
    {
        double width=Math.Min(Children.OfType<Button>().Any(b=>b.Name=="StatisticsShortcut"&&b.Visibility==Visibility.Visible)?520:368,availableSize.Width);
        foreach(var button in Children.OfType<Button>()){
            if(button.Name=="FishingShortcut")button.Content=width<270?"Accueil":"⌂ Accueil";
            if(button.Name=="InventoryShortcut")button.Content=width<270?"Inv.":"Inventaire";
            button.Padding=new Thickness(width<270?3:6,5, width<270?3:6,5);
        }
        var measured=base.MeasureOverride(new Size(width,availableSize.Height));
        return new Size(width,measured.Height);
    }
}
