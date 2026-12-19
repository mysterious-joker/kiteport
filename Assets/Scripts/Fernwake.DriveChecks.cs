using System.Collections;
using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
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
        Dismount();
        Place(origin+V(52,0,0),0);Mount(0);Run(72);
        expect(ride && Here.y>origin.y+2,"saloon handles a 37 degree incline "+Here);
        Dismount();
        Place(origin+V(93,0,0),0);Mount(3);Run(72);
        expect(Offroad && Here.y>origin.y+5,"Ridgeback climbs 54 degree hillside "+Here);
        Dismount();
        foreach(var vehicle in garage)
            if(vehicle!=null && vehicle.root.position.y>250)vehicle.root.gameObject.SetActive(false);
        track.SetActive(false);Destroy(track);
        Visit(6);hud=hadHud;
    }
}
