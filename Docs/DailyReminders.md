# Daily challenge reminders

Players can opt in from **Settings → Daily reminders**, or from a one-time invitation
shown on returning home after their first daily completion. Notifications are off
until the player chooses to enable them. The default is **19:00 local time**;
Settings offers hourly choices from 06:00 to 22:00 and an immediate off switch.
Device notification settings are accessible from the same panel.

These are scheduled local notifications using Unity Mobile Notifications 2.4.3.
They work offline without an account, server, FCM, or APNs registration. Permission
is requested only after the player taps Enable. Android uses inexact scheduling
with no exact-alarm or battery-exemption permission; the OS may delay delivery.
The Android notification uses a transparent white crown icon.

When the app goes to the background, it schedules up to 14 daily reminders. Every
return rebuilds this window on the next background transition. There is at most one
reminder per local calendar day; completing today's puzzle suppresses today's
reminder. Returning to the game clears pending reminders and delivered daily
alerts, so reminders do not interrupt an active game. Turning reminders off
cancels only this feature's notifications. Moving the reminder hour after a due
attempt does not create another alert that day. Reboot restoration is enabled on
Android. Local date/time and permission changes are rechecked when the app returns. Already
queued reminders retain their original scheduled instant until then.

Tapping a daily notification opens **today's** daily puzzle, including when the
notification is from an older day. Duplicate launch intents are consumed once;
ad or completion transitions finish before navigation. Playing campaign levels
and earning a daily streak remain separate.

## Message rotation

The date selects one of twelve messages, with no repeat until all twelve are used.
Future messages do not claim a specific streak length that may have changed.

1. Your next crown is waiting. Play today's daily puzzle and keep your streak growing.
2. A fresh kingdom, a fresh challenge. Make room for today's daily crown.
3. Keep your daily rhythm going: one puzzle, six queens, a satisfying finish.
4. Your daily kingdom is ready. A little logic today can build a lasting streak.
5. Ready for a clever little challenge? Today's six queens are waiting for you.
6. One more day, one more crown. Visit today's daily puzzle when you have a moment.
7. Give your mind a playful break. Your daily Queens challenge is ready.
8. Turn today's puzzle into another crown on your calendar.
9. A new pattern is waiting to be discovered. Come back for your daily challenge.
10. Small daily wins add up. Find today's queens and grow your streak.
11. Your next logic adventure is here. Keep the daily crown collection growing.
12. Make today a crowned day. Your daily kingdom is ready whenever you are.

## Verification

`Tools → Queens → Validate Daily Reminders` exercises opt-in preferences,
message rotation, schedule bounds, completed-day suppression, repeat-attempt
suppression, safe payloads, leap/month/year boundaries, and package settings.
The editor previews settings and opt-in but cannot display native phone alerts.

Before release, check on Android 13+ and iOS devices: allow/deny permission,
change permission in device settings, background around the chosen hour, complete
today before the reminder, change the hour after delivery, reboot Android, change
timezone, and tap notifications on cold/warm launches. Force-stopping an Android
app or OS battery restrictions can prevent delivery until it is reopened.

API references: [Unity Android notifications](https://docs.unity3d.com/Packages/com.unity.mobile.notifications@2.4/manual/Android.html)
and [Unity iOS notifications](https://docs.unity3d.com/Packages/com.unity.mobile.notifications@2.4/manual/iOS.html).
