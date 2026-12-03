using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

internal sealed partial class OverlayDashboard:Grid
{
    private readonly OverlayWindow owner;
    private readonly bool customizable;
    private readonly Canvas surface=new(){ClipToBounds=true,Background=Brushes.Transparent};
    private readonly Dictionary<string,Border> tiles=[];
    private readonly WrapPanel toolbar=new(){Orientation=Orientation.Horizontal};
    private OverlayWidget[] layout;
    internal bool Editing {get;private set;}
    internal OverlayWidget[] Layout=>layout.ToArray();
    internal Canvas Surface=>surface;
    internal static readonly Dictionary<string,string> Labels=new(){["portrait"]="Image du poisson",["identity"]="Identité complète",["price"]="Prix et variation",["history"]="Historique du prix",["zone"]="Zone",["today"]="Aujourd’hui",["name"]="Nom du poisson",["stars"]="Étoiles",["size"]="Taille et variante",["owned"]="Quantité possédée",["origin"]="Date de capture",["value"]="Valeur du poisson",["change"]="Variation",["minimum"]="Prix minimum",["mean"]="Prix moyen",["maximum"]="Prix maximum",["stock"]="Valeur de l’inventaire",["status"]="Statut de lecture",["navigation"]="Navigation",["title"]="Titre",["zone-count"]="Zone : captures",["zone-value"]="Zone : valeur",["zone-species"]="Zone : espèces",["today-count"]="Aujourd’hui : captures",["today-value"]="Aujourd’hui : valeur",["today-species"]="Aujourd’hui : espèces",["price-age"]="Date du prix",["button-inventory"]="Bouton Inventaire",["button-market"]="Bouton Marché",["button-farm"]="Bouton Farm",["button-zone-reset"]="Bouton de remise à zéro Zone"};
    internal OverlayDashboard(OverlayWindow owner,OverlayWidget[] saved,bool customizable)
    {
        this.owner=owner;this.customizable=customizable;
        var defaults=OverlayWidgetDefaults.Create();
        layout=defaults.Select(d=>saved.LastOrDefault(x=>x.Id==d.Id&&x.Valid)??d).ToArray();
        RowDefinitions.Add(new(){Height=GridLength.Auto});RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});
        var blocks=Ui.Button("Blocs ▾",()=>{var menu=CreateBlocksMenu();menu.PlacementTarget=toolbar;menu.IsOpen=true;});
        var presets=Ui.Button("Presets ▾",()=>{var menu=CreatePresetsMenu();menu.PlacementTarget=toolbar;menu.IsOpen=true;});
        var reset=Ui.Button("Réinitialiser",()=>{if(Ui.Message(owner,"Remplacer votre disposition personnalisée par les blocs par défaut ?","Disposition",MessageBoxButton.YesNo)==MessageBoxResult.Yes){layout=OverlayWidgetDefaults.Create();Rebuild();Save();}});
        var done=Ui.Button("Terminer",owner.FinishCustomEditing);toolbar.Children.Add(done);
        toolbar.Children.Add(blocks);toolbar.Children.Add(presets);toolbar.Children.Add(reset);toolbar.Children.Add(new TextBlock{Text="Glisser · coin pour redimensionner · clic droit : style",FontSize=10,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center});
        Children.Add(toolbar);SetRow(surface,1);Children.Add(surface);surface.SizeChanged+=(_,_)=>ArrangeTiles();Rebuild();
    }
    internal void SetEditing(bool value){Editing=customizable&&value;Rebuild();}
    internal void Change(string id,Func<OverlayWidget,OverlayWidget> edit)
    {
        int i=Array.FindIndex(layout,x=>x.Id==id);if(i<0)return;var next=edit(layout[i]);if(!next.Valid)return;layout[i]=next;Rebuild();Save();
    }
    internal void LoadLayout(OverlayWidget[] widgets){layout=OverlayWidgetDefaults.Create().Select(d=>widgets.LastOrDefault(x=>x.Id==d.Id&&x.Valid)??d).ToArray();Rebuild();Save();}
    private void Save(){if(customizable)owner.SaveCustomWidgets(layout);}
    private void Rebuild()
    {
        toolbar.Visibility=Editing?Visibility.Visible:Visibility.Collapsed;surface.Children.Clear();tiles.Clear();
        foreach(var spec in layout.Where(x=>x.Visible)){
            var content=owner.DashboardContent(spec.Id,1,spec.Alignment,spec.Color);
            ApplyTextStyle(content,spec);
            var box=new Viewbox{Child=content,Stretch=Stretch.Uniform,StretchDirection=customizable?StretchDirection.Both:StretchDirection.DownOnly,HorizontalAlignment=spec.Alignment=="Right"?HorizontalAlignment.Right:spec.Alignment=="Center"?HorizontalAlignment.Center:HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(3)};
            var grid=new Grid();grid.Children.Add(box);
            var tile=new Border{Child=grid,Background=TileBackground(spec),CornerRadius=new CornerRadius(10),ClipToBounds=true,BorderBrush=Editing?Ui.Color("#64DED4"):CardOutline(spec),BorderThickness=new Thickness(Editing||HasCardOutline(spec)?1:0),ToolTip=Labels[spec.Id]};
            if(Editing){
                var drag=new Thumb{Background=Brushes.Transparent,Cursor=Cursors.SizeAll,Template=TransparentThumb()};grid.Children.Add(drag);
                drag.DragDelta+=(_,e)=>Move(spec.Id,e.HorizontalChange,e.VerticalChange,false);
                drag.DragCompleted+=(_,_)=>Save();
                var resize=new Thumb{Width=11,Height=11,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Bottom,Background=Ui.Color("#64DED4"),Cursor=Cursors.SizeNWSE};grid.Children.Add(resize);
                resize.DragDelta+=(_,e)=>Move(spec.Id,e.HorizontalChange,e.VerticalChange,true);resize.DragCompleted+=(_,_)=>Save();
                var menu=new ContextMenu();void Item(string title,Action action){var item=new MenuItem{Header=title};item.Click+=(_,_)=>action();menu.Items.Add(item);}
                Item("Dimensions et style…",()=>EditProperties(spec.Id));Item("Masquer",()=>Change(spec.Id,x=>x with{Visible=false}));Item("Premier plan",()=>Change(spec.Id,x=>x with{Layer=layout.Max(z=>z.Layer)+1}));Item("Arrière-plan",()=>Change(spec.Id,x=>x with{Layer=layout.Min(z=>z.Layer)-1}));tile.ContextMenu=menu;
                tile.Focusable=true;tile.PreviewKeyDown+=(_,e)=>{double step=Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)?10:1;switch(e.Key){case Key.Left:Move(spec.Id,-step,0,false);break;case Key.Right:Move(spec.Id,step,0,false);break;case Key.Up:Move(spec.Id,0,-step,false);break;case Key.Down:Move(spec.Id,0,step,false);break;case Key.Delete:Change(spec.Id,x=>x with{Visible=false});break;default:return;}e.Handled=true;Save();};
            }
            tiles[spec.Id]=tile;surface.Children.Add(tile);
        }
        ArrangeTiles();
    }
    private static bool HasCardOutline(OverlayWidget spec)=>spec.Background>0&&spec.Id is ("price" or "history" or "zone" or "today");
    private Brush CardOutline(OverlayWidget spec){if(!HasCardOutline(spec))return Brushes.Transparent;var brush=(owner.TryFindResource("Cyan") as Brush??Ui.Color("#64DED4")).CloneCurrentValue();brush.Opacity=.16;return brush;}
    private Brush TileBackground(OverlayWidget spec)
    {
        var color=spec.BackgroundColor!=null?(System.Windows.Media.Color)ColorConverter.ConvertFromString(spec.BackgroundColor):owner.TryFindResource("Surface") is SolidColorBrush brush?brush.Color:System.Windows.Media.Color.FromRgb(40,57,72);
        color.A=(byte)(255*spec.Background);return new SolidColorBrush(color);
    }
    private static void ApplyTextStyle(DependencyObject node,OverlayWidget spec)
    {
        if(node is Control control){control.FontSize=Math.Clamp(control.FontSize*spec.TextScale,.01,10000);control.FontFamily=new FontFamily(spec.FontFamily);control.FontWeight=spec.Bold?FontWeights.Bold:FontWeights.Normal;if(spec.Color!=null)control.Foreground=Ui.Color(spec.Color);}
        if(node is TextBlock text){text.FontSize=Math.Clamp(text.FontSize*spec.TextScale,.01,10000);if(spec.Color!=null)text.Foreground=Ui.Color(spec.Color);text.FontFamily=new FontFamily(spec.FontFamily);text.FontWeight=spec.Bold?FontWeights.Bold:FontWeights.Normal;if(Enum.TryParse<TextAlignment>(spec.Alignment,out var alignment))text.TextAlignment=alignment;}
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++)ApplyTextStyle(VisualTreeHelper.GetChild(node,i),spec);
    }
    internal void RefreshTheme(){foreach(var spec in layout.Where(x=>x.Visible))if(tiles.TryGetValue(spec.Id,out var tile)) {tile.Background=TileBackground(spec);if(!Editing)tile.BorderBrush=CardOutline(spec);}}
    private static ControlTemplate TransparentThumb(){var template=new ControlTemplate(typeof(Thumb));var factory=new FrameworkElementFactory(typeof(Border));factory.SetValue(Border.BackgroundProperty,Brushes.Transparent);template.VisualTree=factory;return template;}
    private void Move(string id,double dx,double dy,bool resize)
    {
        int index=Array.FindIndex(layout,x=>x.Id==id);var s=layout[index];double w=Math.Max(1,surface.ActualWidth),h=Math.Max(1,surface.ActualHeight);
        layout[index]=resize?s with{Width=Math.Max(.001,s.Width+dx/w),Height=Math.Max(.001,s.Height+dy/h)}:s with{X=s.X+dx/w,Y=s.Y+dy/h};ArrangeTiles();
    }
    private void ArrangeTiles(){foreach(var spec in layout.Where(x=>x.Visible)){if(!tiles.TryGetValue(spec.Id,out var tile))continue;Canvas.SetLeft(tile,spec.X*surface.ActualWidth);Canvas.SetTop(tile,spec.Y*surface.ActualHeight);tile.Width=Math.Max(.01,spec.Width*surface.ActualWidth);tile.Height=Math.Max(.01,spec.Height*surface.ActualHeight);SetZIndex(tile,spec.Layer);}}
    private void EditProperties(string id)
    {
        var spec=layout.Single(x=>x.Id==id);var x=Ui.Input((spec.X*100).ToString("0.##"));var y=Ui.Input((spec.Y*100).ToString("0.##"));var w=Ui.Input((spec.Width*100).ToString("0.##"));var h=Ui.Input((spec.Height*100).ToString("0.##"));var text=Ui.Input(spec.TextScale.ToString("0.##"));var color=Ui.Input(spec.Color??"");var opacity=Ui.Input((spec.Background*100).ToString("0.##"));var alignment=Ui.Select(new[]{"Gauche","Centré","Droite"},spec.Alignment=="Right"?"Droite":spec.Alignment=="Center"?"Centré":"Gauche");var backgroundColor=Ui.Input(spec.BackgroundColor??"");var family=Ui.Select(Fonts.SystemFontFamilies.Select(f=>f.Source).Order(),spec.FontFamily);var bold=new CheckBox{Content="Texte en gras",IsChecked=spec.Bold};
        var body=Ui.Column(Ui.Text("Position et taille en % de la zone. Superpositions autorisées ; les blocs hors cadre restent accessibles dans Blocs."),Ui.Text("X / Y"),x,y,Ui.Text("Largeur / hauteur"),w,h,Ui.Text("Échelle du texte"),text,Ui.Text("Couleur #RRGGBB (vide : thème)"),color,Ui.Text("Fond : opacité %"),opacity,Ui.Text("Alignement"),alignment,Ui.Text("Couleur de fond (vide : thème)"),backgroundColor,Ui.Text("Police"),family,bold);
        var dialog=Ui.Dialog(owner,Labels[id],body,460);
        body.Children.Add(Ui.Button("Appliquer",()=>{try{string? chosen=string.IsNullOrWhiteSpace(color.Text)?null:color.Text.Trim();if(chosen!=null)_=ColorConverter.ConvertFromString(chosen);string? background=string.IsNullOrWhiteSpace(backgroundColor.Text)?null:backgroundColor.Text.Trim();if(background!=null)_=ColorConverter.ConvertFromString(background);double N(TextBox input,string label,decimal min=-1000000,decimal max=1000000)=>(double)Ui.Number(input.Text,label,min,max);Change(id,s=>s with{X=N(x,"X")/100,Y=N(y,"Y")/100,Width=N(w,"Largeur",.001m)/100,Height=N(h,"Hauteur",.001m)/100,TextScale=N(text,"Texte",.01m),Color=chosen,Background=N(opacity,"Opacité",0,100)/100,Alignment=alignment.SelectedIndex==2?"Right":alignment.SelectedIndex==1?"Center":"Left",BackgroundColor=background,FontFamily=family.SelectedItem?.ToString()??"Segoe UI",Bold=bold.IsChecked==true});dialog.DialogResult=true;}catch(Exception ex){Ui.Message(dialog,ex.Message,"Disposition");}}));dialog.ShowDialog();
    }
}
