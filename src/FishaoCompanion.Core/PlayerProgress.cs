namespace FishaoCompanion.Core;

public static class PlayerProgress
{
    public static Profile Set(Profile profile,int level,long xp,long? required)
    {
        if(level is <1 or >10000)throw new ArgumentException("Le niveau doit être compris entre 1 et 10 000.");
        if(xp<0||required is <=0||required.HasValue&&xp>required.Value)throw new ArgumentException("L’XP doit être positive ou nulle et ne pas dépasser l’XP requise.");
        return profile with{Level=level,CurrentXp=xp,RequiredXp=required};
    }
    public static bool CanFarm(Area area,Profile player)=>(area.Level is not int level||level<=player.Level)&&
        (!area.Id.EndsWith("-tournament",StringComparison.Ordinal)||player.Level>=5)&&
        (!area.RequiresConfirmation||player.UnlockedAreas?.Contains(area.Id)==true);
    public static double? Percent(Profile player)=>player.RequiredXp is >0?100d*player.CurrentXp/player.RequiredXp.Value:null;
}
