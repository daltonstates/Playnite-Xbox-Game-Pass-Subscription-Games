using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using SubscriptionLibraries.Core.Models;
using SubscriptionLibraries.Core.Services;
using SubscriptionLibraries.Core.Utilities;

namespace SubscriptionLibraries.Core.Providers;

public sealed class LunaProvider : ISubscriptionProvider
{
    public const string ProviderId = "amazon-luna";
    public const string ProviderName = "Amazon Luna";
    public const string GameIdPrefix = "sub:amazon-luna:";
    public const string Sitemap = "https://luna.amazon.com/sitemap.xml";
    private const string GameRoot = "https://luna.amazon.com/game/";
    private static readonly Regex GamePath = new(
        @"\Ahttps://luna\.amazon\.com/game/(?<slug>[a-z0-9-]+)(?:/(?<id>[A-Z0-9]{10}))?\z",
        RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    private static readonly Regex StructuredData = new(
        @"<script\b[^>]*\btype=[""']application/ld\+json[""'][^>]*>(.*?)</script>",
        RegexOptions.Singleline | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
    private static readonly Regex Image = new(
        @"<meta\s+property=""og:image""\s+content=""(https://m\.media-amazon\.com/images/[a-zA-Z0-9/._+-]+)""",
        RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));

    private readonly IHttpClientService http;

    public LunaProvider(IHttpClientService http)
    {
        this.http = http ?? throw new ArgumentNullException(nameof(http));
    }

    public static bool Supports(string region, string language) =>
        string.Equals(region, "US", StringComparison.OrdinalIgnoreCase) &&
        string.Equals(language, "en-US", StringComparison.OrdinalIgnoreCase);

    public string Id => ProviderId;
    public string Name => ProviderName;

    public async Task<IReadOnlyCollection<SubscriptionGame>> GetGamesAsync(
        CancellationToken cancellationToken = default)
    {
        var xml = await http.GetStringAsync(new Uri(Sitemap), cancellationToken).ConfigureAwait(false);
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var root = XElement.Parse(xml);
        if (root.Name != ns + "urlset")
        {
            throw new CatalogDataException("Unexpected Amazon Luna sitemap format.");
        }

        var pages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in root.Elements(ns + "url"))
        {
            var url = entry.Element(ns + "loc")?.Value.Trim();
            if (string.IsNullOrEmpty(url)) throw new CatalogDataException("Missing Luna sitemap URL.");
            if (!url!.StartsWith(GameRoot, StringComparison.Ordinal)) continue;
            var key = GameKey(url) ?? throw new CatalogDataException("Unexpected Luna game URL.");
            if (pages.TryGetValue(key, out var existing) && existing != url)
            {
                throw new CatalogDataException($"Conflicting Luna pages for {key}.");
            }
            pages[key] = url;
        }
        if (pages.Count == 0 || pages.Count > 1000)
        {
            throw new CatalogDataException("Unexpected Amazon Luna game count.");
        }

        // A missing page can mean a temporary outage. Only publish a complete snapshot.
        var games = new List<SubscriptionGame>();
        var entries = pages.ToArray();
        async Task<SubscriptionGame> ReadPageAsync(KeyValuePair<string, string> entry)
        {
            var uri = new Uri(entry.Value);
            var html = await http.GetStringAsync(uri, cancellationToken).ConfigureAwait(false);
            return ParseGame(entry.Key, uri, html);
        }

        const int batchSize = 4;
        for (var offset = 0; offset < entries.Length; offset += batchSize)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var batch = entries.Skip(offset).Take(batchSize).Select(ReadPageAsync);
            games.AddRange(await Task.WhenAll(batch).ConfigureAwait(false));
        }
        return games;
    }

    private static string? GameKey(string url)
    {
        var match = GamePath.Match(url);
        if (!match.Success) return null;
        return match.Groups["id"].Success
            ? match.Groups["id"].Value : "slug:" + match.Groups["slug"].Value;
    }

    public static bool IsGamePage(Uri? uri, string gameId)
    {
        if (uri is null || !uri.IsAbsoluteUri || uri.OriginalString != uri.AbsoluteUri) return false;
        var key = GameKey(uri.AbsoluteUri);
        return key is not null && string.Equals(GameIdPrefix + key, gameId, StringComparison.OrdinalIgnoreCase);
    }

    private static SubscriptionGame ParseGame(string key, Uri page, string html)
    {
        foreach (Match script in StructuredData.Matches(html))
        {
            var data = SafeJson.ParseToken(script.Groups[1].Value);
            if ((string?)data["@type"] != "VideoGame" || (string?)data["url"] != page.AbsoluteUri)
                continue;
            var name = ((string?)data["name"])?.Trim();
            if (string.IsNullOrWhiteSpace(name)) break;
            var image = Image.Match(html);
            return new SubscriptionGame
            {
                ProviderId = ProviderId,
                ProviderName = ProviderName,
                ProviderGameId = GameIdPrefix + key,
                Name = name!,
                Description = (string?)data["description"],
                StoreUri = page,
                ImageUri = image.Success ? new Uri(image.Groups[1].Value) : null,
                AccessPlatforms = SubscriptionPlatforms.Cloud,
                Platform = "Cloud"
            };
        }
        throw new CatalogDataException($"Could not verify the Amazon Luna game page for {key}.");
    }
}
