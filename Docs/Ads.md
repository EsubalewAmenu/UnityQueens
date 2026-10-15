# Queens test ads

Ads begin at **Level 5**. Levels 1–4 and the level chooser are ad-free. Only
Levels 1–2 are guided tutorials; Levels 3–10 are regular puzzles starting empty.

## Placements and hint credits

- An adaptive top banner appears during eligible gameplay. The page fits below
  the native banner and the top safe-area inset, keeping the board and controls clear.
- A completion interstitial is eligible only when a level is solved. Completion
  interstitials have a minimum **120-second gap** since the preceding fullscreen
  ad; rewarded ads also restart this cooldown.
  Missing ads do not delay completion, and unavailable completions are not queued
  to interrupt a later puzzle. Reopening a completed saved board is not a fresh
  completion and should not produce another completion ad.
- Hints are free on Levels 1–4. A new actionable hint costs **1 credit** from Level 5.
  Reopening the same hint without changing the board is free. Conflict explanations
  and feedback without an actionable square are free. Undo and Clear remain free.
- At zero credits, Hint offers an optional rewarded ad for **3 credits**, then uses
  one for the requested hint. Keep playing dismisses the offer. Closing an ad early
  or an ad failure awards nothing. Credits are granted only by the SDK reward
  callback, with duplicate grants guarded, and saved under `Queens.Ads.HintCredits`.

## Test configuration

The Google Mobile Ads Unity plugin is pinned to **11.5.0** through OpenUPM.
`Assets/Resources/QueensAds.json` has `useTestAds: true`; production fields are
blank intentionally. Editor ads are explicitly labeled interactive simulations.
Android/iOS devices use Google's native test ad units. Editor simulations check
logic, not native ad delivery. Development builds always select test units.

| Platform | App | Adaptive banner | Interstitial | Rewarded |
| --- | --- | --- | --- | --- |
| Android | ca-app-pub-3940256099942544~3347511713 | ca-app-pub-3940256099942544/9214589741 | ca-app-pub-3940256099942544/1033173712 | ca-app-pub-3940256099942544/5224354917 |
| iOS | ca-app-pub-3940256099942544~1458002511 | ca-app-pub-3940256099942544/2435281174 | ca-app-pub-3940256099942544/4411468910 | ca-app-pub-3940256099942544/1712485313 |

SDK app IDs are in `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset`.
Production Queens IDs will be configured when supplied; unrelated app IDs are not
reused. No production ads or revenue are enabled in this configuration.

## Consent and lifecycle

At the first eligible gameplay session, UMP updates consent information and shows
any required form before initialization. Ad requests require `CanRequestAds()`.
An Ad privacy button appears when UMP requires a privacy-options entry point.
Callbacks are marshalled to Unity's main thread. Fullscreen ads temporarily pause
audio and disable puzzle controls. The service persists across gameplay scenes,
hides banners on the chooser and early-level replays, expires old fullscreen ads,
and retries load failures after 60 seconds. Consent failure/no internet does not
prevent playing.

Audience flags remain configurable and unspecified for child-directed treatment
unless explicitly configured. Actual audience settings and the applicable AdMob
privacy messages should be configured when preparing production IDs.

## Verification

**Tools → Queens → Validate Campaign** checks the two tutorials and eight normal
boards. **Tools → Queens → Validate Ads** checks the Level-5 boundary, cooldown,
no-fill/cancellation, reward deduplication, credit spending and persistence. The
checks restore the original credit balance. **Tools → Queens → Render Campaign
Previews** checks UI completion and progression and renders banner-reserved screens.

Native device testing remains necessary for real test-ad load/show, backgrounding,
ad-close behavior, adaptive banner dimensions, and UMP forms. Editor simulation
alone does not verify those native SDK interactions.

Official implementation references:
[Setup](https://developers.google.com/admob/unity/quick-start),
[Consent](https://developers.google.com/admob/unity/privacy),
[Banners](https://developers.google.com/admob/unity/banner),
[Interstitials](https://developers.google.com/admob/unity/interstitial),
[Rewards](https://developers.google.com/admob/unity/rewarded),
[Test IDs](https://developers.google.com/admob/unity/test-ads).
