#import <AppKit/AppKit.h>

// Observe only events already delivered to the game, leaving ordinary AppKit
// event delivery intact. All calls, including the monitor, are on the UI thread.
static id token;
static float dx,dy,zoom;
// Convert AppKit scrolling to finger motion in Unity axes (+right, +up).
// AppKit reports the two physical axes with opposite signs.
static void accumulateScroll(CGFloat x, CGFloat y, BOOL inverted) {
    const float sign=inverted ? 1.f : -1.f;
    dx+=sign*x;
    dy-=sign*y;
}
int KitepadStart(void) {
    if (token) return 1;
    token=[NSEvent addLocalMonitorForEventsMatchingMask:(NSEventMaskScrollWheel|NSEventMaskMagnify)
        handler:^NSEvent *(NSEvent *e) {
            if (![NSApp isActive] || !e.window.isKeyWindow) return e;
            if (e.type==NSEventTypeMagnify) zoom+=e.magnification*6;
            else if (e.momentumPhase!=NSEventPhaseNone) return e;
            else if (!e.hasPreciseScrollingDeltas || (e.modifierFlags & NSEventModifierFlagOption))
                zoom+=e.scrollingDeltaY*(e.hasPreciseScrollingDeltas?.018f:.42f);
            else accumulateScroll(e.scrollingDeltaX,e.scrollingDeltaY,e.directionInvertedFromDevice);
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
