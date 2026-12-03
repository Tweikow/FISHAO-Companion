using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Core;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;

internal sealed class PlayerSettingsView:UserControl
{
    private readonly TextBox level,xp,required;
    private readonly Workspace model;
    private readonly TextBlock status=Text("",12,"#64DED4");
    internal PlayerSettingsView(Workspace model)
    {
        this.model=model;level=Input(model.Profile.Level.ToString());xp=Input(model.Profile.CurrentXp.ToString());required=Input(model.Profile.RequiredXp?.ToString()??"");
        var observed=model.Store.Get<LevelObservation?>("player-level-observation",null);
        var bar=new ProgressBar{Minimum=0,Maximum=100,Height=7,Value=observed?.Level==model.Profile.Level?observed.Percent:PlayerProgress.Percent(model.Profile)??0,Margin=new Thickness(0,0,0,12)};
        Content=Card(Text("Mon joueur",19,bold:true),Text(observed?.Level==model.Profile.Level?$"Dernière lecture en jeu : niveau {observed.Level} · {observed.Percent} % XP":"En attente d’une lecture stable du niveau dans le jeu.",12,"#64DED4"),Text("Réglage initial ou correction. Le niveau et le pourcentage d’XP sont ensuite lus dans la barre du jeu, au premier plan. Farm s’adapte aux nouveaux niveaux.",12,"#A8B9CA"),
            bar,new Expander{Header="Correction manuelle facultative",Content=Column(Text("Niveau"),level,Text("XP actuelle (saisie manuelle)"),xp,Text("XP requise (saisie manuelle facultative)"),required,
            Text("Les seuils d’XP par niveau ne sont pas publiés dans le guide officiel consulté. Le niveau est relu visuellement ; aucun seuil numérique d’XP n’est inventé.",11,"#A8B9CA"),
            Button("Enregistrer mon joueur",()=>{try{Save();bar.Value=observed?.Level==model.Profile.Level?observed.Percent:PlayerProgress.Percent(model.Profile)??0;status.Text=$"Niveau {model.Profile.Level} enregistré · "+(model.Profile.RequiredXp is long total?$"{model.Profile.CurrentXp:N0} / {total:N0} XP":"XP requise non renseignée");}catch(ArgumentException ex){status.Text=ex.Message;}},true))},status);
    }
    private void Save()=>model.SaveProfile(PlayerProgress.Set(model.Profile,(int)Integer(level.Text,"Niveau",1,10000),Integer(xp.Text,"XP actuelle"),string.IsNullOrWhiteSpace(required.Text)?null:Integer(required.Text,"XP requise",1)));
    internal void SaveValues(int newLevel,long currentXp,long? requiredXp){level.Text=newLevel.ToString();xp.Text=currentXp.ToString();required.Text=requiredXp?.ToString()??"";Save();}
}
