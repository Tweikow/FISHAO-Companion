using System.Text.Json;
using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class GuidesTests
{
    private static GuideLibrary Read()=>JsonSerializer.Deserialize<GuideLibrary>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"guides.json")))!;
    [Fact]public void CatalogueIsValid(){var l=Read();l.Validate();Assert.Equal(10,l.Categories.Length);Assert.Equal(25,l.Articles.Length);Assert.All(l.Articles,a=>Assert.NotEmpty(a.Sections));}
    [Fact]public void AccentsAndCaseAreNormalized(){Assert.Equal(Read().SearchArticles("équipements").Select(x=>x.Id),Read().SearchArticles("ÉQUIPEMENTS").Select(x=>x.Id));}
    [Fact]public void UnknownArticleIsSafe()=>Assert.Null(Read().Find("removed-old-favorite"));
    [Fact]public void NoResultsAreExplicit()=>Assert.Empty(Read().SearchArticles("xyznotaguide123"));
    [Theory][InlineData("javascript:alert(1)")][InlineData("file:///private")][InlineData("https://evil.test/wiki")][InlineData("docs/../../secret")]
    public void ActiveOrForeignSourcesAreRefused(string source)=>Assert.False(GuideLibrary.SafeSource(source));
    [Fact]public void DuplicateIdsAreRefused(){var l=Read();Assert.Throws<InvalidDataException>(()=>(l with{Articles=[l.Articles[0],l.Articles[0]]}).Validate());}
    [Fact]public void EveryCategoryHasUsefulContent()=>Assert.All(Enumerable.Range(0,10),i=>Assert.True(Read().Articles.Count(x=>x.Category==i)>=2));
}
