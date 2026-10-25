#import <AppTrackingTransparency/AppTrackingTransparency.h>
#import <UIKit/UIKit.h>

static bool queensTrackingComplete = false;
extern "C" void QueensRequestTracking()
{
    queensTrackingComplete = false;
    dispatch_async(dispatch_get_main_queue(), ^{
        if (@available(iOS 14, *)) {
            if (ATTrackingManager.trackingAuthorizationStatus == ATTrackingManagerAuthorizationStatusNotDetermined) {
                [ATTrackingManager requestTrackingAuthorizationWithCompletionHandler:^(ATTrackingManagerAuthorizationStatus status) {
                    dispatch_async(dispatch_get_main_queue(), ^{ queensTrackingComplete = true; });
                }];
            } else { queensTrackingComplete = true; }
        } else { queensTrackingComplete = true; }
    });
}
extern "C" bool QueensTrackingComplete() { return queensTrackingComplete; }
