#import <AppKit/AppKit.h>

// Observe only events already delivered to the game, leaving ordinary AppKit
// event delivery intact. All calls, including the monitor, are on the UI thread.
static id token;
static float dx,dy,zoom;
int KitepadStart(void) {
    if (token) return 1;
    token=[NSEvent addLocalMonitorForEventsMatchingMask:(NSEventMaskScrollWheel|NSEventMaskMagnify)
        handler:^NSEvent *(NSEvent *e) {
            if (![NSApp isActive] || !e.window.isKeyWindow) return e;
            if (e.type==NSEventTypeMagnify) zoom+=e.magnification*6;
            else if (!e.hasPreciseScrollingDeltas || (e.modifierFlags & NSEventModifierFlagOption))
                zoom+=e.scrollingDeltaY*(e.hasPreciseScrollingDeltas?.018f:.42f);
            else if (e.momentumPhase==NSEventPhaseNone) {
                // Physical right/up gestures turn right/up with either system scroll setting.
                float sign=e.directionInvertedFromDevice?1:-1;
                dx+=sign*e.scrollingDeltaX;
                dy+=sign*e.scrollingDeltaY;
            }
            return e;
        }];
    return token!=nil;
}
void KitepadRead(float *x,float *y,float *z){
    *x=dx; *y=dy; *z=zoom;
    dx=dy=zoom=0;
}
void KitepadStop(void){
    if (token) [NSEvent removeMonitor:token];
    token=nil;
}
