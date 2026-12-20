using System.Collections;
using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    IEnumerator BayBridgeChecks(System.Action<bool,string> check,System.Func<string,IEnumerator> photo)
    {
        const float x=BayIsland.BayBridgeX,south=BayIsland.BayBridgeSouth,
            north=BayIsland.BayBridgeNorth,deck=BayIsland.TownDeck;
        Physics.SyncTransforms();
        // Cast from above the old hill, not from the car's suspension range.
        // Test the generated physics triangles, including the fine/coarse join.
        int count=0,bad=0;
        float error=0;
        for(int j=0;j<=480;j++)
        for(int i=-8;i<=8;i++)
        {
            float z=Lerp(south+.02f,north-.02f,j/480f);
            var probe=V(x+i*.5f,deck,z);
            count++;
            if(!Physics.Raycast(probe+Vector3.up*15,Vector3.down,out var floor,25,1<<3) ||
                floor.normal.y<.999f || Abs(floor.point.y-deck)>.004f)bad++;
            else error=Max(error,Abs(floor.point.y-deck));
        }
        check(bad==0,$"Blossom River deck {count} samples, {bad} misses, height error {error:F4}");
        foreach(int dir in new[]{1,-1})
        {
            float start=dir==1?south-6:north+5,end=dir==1?north+4:south-5;
            float face=dir==1?0:180;
            Place(V(x,4.1f,start),face);
            bool grounded=true;
            for(int j=0;j<850 && (end-Here.z)*dir>0;j++){
                Move(Vector3.forward*dir,dir<0,false,1/20f);
                grounded &= Here.y>3.94f && Here.y<4.22f && !swimming;
            }
            check(grounded && (Here.z-end)*dir>=0,"Blossom crossing on foot "+dir+" "+Here);
            foreach(int kind in new[]{3,1,0})
            {
                float lane=kind==3?0:kind==1?2.15f:-2.15f;
                Place(V(x+lane,4.1f,start),face);
                Mount(kind);
                float deviation=0,tilt=0;
                for(int j=0;j<560 && ride && (end-Here.z)*dir>0;j++)
                {
                    Drive(1,0,false,1/60f);
                    if(Here.z>south+2 && Here.z<north-2){
                        deviation=Max(deviation,Abs(Here.y-deck));
                        tilt=Max(tilt,Vector3.Angle(ride.up,Vector3.up));
                    }
                }
                check(ride && (Here.z-end)*dir>=0 && deviation<.01f && tilt<2,
                    $"Blossom car {kind} direction {dir}, y error {deviation:F3}, tilt {tilt:F2} at {Here}");
                Dismount();
                if(garage[kind]!=null)garage[kind].root.gameObject.SetActive(false);
            }
        }
        Place(V(x,deck+.05f,-123),0);Mount(3);
        if(ride){
            yaw=118;pitch=24;zoom=desiredZoom=4.4f;cameraReady=false;
            yield return photo("BlossomDeck");
            yaw=0;pitch=12;cameraReady=false;
            yield return photo("BlossomApproach");
            var parked=Here;RecoverCar();RecoverCar();
            check(Offroad && Here==parked && ride.position==parked && Abs(Here.y-deck)<.01f,
                "U leaves a clear Jeep on the same bridge tile "+Here);
            Dismount();
            garage[3].root.gameObject.SetActive(false);
        }
        else check(false,"Jeep can start at the reported hill");
        Place(V(x,deck+.05f,-123),90);Mount(3);
        for(int j=0;j<110 && ride;j++)Drive(1,0,false,1/60f);
        check(Offroad && Here.x>x+1 && Here.x<x+4 && Abs(mph)<.5f,"Blossom parapet stops Jeep "+Here);
        if(ride)
        {
            var atRail=Here;
            ToggleCockpit();
            yaw=157;pitch=14;
            RecoverCar();
            check(Here.x<atRail.x && (Here-atRail).magnitude<=2.5f && Abs(Here.y-deck)<.01f &&
                cockpit && yaw==157 && pitch==14 && heading==90 && ride.position==Here,
                "U backs up from parapet in the same cockpit "+atRail+" to "+Here);
            var clear=Here;
            RecoverCar();
            check(Here==clear,"U does not keep moving a freed car "+Here);
        }
        Dismount();if(garage[3]!=null)garage[3].root.gameObject.SetActive(false);
    }

    IEnumerator DriveChecks(System.Action<bool,string> expect,System.Func<string,IEnumerator> photo)
    {
        Dismount();
        Show(Page.Explore);
        bool hadHud=hud;hud=false;worldHours=16;
        void Run(int frames,float power=1,float turn=0,bool brake=false)
        {
            for(int i=0;i<frames && ride;i++)Drive(power,turn,brake,1/60f);
        }
        // Skip the asphalt collider entirely. The shoulder crosses the fine
        // terrain, the transition mesh and the first continental triangles.
        Place(V(176,5.1f,-10),90);Mount(1);
        bool seam=false;
        float largestStep=0;
        for(int i=0;i<105 && ride;i++)
        {
            var was=Here;
            Run(1);
            largestStep=Max(largestStep,Abs(Here.y-was.y));
            seam|=GroundAt(Here,out var contact) && contact.collider.name=="Fernwake shoreline transition";
        }
        expect(ride && seam && Here.x>195 && largestStep<.18f,"wheel contact across the graded shoreline "+Here);
        Run(84,0,0,true);
        if(ride)
        {
            ToggleCockpit();
            expect(!car.chassis.Find("Smoked windows").gameObject.activeInHierarchy,
                "clear windscreen in the hypercar");
            Dismount(true);
            var parked=garage[1];
            for(float t=0;t<.61f;t+=Time.deltaTime)yield return null;
            bool lifted=false;
            foreach(Transform part in parked.chassis)
                lifted|=part.name=="Dihedral hinge" && Quaternion.Angle(part.localRotation,Quaternion.identity)>46;
            expect(lifted,"driver door lifts clear when parking");
            yaw=heading+141;pitch=12;zoom=desiredZoom=5.07f;cameraReady=false;
            yield return photo("Butterfly");
            yaw=heading;
            Mount(0);
            expect(!ride && parked.parked.enabled,"reject a summon overlapping a parked hypercar");
            Dismount();
        }
        // Find open sand on the actual sloping coast, away from palm trunks
        // or deck chairs. Cross the shallows without pressing the park key.
        bool found=false;
        Vector3 shore=Vector3.zero;
        for(int z=-243;z>=-494 && !found;z-=9)
        {
            if(!Physics.Raycast(V(-1660,16,z),Vector3.down,out var start,18,1<<3) || start.point.y<2)continue;
            if(Physics.CheckBox(V(-1693,3,z),V(36,5,2),Quaternion.identity,ObstacleMask,QueryTriggerInteraction.Ignore))continue;
            shore=start.point;found=true;
        }
        expect(found,"clear approach to Meridian beach");
        if(found)
        {
            Place(shore,-90);Mount(3);
            expect(Offroad,"summon high-clearance vehicle on sand "+Here);
            if(Offroad)
            {
                int prints=traceCount;
                Run(36);
                expect(traceCount>prints,"tracks form on open sand");
                DrawTracks();
                yaw=heading+135;pitch=10;zoom=desiredZoom=3.6f;cameraReady=false;
                yield return photo("Ridgeback");
                yaw=heading;pitch=7;ToggleCockpit();
                yield return photo("TrailCabin");
                bool shallow=false;
                for(int j=0;j<241 && ride;j++)
                {
                    Run(1);
                    shallow|=ride && Here.y<-.24f;
                }
                expect(shallow,"ford shallow surf without losing the car");
                expect(swimming && !ride && !cockpit && body.enabled && avatar.gameObject.activeSelf &&
                    !garage[3].root.gameObject.activeSelf,"swim after water recovery "+Here);
                yield return photo("BeachRecovery");
                Dismount();Place(shore,180);
                expect(swimAmount==0 && flightBlend==0,"dry transfer clears swim and flight poses");
                int beforeWalk=traceCount;
                for(int i=0;i<46;i++)Move(Vector3.back,false,false,1/30f);
                expect(traceCount>beforeWalk,"alternating boot impressions on Meridian beach");
                DrawTracks();yaw=0;pitch=38;zoom=desiredZoom=4;cameraReady=false;
                yield return photo("Boots");
                Place(shore,-90);Mount(3);
                expect(Offroad && !swimming,"summon recovered car on dry sand");
                Dismount();
            }
        }

        // Reconstruct the player's HUD on the *actual* Seven Wells slope.
        // The prior build could follow a contour sideways at walking speed.
        Vector3 well=Stations[6].at;
        RaycastHit cliff=default;
        float best=float.MaxValue;
        for(int x=1125;x<=1380;x++)
        for(int z=0;z<46;z++)
        {
            if(!Physics.Raycast(V(x,160,338.1f+z*.5f),Vector3.down,out var wall,170,1<<3) ||
                wall.normal.y>.53f || wall.normal.y<.05f)continue;
            var d=wall.point-well;
            float error=Abs(d.magnitude-256)+Abs(d.y-42);
            if(error>=best)continue;
            best=error;cliff=wall;
        }
        expect(best<12,"find the Jade Oasis cliff near the reported bearing "+cliff.point+" error "+best);
        if(best<12)
        {
            var road=V(cliff.point.x,9.15f,365);
            Place(road,180);Mount(1);
            expect(ride && model==1,"start beside the Oasis cut");
            if(ride)
            {
                Run(185);
                expect(Here.z>cliff.point.z && mph==0,"cut stops the hypercar below the cliff "+Here);
                float bank=Here.z;
                Run(65,-1);
                expect(Here.z>bank+2,"can reverse away from the steep shoulder");
                var moving=Here;
                RecoverCar();
                expect(Here==moving && mph<0,"recovery never moves a running car");
                float tangent=Atan2(cliff.normal.z,-cliff.normal.x)*Rad2Deg;
                var q=Quaternion.FromToRotation(Vector3.up,cliff.normal)*Yaw(tangent);
                // Recreate a previously stranded driver with no usable history.
                StartDriveAt(cliff.point,tangent,q);
                for(int j=0;j<20;j++)Drive(1,0,false,1/60f);
                expect(mph==0 && Vector3.Distance(Here,cliff.point)<.1f,"no low-speed sideways creep up rock");
                tracked=6;
                Dismount(true);
                expect(ride!=null,"unsafe doors stay shut on the Oasis cliff");
                if(ride)
                {
                    ToggleCockpit();
                    RecoverCar();
                    expect(ride && model==1 && mph==0 && cockpit && tracked==6 &&
                        (Here-cliff.point).magnitude<.1f,"U refuses the distant road below Jade Oasis "+Here);
                    hud=true;yield return photo("OasisRecovery");hud=false;
                }
                Dismount();
                Place(road,90);Mount(1);
                if(ride)
                {
                    StartDriveAt(cliff.point,tangent,q);
                    Track(6,true);
                    expect(!ride && body.enabled && tracked==6 && (Here-Ports[12].spot).sqrMagnitude<2,
                        "visit nearby stop releases a stranded driver at Seven Wells");
                }
                tracked=-1;
            }
        }

        // A temporary proving ground high above the sea isolates grade, input
        // and impacts from the random pedestrians on real-world roads.
        var track=new GameObject("Drive test fixtures");
        var origin=V(-1880,265,1660);
        void Deck(Vector3 center,Vector3 size,float slope=0,int layer=3)
        {
            var node=new GameObject("Test road");
            node.transform.SetParent(track.transform);
            var q=Quaternion.Euler(-slope,0,0);
            node.transform.SetPositionAndRotation(origin+center-q*Vector3.up*size.y*.5f,q);
            node.layer=layer;node.AddComponent<BoxCollider>().size=size;
        }
        Deck(Vector3.zero,V(64,.4f,156));
        Deck(V(0,3,36),V(19,3,.18f),0,0);
        Deck(V(0,2,-35),V(12,2,.025f),0,0);
        Deck(V(52,0,0),V(18,.4f,120),37);
        Deck(V(93,0,0),V(18,.4f,120),54);
        Physics.SyncTransforms();
        Place(origin,0);Mount(1);
        Run(90);Run(7,1,1);expect(steering>.92f && heading>0 && heading<8,"responsive steering at speed");
        Run(8,0,0,true);
        expect(Abs(steering)<.1f && mph>12 && driftAngle>0,"self-centre and retain slip under braking");
        Run(48);
        expect(Here.z-origin.z<34 && Here.z-origin.z>30 && Abs(mph)<1,"halt at a thin solid wall "+Here);
        Run(58,-1);Run(30,0,0,true);
        expect(Here.z-origin.z<29 && Abs(mph)<.1f,"reverse clear and brake to rest");
        var beforeRecovery=Here;
        RecoverCar();
        expect(ride && Here==beforeRecovery && mph==0 &&
            ExitSpot(Here,heading,out _),"U ignores older points on a clear road "+Here);
        Dismount();
        garage[1].root.gameObject.SetActive(false);
        Place(origin+V(0,0,-32.25f),180);Mount(1);
        if(ride)
        {
            var near=Here;
            expect(!NudgePath(near+Vector3.back*1.8f) && !NudgePath(near+Vector3.up) &&
                !NudgePath(near+Vector3.forward*2.51f),"reject wall, vertical snap and oversized correction");
            Run(30);
            var wedged=Here;
            RecoverCar();
            expect(Here.z>wedged.z && (Here-wedged).magnitude<=2.5f && heading==180 &&
                ExitSpot(Here,heading,out _),"local hypercar clearance at thin wall "+wedged+" to "+Here);
            Dismount(true);
            expect(!ride && body.enabled && avatar.gameObject.activeSelf,"safe exit after local recovery");
        }
        else expect(false,"start by thin wall");
        Place(origin+V(52,0,0),0);Mount(0);Run(72);
        expect(ride && Here.y>origin.y+2,"saloon handles a 37 degree incline "+Here);
        Dismount();
        Place(origin+V(93,0,0),0);Mount(3);Run(72);
        expect(Offroad && Here.y>origin.y+5,"Ridgeback climbs 54 degree hillside "+Here);
        Dismount();
        foreach(var vehicle in garage)
            if(vehicle!=null && vehicle.root.position.y>250)vehicle.root.gameObject.SetActive(false);
        track.SetActive(false);Destroy(track);
        yield return BayBridgeChecks(expect,photo);
        Visit(6);hud=hadHud;
    }
}
