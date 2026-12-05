using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public sealed class SaleOcrSuggestionTests
{
    private static readonly Fish[] Fish=[new("longhorn","Longhorn Cowfish",1,1,5,[],[],""),new("honeycomb","Honeycomb Cowfish",1,1,5,[],[],""),new("clown","Clownfish",1,1,5,[],[],"")];
    [Theory][InlineData("Longhom Cowfish","longhorn")][InlineData("Clownflsh","clown")][InlineData("Shiny Honeycomh Cowfish","honeycomb")]
    public void RanksOcrSuggestionsWithoutClaimingIdentity(string text,string id){var rows=SaleOcrSuggestions.Rank(text,Fish);Assert.Equal(id,rows[0].FishId);Assert.Equal(text.StartsWith("Shiny ")?Variant.Shiny:Variant.Normal,rows[0].Variant);}
    [Theory][InlineData("")][InlineData("fish")][InlineData("unknown object")]
    public void DoesNotSuggestUnrelatedNames(string text)=>Assert.Empty(SaleOcrSuggestions.Rank(text,Fish));
    [Fact] public void ApproximateConfirmationCannotBecomeSuccess(){var lines=new[]{new[]{new SaleWord("John's Bids for today",0,0,180,20)},new[]{new SaleWord("You've successfully sold your Longhom Cowfish!",20,100,400,20)}};var screen=JohnSaleVisual.Parse(lines,Fish);Assert.Equal(JohnScreenKind.Uncertain,screen.Kind);Assert.Null(screen.SuccessFishId);Assert.Single(SaleOcrSuggestions.Rank(screen.ExtractedName,Fish));}
}
