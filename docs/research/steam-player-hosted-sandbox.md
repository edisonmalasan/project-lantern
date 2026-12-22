# Player-hosted sandbox games on Steam: market, technology and ideas

Research date: **2026-12-22**. Live Steam numbers were read that day at about 13:48–13:56 UTC, during the Steam Winter Sale.

## Summary

**The short version.** Letting a player's own PC act as the server is normal, proven and cheap. It is not the reason people buy a game. They buy a funny or absorbing thing to do with friends, and hosting is the plumbing.

**What I found**

1. **Small teams can win here.** MECCHA CHAMELEON, reported as a two-person project, says it sold [over 20 million copies](https://store.steampowered.com/news/app/4704690/view/1840944183772986). RV There Yet?, which its makers call an [8-week game-jam game](https://store.steampowered.com/news/app/3949040/view/1814309641437263), passed [4.5 million](https://store.steampowered.com/news/app/3949040/view/1818752592135742).
2. **Most games do not win.** Steam was [heading past 34,000 new releases in 2026](https://egamers.io/steam-replay-2026-data-2026-releases-got-just-10-of-playtime-while-new-games-on-steam-passed-34000/), yet games released this year took [only 10% of playtime](https://notebookcheck.net/Steam-Replay-2026-is-live-as-new-games-take-just-10-of-playtime.1480923.0.html). Experienced studios miss too: Anymaker, from the makers of Stormworks, had 436 reviews and 58% positive.
3. **Friend groups are the customer.** In a GameDiscoverCo survey of engaged Steam players, 37% of co-op players [always play with the exact same group](https://newsletter.gamediscover.co/p/how-do-steam-fans-think-about-playing). Only 19.6% mainly play with people met through matchmaking.
4. **The classic hosting complaint is "the host is offline, so we can't play".** You can reduce it by letting friends pass the world save between them, and by offering a separate server program later.
5. **Steam supplies the hard networking parts.** Its relay hides players' addresses and avoids most router problems. It does not stop cheating, fix desync or save your world.

**Recommendation (my judgement).** Prototype **Repair Yard** first: 1–4 friends run a scrapyard workshop, taking strange machines apart and putting them back together. Keep **Storm Shelter** as the backup: friends build a shelter from junk, then a storm tests it. Test cheaply before committing.

**Biggest risks**

- Nobody notices the game. This is the most likely failure.
- Physics looks different on each player's screen (desync). This is the main technical risk in both top ideas.
- Building too much. Large survival worlds are poor first projects for a small team.
- Lost or stuck saves, which destroy trust.

> **High-selling examples do not predict sales for a new game.** The hits below are visible because they won. Use them to learn what players respond to, not to forecast revenue.

### Assumptions

Team size, budget, engine, skills and genre are unknown. I assumed a solo developer or a team of up to about four, a limited budget, PC first, and 2–8 friends per session. If any of that is wrong, the ranking in section 5 could change.

### How to read the evidence

- **Live numbers.** Prices, dates and developers come from Steam's `appdetails` and `IStoreBrowseService/GetItems` endpoints. Review totals come from `GetItems`, because `appreviews` redirected to the store home page from this network.
- **"Online now"** is one reading of `GetNumberOfCurrentPlayers`, not a daily peak.
- **Prices** are US list prices, before the sale discount.
- **"Players" is not "copies sold".** I keep the developer's own word.
- **Estimate** marks third-party guesses. **Unverified** marks things I could not confirm.

---

## 1. Market

### 1a. Games that did well

Reviews, prices and "online now" are from the Steam endpoints above. Each game name links to its store page.

| Game | Released (first / 1.0) | List price | Reviews, % positive | Online now | Sales or players | Team | Hosting | Mods |
|---|---|---|---|---|---|---|---|---|
| [Garry's Mod](https://store.steampowered.com/app/4000/) | 2006 | $9.99 | 1,106,307 · 96% | 24,517 | [25,560,290 copies](https://gamesradar.com/platforms/pc-gaming/garrys-mod-dev-says-he-didnt-want-to-sell-it-originally-because-no-one-would-pay-for-it-25-million-copies-later-he-admits-he-was-wrong) (Garry Newman, Nov 2024) | Unverified | [Multiplayer servers, online and LAN](https://store.steampowered.com/app/4000/) | Workshop |
| [Terraria](https://store.steampowered.com/app/105600/) | 2011 | $9.99 | 1,255,429 · 97% | 45,447 | [70M, of which 39.6M on PC](https://pcgamer.com/games/survival-crafting/terraria-devs-reveal-the-games-average-playtime-on-pc-is-over-100-hours-as-it-passes-70-million-copies-sold) (May 2026) | Unverified | Online co-op; exact model unverified | Workshop; tModLoader has [over 10,000 mods](https://store.steampowered.com/news/app/105600/view/1850460852986815) |
| [Valheim](https://store.steampowered.com/app/892970/) | Feb 2021 / Sep 2026 | $29.99 | 504,246 · 93% | 21,297 | [12M copies](https://gamedeveloper.com/business/-i-valheim-i-has-crafted-12-million-sold-copies) (Embracer, about 2023) | [16 at the studio, 8 on Valheim](https://automaton-media.com/en/interviews/valheim-developers-continue-to-work-with-only-8-team-members-we-ask-them-why-they-stick-to-small-scale-development-amid-growing-competition/) | Host's PC or [dedicated server](https://store.steampowered.com/news/app/892970/view/1846651706676865); 1–10 players | No Workshop listed |
| [Palworld](https://store.steampowered.com/app/1623730/) | Jan 2024 / Jul 2026 | $29.99 | 433,662 · 94% | 70,614 | [40M players](https://store.steampowered.com/news/app/1623730/view/1836506165579541) (not copies) | Unverified | [Co-op up to 4; dedicated server up to 32](https://store.steampowered.com/app/1623730/) | Workshop |
| [Enshrouded](https://store.steampowered.com/app/1203620/) | Jan 2024 / Oct 2026 | $39.99 | 108,513 · 86% | 15,948 | [6M players](https://store.steampowered.com/news/app/1203620/view/1850460853002787) | Unverified | Host's PC or [dedicated](https://store.steampowered.com/news/app/1203620/view/1846651706674432); up to 16 | No Workshop listed |
| [Satisfactory](https://store.steampowered.com/app/526870/) | Early Access year unverified / Sep 2024 | $39.99 | 240,941 · 97% | 17,144 | [5M copies](https://www.pcgamesinsider.biz/news/74222/satisfactory-has-sold-over-five-million-copies/) (Jan 2024) | Unverified | Host's PC or dedicated; [4 officially supported](https://satisfactory.wiki.gg/wiki/Multiplayer) | Community mods |
| [Core Keeper](https://store.steampowered.com/app/1621690/) (2D) | Mar 2022 / Aug 2024 | $19.99 | 52,217 · 92% | 5,129 | [1M sales](https://store.steampowered.com/news/app/1621690/view/4474904295755187204) (Jun 2022) | Unverified | Online co-op or [your own dedicated server](https://store.steampowered.com/app/1621690/); 1–8 | [Mods supported](https://store.steampowered.com/news/app/1621690/view/1852363463723953) |
| [Abiotic Factor](https://store.steampowered.com/app/427410/) | May 2024 / Jul 2025 | $34.99 | 44,262 · 95% | 2,356 | [600,000 copies](https://store.steampowered.com/news/app/427410/view/5963414363385402536) (Aug 2024); later ["1.4 million scientists"](https://store.steampowered.com/news/app/427410/view/1808601382461602) | Unverified | [Peer-to-peer](https://store.steampowered.com/news/app/427410/view/1806698490763786) or [dedicated](https://store.steampowered.com/news/app/427410/view/1832700592785032); 1–6 | [Official support](https://store.steampowered.com/news/app/427410/view/1851729137112000) |
| [The Planet Crafter](https://store.steampowered.com/app/1284190/) | Mar 2022 / Apr 2024 | $23.99 | 71,381 · 96% | 5,411 | [1M copies](https://store.steampowered.com/news/app/1284190/view/5746109972566934436) (Jun 2024) | [6](https://store.steampowered.com/news/app/1284190/view/5746109972566934436) | [Host's PC only; no dedicated server at 1.0](https://store.steampowered.com/news/app/1284190/view/5762993398269383075) | No Workshop listed |
| [Necesse](https://store.steampowered.com/app/1169040/) (2D) | Dec 2019 / Oct 2025 | $14.99 | 25,115 · 92% | 972 | [1M copies](https://store.steampowered.com/news/app/1169040/view/5410576585150332912) (Dec 2023) | [Began as a hobby project](https://store.steampowered.com/news/app/1169040/view/5410576585150332912); headcount unverified | Co-op or [dedicated](https://store.steampowered.com/news/app/1169040/view/1816849002010901) | [Mods supported](https://store.steampowered.com/news/app/1169040/view/1850460853000008) |
| [Lethal Company](https://store.steampowered.com/app/1966720/) | Oct 2023 (Early Access) | $9.99 | 412,669 · 96% | 3,131 | No developer figure found. Estimate: [about 10M](https://gamedeveloper.com/business/lethal-company-sold-an-estimated-10-million-copies) (Jan 2024) | [Solo](https://gameworldobserver.com/2023/11/16/lethal-company-sales-640k-copies-57k-ccu-new-indie-hit-zeekerss) | [Host and clients](https://store.steampowered.com/news/app/1966720/view/1828894815563326) | [Community mods](https://store.steampowered.com/news/app/1966720/view/1828894815563326) |
| [R.E.P.O.](https://store.steampowered.com/app/3241660/) | Feb 2025 (Early Access) | $9.99 | 360,531 · 96% | 29,147 | No developer figure found. [Early 2025 estimates](https://wnhub.io/news/indie/item-47358) ran from 1.5M to 3.1M | Headcount unverified | Online co-op up to 6; exact model unverified | [Workshop not planned](https://store.steampowered.com/news/app/3241660/view/1826362059924100) |
| [Schedule I](https://store.steampowered.com/app/3164500/) | Mar 2025 (Early Access) | $19.99 | 297,567 · 97% | 7,943 | No developer figure found. Estimate: [8M](https://www.gamingamigos.com/post/schedule-1-reportedly-sold-8-million-copies) (May 2025) | [Solo at launch](https://www.pcgamer.com/games/life-sim/schedule-1-developer-tvgs-is-an-actual-game-studio-now-with-an-office-desks-and-a-new-guy-named-rob-by-the-end-of-the-year-there-will-likely-be-4-people-working-on-schedule-1), [growing toward 4](https://store.steampowered.com/news/app/3164500/view/1819386365124991) | [Host and non-host clients](https://store.steampowered.com/news/app/3164500/view/1811772772305948) | [Planned](https://store.steampowered.com/news/app/3164500/view/1827626365752067) |
| [PEAK](https://store.steampowered.com/app/3527290/) | Jun 2025 | $7.99 | 321,772 · 94% | 16,122 | [2M in 9 days](https://store.steampowered.com/news/app/3527290/view/1803527891478230); later [11M](https://www.gamesradar.com/games/co-op/after-a-few-months-of-work-led-to-11-million-copies-sold-on-steam-peak-devs-embrace-what-many-companies-refuse-to-learn-were-not-going-to-continually-have-a-graph-go-up/) (press) | Two studios; [mostly built in a 4-week jam](https://www.pcgamer.com/games/sim/peak-devs-say-the-hit-comedy-climber-was-pitched-in-a-swedish-hot-tub-and-developed-in-a-frantic-4-week-korean-game-jam-we-brought-our-computers-to-an-airbnb-in-hongdae-and-locked-tf-in-for-a-month) | [Lobby host](https://store.steampowered.com/news/app/3527290/view/1822556746169760); 4 players | [Community mods; chose not to use Workshop](https://store.steampowered.com/news/app/3527290/view/1840310314354680) |
| [RV There Yet?](https://store.steampowered.com/app/3949040/) | Oct 2025 | $7.99 | 79,612 · 90% | 2,909 | [4.5M units](https://store.steampowered.com/news/app/3949040/view/1818752592135742) (Dec 2025) | Headcount unverified; [8-week jam](https://store.steampowered.com/news/app/3949040/view/1814309641437263) | [Uses Steam's relay](https://store.steampowered.com/news/app/3949040/view/1816849002009947); 4 players | None listed |
| [MECCHA CHAMELEON](https://store.steampowered.com/app/4704690/) | Jun 2026 | $5.99 | 104,566 · 89% | 3,691 | [20M units](https://store.steampowered.com/news/app/4704690/view/1840944183772986) (Aug 2026) | [Reported as 2](https://www.windowscentral.com/gaming/the-viral-hit-of-2026-has-sold-15-million-copies-in-a-month-on-steam-costs-usd5-and-was-made-by-2-people) | [Player host; 2–10 recommended](https://store.steampowered.com/app/4704690/) | Workshop |
| [Teardown](https://store.steampowered.com/app/1167630/) | Oct 2020 / Apr 2022 | $29.99 | 130,420 · 95% | 3,040 | [Over 1M players](https://store.steampowered.com/news/app/1167630/view/5125698536855105539) (Mar 2023) | Unverified | [Player host, no dedicated servers](https://blog.voxagon.se/2026/03/13/teardown-multiplayer.html); up to 12, [added Mar 2026](https://store.steampowered.com/news/app/1167630/view/1826992588592355) | Workshop |

Useful comparisons:

- [People Playground](https://store.steampowered.com/app/1118200/): 303,066 reviews at 97%, $9.99, Workshop. Its store page lists **no multiplayer**, so physics toys can sell without it.
- [Supermarket Together](https://store.steampowered.com/app/2709570/): free, up to 16 players, 102,973 reviews at 94%.
- [Moon Sweepers](https://store.steampowered.com/app/5335510/): released 2026-10-23, $8.99, up to 16 players. 19,990 reviews at 82%, and 19,186 online now.
- [Scrap Mechanic](https://store.steampowered.com/app/387990/): [3 million copies](https://store.steampowered.com/news/app/387990/view/1839676055886007) over ten years.
- [How to Fish](https://store.steampowered.com/app/4001890/): $7.99, [10 million players in two months](https://store.steampowered.com/news/app/4001890/view/1846018067940683).

### 1b. Games that struggled, failed or lost their players

| Game | On 2026-12-22 | Why |
|---|---|---|
| [Nightingale](https://store.steampowered.com/app/1928980/) | 15,393 reviews, 65%; 80 online | Launched [online-only, even for solo play](https://www.nme.com/news/nightingale-focusing-on-offline-mode-after-rocky-early-access-launch-3592027). Its CEO said it was not ["commercially successful enough"](https://www.pcgamer.com/games/survival-crafting/despite-making-significant-changes-to-survival-game-nightingale-developer-inflexion-games-says-it-hasnt-been-commercially-successful-enough-to-avoid-dozens-of-layoffs) to keep the studio at its size. It later [dropped its own servers](https://store.steampowered.com/news/app/1928980/view/1805065414336638), noting that many people used them to play alone |
| [Plasma](https://store.steampowered.com/app/1409160/) | 1,187 reviews, 90%; 4 online | An engineering sandbox. The developers wrote that it ["totally failed as a commercial project"](https://store.steampowered.com/news/app/1409160/view/5741605105604703457) and made it free. **Good reviews did not save it** |
| [Anymaker](https://store.steampowered.com/app/4435340/) | 436 reviews, 58%; 49 online | A builder sandbox from the studio behind [Stormworks](https://store.steampowered.com/app/573090/) (55,506 reviews). No stated cause. In Early Access since Sep 2026, so it may recover |
| [Main Assembly](https://store.steampowered.com/app/1078920/) | 1,007 reviews, 83%; 2 online | Robot-building sandbox. No developer explanation found |
| [Crashout Crew](https://store.steampowered.com/app/3583210/) | 1,245 reviews, 94%; 22 online | From PEAK co-developer Aggro Crab, with [over 100,000 wishlists](https://www.gamesradar.com/games/co-op/after-a-few-months-of-work-led-to-11-million-copies-sold-on-steam-peak-devs-embrace-what-many-companies-refuse-to-learn-were-not-going-to-continually-have-a-graph-go-up/) before launch. Far smaller than PEAK at the same price |
| [s&box](https://store.steampowered.com/app/590830/) | 14,746 reviews, 62%; 2,955 online | From the makers of Garry's Mod, and listed as free. Even the original studio finds a successor hard |
| [Bandit Trap](https://store.steampowered.com/app/2982360/) | 28 reviews; 0 online | One trap-setter against a team. Too few reviews to judge quality; the problem is reach |
| [Haul Yeah!](https://store.steampowered.com/app/3091040/) | 21 reviews, 28% | Physics delivery game. One week old, so an early reading |

**Hits also fade.** Windrose announced [2 million copies](https://store.steampowered.com/news/app/3041230/view/1832700592789857) and [over 200,000 players online at once](https://store.steampowered.com/news/app/3041230/view/1830163047264252) in spring 2026. It had 1,487 online in my reading. That compares one weekday reading with a launch peak, but the drop is large. Player hosting helps here: you have no large server bill after the crowd leaves.

**The base rate is harsh.** SteamDB data [reported by 80.lv](https://80.lv/articles/steam-earned-usd16b-in-2025-but-nearly-half-of-19-000-games-got-under-10-reviews) shows nearly half of about 19,000 games released in 2025 got fewer than 10 reviews. I read this through a search result, not the page itself.

---

## 2. What works, and what players complain about

### What the successes share

These are patterns I see in the table, not proven causes.

- **One sentence explains the fun.** "Paint yourself to blend in." "Drive one RV together."
- **Failure is funny.** Physics and voice chat turn mistakes into stories and clips.
- **The price suits a group.** One survey respondent said prices [below $10 or $5](https://newsletter.gamediscover.co/p/how-do-steam-fans-think-about-playing) help more of the group join. The survey also found that lack of time is still the key barrier.
- **Two shapes work.** Short party games at $6–10 can sell fast, then fade. Deep crafting worlds at $15–40 tend to last longer and take years to build.
- **Most can be played alone.** Nightingale's launch shows how much this matters.

Three co-op games under $10 made GameDiscoverCo's 2026 top 10 by [estimated units](https://indietooling.com/posts/cheap-coop-steam-top-10-2026): MECCHA CHAMELEON, How to Fish and Gamble With Your Friends.

### Hosting complaints and practical answers

The right-hand column is my advice unless it links to a source.

| Problem | Evidence | What to do |
|---|---|---|
| **Host leaves, world goes offline** | Nightingale's own guide says a listen server is [unavailable once the host logs off](https://store.steampowered.com/news/app/1928980/view/1811772772547667). Players ask about it for [Valheim](https://steamcommunity.com/app/892970/discussions/0/3106891514137788821/), [Palworld](https://steamcommunity.com/app/1623730/discussions/0/4132682727131797667/) and [Enshrouded](https://steamcommunity.com/app/1203620/discussions/0/4206994023679502424/) | Design around sessions; let trusted friends hold a copy of the world; add a dedicated server later |
| **Save belongs to the host** | Palworld players struggled to [hand a world to a friend](https://steamcommunity.com/app/1623730/discussions/0/4132683013933079090/), because the new host got the old host's character (early 2024; may be fixed) | From day one, identify every character by Steam ID and never treat the host's as special |
| **Save corruption** | Windrose found rare corruption, more often with [Steam Cloud across several PCs](https://store.steampowered.com/news/app/3041230/view/1830163047263736), and added up to 30 automatic backups | Automatic backups, safe writes and a visible "restore" button |
| **Connection and router (NAT) failures** | Windrose saw [direct connections blocked by routers, providers and firewalls](https://store.steampowered.com/news/app/3041230/view/1831432155567170) and added a forced-relay option. Abiotic Factor added a [NAT compatibility setting](https://store.steampowered.com/news/app/427410/view/1806698490763786) | Use Steam's relay by default; show connection status in the menu, as [RV There Yet?](https://store.steampowered.com/news/app/3949040/view/1816849002009947) does |
| **Desync** | PEAK [disabled its rising lava](https://store.steampowered.com/news/app/3527290/view/1807966710826634) for a time because it differed between players. Schedule I has fixed several [non-host mismatches](https://store.steampowered.com/news/app/3164500/view/1811772772305948) | Let the host decide all important results; limit moving objects |
| **Too much data** | Schedule I's developer said many connection issues were [likely due to exceeded bandwidth limits](https://store.steampowered.com/news/app/3164500/view/1815034432980586) | Set a data budget per player and test it early |
| **Cheating and griefing** | Unity warns that a listen server is a [single point of failure if the host is compromised](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.5/manual/terms-concepts/network-topologies.html). RV There Yet? [added bans for trolls](https://store.steampowered.com/news/app/3949040/view/1817483467047861). Moon Sweepers [added kick and ban](https://store.steampowered.com/news/app/5335510/view/1847286114039880) the day after launch | Make friends-only co-op the core; ship kick and ban at launch; avoid ranked play |

I did not count how often each complaint appears in reviews. These are documented examples, not a measured ranking.

---

## 3. Steam mechanics that affect sales

| Topic | What the source says | What it means for you |
|---|---|---|
| **Entry fee** | [$100 per game](https://partner.steamgames.com/doc/gettingstarted/appfee), non-refundable, recouped after $1,000 of adjusted gross revenue | Cheap to enter, so competition is huge |
| **Revenue share** | Developers keep [75% of earnings beyond $10M and 80% beyond $50M](https://steamcommunity.com/groups/steamworks/announcements/detail/1697191267930157838). Steam's 30% cut below that is [widely reported](https://www.geekwire.com/2018/valves-new-steam-revenue-sharing-tiers-spur-controversy-among-indie-game-developers/) | A $9.99 sale leaves about $6.99 before tax, refunds and lower regional prices (my arithmetic) |
| **Tags** | [At least 5 required, up to 20 recommended](https://partner.steamgames.com/doc/store/tags); only the top 20 affect visibility | Choose accurate, specific tags and order them carefully |
| **Wishlists** | [Mostly not a factor](https://partner.steamgames.com/doc/marketing/visibility) in Steam's algorithm, except in places such as Popular Upcoming. They can trigger [emails at release and at discounts of 20% or more](https://partner.steamgames.com/doc/marketing/wishlist) | A wishlist is a reminder to a real person, not a ranking trick |
| **Visibility** | [Purchases and play matter](https://partner.steamgames.com/doc/marketing/visibility). Page traffic and conversion rate do not. Review score mostly does not, provided it stays at 40% or above | You must bring the first crowd yourself |
| **Languages** | Steam is [more likely to show a game](https://partner.steamgames.com/doc/marketing/visibility) to people whose language it supports | Low-text games are cheaper to translate |
| **Next Fest** | A week in [February, June and October](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest). Each game may join **once**, before release, with a public demo submitted at least 3 weeks ahead | Do not spend your one entry on a rough demo |
| **Early Access** | The game must be [playable and worth its current price](https://partner.steamgames.com/doc/store/earlyaccess). Make no specific promises about the future, and do not rely on it as your only funding | Good for a sandbox that already works, not for an untested idea |
| **Second launch** | Leaving Early Access is [treated like a first full release](https://partner.steamgames.com/doc/marketing/visibility) | You get another launch moment |
| **Regional pricing** | [37 currencies and 4 region groups](https://partner.steamgames.com/doc/store/pricing), with conversion tools that include purchasing power | Review the suggestions instead of converting straight from dollars |
| **Workshop** | [Fairly advanced to integrate](https://partner.steamgames.com/doc/features/workshop), and you must plan for malicious content | Add it once players want to build. Prefer data files over running players' code |

A Next Fest demo can work: Windrose reported [over 800,000 demo players and 1.5 million wishlists](https://store.steampowered.com/news/app/3041230/view/1827626365763884) before launch. That is an outlier.

---

## 4. Can a player's game act as the server?

**Yes.** Teardown does exactly this. Its creator writes that it [does not use dedicated servers; the hosting player also acts as the server](https://blog.voxagon.se/2026/03/13/teardown-multiplayer.html).

### Three terms to know

- **Listen server:** one player's game runs the world and also plays in it. It costs you nothing to run, but it is gone when that player quits.
- **Dedicated server:** a separate program with no player attached. The world can stay up all day, but someone must run it.
- **Host migration:** when the host leaves, another player takes over without ending the session.

### What Steam provides

- **Relay (Steam Datagram Relay).** It carries [both peer-to-peer and dedicated-server traffic](https://partner.steamgames.com/doc/features/multiplayer/steamdatagramrelay), hides IP addresses, and encrypts and authenticates traffic. It is only for games distributed on Steam. Players on other stores can use it under conditions, with no permanent guarantee. The page states no fee; confirm this in your Steamworks agreement.
- **Networking Sockets.** This is the connection interface. Players can connect [by identity through the relay](https://partner.steamgames.com/doc/api/ISteamNetworkingSockets) instead of by IP address, which should avoid manual router setup. An [open-source version](https://github.com/ValveSoftware/GameNetworkingSockets) exists, without access to Valve's network.
- **Lobbies.** A meeting room for invitations, holding [up to 250 users; most games have 2–16](https://partner.steamgames.com/doc/features/multiplayer/matchmaking). **250 is a lobby limit, not a promise that your game can run 250 players.**
- **Dedicated servers.** You can let the community [host them](https://partner.steamgames.com/doc/features/multiplayer/game_servers) and [download them without a Steam login](https://partner.steamgames.com/doc/sdk/uploading/distributing_gs).

### Host migration is only partly solved

Steam [automatically picks a new lobby owner](https://partner.steamgames.com/doc/api/ISteamMatchmaking) when the owner leaves. That moves the *room*, not the *world*. You must still copy positions, inventories and half-finished actions. Void Crew offers host migration, and was [still fixing bugs in it](https://store.steampowered.com/news/app/1063420/view/1851729137133191) in December 2026.

**My advice:** start with "save, return to the lobby, a friend re-hosts". It is far simpler than seamless migration and removes most of the pain.

### Player counts that are documented

| Source | Figure |
|---|---|
| [Windrose](https://store.steampowered.com/app/3041230/) | Up to 8, but recommends **up to 4** for performance |
| [Palworld](https://store.steampowered.com/app/1623730/) | 4 in co-op, 32 on a dedicated server |
| [Satisfactory](https://satisfactory.wiki.gg/wiki/Multiplayer) | 4 officially supported; no hard limit on PC |
| [The Planet Crafter](https://store.steampowered.com/news/app/1284190/view/5762993398269383075) | No fixed maximum; depends on the host's PC and connection |
| [Teardown](https://store.steampowered.com/app/1167630/) | Up to 12 |
| [Unity Relay](https://docs.unity.com/en-us/relay/limitations) | Up to 150 joining a host, with a warning about the load on that host |
| [Godot ENet](https://docs.godotengine.org/en/stable/classes/class_enetmultiplayerpeer.html) | Accepts up to 4,095 clients, though the achievable number "may be far lower" |

**Plan for 4 and test at 8.** Teardown budgets [around one Mbit per client](https://blog.voxagon.se/2026/03/13/teardown-multiplayer.html), so a full 12-player game could need roughly 11 Mbit/s of upload from the host (my arithmetic: 11 clients × 1).

**Physics warning.** Teardown's first experiment sent changed world data and [choked the connection](https://blog.voxagon.se/2026/03/13/teardown-multiplayer.html). Serious work began in late 2022 and shipped in March 2026, including almost three months just to merge it into the existing game. Build multiplayer in from the start, and avoid free-form destruction.

### Engines

| | Unity | Unreal Engine | Godot |
|---|---|---|---|
| **Player as server** | [Yes](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.5/manual/terms-concepts/network-topologies.html), through Netcode for GameObjects (NGO), meant for [smaller player counts and simpler logic](https://docs.unity.com/en-us/multiplayer/netcode/netcode) | [Yes, built in](https://dev.epicgames.com/documentation/en-us/unreal-engine/networking-overview-for-unreal-engine) | [Yes](https://docs.godotengine.org/en/stable/tutorials/networking/high_level_multiplayer.html), through the high-level multiplayer API |
| **Dedicated server** | [Yes](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.5/manual/terms-concepts/network-topologies.html) | Yes, but ["more expensive and challenging to configure"](https://dev.epicgames.com/documentation/en-us/unreal-engine/networking-overview-for-unreal-engine) | Not verified |
| **Steam connection** | Unity offers its own [Relay](https://docs.unity.com/en-us/relay/relay-servers); Steam add-ons not verified | Official [Steam Sockets plugin](https://dev.epicgames.com/documentation/en-us/unreal-engine/using-steam-sockets-in-unreal-engine) with NAT traversal | Community add-on: [GodotSteam](https://godotsteam.com/classes/multiplayer_peer/) |
| **Host migration** | [Default data migration only for Netcode for Entities](https://docs.unity.com/en-us/mps-sdk/session-host-migration). NGO users are pointed to Distributed Authority | Not verified | Not verified |
| **Cost** | [Free below $200,000](https://unity.com/products/unity-personal) in revenue and funding over 12 months; then Pro, [from $2,310 a year](https://unity.com/products) | [5% royalty after a product's first $1M](https://www.unrealengine.com/news/whats-changing-in-the-unreal-engine-eula-with-5-9), or 3.5% for eligible games also launched on Epic¹ | [Free, MIT licence](https://godotengine.org/license/); you must include the licence notice |
| **Extra fees** | Unity Relay: [first 50 average users free, then $0.16 each](https://unity.com/products/gaming-services/pricing), plus data charges | Not verified | Not verified |

¹ Epic's site refused automated access. These terms come from search results quoting Epic's pages, so read the current licence before deciding.

**Which engine?** Use the one your team already knows. With no preference, my judgement is:

- **Unity** for a small 3D co-op game. How to Fish, released in August 2026, [uses FishNet](https://store.steampowered.com/news/app/4001890/view/1842846814447104), a networking library for Unity.
- **Godot** for 2D, or if licence freedom matters most.
- **Unreal** if you want built-in networking and realistic 3D, and accept its complexity.

---

## 5. Game ideas

> **This whole section is my judgement, not sourced fact.** Links support only the specific facts beside them. Scores are informed opinions. Competitor review counts were read on 2026-12-22.

### Ranking

Each criterion is scored 1–5. Weights: **Demand** 25%, **Feasible** for a small team 25%, **Hosting** fit 20%, **Distinct** 15%, **Lasting** play 15%.

| Rank | Idea | Demand | Feasible | Hosting | Distinct | Lasting | Score /100 | Scope |
|---|---|---|---|---|---|---|---|---|
| 1 | Repair Yard | 4 | 4 | 4 | 3 | 4 | 77 | Medium |
| 2 | Storm Shelter | 3 | 3 | 4 | 4 | 4 | 70 | Medium |
| 3 | Room Makers | 3 | 3 | 5 | 2 | 4 | 68 | Medium–large |
| 4 | Pocket Colony (2D) | 4 | 1 | 5 | 2 | 5 | 66 | Large |
| 5 | Host Is the Storm | 1 | 4 | 5 | 4 | 2 | 63 | Small–medium |
| 6 | Junk Convoy | 3 | 2 | 4 | 3 | 4 | 62 | Large |
| 7 | Walking Town | 4 | 1 | 4 | 3 | 4 | 62 | Large |

Ranks 2 to 7 are close, and one different opinion could reorder them. Number 1 has a clearer lead, but that is still not proof.

### 1. Repair Yard — recommended

- **Hook:** You and your friends run a scrapyard workshop, taking strange machines apart and putting them back together, badly.
- **Core loop:** A broken machine arrives → pull it apart by hand → find, swap or bodge parts → test it (it may explode) → get paid → expand the yard.
- **Why player hosting helps:** 1–4 friends share one persistent yard. One small location is easy to save, back up and pass on.
- **Closest competitors:** [Car Service Together](https://store.steampowered.com/app/3501070/) (3,994 reviews, 78%), [ReStory](https://store.steampowered.com/app/3812600/) and [Uncle Chop's Rocket Shop](https://store.steampowered.com/app/1849790/) (1,127 reviews). [Workers Comp](https://store.steampowered.com/app/4044080/) and [Hold My Thing](https://store.steampowered.com/app/4498480/) are unreleased.
- **Evidence of demand:** ReStory, an electronics repair game, has 17,768 reviews at 96% since August 2026. Shared-job co-op also draws crowds: see Supermarket Together and Moon Sweepers in section 1.
- **Main risk:** It becomes one more "Together" job simulator. The machines must be funny and surprising, not realistic.
- **Scope:** Medium. The first test can be small: one room and three machines.
- **Cheap test:** Build one machine and let four friends repair it online. Do they laugh, and do they ask for another? Then post short clips and open a store page.

### 2. Storm Shelter — backup

- **Hook:** You have ten minutes to build a shelter from junk. Then the storm arrives.
- **Core loop:** Scavenge → build → survive as pieces rip away → salvage what is left → face a worse storm.
- **Why player hosting helps:** Rounds are short, so a host leaving costs little. Groups can keep a favourite shelter between sessions.
- **Closest competitors:** [Funnel Runners](https://store.steampowered.com/app/3712080/), where you fix a van to escape a tornado; [Stormforge](https://store.steampowered.com/app/2826790/); [Twister City](https://store.steampowered.com/app/4968530/). I found no direct match for "your building is what gets tested", but I only searched briefly.
- **Evidence of demand:** Moderate. Funnel Runners has 3,715 reviews at 82%. Twister City has 2 reviews, so the theme alone sells nothing.
- **Main risk:** Synchronising many flying pieces. Use snap-together parts, cap the number, and let the host decide what breaks.
- **Scope:** Medium.
- **Cheap test:** Grey boxes, one storm and four players online with simulated lag. If the collapse looks different on each screen, simplify or stop.

### 3. Room Makers

- **Hook:** Build a silly party-game room in minutes, and your friends are playing it seconds later.
- **Core loop:** Snap together a room → choose rules → friends play → vote → remix and share it.
- **Why player hosting helps:** The host owns the room and its rules, like a small Garry's Mod server.
- **Closest competitors:** Garry's Mod, s&box, MECCHA CHAMELEON.
- **Evidence of demand:** MECCHA CHAMELEON pairs a simple rule with Workshop support. s&box, at 62%, suggests a general toolkit is harder to land.
- **Main risk:** Empty at launch. It needs several great built-in modes before anyone will create.
- **Scope:** Medium to large.
- **Cheap test:** Make one mode with a simple editor. See whether testers build a second room without being asked.

### 4. Pocket Colony (2D)

- **Hook:** A tiny underground colony that lives on whichever friend's PC is on tonight.
- **Core loop:** Dig → gather → build → recruit settlers → automate → defend.
- **Why player hosting helps:** A portable world directly answers the "host is offline" complaint.
- **Closest competitors:** Terraria, Core Keeper, Necesse.
- **Evidence of demand:** Strong and long-lasting; see section 1.
- **Main risk:** It needs huge amounts of content against beloved rivals. Necesse began [over ten years before](https://store.steampowered.com/news/app/1169040/view/5410576585150332912) it reached a million copies.
- **Scope:** Large.
- **Cheap test:** Test only the world hand-over with an existing group. Would they switch games for it?

### 5. Host Is the Storm

- **Hook:** One friend controls the disasters live while the others try to survive them.
- **Core loop:** Survivors build and scavenge → the host spends points on trouble → scores → swap roles.
- **Why player hosting helps:** It turns the host's unfair advantage into the game itself.
- **Closest competitors:** Bandit Trap, and the unreleased [Dungeon Master](https://store.steampowered.com/app/3024560/).
- **Evidence of demand:** Weak. Bandit Trap has 28 reviews.
- **Main risk:** One role is more fun than the other, and it needs a full group.
- **Scope:** Small to medium. **It works better as a later mode for Storm Shelter.**
- **Cheap test:** Give one tester hidden disaster buttons in the Storm Shelter prototype.

### 6. Junk Convoy

- **Hook:** Build one terrible vehicle together and haul something ridiculous over a mountain.
- **Core loop:** Bolt parts on → drive → things fall off → repair on the road → deliver → unlock parts.
- **Why player hosting helps:** Everyone shares one vehicle and one short trip.
- **Closest competitors:** RV There Yet?, Scrap Mechanic, [Trailmakers](https://store.steampowered.com/app/585420/), Anymaker.
- **Evidence of demand:** Mixed. RV There Yet? sold millions, while Anymaker and Haul Yeah! started poorly.
- **Main risk:** Several players standing on a moving, player-built physics vehicle is a very hard networking problem.
- **Scope:** Large, or medium with a fixed vehicle frame.
- **Cheap test:** Four players on a moving truck with simulated lag, before any other work.

### 7. Walking Town

- **Hook:** Build a village on the back of a giant creature that never stops walking.
- **Core loop:** Hop off → gather → get back on before it leaves → expand the town → steer it to new lands.
- **Why player hosting helps:** Long-term worlds suit a stable friend group.
- **Closest competitors:** [Raft](https://store.steampowered.com/app/648800/) (326,559 reviews), [Voidtrain](https://store.steampowered.com/app/1159690/) (8,959 reviews, 73%), Windrose.
- **Evidence of demand:** Raft shows the appeal of a moving base.
- **Main risk:** Too much content for a small team, in a crowded genre.
- **Scope:** Large.
- **Cheap test:** Publish a short concept video and compare its reaction with the other ideas.

### What I would do next

1. Build the Repair Yard one-room test, with online play from the first day.
2. Watch at least three real friend groups play. Ask one question: "Do you want another round?"
3. If the answer is lukewarm, try the Storm Shelter test before adding features.
4. Open a store page once a 15-second clip makes strangers understand the joke.
5. Save Next Fest for a stable demo.
6. Include these from the start: Steam relay, host-decided results, characters tied to Steam ID, automatic backups, and kick and ban. Leave dedicated servers and Workshop until people ask.

---

## 6. Open questions for you

1. **Who is building this?** How many people, with which skills, and how many hours a week?
2. **What can you spend**, and how long can you work without income from the game?
3. **Which engine do you already know**, if any?
4. **2D or 3D?** Can anyone on the team make 3D art and animation?
5. **What does "many players" mean?** Many buyers, or many people in one world? These lead to different games. This report assumes many buyers in small groups.
6. **Quick hit or long-lived world?** A $6–10 party game and a $20–30 crafting game are different businesses.
7. **Must the world stay online when the host leaves?** If yes, a dedicated server becomes a launch feature.
8. **How important are mods?** Decide early. Schedule I's developer found that mod support is a [massive influence on code architecture](https://store.steampowered.com/news/app/3164500/view/1827626365752067).
9. **Friends only, or public matchmaking too?** Public play brings cheating and moderation work.
10. **PC only, or consoles and other stores later?** This affects how far you can rely on Steam's network.
11. **What would make you stop?** Choose a clear limit before you start.

## 7. What I could not verify

- **Sales:** I found no developer-stated totals for Lethal Company, R.E.P.O. or Schedule I, and no current totals for Valheim, Satisfactory or Core Keeper.
- **Team sizes and hosting models** marked unverified in the table.
- **Unreal's licence text**, because Epic's page blocked access.
- **How common each complaint is.** Steam's review endpoint was unavailable, so I did not analyse review text.
- **Player trends.** Online figures are single readings.
- **Competitor coverage.** My searches for the ideas were brief. Repeat them before committing.

**About the Steam News links:** I read the announcement text through Steam's public news API. The links are built from each announcement's ID.
