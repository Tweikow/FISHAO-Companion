namespace FishaoCompanion.Core;

/// <summary>Observed prices and a constant current holding, never realized profit.</summary>
public sealed record MarketFinance(Price? Current,Price? Previous,PriceTrend Trend,int Quantity,int RecordedCatches)
{
    public decimal? StockValue=>Quantity==0?0:Current==null?null:(decimal)Current.Value*Quantity;
    public long? LastDifference=>Current==null||Previous==null?null:Current.Value-Previous.Value;
    public double? LastPercent=>LastDifference is long difference&&Previous?.Value is >0?100d*difference/Previous.Value:null;
    public decimal? StockPeriodChange=>Trend.Change is long change?(decimal)change*Quantity:null;
    public double? Position=>Current==null||Trend.Points.Length<2||Trend.Minimum==Trend.Maximum?null:
        ((double)Current.Value-Trend.Minimum!.Value)/(Trend.Maximum!.Value-(double)Trend.Minimum.Value);
    public static MarketFinance Build(IEnumerable<Price> history,int period,DateOnly today,int quantity,int recordedCatches)
    {
        if(quantity<0||recordedCatches<0)throw new ArgumentOutOfRangeException(nameof(quantity));
        var rows=PriceHistory.Daily(history);
        return new(rows.LastOrDefault(),rows.Length>1?rows[^2]:null,PriceHistory.Describe(rows,period,today),quantity,recordedCatches);
    }
}
