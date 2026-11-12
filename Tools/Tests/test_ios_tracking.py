#!/usr/bin/env python3
"""Exercise the real native ATT bridge with a controllable iOS API double on macOS."""
from pathlib import Path
import subprocess, tempfile, sys
root=Path(__file__).resolve().parents[2]
with tempfile.TemporaryDirectory(prefix='queens-att-') as directory:
 p=Path(directory)
 (p/'UIKit').mkdir();(p/'AppTrackingTransparency').mkdir()
 (p/'UIKit/UIKit.h').write_text('''#import <Foundation/Foundation.h>
#import <dispatch/dispatch.h>
typedef NS_ENUM(NSInteger, UIApplicationState) { UIApplicationStateActive, UIApplicationStateInactive, UIApplicationStateBackground };
@interface UIApplication : NSObject
@property(class,nonatomic,readonly) UIApplication *sharedApplication;
@property(nonatomic) UIApplicationState applicationState;
@end
''')
 (p/'AppTrackingTransparency/AppTrackingTransparency.h').write_text('''#import <Foundation/Foundation.h>
typedef NS_ENUM(NSInteger, ATTrackingManagerAuthorizationStatus) { ATTrackingManagerAuthorizationStatusNotDetermined, ATTrackingManagerAuthorizationStatusRestricted, ATTrackingManagerAuthorizationStatusDenied, ATTrackingManagerAuthorizationStatusAuthorized };
@interface ATTrackingManager : NSObject
@property(class,nonatomic,readonly) ATTrackingManagerAuthorizationStatus trackingAuthorizationStatus;
+ (void)requestTrackingAuthorizationWithCompletionHandler:(void (^)(ATTrackingManagerAuthorizationStatus))completion;
@end
''')
 harness=r'''#import <UIKit/UIKit.h>
#import <AppTrackingTransparency/AppTrackingTransparency.h>
#import <CoreFoundation/CoreFoundation.h>
#include <cassert>
#include <cstdio>
static ATTrackingManagerAuthorizationStatus fakeStatus;
static void (^reply)(ATTrackingManagerAuthorizationStatus);
static int calls;
@implementation UIApplication
+ (UIApplication *)sharedApplication { static UIApplication *app; if(!app)app=[UIApplication new]; return app; }
@end
@implementation ATTrackingManager
+ (ATTrackingManagerAuthorizationStatus)trackingAuthorizationStatus { return fakeStatus; }
+ (void)requestTrackingAuthorizationWithCompletionHandler:(void (^)(ATTrackingManagerAuthorizationStatus))completion { calls++; reply=[completion copy]; }
@end
#include "BRIDGE_PATH"
static int checks;
static void check(bool ok) { checks++; if(!ok){fprintf(stderr,"FAIL native ATT check %d\n",checks);exit(1);} }
static void pump() { for(int i=0;i<4;i++)CFRunLoopRunInMode(kCFRunLoopDefaultMode,0.01,false); }
static void reset(ATTrackingManagerAuthorizationStatus status) { queensTrackingComplete.store(false);queensTrackingRequestInFlight=false;fakeStatus=status;calls=0;reply=nil;UIApplication.sharedApplication.applicationState=UIApplicationStateActive; }
static void respond(ATTrackingManagerAuthorizationStatus status) { fakeStatus=status;auto callback=reply;reply=nil;callback(status);pump(); }
int main() { @autoreleasepool {
 reset(ATTrackingManagerAuthorizationStatusNotDetermined);
 UIApplication.sharedApplication.applicationState=UIApplicationStateInactive;
 QueensRequestTracking();pump();check(calls==0);check(!QueensTrackingComplete());
 UIApplication.sharedApplication.applicationState=UIApplicationStateBackground;
 QueensRequestTracking();pump();check(calls==0);check(!QueensTrackingComplete());
 UIApplication.sharedApplication.applicationState=UIApplicationStateActive;
 QueensRequestTracking();pump();check(calls==1);check(!QueensTrackingComplete());
 QueensRequestTracking();pump();check(calls==1); // pending requests are not duplicated
 respond(ATTrackingManagerAuthorizationStatusNotDetermined);check(!QueensTrackingComplete());
 QueensRequestTracking();pump();check(calls==2); // retry skipped OS prompt
 respond(ATTrackingManagerAuthorizationStatusAuthorized);check(QueensTrackingComplete());
 QueensRequestTracking();pump();check(calls==2); // completed permission is not requested again
 reset(ATTrackingManagerAuthorizationStatusNotDetermined);
 QueensRequestTracking();pump();respond(ATTrackingManagerAuthorizationStatusDenied);check(QueensTrackingComplete());
 for(auto status:{ATTrackingManagerAuthorizationStatusRestricted,ATTrackingManagerAuthorizationStatusDenied,ATTrackingManagerAuthorizationStatusAuthorized}) {
  reset(status);QueensRequestTracking();pump();check(QueensTrackingComplete());check(calls==0);
 }
 printf("PASS: %d native ATT lifecycle checks (real bridge, simulated system API).\n",checks);
}}
'''.replace('BRIDGE_PATH',str(root/'Assets/Plugins/iOS/QueensTracking.mm'))
 # initializer-list deduction requires the standard header on older Clang versions.
 harness='#include <initializer_list>\n'+harness
 (p/'test.mm').write_text(harness)
 subprocess.run(['/usr/bin/clang++','-fobjc-arc','-fblocks','-std=c++11','-I'+str(p),str(p/'test.mm'),'-framework','Foundation','-framework','CoreFoundation','-o',str(p/'test')],check=True)
 subprocess.run([str(p/'test')],check=True)
