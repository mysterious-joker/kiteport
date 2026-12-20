using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    Vector3 lastRoomCheck=Vector3.positiveInfinity;
    int lastRoom=-1;
    int room
    {
        get
        {
            if(bay==null || !body || sailing || ride!=null)return -1;
            var p=Here;
            if(lastRoomCheck!=p)
            {
                lastRoomCheck=p;
                lastRoom=bay.OccupiedShop(p);
            }
            return lastRoom;
        }
    }
    bool Inside=>room>=0;
    bool seated;
    Vector3 riseAt;
    Vector3 RoomLocal=>bay.stock[room].InverseTransformPoint(Here);
    bool BySofa => (room==5 || room==6) && Abs(RoomLocal.x+4.06f)<1.6f && Abs(RoomLocal.z+.25f)<1.86f;
    void Sit()
    {
        var floor=bay.stock[room];
        riseAt=Here;
        seated=true;
        velocity=Vector3.zero;
        body.enabled=false;
        body.transform.SetPositionAndRotation(floor.TransformPoint(V(-4.06f,.048f,-.62f)),floor.rotation*Yaw(180));
    }
    void Stand()
    {
        if(!seated)return;
        seated=false;
        body.transform.position=riseAt;
        body.enabled=true;
        body.Move(Vector3.down*.13f);
        vertical=-1;
    }
    readonly List<Transform> fruit=new();
    readonly List<Vector3> orchards=new();
    static readonly string[] goods={"Milk bread","Wild bouquet","Field guide","Jasmine tea","Oak bench"};
    static readonly string[] hosts={"Bruno","Poppy","Rin","Clover","Bamboo"};
    static readonly int[] price={80,120,200,60,280};
    static readonly string[] descriptions={
        "Warm rolls from the morning oven.",
        "Bring some colour to either house.",
        "Read about the bay and its wildlife.",
        "A floral blend with a hint of citrus.",
        "A hand-carved bench for your home."};
    string shopNote="";
    float restedUntil;
    bool Energized=>restedUntil>time;

    void PrepareLife()
    {
        var b=new BayMesh();
        var fruitMesh=new BayMesh();
        fruitMesh.Oval(Vector3.zero,V(.155f,.166f,.152f),C(0xff642a),12,8);
        fruitMesh.Oval(V(.092f,.164f,0),V(.124f,.042f,.071f),C(0x86bb31),8,5);
        var orange=fruitMesh.Finish("Mandarin",bay.root,bay.paint);
        foreach(var site in new[]{V(-4,0,-9),V(5,0,-6),V(8,0,-27),V(-14,0,-18),V(-31,0,12),
            V(44,0,21),V(45,0,15),V(45,0,9),V(46,0,3),V(-70,0,-19),V(10,0,-63)})
        {
            var p=BayIsland.Ground(site.x,site.z);
            if(p.z< -21 && p.z> -43 && Abs(p.x)<31) p=BayIsland.Ground(32,-29);
            var top=p+Vector3.up*2.13f;
            b.Pole(p-Vector3.up*.25f,top,.18f,.1f,C(0x644029));
            BayIsland.Block(bay.root,p+Vector3.up,V(.32f,2.38f,.32f));
            for(int i=0;i<5;i++)
            {
                var leaf=top+Ring(i*PI*.4f)*.76f;
                b.Pole(top-Vector3.up,leaf,.085f,.042f,C(0x60371e));
                b.Oval(leaf,V(.89f,.68f,.87f),i%2==1?C(0x39823e):C(0x589832),10,6,.14f,.33f);
                var item=fruit.Count==0?orange:Instantiate(orange,bay.root);
                item.position=leaf+Ring(i*PI*.4f)*.53f-Vector3.up*.46f;
                fruit.Add(item);
            }
            b.Oval(top+Vector3.up*.52f,V(1.18f,.8f,1.11f),C(0x82af35),10,6,.14f,.46f);
            orchards.Add(p);
        }
        b.Finish("Mandarin grove",bay.root,bay.paint);
        RefreshFruit();
    }
    void RefreshFruit()
    {
        for(int i=0;i<fruit.Count;i++) fruit[i].gameObject.SetActive(!progress.harvested.Contains(i/5));
    }
    void Advance(float hours)
    {
        int today=DayNumber;
        worldHours+=hours;
        if(today==DayNumber) return;
        progress.harvested.Clear();
        RefreshFruit();
        Save();
    }
    void Rest()
    {
        Advance(24-Day+8.5f);
        restedUntil=time+150;RefillBoth();
        Save(); Chime();
        Show(Page.Explore);
        Notice("A new morning    /    08:30");
    }
    void Travel(int stop)
    {
        Dismount();
        Show(Page.Explore);
        Place(BayIsland.Stops[stop],BayIsland.Headings[stop]);
        if(stop==8) pitch=-11;
        if(stop==6) pitch=-10;
        if(stop==0){ pitch=3; desiredZoom=zoom=4.35f; }
        Notice(BayIsland.Places[stop]);
    }
    int Door()
    {
        for(int i=0;i<bay.doors.Length;i++)
            if((bay.doors[i]-Here).sqrMagnitude<5.1f) return i;
        return -1;
    }
    int Orchard()
    {
        for(int i=0;i<orchards.Count;i++)
            if((orchards[i]-Here).sqrMagnitude<5.29f && !progress.harvested.Contains(i)) return i;
        return -1;
    }
    bool Open(int i)=>Day>=BayIsland.Opens[i] && Day<BayIsland.Closes[i];
    static string Hours(int i)=>BayIsland.Closes[i]==24?"Always open":$"{BayIsland.Opens[i]:00}:00  –  {BayIsland.Closes[i]:00}:00";
    bool NearCounter => Inside && Abs(RoomLocal.x)<2.42f && RoomLocal.z>-.61f;
    string Prompt()
    {
        if(Inside)
        {
            if(flying)return Words.Pair("Landing","正在降落");
            if(seated)return "E    Stand up";
            if(BySofa)return "E    Sit on the sofa";
            if(!Open(room))return "Market closed    /    "+Hours(room);
            if(RoomLocal.z< -3.15f)return Words.Pair("Walk inside or turn back to the street","向里走，或转身回到街上");
            if(NearCounter) return room switch {
                5 or 6=>"E    Rest or furnish the house", 7=>"E    Examine the skeleton",
                8=>"E    Visit the baths", _=>"E    Talk to "+hosts[room]};
            return "Walk up to the "+(room switch {5 or 6=>"bed",7=>"exhibit",8=>"bath",_=>"counter"});
        }
        if(climbing)return "F   Keep climbing    /    Shift   Faster";
        if(ride!=null && !Afloat && Abs(mph)<=.65f)
            return "W / S   Drive or reverse    /    E   Exit    /    U   Unstick car    /    K   View";
        if(ride!=null)return RoundToInt(Abs(mph)*3.6f)+" km/h    /    WASD   Steer    /    Space   Brake"+(Afloat?"":"    /    K   View")+(freeLook?"    /    R   Face forward":"")+"    /    E   Exit";
        if(Landmark(false) is string landmark)return landmark;
        string extra=TravelPrompt(false);
        if(!string.IsNullOrEmpty(extra))return extra;
        string story=StoryPrompt(false);
        if(story!="")return story;
        if(flying)return "WASD   Fly    /    Space   Rise    /    Q   Descend    /    Shift   Soar    /    T   Land";
        string local=CityPrompt(false);
        if(!string.IsNullOrEmpty(local))return local;
        local=CourtPrompt(false);
        if(!string.IsNullOrEmpty(local))return local;
        local=FieldPrompt(false);
        if(local!="")return local;
        int i=Door();
        if(i>=0)return ShopWelcome(i);
        int animal=bay.NearbyAnimal;
        if(animal>=0) return bay.Eating(animal,time)?"Enjoying a mandarin":progress.fruit>0?"E    Feed a hornback":"E    Greet a hornback";
        if(Orchard()>=0) return "E    Pick mandarins";
        if(distanceToPier<3.8f || distanceToFar<4.1f) return "E    "+(distanceToPier<3.8f?"Talk to Pip":"Ferry to Otter Pier");
        if(SurfaceSpell)return "G   Raise ice    /    Q   Dive    /    Shift   Faster    /    V   Sail";
        if(swimming) return "Q   Dive    /    Space   Rise    /    Shift   Faster    /    V   Sail";
        if(ParkedPrompt() is string parked)return parked;
        if(Max(Abs(Here.x),Abs(Here.z))>115)return Words.Pair("1–3   Garage slots    /    M   Atlas    /    L   Journal","1–3   车位    /    M   地图    /    L   手记");
        if(IsPlot(Here)) return "B    Build here";
        return "";
    }
    void Interact()
    {
        if(Inside)
        {
            if(flying){descending=true;return;}
            if(seated) Stand();
            else if(BySofa) Sit();
            else if(!Open(room))Notice(Prompt());
            else if(NearCounter) {shopNote="";Show(Page.Shop);}
            else Notice(Prompt());
            return;
        }
        if(Landmark(true)!=null)return;
        if(!string.IsNullOrEmpty(TravelPrompt(true)))return;
        if(StoryPrompt(true)!="")return;
        if(!string.IsNullOrEmpty(CityPrompt(true)) || !string.IsNullOrEmpty(CourtPrompt(true)))return;
        if(FieldPrompt(true)!="")return;
        int door=Door(), tree=Orchard();
        int animal=bay.Greeting(Here);
        if(animal>=0)
        {
            if(bay.Eating(animal,time))return;
            if(progress.fruit<1){Notice("It sniffs your bag for mandarins.");return;}
            progress.fruit--;
            bay.OfferFruit(animal,time);Chime();Save();
            Notice("The hornback takes a mandarin.");
        }
        else if(door>=0) Notice(ShopWelcome(door));
        else if(tree>=0)
        {
            progress.harvested.Add(tree);
            progress.fruit+=3; RefreshFruit(); Save(); Chime();
            Notice("3 mandarins    /    Sell at the market");
        }
        else if(distanceToPier<3.8f || distanceToFar<4.1f) Show(Page.Ferryman);
        else if(ParkedNearby()>=0)Mount(ParkedNearby());
    }

    string ShopWelcome(int id)
    {
        string name=BayIsland.Shops[id];
        return Open(id)?Words.Pair("Walk in    /    "+name,"走进"+Words.Zh(name)):
            Words.Pair(name+"   /   Closed   "+Hours(id),Words.Zh(name)+"   /   已打烊   "+Hours(id));
    }
    int Count(int id)=>id switch {0=>progress.loaves,1=>progress.bouquets,2=>progress.books,3=>progress.tea,_=>progress.lumber};
    void AddItem(int id,int delta)
    {
        switch(id)
        {
            case 0: progress.loaves+=delta;break;
            case 1: progress.bouquets+=delta;break;
            case 2: progress.books+=delta;break;
            case 3: progress.tea+=delta;break;
            case 4: progress.lumber+=delta;break;
        }
    }
    void Trade(bool buy)=>Trade(buy,room);
    void Trade(bool buy,int item)
    {
        if(item<0 || item>4) return;
        if(!Open(item)){shopNote="Closed for the day. Come back tomorrow.";return;}
        if(buy)
        {
            if(progress.coins<price[item]){shopNote="You can sell mandarins here for coins.";return;}
            progress.coins-=price[item]; AddItem(item,1);
            shopNote=goods[item]+" added to your bag.";
        }
        else
        {
            if(progress.fruit<=0){shopNote="Pick the orange fruit on the small trees.";return;}
            progress.coins+=progress.fruit*40;
            shopNote="Sold "+progress.fruit+" mandarins for "+progress.fruit*40+" coins.";
            progress.fruit=0;
        }
        Save();Chime();
    }
    void UseItem(int id)
    {
        if(Count(id)<1)return;
        if(id==2){shopNote="Longnecks wade on the sandbank under the arch.";return;}
        if(id==1 || id==4)
        {
            int lodge=LodgeAt(out _);
            if(room!=5 && room!=6 && lodge<0){shopNote="Take this to Seaglass House or the cottage.";return;}
            int bit=DecorBit(id,lodge>=0?BayIsland.LodgePlan(lodge):room);
            if((progress.decor&bit)!=0){shopNote="The house already has one.";return;}
            progress.decor|=bit; Furnish();
            shopNote="Your "+goods[id].ToLower()+" is in place.";
        }
        else {restedUntil=time+120;shopNote="Refreshed! Run faster for two minutes.";}
        AddItem(id,-1); Save();Chime();
    }
    static int DecorBit(int id,int plan)=>1<<((plan-5)*2+(id==4?1:0));
    void Furnish()
    {
        for(int i=5;i<=6;i++)FurnishPlan(i,bay.stock[i]);
        // The two historical guest-room plans already share their decoration
        // bits with the bay. Keep them consistent on both old and new saves.
        for(int i=0;i<bay.SnowLodges.Length;i++)
            FurnishPlan(BayIsland.LodgePlan(i),bay.SnowLodges[i]);
    }
    void FurnishPlan(int plan,Transform floor)
    {
        foreach(int id in new[]{1,4})
        {
            string key="Decoration "+id;
            if((progress.decor&DecorBit(id,plan))==0 || floor.Find(key)!=null) continue;
            int kind=id==1?2:0;
            var obj=Instantiate(prefabs[kind],floor);
            obj.name=key;
            obj.localPosition=V(id==1?-1.75f:1.93f,0,-.97f);
            obj.localRotation=Yaw(id==1?0:90);
            var box=obj.gameObject.AddComponent<BoxCollider>();
            box.size=dimensions[kind];box.center=Vector3.up*box.size.y*.5f;
            obj.gameObject.SetActive(true);
        }
    }
}
