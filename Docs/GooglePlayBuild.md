# Queens: Color Kingdoms — Google Play build

Package identifier: **com.herma.queensgame**. Release build uses IL2CPP, ARM64 and
ARMv7, target SDK 36, and the configured Android production AdMob IDs. Development
builds and Unity Editor simulations retain test ads.

The local build entry point is **Tools → Queens → Build Google Play AAB and Symbols**.
It produces a signed AAB and debugging symbols under `Builds/GooglePlay`. The
first release is version 1.0.0 with version code 1. The build uses the version
code configured in Player Settings; increase it for subsequent Play releases.
Version 1.0.1 (code 2) fixes the missing AdMob manifest app ID that caused a
pre-Unity startup failure. A generated-manifest callback inserts the required
metadata and bundletool checks the final bundle before success is reported.
This build includes the thirty playable levels, drag painting/erasing, clean completed
level replays, and a 60-second completion-interstitial cooldown.

## Upload signing key

A new RSA 3072-bit **upload key** was created for this game. Its private key and
credentials are excluded from Git and restricted to the local user:

- `Keystore/queens-upload.p12` — encrypted upload keystore.
- `Keystore/queens-signing.local.json` — alias, paths, and signing credentials.
- `Keystore/queens-upload-certificate.pem` — public upload certificate.
- `Keystore/queens-upload-backup.zip` — private key, credentials, and public certificate.

Keep the backup private and copy it to secure storage for future uploads. The
backup contains credentials; it is **not** an app artifact to upload publicly.
When creating the first Play release, enroll in Play App Signing and let Google
manage the app signing key. The local key signs bundles submitted for upload.

## Build from the command line

```sh
QUEENS_SIGNING_FILE=/absolute/path/Keystore/queens-signing.local.json \
QUEENS_RELEASE_OUTPUT=/absolute/path/Builds/GooglePlay \
Unity -batchmode -nographics -buildTarget Android -projectPath /absolute/project \
  -executeMethod Queens.Editor.QueensAndroidBuild.Build -quit -logFile /tmp/queens-build.log
```

The supplied signing-file path keeps credentials out of command arguments. Unity
reads them locally at build time. No passwords are written to source control.

After the build, validate the bundle manifest/signature and the symbol archive.
Store listing, Play Console setup, and native device testing remain separate from
creating the upload artifacts. No Play Console upload is performed by the build.

Official references: [Play App Signing](https://support.google.com/googleplay/android-developer/answer/9842756),
[Native debug symbols](https://support.google.com/googleplay/android-developer/answer/9848633),
[Unity Google Play builds](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/building-and-delivering/distribution/google-play).
