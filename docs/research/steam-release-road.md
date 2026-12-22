# The Road from First Test to Steam Release

Research date: **2026-12-23**. All external links were opened and read on **2026-12-23** unless noted. Opinions and recommendations are marked **judgement**. Existing technical details in [docs/design.md](../design.md), [docs/third-party.md](../third-party.md), [docs/steam-testing.md](../steam-testing.md), [concept-competitors-and-name.md](concept-competitors-and-name.md), [steam-player-hosted-sandbox.md](steam-player-hosted-sandbox.md), and [unity-networking-choice.md](unity-networking-choice.md) are linked rather than repeated.

## Summary

You can build and test the first playable **Host**/**Guest** fight for **$0** using Unity Personal and Steam's free test app 480, paying nothing until your friends' playtest proves the game is fun. After that gate, the only unavoidable cash cost is Valve's **$100 USD** Steam Direct fee (plus any local consumption tax), which Valve pays back once the game passes **$1,000** in adjusted gross sales. Onboarding, tax checks, store review, and mandatory waiting clocks mean you need at least **4 to 6+ weeks** between paying the fee and releasing—longer right now because Valve warned in late November 2026 of review and Steam Direct onboarding backlogs and cancelled the February 2027 Next Fest. For a 1–4 player co-op game, measured Steam data shows that most co-op players play with a steady friend crew, that cheap games (<$10) convert better than $15–$30 games, and that public demos played well before Next Fest—paired with creator coverage and pre-fest wishlists—do far more heavy lifting than launch discounts alone.

---

## 1. Steamworks Partner Account: Cost, Paperwork, Country Rules, and Waits

| Item | Rule (read 2026-12-23) | Source |
|---|---|---|
| **Fee per game** | **$100 USD** (or local equivalent) Steam Direct fee per app; non-refundable, cannot use Steam Wallet funds | [Steam Direct Fee](https://partner.steamgames.com/doc/gettingstarted/appfee) |
| **When returned** | Recouped in the monthly payout after **$1,000.00 Adjusted Gross Revenue** (store + in-app purchases) | [Steam Direct Fee](https://partner.steamgames.com/doc/gettingstarted/appfee) |
| **Minimum payout** | Monthly by the 30th of the next month, once earnings pass **$100 USD** (you can set a higher hold limit) | [Payments FAQ](https://partner.steamgames.com/doc/finance/payments_salesreporting/faq) |
| **Tax/ID check wait** | Usually **2–7 business days**; up to **30 days** if a new TIN or extra documents are needed | [Onboarding](https://partner.steamgames.com/doc/gettingstarted/onboarding), [Onboarding FAQ](https://partner.steamgames.com/doc/gettingstarted/faq) |
| **Fee-to-release wait** | **21 days** after paying the fee before releasing your first few games; **3 weeks** after App ID creation before requesting Steam keys | [Onboarding](https://partner.steamgames.com/doc/gettingstarted/onboarding), [Steam Keys](https://partner.steamgames.com/doc/features/keys) |
| **Coming Soon wait** | Must be publicly visible as Coming Soon for **at least 2 weeks** before launch | [Coming Soon](https://partner.steamgames.com/doc/store/coming_soon), [Release Process](https://partner.steamgames.com/doc/store/releasing) |

**Identity, bank, and tax steps.** You sign the NDA and Steam Distribution Agreement online, pay the $100 fee (invoice goes to the personal Steam account that pays), and complete identity, bank, and tax forms ([Onboarding](https://partner.steamgames.com/doc/gettingstarted/onboarding), [App Fee](https://partner.steamgames.com/doc/gettingstarted/appfee)). An individual can onboard as a "Sole Proprietorship" using their exact legal first and last name—no nicknames, aliases, or non-English letters—and Valve may request a clear selfie holding your government ID ([Onboarding FAQ](https://partner.steamgames.com/doc/gettingstarted/faq), [ID Best Practices](https://partner.steamgames.com/doc/gettingstarted/documents)). Your bank account must be in that exact same legal name ([Onboarding](https://partner.steamgames.com/doc/gettingstarted/onboarding)).

**What depends on your country (since yours is not set):**
- **Sanctions:** Valve cannot do business with US-sanctioned countries or listed persons (including Crimea, Cuba, Iran, and North Korea) ([Onboarding FAQ](https://partner.steamgames.com/doc/gettingstarted/faq)).
- **Tax forms and withholding:** US partners file W-9 (SSN or EIN). Non-US partners complete W-8BEN/W-8BEN-E; without a US tax treaty and a foreign or US TIN (Slovakia specifically requires a US TIN), Valve withholds **30%** of US sales revenue for the IRS ([Onboarding FAQ](https://partner.steamgames.com/doc/gettingstarted/faq), [Taxes FAQ](https://partner.steamgames.com/doc/finance/taxfaq)). Annual statements are 1099 (US, by Jan 31) or 1042-S (non-US, by Mar 15) ([Taxes FAQ](https://partner.steamgames.com/doc/finance/taxfaq)).
- **Payout method and bank fees:** Valve pays in **USD only**—ACH inside the US, **USD SWIFT wire** outside the US ([Payments FAQ](https://partner.steamgames.com/doc/finance/payments_salesreporting/faq)). Receiving/intermediary wire fees depend on your bank, so non-US developers often raise their payment hold threshold above $100 ([Payments FAQ](https://partner.steamgames.com/doc/finance/payments_salesreporting/faq)).
- **Sales taxes:** Valve charges consumption tax on the $100 fee where required, and collects VAT/GST/JCT (included in Steam prices) or US/Canadian sales tax (added at checkout) across listed countries ([App Fee](https://partner.steamgames.com/doc/gettingstarted/appfee), [Taxes FAQ](https://partner.steamgames.com/doc/finance/taxfaq)).

*Note:* On Nov 30, 2026, Valve warned that new Steam Direct partner signups are waiting longer than normal due to an influx ([Steamworks News](https://store.steampowered.com/feeds/news/group/4145017)).

---

## 2. Store Page Requirements and Review Times

You do **not** need a finished game build to open a Coming Soon page (build review happens later, except for Adult-Only sexual content) ([Review Process](https://partner.steamgames.com/doc/store/review_process)). A trailer is only required on the Game Build checklist, though Valve recommends one on Coming Soon ([Review Process](https://partner.steamgames.com/doc/store/review_process), [Coming Soon](https://partner.steamgames.com/doc/store/coming_soon)).

Before clicking **Mark as ready for review** on **Store Presence**, you need:
- **Basic info & text:** Final English title (consistent everywhere), Windows platform, languages, controller support wizard, support email/URL, min Windows specs, detailed time-agnostic description (no prices or external links inside the description body), at least **5 tags** (up to 20 recommended), and a planned release window ([Review Process](https://partner.steamgames.com/doc/store/review_process), [Store Editing](https://partner.steamgames.com/doc/store/editing), [Steam Tags](https://partner.steamgames.com/doc/store/tags)).
- **Content Survey:** General content, mature content, and generative AI answers ([Content Survey](https://partner.steamgames.com/doc/gettingstarted/contentsurvey)).
- **At least 5 gameplay screenshots:** Minimum `1920×1080` (16:9) showing real gameplay ([Graphical Assets](https://partner.steamgames.com/doc/store/assets), [Review Process](https://partner.steamgames.com/doc/store/review_process)).
- **Capsules & library art (artwork + game title/logo only—no scores, awards, or "Wishlist now!" text on base capsules):**
  - Store capsules: Header (`920×430`), Small (`462×174`), Main (`1232×706`), Vertical (`748×896`) ([Graphical Assets](https://partner.steamgames.com/doc/store/assets), [Asset Rules](https://partner.steamgames.com/doc/store/assets/rules)).
  - Icons: Shortcut (`256×256` `.ico`/`.png`), App (`184×184` `.jpg`) ([Graphical Assets](https://partner.steamgames.com/doc/store/assets)).
  - Library assets: Capsule (`600×900`), Hero (`3840×1240` `.png`, no text), Logo (`1280px` wide and/or `720px` tall transparent `.png`), Library Header (`920×430`) ([Library Assets](https://partner.steamgames.com/doc/store/assets/libraryassets)).

**Review times:** Store page and build reviews usually take **3–5 business days** each (pricing takes **1–2 business days**), and Valve advises submitting **at least 7 business days** early ([Release Process](https://partner.steamgames.com/doc/store/releasing), [Pricing](https://partner.steamgames.com/doc/store/pricing)). Store review must be submitted before build review, and Valve noted significant review backlogs as of Nov 30, 2026 ([Release Process](https://partner.steamgames.com/doc/store/releasing), [Steamworks News](https://store.steampowered.com/feeds/news/group/4145017)).

---

## 3. Steam Rules on AI-Made Content

Valve's [Content Survey](https://partner.steamgames.com/doc/gettingstarted/contentsurvey) (read 2026-12-23; summarized in [concept-competitors-and-name.md](concept-competitors-and-name.md)) splits AI use into two rules:
- **Player-consumed AI content must be disclosed:** Artwork, audio, text, localization, or store graphics shipped with the game count as **Pre-Generated** AI content; anything generated while running is **Live-Generated** (which also requires guardrails). Your disclosure text is shown publicly on your store page, and you promise under the Steam Distribution Agreement that the content is legal and non-infringing.
- **Coding helpers do not:** Behind-the-scenes tools such as AI coding assistants do not need disclosure.

**What this means for this game:** Because AI image tools draw the jointed cut-outs (and likely store art if AI-made), you must tick **Pre-Generated** in the survey and describe what was made with AI image tools; AI coding agents used for Unity scripts do not need disclosure. Remember the risk noted in [docs/design.md](../design.md): some players reject AI-made art, so keep style consistent and disclose clearly.

---

## 4. What the Partner Account Unlocks for Testing

Before paying, you use test app **480** (*Spacewar*), whose limits are in [docs/steam-testing.md](../steam-testing.md) and [unity-networking-choice.md](unity-networking-choice.md). Paying the $100 fee unlocks your own App ID plus four real testing tools:

| Tool | What it does | Key limits / rules (read 2026-12-23) | Source |
|---|---|---|---|
| **Own App ID** | Isolates Steam lobbies, saves, and achievements; invites show your game's name | Steamworks partner accounts own it automatically via the Dev Comp package | [Testing on Steam](https://partner.steamgames.com/doc/store/testing) |
| **Beta Branches** | Upload builds via SteamPipe and gate a branch with a password for friends | Testers switch branches in Steam Properties; manual "Set Build Live" on Default | [Branches](https://partner.steamgames.com/doc/store/application/branches) |
| **Release Override Keys** | Keys that unlock an unreleased base app for private testers or streamers | Up to **2,500** beta keys case-by-case; **3-week wait** on first game; never sell | [Steam Keys](https://partner.steamgames.com/doc/features/keys) |
| **Steam Playtest** | Free child App ID with a signup button on your store page; won't affect reviews/refunds; supports **Friend Invites** | Simplified asset+build review; wave or open signup, or up to **50,000** Playtest keys; can turn "Not Playable" any time | [Steam Playtest](https://partner.steamgames.com/doc/features/playtest) |

**Co-op Demo warning:** A **Demo** is also a separate child App ID (with its own build/asset review, optional standalone store page, and a one-time wishlist email button usable within 14 days of demo launch), **but Steam multiplayer matchmaking does not connect Demo users with Full Game users** ([Demos](https://partner.steamgames.com/doc/store/application/demos)).

---

## 5. Steam Next Fest: Rules and 2027 Dates

- **Rules:** Free to enter, **once per game ever**, for unreleased games whose base store page is public, with a playable demo live by launch and full release *after* the fest ends ([Next Fest](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest)).
- **2027 dates (read 2026-12-23):**
  - **February 22 – March 1, 2027:** **CANCELLED** by Valve on Nov 30, 2026 due to review/onboarding backlogs and fest redesign ([Feb 2027 Next Fest](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/feb_2027), [Steamworks News](https://store.steampowered.com/feeds/news/group/4145017)).
  - **June 14 – June 21, 2027:** Confirmed. Registration deadline **April 25, 2027**; official trailer pull **May 3**; submit demo build & store presence by **May 10** for Press Preview (starts June 3) or **May 24** final deadline ([June 2027 Next Fest](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/june_2027)).
  - **October 2027:** Planned, exact dates not yet published ([June 2027 Next Fest](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest/june_2027)).
- **When the demo should be ready:** Valve requires submission **3–5 weeks** before the fest, but **judgement** based on analyst data (Section 7) says to ship and test the demo **months earlier** so bugs and balance are fixed before your one Next Fest shot ([Next Fest](https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest), [Next Fest Benchmarks](https://howtomarketagame.com/2025/03/26/benchmarks-how-many-wishlists-can-i-get-from-steam-next-fest/)).

---

## 6. Unity Personal: Revenue Limit, Splash Screen, and Runtime Cost

- **Revenue limit:** **$200,000 USD** in gross revenue and funding over the trailing 12 months ([Unity Personal](https://unity.com/products/unity-personal), [Unity Editor Terms](https://unity.com/legal/editor-terms-of-service/software), updated Nov 16, 2026). Above $200,000 (or to publish on consoles), you must upgrade to **Unity Pro** at **$210/month** or **$2,310/year** ([Unity Pricing](https://unity.com/products/pricing-updates)).
- **Splash screen:** **Optional** on Unity Personal for Unity 6 and newer (this project uses Unity 6.7 LTS) ([Unity Personal](https://unity.com/products/unity-personal), [Runtime Cancellation](https://unity.com/blog/unity-is-canceling-the-runtime-fee)).
- **Runtime cost:** **$0.** Unity cancelled the per-install Runtime Fee on Sept 12, 2024, and Section 2.2 of the Nov 16, 2026 [Unity Editor Terms](https://unity.com/legal/editor-terms-of-service/software) guarantees royalty-free, runtime-fee-free distribution for Unity 6+ builds while Tier Eligible.

---

## 7. What Sells Small Co-op Games: Evidence vs. Judgement

**Measured evidence (dates and sample sizes from the pages read):**
- **Co-op buyers move in fixed friend groups:** In a Nov 2026 GameDiscoverCo survey (~5,500 Steam buyers; ~2,000 open replies), >75% play multiplayer/co-op and **37%** always play with the exact same crew (vs. **19.6%** mainly matchmaking). Respondents noted prices under **$10 or $5** help whole groups buy in, and friend groups pull reluctant buyers along, though lack of time is the biggest barrier ([GDCo Co-op Survey](https://newsletter.gamediscover.co/p/how-do-steam-fans-think-about-playing)).
- **Wishlists predict rank, but conversion varies 10× and has halved:** Valve states wishlists mostly do not drive store algorithms (aside from Popular Upcoming), though they send emails at launch (Early Access and 1.0), once for a demo launch, and on **≥20%** discounts ([Steam Visibility](https://partner.steamgames.com/doc/marketing/visibility), [Wishlists](https://partner.steamgames.com/doc/marketing/wishlist)). In a May 2024 GameDiscoverCo/Gamalytic sample of **700** Steam games (≥5,000 wishlists, ≥500 Month-1 sales), Month-1 median sales/wishlist was **0.27×** (Week-1 **0.22×**); **$1–$10** games converted better than **$15–$30** games, and **95%+** review scores averaged **0.51×** ([GDCo May 2024](https://gamedevreports.substack.com/p/gamediscoverco-conversion-benchmarks)). By Oct 2025 (games >25k wishlists), GDCo found a Week-1 median of **0.15×** (**0.10×** above $10), while viral co-op hits soared past pre-launch wishlists (*PEAK* **29.29×**, *Mage Arena* **8.67×**, *R.E.P.O.* **7.51×**) ([GDCo Oct 2025](https://newsletter.gamediscover.co/p/the-state-of-steam-wishlist-conversions), [GDCo Nov 2025 summary](https://gamedevreports.substack.com/p/gamediscoverco-the-state-of-steam)). Separately, Chris Zukowski's Oct 2026 study of **160** games (34 from 2020–2022, 126 from 2023–2025) measured Month-1 median conversion dropping from **0.45×** to **0.22×**, though wishlists still correlated strongly with sales (R²=0.72) ([HTMAG Oct 2026 summary](https://gamedevreports.substack.com/p/how-to-market-a-game-steam-wishlists)).
- **Visibility floors & demos:** In June 2026, Zukowski sampled **100** games on Steam's Personalized Calendar (+90 SteamDB-only games) and estimated **5,000+** wishlists (Bronze) to **8,000+** (Silver) to appear there ([HTMAG Wishlists](https://howtomarketagame.com/2022/09/26/how-many-wishlists-should-i-have-when-i-launch-my-game/)). In his Feb 2026 Next Fest survey (**182** responses; **170–174** analyzed), pre-fest wishlists correlated strongly with fest wishlists (`r = 0.825`), games entering with **2,000+** wishlists had much higher upside, and demos released well before Next Fest earned **2.5×** more wishlists ([Next Fest Benchmarks](https://howtomarketagame.com/2025/03/26/benchmarks-how-many-wishlists-can-i-get-from-steam-next-fest/)). Notably, co-op games often showed **<10%** demo-to-wishlist conversion yet won 30k+ wishlists because one friend recruits the rest ([Next Fest Benchmarks](https://howtomarketagame.com/2025/03/26/benchmarks-how-many-wishlists-can-i-get-from-steam-next-fest/)). Across **130** demos (62 released) in 2022 surveys, median demo playtime separated $0–$10k games (**7 min**) from $10k–$250k (**18 min**) and $250k+ (**38 min**) ([Demo Playtime](https://howtomarketagame.com/2022/10/26/what-is-a-good-median-play-time-for-a-demo-benchmark/)).
- **Launch discounts:** Valve allows **7–14 day** launch discounts up to **40%** (suggesting **10–15%**) and enforces a **30-day** post-launch cooldown on new discounts ([Discounts](https://partner.steamgames.com/doc/marketing/discounts)). In Gamalytic's **~700-game** June 2024 sample, Month-1 conversion barely differed between **0%** and **15%** launch discounts, though non-discounting niche games may bias the sample ([Jump Ship & Discounts](https://newsletter.gamediscover.co/p/how-jump-ship-added-nearly-300k-wishlists)).
- **Streamers:** Public case studies (*CleanFall* hitting New & Trending after a 166k-subscriber YouTuber and 1,800 wishlists; *Jump Ship* adding 293k wishlists around GDC creator/press previews) link playable builds plus creators to spikes ([Demo Strategy](https://howtomarketagame.com/2024/07/31/what-steams-big-demo-update-means-for-your-marketing-strategy/), [Jump Ship](https://newsletter.gamediscover.co/p/how-jump-ship-added-nearly-300k-wishlists)), though no large controlled study isolating streamer ROI was verified.

**Judgement for this game:** Pricing at **$15** ([docs/design.md](../design.md)) sits in the harder $15–$30 conversion bracket, so you must clearly show depth (solo + 4-player co-op, boss-part crafting, multiple weapons) or reconsider **$9.99–$12.99** if the final scope stays small. Lead with *"play solo or with up to 3 friends"* so solo buyers are not scared off ([Jump Ship](https://newsletter.gamediscover.co/p/how-jump-ship-added-nearly-300k-wishlists)). Use a **10–15%** launch discount (low risk) and save your first **≥20%** discount for a **30+ day** update or Seasonal Sale to trigger wishlist emails.

---

## 8. Condition-Based Order of Steps and Money Needed

| Gate / Condition | What to do | Cash needed |
|---|---|---|
| **Now -> Step 1 Playtest Gate** | Build the first boss room + **Tether** in Unity Personal on test app **480**. Pass the gate in [docs/design.md](../design.md) (3 pairs of friends play; continue only when **≥2 pairs** ask for another round unprompted) | **$0** |
| **When Step 1 passes AND public name + look are chosen** | Join Steamworks (legal ID, bank, tax interview), pay the Steam Direct fee, and switch builds from app 480 to your own App ID | **$100 USD** (+ any local tax) |
| **When onboarding clears & real-art vertical slice exists** | Complete Store Presence checklist (5+ gameplay screenshots, capsules, AI disclosure), pass review (allow **≥7 business days** + possible backlog), publish **Coming Soon**; invite friends via a **Beta Branch** or **Steam Playtest** (using Friend Invites) | **$0** |
| **When strangers enjoy the playtest (~15–20+ min median session)** | Launch a separate **Demo** (months before Next Fest), send your one-time demo wishlist email once you have an audience, and pitch small co-op streamers/YouTubers | **$0** |
| **When demo is polished & you have momentum (ideally 2,000+ wishlists)** | Register for **one** Next Fest (**June 14–21, 2027** if ready by late April/May, or **October 2027**); submit demo build **3–5+ weeks** early | **$0** |
| **When Balanced scope is solid, ≥21 days post-fee, & ≥14 days Coming Soon** | Pass Game Build review (**≥7 business days** early), launch with optional **10–15%** 7–14 day discount; recoup $100 after $1,000 revenue; run **≥20%** discounts 30+ days later | **$0** *(Unity Pro $2,310/yr only if trailing 12-mo revenue/funding >$200k)* |

---

## What Could Not Be Verified

- **Your country's exact tax treaty rate, bank wire fee, and invoice tax:** Developer's country is unknown, so exact withholding (0%–30%) and VAT/GST on the $100 fee depend on country and TIN status.
- **Exact October 2027 Steam Next Fest dates and current review backlog length:** Valve has not yet published October 2027 dates or exact days added by the Nov 2026 review/onboarding backlog.
- **Controlled streamer ROI studies:** Only case studies and co-op survey observations were found, not randomized trials isolating creator impact on co-op sales.
- **Full text inside Steam's Nov 30, 2026 blog URL HTML directly:** `store.steampowered.com` news URLs returned a client-rendered wrapper; the full Nov 30, 2026 announcement text was read directly from Valve's official [Steamworks RSS feed](https://store.steampowered.com/feeds/news/group/4145017) on **2026-12-23**.
