#import <UIKit/UIKit.h>
extern "C" UIViewController* UnityGetGLViewController();

extern "C" bool QueensShareText(const char* text)
{
    UIViewController* presenter=UnityGetGLViewController();
    if(presenter==nil||presenter.view.window==nil||text==nullptr)return false;
    while(presenter.presentedViewController!=nil)presenter=presenter.presentedViewController;
    if([presenter isKindOfClass:[UIActivityViewController class]]||presenter.isBeingDismissed)return false;
    NSString* message=[NSString stringWithUTF8String:text];
    if(message==nil)return false;
    UIActivityViewController* sheet=[[UIActivityViewController alloc] initWithActivityItems:@[message] applicationActivities:nil];
    UIPopoverPresentationController* popover=sheet.popoverPresentationController;
    if(popover!=nil)
    {
        popover.sourceView=presenter.view;
        popover.sourceRect=CGRectMake(CGRectGetMidX(presenter.view.bounds),CGRectGetMidY(presenter.view.bounds),1,1);
        popover.permittedArrowDirections=0;
    }
    [presenter presentViewController:sheet animated:YES completion:nil];
    return true;
}
