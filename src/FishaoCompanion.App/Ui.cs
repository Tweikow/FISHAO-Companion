using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Data;
using System.Globalization;

namespace FishaoCompanion.App;
public static class Ui
{
    public static Brush Color(string hex)=>new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(hex));
    public static TextBlock Text(string text,double size=14,string color="#EDF3FA",bool bold=false)=>new(){Text=text,FontSize=size,Foreground=Color(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,Margin=new Thickness(0,0,0,8),TextWrapping=TextWrapping.Wrap};
    public static Button Button(string label,Action action,bool primary=false){var b=new Button{Content=label};if(primary)b.Background=Color("#286965");b.Click+=(_,_)=>action();return b;}
    public static Border Card(params UIElement[] children){var panel=new StackPanel();foreach(var c in children)panel.Children.Add(c);return new(){Background=Color("#1C2937"),CornerRadius=new CornerRadius(12),Padding=new Thickness(18),Margin=new Thickness(0,0,0,14),Child=panel};}
    public static StackPanel Column(params UIElement[] children){var p=new StackPanel();foreach(var c in children)p.Children.Add(c);return p;}
    public static WrapPanel Row(params UIElement[] children){var p=new WrapPanel{Margin=new Thickness(0,3,0,4)};foreach(var c in children)p.Children.Add(c);return p;}
    public static TextBox Input(string value="")=>new(){Text=value};
    public static ComboBox Select(IEnumerable<string> values,string? selected=null){var c=new ComboBox{ItemsSource=values.ToArray(),MinWidth=150};c.SelectedItem=selected;if(c.SelectedIndex<0&&c.Items.Count>0)c.SelectedIndex=0;return c;}
    public static DataGrid Table(object items,params (string Title,string Property,double Width)[] columns){var grid=new DataGrid{ItemsSource=(System.Collections.IEnumerable)items,Height=440,Margin=new Thickness(0,6,0,14)};foreach(var c in columns)grid.Columns.Add(new DataGridTextColumn{Header=c.Title,Binding=new Binding(c.Property),Width=c.Width<=0?new DataGridLength(1,DataGridLengthUnitType.Star):new DataGridLength(c.Width)});return grid;}
    public static decimal Number(string text,string label,decimal min=0,decimal max=decimal.MaxValue){if(!decimal.TryParse(text.Replace(',','.'),NumberStyles.Number,CultureInfo.InvariantCulture,out var value)||value<min||value>max)throw new ArgumentException($"{label} : nombre attendu entre {min} et {max}.");return value;}
    public static long Integer(string text,string label,long min=0,long max=long.MaxValue){var d=Number(text,label,min,max);if(d!=decimal.Truncate(d))throw new ArgumentException(label+" : nombre entier attendu.");return (long)d;}
    public static void OpenLink(string link){if(!Uri.TryCreate(link,UriKind.Absolute,out var u)||u.Scheme!="https"||u.Host!="www.fishao.net")throw new ArgumentException("Lien non autorisé.");System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(u.AbsoluteUri){UseShellExecute=true});}
    internal static Window? OwnerWindow(DependencyObject owner)=>owner switch
    {
        OverlayDialog dialog=>dialog.HostWindow,
        ToolsView tools=>tools.HostWindow,
        InventoryView inventory=>inventory.HostWindow,
        Window window=>window,
        _=>Window.GetWindow(owner)
    };
    public static OverlayDialog Dialog(DependencyObject owner,string title,StackPanel body,double width=520)
    {
        return new OverlayDialog(OwnerWindow(owner),title,body,width);
    }
    public static MessageBoxResult Message(DependencyObject owner,string text,string title,MessageBoxButton buttons=MessageBoxButton.OK,MessageBoxImage image=MessageBoxImage.Information)
    {
        var window=OwnerWindow(owner);if(window is not OverlayWindow)return MessageBox.Show(window,text,title,buttons,image);
        var panel=Column(Text(text,14));var dialog=Dialog(window,title,panel,480);var result=MessageBoxResult.Cancel;
        var choices=buttons switch{MessageBoxButton.YesNo=>new[]{("Confirmer",MessageBoxResult.Yes),("Annuler",MessageBoxResult.No)},MessageBoxButton.YesNoCancel=>new[]{("Oui",MessageBoxResult.Yes),("Non",MessageBoxResult.No),("Annuler",MessageBoxResult.Cancel)},MessageBoxButton.OKCancel=>new[]{("Valider",MessageBoxResult.OK),("Annuler",MessageBoxResult.Cancel)},_=>new[]{("Compris",MessageBoxResult.OK)}};
        foreach(var (label,value) in choices)panel.Children.Add(Button(label,()=>{result=value;dialog.Close();},value is MessageBoxResult.Yes or MessageBoxResult.OK));
        dialog.ShowDialog();return result;
    }
}
