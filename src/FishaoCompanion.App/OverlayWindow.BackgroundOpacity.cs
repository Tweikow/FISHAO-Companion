using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private sealed class BackgroundState
    {
        internal Brush? Original;
        internal Brush? Applied;
    }
    private readonly ConditionalWeakTable<DependencyObject,Dictionary<DependencyProperty,BackgroundState>> backgroundOpacityStates=new();
    private readonly ConditionalWeakTable<Brush,Brush> originalBackgroundBrushes=new();
    private bool backgroundOpacityQueued;
    private void InitializeBackgroundOpacity()
    {
        Frame.AddHandler(FrameworkElement.LoadedEvent,new RoutedEventHandler((_,_)=>QueueBackgroundOpacity()));
        Frame.AddHandler(ScrollViewer.ScrollChangedEvent,new ScrollChangedEventHandler((_,_)=>QueueBackgroundOpacity()));
        Frame.AddHandler(Selector.SelectionChangedEvent,new SelectionChangedEventHandler((_,_)=>QueueBackgroundOpacity()));
    }
    private void QueueBackgroundOpacity()
    {
        if(!ready||ending||backgroundOpacityQueued)return;
        backgroundOpacityQueued=true;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded,new Action(()=>{backgroundOpacityQueued=false;if(ready&&!ending)ApplyBackgroundOpacity();}));
    }
    private void ApplyBackgroundOpacity()
    {
        if(!ready)return;
        // Never fade the window or containers: their children must remain fully visible.
        Opacity=1;OpacityLabel.Text=$"{OpacitySlider.Value:F0} %";
        double amount=OpacitySlider.Value/100;
        void Visit(DependencyObject node)
        {
            // Button template backgrounds and their visual states are deliberately untouched.
            if(node is ButtonBase or Thumb or Image or ComboBox)return;
            DependencyProperty[] properties=node switch {
                Border=>[Border.BackgroundProperty],
                Panel=>[Panel.BackgroundProperty],
                TextBlock=>[TextBlock.BackgroundProperty],
                DataGrid=>[Control.BackgroundProperty,DataGrid.RowBackgroundProperty,DataGrid.AlternatingRowBackgroundProperty],
                Control=>[Control.BackgroundProperty],
                _=>[]
            };
            foreach(var property in properties){
                if(node.GetValue(property) is not Brush current)continue;
                var states=backgroundOpacityStates.GetOrCreateValue(node);
                if(!states.TryGetValue(property,out var state)){state=new();states[property]=state;}
                if(!ReferenceEquals(current,state.Applied)){state.Original=originalBackgroundBrushes.TryGetValue(current,out var original)?original:current;state.Applied=null;}
                if(state.Original==null)continue;
                double wanted=state.Original.Opacity*amount;
                if(ReferenceEquals(current,state.Applied)&&Math.Abs(current.Opacity-wanted)<.00001)continue;
                var brush=state.Original.CloneCurrentValue();brush.Opacity=wanted;if(brush.CanFreeze)brush.Freeze();
                originalBackgroundBrushes.Add(brush,state.Original);state.Applied=brush;node.SetCurrentValue(property,brush);
            }
            for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++)Visit(VisualTreeHelper.GetChild(node,i));
        }
        Visit(Frame);
    }
}
