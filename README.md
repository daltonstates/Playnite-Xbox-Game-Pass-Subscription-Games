# Subscription Libraries for Playnite

**Browse Game Pass, Ubisoft+ PC, and Amazon Luna games beside the games you own in Playnite.** Choose your plan and update your library. The extension adds separate, clearly labeled catalog entries for subscription discovery.

These entries represent **regional catalog availability**, not games you own or proof that your account can play them. The extension does not sign in to a store, download or track installed games, or change records from your other Playnite libraries.

For example, if you own a game on Steam and it also appears in Game Pass, Playnite can show both entries. If it later leaves Game Pass, only this extension's Game Pass entry changes; your Steam entry stays as it was.

## What it does

- Imports PC and Xbox console Game Pass catalog games as separate, uninstalled entries with a **Game Pass** source, subscription tags, a Microsoft Store link, and available artwork and metadata.
- Optionally imports the verified US/en-US **Ubisoft+ PC** catalog with separate Classics and Premium selection. It excludes products without a clear tier, DLC, preorders, and unavailable products.
- Imports public Amazon Luna game pages with a browser Play action, descriptions and available artwork.
- Lets you choose a plan, PC or Xbox platforms, Xbox One or Series X|S generations, and a region. The default for new settings is **Xbox Game Pass Ultimate / PC games / United States**.
- Marks games that are leaving soon, have left the catalog, or no longer match your selected view. Newly detected additions can receive a temporary **Recently Added to Game Pass** tag.
- Offers a **Show active subscription games** menu filter, a per-game **Check Game Pass availability** action, and provider-specific **Refresh and Apply** actions that preview library changes.
- Opens an eligible PC game's product page from Playnite's **Install** button or right-click menu. Choose the Xbox app (default) or Microsoft Store once in settings, then choose **Install** in that app.

Ubisoft+ and Amazon Luna appear when **Region = US** and **Language = en-US**. Selecting **All catalogs** shows games across plans.

## Get started

Download the `.pext` installer attached to the [latest GitHub release](https://github.com/daltonstates/Playnite-Xbox-Game-Pass-Subscription-Games/releases/latest). You do not need to build from source. This project is not yet in Playnite's add-on browser.

1. Open the downloaded `.pext` file with Playnite, confirm installation, and restart Playnite.
2. Open **Add-ons > Extension settings > Libraries > Subscription Libraries**.
3. Leave Game Pass enabled. Choose your plan, the PC/Xbox games to show, and an Xbox generation if your view includes console games. Choose a region and language if the defaults do not fit you, then save.
4. To add Ubisoft+ PC, use US/en-US, enable it in the same settings page, and choose Classics or Premium. Save, then run **Update Game Library** for **Subscription Libraries**.
5. For cloud games, select US/en-US and enable **Amazon Luna (cloud gaming)**. Choose **Refresh and Apply Amazon Luna...** to preview the import, then confirm. You can enable Luna on its own.

## Play Amazon Luna games

Filter by **Source > Amazon Luna** and select **Play**. Playnite opens the game's page in your default browser. Sign in to Amazon there and start the stream. Playnite marks cloud entries as installed so the Play button is available. The default cleanup policy hides those entries when their pages leave the index.

The extension reads [Amazon's US sitemap](https://luna.amazon.com/sitemap.xml) and checks each listed game page for a matching title and URL. The first refresh can take a minute. The index can omit titles and include games outside your plan. Amazon checks your access when you open a game. Personal favorites, plan filters and downloadable Prime claims are outside this import.

## Choose a Game Pass view

Your plan and platform choices are independent. **PC Game Pass + Xbox-only** and **legacy Xbox Game Pass for Console + PC-only** produce empty views. The settings page points out these combinations and disables the Xbox generation control when it cannot affect the view.

The extension does not remove entries created by another Xbox or Game Pass plugin. If you use one, you may see duplicate titles until you disable that plugin's updates or manage its records yourself.

## Use it day to day

**Update Game Library** uses your saved settings and normally checks the catalog when its cache expires. The default cache lifetime is 24 hours. Changing only the plan or platform can reuse a fresh catalog; changing the region, language, or advanced catalog IDs requires a new one.

Use **Refresh and Apply...** in the extension settings or the Playnite **Subscription Libraries** menu when you want a fresh catalog now. It previews additions, hiding, and permanent removals before you confirm. When run from the settings dialog, confirming also saves the settings being applied, even if you later cancel that dialog. A normal library update applies your chosen cleanup policy without that preview.

The settings page shows the last checked game count with the plan, platform, region, language, and catalog verification time used to calculate it. After changing settings, refresh or update the library to get a count for the new view.

The **Show active subscription games** menu item temporarily filters Playnite to active entries from this extension. Right-click a single game and choose **Check Game Pass availability** for likely matches in your selected Game Pass view. Title matches are suggestions; the extension does not merge records.

Under **Preferred install app** in extension settings, choose **Xbox app** (default) or **Microsoft Store**. For an active Game Pass entry with PC access, use Playnite's **Install** button, right-click **Install**, or the **Subscription Libraries > Open ... page to install** action. The app opens the game's product page; you sign in and start the installation there. If that app is unavailable, change the preference. Console-only and unavailable entries do not offer this handoff. Playnite returns the catalog entry to **Not installed** after opening the page because the extension cannot verify the download or completion. Your installed game may appear separately through Playnite's Xbox integration.

For an active Ubisoft+ PC entry, those Install actions open its Ubisoft Store product page. Sign in to Ubisoft Connect and start the download there. The extension does not claim the game is installed after opening the page.

## Understand availability

| What you see | Meaning |
| --- | --- |
| **Access: Subscription** | The last verified catalog places the game in your selected plan and platform view. |
| **Leaving Game Pass** | A relevant public Leaving Soon collection includes it. The collection does not provide a dependable departure date. |
| **Access: Not in selected plan** or **Access: Outside selected platform** | You previously imported the game, but it is outside your current view. This does not mean it left Game Pass. |
| **Access: Excluded free-to-play** | Your optional free-to-play filter excluded a previously imported entry using clear Store pricing evidence. |
| **Access: Removed** | A verified refresh found that a previously cataloged game is no longer in the Game Pass collections. |
| **Access: Catalog unverified** | The extension is showing an older catalog after a failed or overdue verification. Treat availability as historical until refresh succeeds. |

Leaving Soon warnings come from the PC Game Pass feed for PC games and the Ultimate feed for console games. They appear only when that platform is in your selected view; the extension does not infer warnings for other plans or invent leaving dates. A game's first appearance after the initial catalog baseline can be marked as recently added; the first import is not treated as a batch of new releases.

### Choose what happens to unavailable entries

This setting applies only to entries owned by this extension, scoped to the affected provider, when a game leaves its catalog or falls outside your selected view:

| Setting | Result |
| --- | --- |
| **Keep and mark unavailable** | Leave the entry visible with its new status. |
| **Hide unavailable entries** | Hide it without deleting your play history or edits; show it again if it becomes eligible. Entries you hid yourself stay hidden. |
| **Remove unplayed entries; hide played/installed entries** (default for new settings) | Permanently remove eligible unplayed, uninstalled, idle entries. Hide played, installed, busy, or user-hidden entries instead. Removal loses edits to that Game Pass entry. |

The extension does not delete entries based on an unverified catalog. It also leaves records from Steam, Xbox, and other libraries untouched. If you manually delete one of its entries, Playnite's import exclusion prevents the extension from recreating it automatically.

## What the catalog can and cannot tell you

The extension reads Microsoft's public regional Game Pass collections and Store product metadata. It uses Microsoft product IDs to track entries and requires Windows evidence before labeling a game as available on PC. PC and console editions can have different IDs, so similar titles may appear as separate entries.

For Ubisoft+ PC, the extension reads Ubisoft's public US/en-US subscription catalog. Classics and Premium membership follows each product's explicit catalog label; the extension does not infer Xbox or PlayStation access from a PC product. Ubisoft+ game IDs are namespaced so a Ubisoft refresh cannot change an existing Game Pass entry.

It does **not** check your account, subscription payment, family sharing, trials, purchases, or personal entitlements. A catalog listing can include a free-to-play game or a game with plan-specific benefits; it does not prove that payment is required to play it. The optional free-to-play filter excludes only titles with clear zero-price evidence and leaves ambiguous ones visible. The install-page links are a handoff to Microsoft apps, not a Playnite-managed installation or game launch action.

The catalog endpoints are public-facing but are not guaranteed as a third-party API. If an endpoint fails, a previous cache can remain visible with **Catalog unverified** status; that fallback cannot add, hide, restore, or delete entries. The extension also rejects unexpectedly large catalog drops so an incomplete upstream response cannot trigger cleanup. See [architecture](docs/ARCHITECTURE.md) and the dated [research and live diagnostics](docs/RESEARCH.md) for source details and point-in-time counts.

Catalog requests send the selected market, language, public collection IDs, and public product IDs. The extension does not request credentials or store tokens.

## Troubleshooting

- **No games appear:** Confirm Game Pass is enabled, choose a compatible plan and platform, save, then update this extension's library. PC Game Pass does not include an Xbox console catalog.
- **An older entry is still visible:** Check your unavailable-entry policy. **Keep and mark unavailable** leaves it visible; the default policy removes eligible unplayed entries and hides played, installed, busy, or user-hidden entries. Saved choices from earlier versions are retained.
- **Catalog unverified or refresh failed:** Check the last error in settings and Playnite's logs. The old catalog remains visible, but library changes wait for a successful verification. Use **Refresh and Apply...** when connectivity returns.
- **A game is missing from your view:** Check the region, plan, platform, and Xbox generation. You can use the [catalog diagnostic tool](#catalog-diagnostic-tool) to inspect current source data.
- **The wrong country's catalog appears:** Set both Region and Language, save, then use **Refresh and Apply...**. Caches are separate by market and language.
- **Ubisoft+ is missing from settings:** Its catalog is currently verified only for Region **US** and Language **en-US**. Set both to those values to display the option.

## Build and package from source

The plugin targets Playnite 10.x with PlayniteSDK 6.17.0 and .NET Framework 4.6.2. It was validated against Playnite 10.60 at the 2026-09-16 research checkpoint. Building requires Windows and either Visual Studio 2022 with the .NET desktop workload and .NET Framework 4.6.2 targeting pack, or a .NET SDK that can build `net462` and `net8.0`.

From the repository root:

```powershell
dotnet restore .\SubscriptionLibraries.sln
dotnet build .\SubscriptionLibraries.sln -c Debug
dotnet test .\SubscriptionLibraries.Tests\SubscriptionLibraries.Tests.csproj -c Debug
```

The normal tests use local fixtures and do not contact Microsoft. To run the live integration test:

```powershell
$env:SUBSCRIPTIONLIBRARIES_RUN_LIVE_TESTS = '1'
dotnet test .\SubscriptionLibraries.Tests\SubscriptionLibraries.Tests.csproj -c Release --filter Category=Integration
```

To create an installable `.pext`, use PowerShell and Playnite's `Toolbox.exe`:

```powershell
.\build\pack.ps1 -Configuration Release -ToolboxPath 'C:\Path\To\Playnite\Toolbox.exe'
```

The package is written under `artifacts/`. You can omit `-ToolboxPath` if Playnite is installed in a standard location. For development, build Debug, add `SubscriptionLibraries/bin/Debug/net462` in Playnite's **Settings > For developers**, and restart Playnite after rebuilding the plugin.

### Playnite add-on listing and updates

The [listing manifest](manifests/SubscriptionLibraries.yaml) is ready for review when [Playnite accepts submissions](https://github.com/JosefNemec/PlayniteAddonDatabase#readme). The [installer manifest](manifests/installer.yaml) links each version to a GitHub release. Keep the extension ID stable so existing installations retain their settings.

For each release, match the project version to `extension.yaml`, then build and test the package. Add the newest package first in the installer manifest, including the required SDK version and release date. After publishing, verify both public URLs with Playnite Toolbox from the repository root.

```powershell
& $ToolboxPath verify Installer (Resolve-Path .\manifests\installer.yaml).Path
& $ToolboxPath verify Addon (Resolve-Path .\manifests\SubscriptionLibraries.yaml).Path
```

### Catalog diagnostic tool

The standalone tool inspects the live catalog without Playnite:

```powershell
dotnet run --project .\SubscriptionLibraries.CatalogTool -- --region US --language en-US --plan essential --selection both
```

Run it with `--help` for plan, platform, Xbox generation, rejected-product, JSON output, and advanced catalog ID options. The output includes selected-view counts, platform evidence, and missing metadata; live numbers change over time.

Run `dotnet run --project .\SubscriptionLibraries.CatalogTool -- --luna` to check the public Luna game pages and count titles with artwork.

For the verified Ubisoft+ PC feed, run `dotnet run --project .\SubscriptionLibraries.CatalogTool -- --ubisoft-us`. It checks full source pagination and reports the accepted Classics and Premium counts without changing Playnite.

## License

MIT. See [LICENSE](LICENSE).
