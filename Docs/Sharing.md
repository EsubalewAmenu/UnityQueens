# Completion popup and sharing

Completing a level saves the result and unlocks the next level, then presents a
completion popup after the short celebration and any eligible interstitial has
closed. No-fill and early levels go straight to the popup after the celebration.

The popup includes **Next Level** and **Share your crown**. Daily challenges return
to the kingdom; Level 500 returns to the puzzle chooser. **View board** dismisses
the popup so players can inspect the solution; the **Level complete · Results**
button reopens it. Replaying a completed level still starts with a clean board.

Share opens the native Android chooser or iPhone/iPad activity sheet. Nothing is
posted automatically: the player chooses the app and confirms or cancels there.
No share reward, extra ad, or progression requirement is attached. Some social
apps may accept only the URL or allow the player to edit the suggested text.
In the Unity Editor and desktop builds, the message is copied to the clipboard
and the popup says it was copied, rather than claiming a post was successful.

Example message:

> I solved Level 8 in Queens: Color Kingdoms! Can you find a crown for every row, column and color?
> Play with me:
> https://play.google.com/store/apps/details?id=com.herma.queensgame

Daily messages use the played challenge's date; the final campaign message says
all 500 kingdoms were completed. The shared link points to the existing Android
app; no unconfigured App Store URL is invented for iOS shares.

`Tools → Queens → Validate Completion Sharing` checks message variants, the
production URL, clipboard fallback, saved completion, unchanged board state,
next destination, popup dismissal, and reopening. The UI preview runner solves
all 500 puzzles through their cell buttons and checks the popup controls.
The live play smoke test checks celebration timing, no-fill, and interstitial
close before displaying the popup.

Before release, test sharing and cancellation on Android, iPhone, and iPad;
verify the link in the chosen social app and confirm returning to the game leaves
Next Level usable. The iOS plugin anchors its popover for iPad.

API references: [Android sharing](https://developer.android.com/training/sharing/send)
and [Apple activity sheet](https://developer.apple.com/documentation/uikit/uiactivityviewcontroller).

## Preview

![Level completion popup](Previews/completion-level-8.png)

## iOS store link

`QueensStore.json` holds the numeric `iosAppId`; sharing on iOS uses `https://apps.apple.com/app/id` followed by that ID. Until configured, test builds share the achievement text without a link. Android continues to use the Google Play URL. The App Store production export rejects a missing iOS app ID.
