using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    static readonly Vector3 KeysDesk=V(-1623,5.15f,-88);
    static readonly Vector3 Starling=V(-1852,5.14f,-763);
    readonly BayCars[] displays=new BayCars[CoastCar.Fleet.Length];
    readonly int[] pads={6,1,4};
    int selected=6,inspect,quote=-1;
    bool dealer,showFloor;
    string garageNote="";
    BayCars loaner;
    Vector3 loanStart;
    float loanYaw,loanTime,showFov,showNear,orbit;
    AudioSource sampler;
    bool InTestDrive=>loaner!=null;
    bool InShowroom=>Abs(Here.z+763)<21.8f && Here.x< -1851.7f && Here.x> -1879.7f && Abs(Here.y-5.18f)<1.75f;
    bool OwnCar(int id)=>CoastCar.Valid(id) && progress.fleet.Contains(id);
    int CarKey(int key)=>key==1?progress.carOne:key==2?progress.carTwo:progress.carThree;
    void SetKey(int key,int id)
    {
        if(key==1)progress.carOne=id;
        else if(key==2)progress.carTwo=id;
        else if(key==3)progress.carThree=id;
    }
    int FindKey(int id)
    {
        for(int i=1;i<=3;i++)if(CarKey(i)==id)return i;
        return 0;
    }
    void NormalizeGarage()
    {
        progress.fleet??=new();
        progress.raceWins??=new();
        var seen=new System.Collections.Generic.HashSet<int>();
        progress.fleet.RemoveAll(id=>!CoastCar.Valid(id) || !seen.Add(id));
        if(!seen.Contains(3))progress.fleet.Add(3);
        seen.Clear();
        for(int key=1;key<=3;key++)
        {
            int id=CarKey(key);
            if(!OwnCar(id) || !seen.Add(id))SetKey(key,-1);
        }
        if(seen.Count==0)SetKey(1,3);
    }
    void GiveKey(int slot)
    {
        if(page!=Page.Garage || quote!=-1 || slot<1 || slot>3 || !OwnCar(selected))return;
        int old=FindKey(selected);
        if(old==slot)return;
        if(old!=0)SetKey(old,CarKey(slot));
        SetKey(slot,selected);Save();Chime();
        garageNote=Pair("Key "+slot+" assigned. All cars are still yours.","已分配到 "+slot+" 号键，其余座驾仍属你所有。");
    }
    void GetQuote()
    {
        if(page!=Page.Garage || !dealer || !InShowroom || OwnCar(selected))return;
        if(CoastCar.Fleet[selected].Award)return;
        if(progress.coins<CoastCar.Fleet[selected].price)
        {
            garageNote=Pair("Not enough coins. Try the coast run at the pastel hotel.","金币不足。海滨彩色旅馆旁有付费兜风委托。");return;
        }
        quote=selected;
    }
    bool PayDealer(bool confirm)
    {
        int id=quote;quote=-1;
        if(!confirm || id!=selected || !dealer || page!=Page.Garage || !InShowroom || OwnCar(id))return false;
        var spec=CoastCar.Fleet[id];
        if(spec.Award || progress.coins<spec.price)return false;
        int key=FindKey(-1);
        progress.coins-=spec.price;progress.fleet.Add(id);
        SetKey(key,id);
        garageNote=key==0?Pair("Stored. Choose a key below to replace a car.","已存入车库。选择下方快捷键换车。"):
            Pair("Purchased. Press "+key+" outside to summon.","已购入，在户外按 "+key+" 召唤。");
        LogEvent("car."+id,6,5,"Bought "+spec.en+" at Starling Key.","在椋鸟岛购入"+spec.zh+"。");
        Save();Chime();return true;
    }

    static Vector3 DisplayPad(int i)=>V(i==0?-1865:-1861,5.25f,-763+(i==0?0:i==1?-13:13));
    void Arrange()
    {
        // Reuse a model when it changes plinths. A driven or personally
        // parked car is never moved by browsing the catalogue.
        int second=selected==1?6:1;
        pads[0]=selected;pads[1]=second;pads[2]=selected!=6 && second!=6?6:selected==4?9:4;
        // Browsing the entire fleet retains only the three plinth cars.
        for(int i=0;i<displays.Length;i++)
        {
            var cached=displays[i];
            if(cached==null || cached==loaner)continue;
            if(System.Array.IndexOf(pads,i)<0 || cached.edition!=Trades.paint.Contains(i))
            {cached.Release();displays[i]=null;}
            else cached.root.gameObject.SetActive(false);
        }
        if(!showFloor)return;
        for(int i=0;i<3;i++)
        {
            int id=pads[i];
            var v=displays[id]??=new BayCars(bay,id,Trades.paint.Contains(id));
            if(v==loaner)continue;
            v.root.SetPositionAndRotation(DisplayPad(i),Yaw(i==2?132:56));
            v.root.gameObject.SetActive(true);v.lift=0;
            v.SetParked(true);v.Exhibit();v.Pose(0,0,0,0,0,0,0,0,false,time);
        }
    }
    string GaragePrompt(bool use)
    {
        if(flying || ride!=null || swimming || building)return "";
        string trial=CardinalTrial(use);
        if(trial!="")return trial;
        bool home=At(V(-12,4,-363),3.1f);
        if(home || InShowroom)
        {
            if(use)
            {
                dealer=!home;AwardMotors();
                int choice=home?progress.carOne:selected;
                if(!home)for(int i=0;i<3;i++)if(At(DisplayPad(i),4.5f))choice=pads[i];
                showNear=eye.nearClipPlane;showFov=eye.fieldOfView;
                Show(Page.Garage);avatar.gameObject.SetActive(false);showFloor=true;
                PickCar(choice<0?3:choice);
            }
            return home?Pair("E   Home garage   /   Assign keys","E   家庭车库   /   分配快捷键"):
                Pair("E   Inspect, compare & test drive","E   看车、比较和试驾");
        }
        if(At(KeysDesk,5.8f))
        {
            if(use)Dispatch();
            return Pair("E   Solana    /    Coast Run & city events","E   索拉纳    /    海岸试车与城市赛事");
        }
        return "";
    }

    void PickCar(int id)
    {
        if(quote!=-1 || !CoastCar.Valid(id) || !dealer && !OwnCar(id))return;
        if(sampler)sampler.Stop();
        selected=id;inspect=0;orbit=33;garageNote="";
        Arrange();GarageView();
    }
    void CloseDealer()
    {
        if(sampler)sampler.Stop();
        ClearDisplaySpace();
        quote=-1;eye.nearClipPlane=showNear;eye.fieldOfView=showFov;
        displays[selected].Cockpit(false);
        Show(Page.Explore);avatar.gameObject.SetActive(true);cameraReady=false;
        Follow(.04f);
    }
    void ClearDisplaySpace()
    {
        if(!InShowroom)return;
        // A coach can be 1.3 m longer than the model on its stand before
        // browsing. Never put the player inside the new bonnet on closing.
        for(int i=0;i<pads.Length;i++)
        {
            var v=displays[pads[i]];
            var p=v.root.InverseTransformPoint(Here);
            if(Abs(p.x)>v.halfWidth+.4f || Abs(p.z)>v.halfLength+.4f || p.y>1.95f)continue;
            var q=v.root.TransformPoint(V((p.x<0?-1:1)*(v.halfWidth+.58f),0,p.z));
            Place(q,yaw);
            break;
        }
    }

    void BeginDemo()
    {
        if(page!=Page.Garage || !InShowroom || !dealer || quote!=-1 || ride!=null || CoastCar.Fleet[selected].Award && !OwnCar(selected))return;
        for(int i=0;i<4;i++)
        {
            // The west apron is a pedestrian promenade at x -1849..-1846.36.
            var p=V(-1844,5.22f,-779+i*9);
            if(!RoadFloor(p,out var floor,selected) || Blocked(floor.point,Yaw(180),selected) || !HasFooting(floor.point,Yaw(180),selected))continue;
            CloseDealer();
            loanStart=Here;loanYaw=yaw;loanTime=60;
            model=selected;loaner=displays[model];
            ride=loaner.root;loaner.SetParked(false);
            body.enabled=false;avatar.gameObject.SetActive(false);
            StartDriveAt(floor.point,180,Yaw(180));StartMotor();
            return;
        }
        garageNote=Pair("Delivery lane full. Move a parked car first.","交车区已满，请先移走一辆车。");
    }
    void ReturnDemo()
    {
        if(!InTestDrive)return;
        if(eventType!=0){EndRace(false);return;}
        if(cockpit)ToggleCockpit();
        StopMotor();
        ride=null;loaner=null;mph=steering=0;showFloor=true;Arrange();
        avatar.gameObject.SetActive(true);Physics.SyncTransforms();
        Place(loanStart,loanYaw);
        Notice(Pair("Test drive complete. No coins spent.","试驾结束，未扣除金币。"));
    }

    void GarageKeys(UnityEngine.InputSystem.Keyboard k)
    {
        if(k.escapeKey.wasPressedThisFrame){if(quote!=-1)PayDealer(false);else CloseDealer();return;}
        if(quote!=-1)return;
        if(k.digit1Key.wasPressedThisFrame)GiveKey(1);
        if(k.digit2Key.wasPressedThisFrame)GiveKey(2);
        if(k.digit3Key.wasPressedThisFrame)GiveKey(3);
        if(k.kKey.wasPressedThisFrame)inspect=(inspect+1)%(selected==6?3:2);
        int step=k.downArrowKey.wasPressedThisFrame?1:k.upArrowKey.wasPressedThisFrame?-1:0;
        if(step!=0)
        {
            var order=CoastCar.Order;
            int start=System.Array.IndexOf(order,selected);
            for(int i=1;i<=order.Length;i++)
            {
                int pick=order[(start+i*step+order.Length)%order.Length];
                if(dealer || OwnCar(pick)){PickCar(pick);break;}
            }
        }
        orbit+=(k.dKey.isPressed?1:k.aKey.isPressed?-1:0)*Min(Time.unscaledDeltaTime,.05f)*75;
    }
    void GarageView()
    {
        var v=displays[selected];if(v==null)return;
        eye.nearClipPlane=.024f;
        eye.fieldOfView=inspect==0?43:78;
        v.Cockpit(inspect!=0);
        if(inspect!=0)v.Pose(0,0,0,0,0,0,0,0,false,time);
        var seat=v.chassis;
        if(inspect==0)
        {
            var focus=seat.TransformPoint(V(0,CoastCar.Fleet[selected].canopy*.44f,0));
            var p=seat.position+seat.rotation*Yaw(orbit)*V(0,2.16f,7.19f+v.halfLength*.945f);
            eye.transform.SetPositionAndRotation(p,Quaternion.LookRotation(focus-p));
        }
        else if(inspect==1)
            eye.transform.SetPositionAndRotation(seat.TransformPoint(v.driver),seat.rotation*Quaternion.Euler(12,13,0));
        else eye.transform.SetPositionAndRotation(seat.TransformPoint(V(0,1.26f,-.36f)),seat.rotation*Quaternion.Euler(26,180,0));
    }

    void Ignition()
    {
        if(!sampler)sampler=gameObject.AddComponent<AudioSource>();
        sampler.Stop();sampler.mute=muted;
        sampler.clip=intakes[selected]??=EngineTone(selected);
        sampler.volume=.158f;sampler.pitch=.78f;sampler.Play();
    }
}
