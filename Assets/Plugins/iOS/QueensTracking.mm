#import <AppTrackingTransparency/AppTrackingTransparency.h>
#import <UIKit/UIKit.h>
#include <atomic>

// Unity polls from its player thread. UIKit and ATT requests stay on the main queue.
static std::atomic<bool> queensTrackingComplete(false);
static bool queensTrackingRequestInFlight = false;

extern "C" void QueensRequestTracking()
{
    dispatch_async(dispatch_get_main_queue(), ^{
        if (@available(iOS 14, *)) {
            auto status = ATTrackingManager.trackingAuthorizationStatus;
            if (status != ATTrackingManagerAuthorizationStatusNotDetermined) {
                queensTrackingComplete.store(true);
                return;
            }
            // iOS does not queue permission requests while inactive or while another
            // system prompt is open. Unity retries after the app becomes active.
            queensTrackingComplete.store(false);
            if (queensTrackingRequestInFlight ||
                UIApplication.sharedApplication.applicationState != UIApplicationStateActive) return;
            queensTrackingRequestInFlight = true;
            NSLog(@"Queens ATT: requesting permission before ads initialization.");
            [ATTrackingManager requestTrackingAuthorizationWithCompletionHandler:^(ATTrackingManagerAuthorizationStatus result) {
                dispatch_async(dispatch_get_main_queue(), ^{
                    queensTrackingRequestInFlight = false;
                    // A callback is not proof the prompt appeared. In particular,
                    // NotDetermined must never unlock the advertising SDK.
                    bool resolved = result != ATTrackingManagerAuthorizationStatusNotDetermined;
                    queensTrackingComplete.store(resolved);
                    NSLog(@"Queens ATT: status=%ld, resolved=%d.", (long)result, resolved);
                });
            }];
        } else {
            queensTrackingComplete.store(true);
        }
    });
}
extern "C" bool QueensTrackingComplete() { return queensTrackingComplete.load(); }
