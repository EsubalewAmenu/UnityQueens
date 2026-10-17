# Android launch failure — version 1.0.1 (2)

The local version-code-1 bundle contains Google's MobileAdsInitProvider but lacks
com.google.android.gms.ads.APPLICATION_ID in the final application manifest.
This is a documented fatal provider initialization defect that occurs before
Unity starts, so the Unity editor simulation cannot reveal it.

QueensAndroidManifest now inserts the supplied app ID directly into the generated
Unity library manifest after Gradle project generation. QueensAndroidBuild uses
bundletool to check the actual packaged manifest before declaring the bundle
validated. The background artifact finalizer additionally checks the signing
certificate, native symbol ZIP, bundle integrity, and ARM64 page alignment before
writing SUCCESS to Builds/GooglePlay/build-result.txt.

Startup configuration regression checks: 5 passed. Campaign checks: 664 passed.
Ad interaction checks: 61 passed. No Android device was connected for a physical
launch check; install the corrected internal-test update and retest startup.

Play listing: Queens: Color Kingdoms, 30 playable levels, Puzzle game category,
datascienceplc@gmail.com, 512×512 icon, 1024×500 feature graphic, four actual
1080×1920 gameplay captures. Listing changes are saved for review. No production
or closed-testing release was submitted.

Google reference: https://firebase.google.com/docs/admob/android/quick-start
