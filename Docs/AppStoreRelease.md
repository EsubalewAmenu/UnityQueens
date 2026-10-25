# iOS release preparation

Queens: Color Kingdoms uses `com.herma.queensgame`, iOS/iPadOS 15+, IL2CPP and portrait gameplay on iPhone and iPad. The initial iOS version is 1.1.0 (build 1). Android releases and signing are independent.

## Account details still required

- Apple Developer Program membership, Apple Team ID, and an App Store Connect app record using the bundle ID above. Apple controls bundle-ID availability; registration has not been verified.
- Numeric App Store app ID in `Assets/Resources/QueensStore.json` (`iosAppId`). Until configured, test builds share the achievement without a store URL; they never send iPhone users to Google Play.
- Published HTTPS `privacyPolicyUrl` and `supportUrl` in that resource. Draft HTML pages are under `Docs/StoreListing/AppStore`; they have not been hosted. Review the policy, add the legal rights holder/effective date, and confirm the intended audience before publishing.
- Separate **iOS** AdMob app ID in Google Mobile Ads Settings, plus `iosBanner`, `iosInterstitial`, `iosRewarded` in `Assets/Resources/QueensAds.json`. Initial test export uses Google's sample iOS app ID and test units. Set `iosUseTestAds=false` only after configuring and testing production iOS IDs. Never use Android IDs for iOS.
- In AdMob, configure applicable consent/privacy messages and link the iOS app to its App Store record. The native ATT request runs after UMP consent and before ad initialization; denial must not block play. If an AdMob IDFA message also requests ATT, Apple's already-determined status prevents a second prompt.

## Export and upload

In Unity, switch the active build platform to iOS. Use **Tools > Queens > iOS > Export TestFlight Xcode Project** while setting up the Apple account, then **Export App Store Xcode Project** for production. The production command rejects missing store URLs, test ads, missing ad IDs, or an unset signing team.

Optional environment variables: `QUEENS_APPLE_TEAM_ID`, `QUEENS_IOS_BUILD_NUMBER` (default 1), `QUEENS_IOS_OUTPUT`. Increment the iOS build number for every subsequent uploaded build. The export writes `build-result.txt` and `release-readiness.txt` next to its Xcode directory.

Open `Builds/AppStore/1.1.0-1/Xcode/Unity-iPhone.xcworkspace`, **not** the `.xcodeproj`. If the workspace is missing, run `pod install` in that directory after resolving network/dependency errors. Select the Unity-iPhone app target and your Apple signing team. Bundle ID must match App Store Connect. Use **Any iOS Device (arm64)**, **Product > Archive**, then Organizer > Validate App > Distribute App > App Store Connect. Keep the `.xcarchive`: its `dSYMs` directory contains the iOS symbols. Android `.symbols.zip` files cannot be used for iOS.

The export configures automatic signing, AppTrackingTransparency.framework, the ATT usage text, Release dSYMs, SKAdNetwork entries through Google's existing processor, the opaque 1024px icon, and the non-exempt-encryption flag. The code uses system HTTPS encryption and does not implement custom cryptography; revisit the export-compliance answer if that changes. Unity's required-reason privacy manifest and the Google SDK manifests must remain in the archive. Local reminders do not need APNs, a push server, or a remote-notification capability.

## Listing and privacy

Copy is in `Docs/StoreListing/AppStore/listing.txt`. Screenshots are generated from the game UI at 1320×2868 (iPhone) and 2064×2752 (iPad), with a separate opaque 1024×1024 icon. These are editor renders; replace or confirm them against the signed device build before submission. Complete the actual copyright, review contact details, pricing, territories, age-rating questionnaire, and content-rights declarations in App Store Connect. Do not select Kids Category without reviewing its advertising restrictions and the game's audience settings.

App Privacy is **not “Data Not Collected”** while AdMob is included. Google's disclosures cover approximate location derived from IP, device identifiers, advertising/product interactions, crash and performance diagnostics, and other applicable data. Use Xcode Organizer's generated privacy report and Google's current disclosure guide to answer each purpose, linkage and tracking question for the final ad configuration. Local-only game progress and local reminder schedules are not sent to our own server. A privacy manifest does not replace App Store Connect privacy answers or the hosted policy.

## Required TestFlight checks

- Cold launch, first two tutorials, campaign resume, daily challenge and final-level completion on a physical iPhone; repeat layout checks on iPad.
- At Level 5: UMP where applicable, ATT allow and deny paths on fresh installs, banner layout, completion ad close/continue, rewarded hints, network failure and return from background.
- Optional local notifications: permission allow/deny, chosen reminder time, cancel after completing today's puzzle, opening the daily board from a notification, and disabling reminders.
- Sharing: share/cancel on iPhone and iPad, return to the completed board, and the real App Store URL.
- Insets around the notch/home indicator, portrait layouts, sound/haptics, and no accidental game-progress changes after overlays.

No signed archive, provisioning profile, upload, store configuration, production ad test, or physical device test is implied by a successful Unity export. The verification report records what actually ran.

References: [Apple screenshots](https://developer.apple.com/help/app-store-connect/reference/app-information/screenshot-specifications), [Apple privacy](https://developer.apple.com/app-store/user-privacy-and-data-use/), [Google iOS privacy and ATT](https://developers.google.com/admob/ios/privacy/strategies), [Google SDK data disclosures](https://developers.google.com/admob/ios/privacy/data-disclosure).

## Account configuration — 22 October 2026

Registered Apple bundle ID `com.herma.queensgame` under DATA S TRADING PLC, Team ID `827LZW9HU5`. Created App Store Connect app `6825800557` (Queens: Color Kingdoms). Source configuration now contains that app ID, the provided iOS production AdMob app/unit IDs, the provided privacy URL `https://datascienceplc.com/privacy-policy`, and the verified public contact page `https://datascienceplc.com/contact/`. Test ads remain enabled until device validation; production export deliberately rejects this state. Chrome verified that the privacy URL loads, but its content is currently the website-only comments/cookies policy. Add the Queens app disclosures from the prepared draft before submission.

The initial Unity export completed but CocoaPods attempted a full Git Specs clone and its install was stopped; no dependencies/workspace or signed archive were verified. A CDN postprocess fix is now included for the next export. The existing export is marked REEXPORT_REQUIRED because it predates the account configuration and latest source changes. A further elevated build check was rejected by automatic approval review because the workspace spend cap was reached. Resolve that review cap before rerunning `python3 Tools/Build/ios_export.py`; use `--production` only after device validation and disabling iOS test ads. The machine also has about 2 GB free; an archive needs additional disk space.

App Store Connect listing metadata and the provided policy URL were saved. App Review uses the public business number +251985287648 shown on the contact page, alongside Esubalew Amenu and datascienceplc@gmail.com. This is the review contact, not a public app-support telephone declaration. Version release is manual. Subtitle and Games/Puzzle category were configured. Screenshots, final App Privacy data declarations, age rating, content rights, pricing/territories and a signed build remain unfinished.

## TestFlight upload — 22 October 2026

Version 1.1.0 (build 1) was archived successfully, distribution-signed for Team 827LZW9HU5, and uploaded to App Store Connect with symbols. Chrome verified the build in TestFlight with status Processing at 5:01 PM EAT. Archive: `Builds/AppStore/1.1.0-1/Queens.xcarchive`; both app and UnityFramework dSYMs are inside it. Test ads remain enabled. No tester invitations were sent. The earlier spend-cap and dependency-install blockers were resolved for this run. Temporary isolated build caches were removed after completion to recover disk space; source and archive remain.
