# Queens: Color Kingdoms — ads

Ads begin at **Level 5**. Levels 1–4 and the level chooser are ad-free. Only
Levels 1–2 are guided tutorials; Levels 3–10 are regular puzzles starting empty.

## Placements and hint credits

- An adaptive top banner appears during eligible gameplay. The page fits below
  the native banner and the top safe-area inset, keeping the board and controls clear.
- A completion interstitial is eligible only when a level is solved. Completion
  interstitials have a minimum **60-second gap** since the preceding fullscreen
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
`Assets/Resources/QueensAds.json` has `useTestAds: false` for Android release
builds and `iosUseTestAds: true` for iOS. Editor ads are explicitly labeled
interactive simulations. Their fullscreen controls use Unity UI and the same
EventSystem touch input as gameplay, including in the Device Simulator. Closing
the overlay restores gameplay input and banner space. Development builds always select Google's native test
units, regardless of the production configuration. Editor simulations check
logic, not native ad delivery.

| Platform | App | Adaptive banner | Interstitial | Rewarded |
| --- | --- | --- | --- | --- |
| Android | ca-app-pub-3940256099942544~3347511713 | ca-app-pub-3940256099942544/9214589741 | ca-app-pub-3940256099942544/1033173712 | ca-app-pub-3940256099942544/5224354917 |
| iOS | ca-app-pub-3940256099942544~1458002511 | ca-app-pub-3940256099942544/2435281174 | ca-app-pub-3940256099942544/4411468910 | ca-app-pub-3940256099942544/1712485313 |

SDK app IDs are in `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset`.
The supplied Android production IDs are now configured:

| Placement | ID |
| --- | --- |
| App | ca-app-pub-8011674951494696~1868224167 |
| Banner | ca-app-pub-8011674951494696/3447145123 |
| Interstitial | ca-app-pub-8011674951494696/3223783841 |
| Rewarded hints | ca-app-pub-8011674951494696/9593751078 |

Android non-development release builds select these units. Editor/development
builds force test units. iOS retains its test app ID and test units because no iOS
production configuration was supplied. The displayed test-unit table above is
reference data; the Android SDK app ID in the asset is the supplied production app ID.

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
unless explicitly configured. Actual audience settings and applicable AdMob privacy messages should be
configured in the account for this app before release.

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

## iOS release

The iOS app needs separate AdMob registrations and unit IDs. Current iOS exports use test ads. After UMP permits requests, the iOS native bridge requests App Tracking Transparency permission (unless child/under-age treatment is configured), then initializes the SDK when the permission request completes. Denial continues with the SDK's restricted identifier availability. The exported plist contains the usage description and delays app measurement initialization. See `Docs/AppStoreRelease.md` for production setup and privacy declarations.

## Release build 2 placement update

Banners are eligible from campaign Level 1 (home remains ad-free); level-complete interstitials are eligible from Level 6, with the existing 60-second gap. Rewarded hint ads and paid-hint eligibility remain at Level 5. Banner consent/SDK initialization now starts with Level 1, independent of fullscreen eligibility. 62 editor regression checks passed, including actual completion bypass at Level 5 and fullscreen close/continue at Level 6.
