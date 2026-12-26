using SubscriptionLibraries.Core.Models;
using SubscriptionLibraries.Core.Providers;
using SubscriptionLibraries.Core.Services;
using Xunit;

namespace SubscriptionLibraries.Tests;

public sealed class LunaProviderTests
{
    private const string Page = "https://luna.amazon.com/game/sample/B012345678";
    private const string Root = "<urlset xmlns='http://www.sitemaps.org/schemas/sitemap/0.9'>";
    private const string Html = """
        <meta property="og:image" content="https://m.media-amazon.com/images/I/123.png">
        <script type="application/ld+json" data-react-helmet="true">
        {"@type":"VideoGame","name":"A \u0026 B","url":"https://luna.amazon.com/game/sample/B012345678","description":"Example"}
        </script>
        """;

    [Fact]
    public async Task UsesOnlyGamePagesAndKeepsStableIdsAcrossSlugChanges()
    {
        var sitemap = Root + "<url><loc>https://luna.amazon.com/plans</loc></url>" +
            $"<url><loc>{Page}</loc></url><url><loc>{Page}</loc></url></urlset>";
        var transport = new RecordingTransport(uri => uri.AbsoluteUri == LunaProvider.Sitemap
            ? sitemap : Html);
        var game = Assert.Single(await new LunaProvider(transport).GetGamesAsync());
        Assert.Equal(2, transport.Requests.Count);
        Assert.Equal("sub:amazon-luna:B012345678", game.ProviderGameId);
        Assert.Equal("A & B", game.Name);
        Assert.Equal(Page, game.StoreUri?.AbsoluteUri);
        Assert.Equal("https://m.media-amazon.com/images/I/123.png", game.ImageUri?.AbsoluteUri);
        Assert.Equal(SubscriptionPlatforms.Cloud, game.AccessPlatforms);
        Assert.Empty(game.PlanPlatforms);

        var renamed = Assert.Single(await new LunaProvider(new RecordingTransport(uri =>
            (uri.AbsoluteUri == LunaProvider.Sitemap ? sitemap : Html).Replace("/sample/", "/new/")))
            .GetGamesAsync());
        Assert.Equal(game.ProviderGameId, renamed.ProviderGameId);
    }

    [Fact]
    public async Task SupportsSlugOnlyGamePages()
    {
        const string slug = "https://luna.amazon.com/game/fortnite";
        var game = Assert.Single(await new LunaProvider(new RecordingTransport(uri =>
            uri.AbsoluteUri == LunaProvider.Sitemap
                ? $"{Root}<url><loc>{slug}</loc></url></urlset>"
                : Html.Replace(Page, slug))).GetGamesAsync());
        Assert.Equal("sub:amazon-luna:slug:fortnite", game.ProviderGameId);
    }

    [Theory]
    [InlineData("https://luna.amazon.com/game/other/B000000000", "<html>Loading</html>")]
    [InlineData("https://luna.amazon.com/game/other/B000000000", Html)]
    [InlineData("https://luna.amazon.com/game/other/B012345678", Html)]
    [InlineData("https://luna.amazon.com/game/../settings", Html)]
    public async Task RejectsPartialOrConflictingCatalogs(string other, string response)
    {
        var transport = new RecordingTransport(uri => uri.AbsoluteUri switch
        {
            LunaProvider.Sitemap => $"{Root}<url><loc>{Page}</loc></url><url><loc>{other}</loc></url></urlset>",
            Page => Html,
            _ => response
        });
        await Assert.ThrowsAsync<CatalogDataException>(() => new LunaProvider(transport).GetGamesAsync());
    }

    [Theory]
    [InlineData(Page, true)]
    [InlineData("https://luna.amazon.com/game/updated/B012345678", true)]
    [InlineData("https://luna.amazon.com/game/sample/B012345679", false)]
    [InlineData("https://luna.amazon.com.example.org/game/sample/B012345678", false)]
    [InlineData("https://luna.amazon.com/game/sample/B012345678?next=elsewhere", false)]
    [InlineData("file:///C:/sample.exe", false)]
    public void ValidatesLaunchPageAgainstTheImportedId(string url, bool expected) =>
        Assert.Equal(expected, LunaProvider.IsGamePage(new Uri(url), "sub:amazon-luna:B012345678"));

    [Theory]
    [InlineData("US", "en-US", true)]
    [InlineData("uk", "en-GB", false)]
    [InlineData("US", "es-US", false)]
    public void RestrictsImportsToVerifiedLocale(string market, string language, bool expected) =>
        Assert.Equal(expected, LunaProvider.Supports(market, language));
}
