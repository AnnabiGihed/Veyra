# Test the app on a real phone

Use this page before you give a build to anyone. The automated tests cannot
prove that Android rings an alarm.

No build has passed all these checks on a real phone yet. In January 2027,
version 1.0.7 was installed on one phone and its test alarm rang. A test build
with a placeholder sign-in passed most alarm checks on an Android 14 emulator
in December 2026. The emulator run did not cover these checks:

- an alarm volume of zero
- installing an update
- signing in with Google and changing accounts
- the export
- Health Connect
- comparing button and gesture navigation

A second emulator run in January 2027 covered only the sound: a locked phone
with exact alarms off, another notification while the alarm rings, no alarm
sound on the phone, and the raised volume after Snooze and Dismiss.

## Before you start

- Install the signed Android package (APK) on the phone. The
  [deployment guide](deploy-and-recover.md#publish-a-release) says where to
  find it.
- Sign in with a Google test account, and allow notifications and exact alarms.
- Confirm a sleep plan with a wake time a few minutes ahead. Repeat this for
  each alarm check.
- To read the log, connect the phone to a computer that has the Android Debug
  Bridge (`adb`).

Repeat the checks on phones of at least five manufacturers. Use Android 14 or
later on at least one of them, and an older version on another.

## Check the alarms

1. Close the app and turn on airplane mode. The alarm rings on time, once, and
   gets louder.
1. Restart the phone and do not unlock it. The alarm rings.
1. Lock the phone. The alarm opens over the lock screen and its buttons work.
1. Keep Veyra open while an alarm rings. The same screen opens over the app.
1. Turn off "Alarms and reminders" for Veyra and open the Alarms screen. It
   shows a warning. Turn the setting on and return to the app. The warning
   disappears without a restart.
1. Turn off "Alarms and reminders" for Veyra in the Android settings. One
   notification appears after the wake time. On the emulator it came one to
   three minutes late. It repeats the alarm sound and has a Dismiss button.
   Opening the notification shade, or another notification, silences it. Keep
   the phone unlocked and in use for this check.
1. Repeat the previous check with the phone locked, and send another
   notification to the phone. The alarm screen opens and keeps sounding.
1. Repeat the previous check and tap the notification. The alarm screen opens
   and rings, with Snooze and Dismiss.
1. Repeat it once more and ignore the notification. After about 10 minutes, or
   a little later, the notification disappears. The app reports the alarm as
   missed the next time it runs.
1. Also block the notifications of Veyra. The Alarms screen shows the alarm as
   missed, not as dismissed.
1. Open the app after these checks. It warns that exact alarms are off. Turn
   both settings on again.
1. Let two alarms ring shortly after each other. The first one is snoozed when
   the second one starts. Dismiss the first one from its notice. The second one
   keeps ringing.
1. Snooze an alarm three times and then ignore it. The app reports it as
   missed.
1. Withdraw the sleep plan while its alarm rings. The sound stops, and no
   missed notice appears.
1. Force-stop the app in the Android settings while an alarm rings. Open the
   app 30 minutes later. It reports the alarm as missed.
1. Set the alarm volume to its lowest step and let an alarm ring. The volume
   rises to half, and returns to the lowest step after Dismiss.
1. Choose no alarm sound in the phone settings and let an alarm ring. The sound
   of Veyra plays.
1. Set the alarm volume to zero, and then try total silence. The Alarms screen
   warns in both cases. Skip the zero volume on a phone that does not allow it.
1. Change the time zone of the phone. The app does not move the wake time
   without asking.

## Check privacy and stored data

1. Hide sensitive content on the lock screen. A supplement reminder shows only
   a neutral text.
1. Tap "Add water" in airplane mode. The app confirms at once, and the entry
   reaches the server later.
1. Restart the phone and install an update. You stay signed in, and waiting
   actions are still there.
1. Sign out and sign in with another account. No data of the first account
   shows.
1. Export the data and open the file.

## Check Health Connect

Use Android 14 or later.

1. Open the permission details of Veyra in Health Connect. The explanation
   opens in the language of the app.
1. Refuse the access. The app says so and keeps working.
1. Remove the access during an import. The app shows an error, and does not
   say that it found nothing.

## Check the screens

1. Open a few screens with button navigation, and again with gesture
   navigation. Nothing hides behind the status bar or the navigation bar.
1. Tap a field at the bottom of a screen. The keyboard does not cover it.
1. Set the largest font size in the Android settings. You can still read and
   use every screen.
1. Search for stores nearby and refuse the location. The app says so, and the
   search by name still works.

## Check the log

Run this command during the checks. The log must contain no name, amount,
token or alarm text.

```bash
adb logcat -s Veyra alarm reminder
```

## Record the result

Record the phone, the Android version, the app version and the result of each
check. Stop the release when an alarm check fails.
