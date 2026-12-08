namespace FishaoCompanion.Core;

public sealed record SaleRecommendation(string FishId,Variant Variant,int Quantity,Price? Current,PriceTrend History,decimal? Percent,bool Recommended,string Status)
{
    public decimal? Value=>Current is {} p?(decimal)p.Value*Quantity:null;
    public decimal? MaximumValue=>History.Maximum is {} m?(decimal)m*Quantity:null;
    public decimal? PotentialGain=>MaximumValue-Value;
}
/// <summary>Informational only. Complete observed history per variant, at least 3 distinct days spanning 2 days; 6h market cache freshness.</summary>
public static class SaleRecommendations
{
    public static int Threshold(int value)=>Math.Clamp(value,80,100);
    public static SaleRecommendation Evaluate(string id,Variant variant,int quantity,bool identified,IEnumerable<Price> prices,int threshold,DateTimeOffset now)
    {
        var rows=PriceHistory.Daily(prices.Where(p=>p.FishId==id&&p.Variant==variant&&p.Day<=DateOnly.FromDateTime(now.UtcDateTime)&&p.ObservedUtc<=now));
        var history=new PriceTrend(rows);var current=rows.LastOrDefault();var max=history.Maximum;
        decimal? percent=current!=null&&max is >0?100m*current.Value/max.Value:null;
        bool covered=rows.Length>=3&&rows[^1].Day.DayNumber-rows[0].Day.DayNumber>=2;
        string status=quantity<=0?"Stock nul":!identified||variant is not (Variant.Normal or Variant.Shiny)?"Identité non vérifiée":current==null||current.Value<0?"Prix inconnu":now-current.ObservedUtc>TimeSpan.FromHours(6)?"Prix ancien (> 6 h)":max is not >0?"Maximum inconnu ou nul":!covered?"Historique insuffisant (3 jours requis)":percent>=Threshold(threshold)?"Vente conseillée":"Sous le seuil";
        return new(id,variant,quantity,current,history,percent,status=="Vente conseillée",status);
    }
}
