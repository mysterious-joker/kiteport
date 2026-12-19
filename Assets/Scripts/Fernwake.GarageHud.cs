using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    void GarageHud()
    {
        float x=width-333,y=height*.5f-306;
        var selectedCar=CoastCar.Fleet[selected];
        var charcoal=new Color(.035f,.074f,.106f,.956f);
        var brass=C(0xf5c27b);
        Plate(18,y,275,612,charcoal,10);
        Text(36,y+16,239,30,dealer?Pair("STARLING   /   MOTOR CLUB","椋鸟岛   /   汽车会所"):Pair("AURELIA   /   GARAGE","奥蕾莉亚   /   家庭车库"),19,brass,true);
        Text(36,y+47,240,22,dealer?Pair("Collection    ·    price or assigned key","车库目录    ·    价格或快捷键"):Pair("Owned    ·    visit Starling Key to buy","已拥有    ·    前往椋鸟岛购车"),14,paper);
        int row=0,count=0,start=0;
        foreach(int id in CoastCar.Order)
        {
            if(!dealer && !OwnCar(id))continue;
            if(id==selected)start=(count/12)*12;
            count++;
        }
        int atRow=0;
        foreach(int id in CoastCar.Order)
        {
            if(!dealer && !OwnCar(id))continue;
            if(atRow++<start || row>=12)continue;
            var spec=CoastCar.Fleet[id];
            float line=y+80+34*row++;
            bool active=id==selected;
            if(active || row%2==0)Fill(new Rect(28,line,255,33),active?brass:new Color(1,1,1,.055f),6);
            Text(33,line,190,33,spec.Name,spec.en.Length>21?12:14,active?ink:paper,active);
            int key=FindKey(id);
            Text(219,line,59,33,!OwnCar(id)?(spec.Award?Pair("Trial","试炼"):spec.price.ToString()):key==0?Pair("Owned","已购"):"#"+key,14,active?ink:OwnCar(id)?mint:brass,true,TextAnchor.MiddleRight);
            if(quote==-1 && GUI.Button(new Rect(25,line,255,32),GUIContent.none,GUIStyle.none)){PickCar(id);return;}
        }
        int totalPages=(count+11)/12;
        if(totalPages>1 && quote==-1)
        {
            int PageShift(int d)=>(start+d*12+totalPages*12)%(totalPages*12);
            void Jump(int d)
            {
                int rowIndex=0;
                foreach(int id in CoastCar.Order)
                    if((dealer || OwnCar(id)) && rowIndex++==PageShift(d)){PickCar(id);break;}
            }
            if(Button(30,y+507,76,34,Pair("Prev","上页"))){Jump(-1);return;}
            Text(107,y+507,97,34,(1+start/12)+" / "+totalPages,16,paper,true,TextAnchor.MiddleCenter);
            if(Button(205,y+507,76,34,Pair("Next","下页"))){Jump(1);return;}
        }
        if(Button(30,y+565,251,34,quote==-1?Pair("Esc     Leave","Esc     离开"):Pair("Esc     Cancel","Esc     取消")))
        {if(quote==-1)CloseDealer();else PayDealer(false);return;}

        Plate(x,y,315,612,charcoal,10);x+=17;
        Text(x,y+15,281,32,selectedCar.Name,selectedCar.en.Length>21?18:21,paper,true);
        Text(x,y+52,281,43,selectedCar.Note,15,mint);
        int km=RoundToInt(selectedCar.top*3.6f);
        void Row(float at,string name,float value,float limit,string suffix)
        {
            Text(x,at,151,23,name,14,paper);
            Text(x+153,at,128,23,suffix,14,brass,true,TextAnchor.MiddleRight);
            Fill(new Rect(x,at+23,281,3),C(0x31454d));
            Fill(new Rect(x,at+23,281*Clamp01(value/limit),3),mint);
        }
        Row(y+108,Pair("Top speed","最高时速"),km,256,Pair(km+" km/h",km+" 公里/时"));
        float sprint=Round(278/selectedCar.run)*.1f;
        Row(y+142,Pair("0 – 100 km/h","零百加速"),selectedCar.run,20,Pair(sprint.ToString("0.0")+" s",sprint.ToString("0.0")+" 秒"));
        Row(y+176,Pair("Braking","制动"),selectedCar.brake,27,Pair(selectedCar.brake.ToString("0.0")+" m/s²",selectedCar.brake.ToString("0.0")+" 米/秒²"));
        Row(y+210,Pair("Cornering","转弯"),selectedCar.turn,26,RoundToInt(selectedCar.turn*10)+"/260");
        Row(y+244,Pair("Ride","悬架"),selectedCar.damping,13,selectedCar.damping<7?Pair("Comfort","舒适"):selectedCar.damping>9?Pair("Track","赛道"):Pair("Road","公路"));
        Text(x,y+286,281,27,selectedCar.Award?Pair("Earned through play","冒险奖励，非卖品"):Pair("Balance   "+progress.coins+"     /     Price   "+selectedCar.price,
            "余额   "+progress.coins+"     /     售价   "+selectedCar.price),15,brass,true);
        if(quote!=-1)
        {
            int result=progress.coins-selectedCar.price,k=FindKey(-1);
            Text(x,y+328,281,69,k==0?Pair("Balance after purchase   "+result+". All keys are full. This car will be stored unassigned.",
                "购买后余额 "+result+"。三个车位均已占用，新车将存入车库，不分配快捷键。"):
                Pair("Balance after purchase   "+result+". Your new car will use key "+k+".","购买后余额 "+result+"。新车将分配至 "+k+" 号键。"),18,paper);
            if(Button(x,y+423,281,51,Pair("Pay "+selectedCar.price+" coins","支付 "+selectedCar.price+" 金币"),true)){PayDealer(true);return;}
            if(Button(x,y+484,281,42,Pair("Cancel purchase","取消购买"))){PayDealer(false);return;}
            return;
        }
        if(OwnCar(selected))
        {
            Text(x,y+317,281,23,Pair("Assign a key    /    keep every car","分配快捷键    /    原车也将保留"),14,paper);
            for(int key=1;key<=3;key++)
            {
                int id=CarKey(key);
                if(Button(x,y+348+(key-1)*34,281,31,id<0?Pair(key+"   Empty",key+"   空车位"):
                    Pair(key+"   "+CoastCar.Fleet[id].en,key+"   "+CoastCar.Fleet[id].zh),id==selected))
                {GiveKey(key);return;}
            }
        }
        else if(selectedCar.Award)Paragraph(x,y+327,281,115,AwardStatus(selected),16,paper);
        else if(Button(x,y+352,281,49,Pair("Review purchase","查看订单"),true)){GetQuote();return;}
        Text(x,y+455,281,45,garageNote,15,amber);
        if(Button(x,y+508,136,37,inspect==0?Pair("K   Cockpit","K   驾驶舱"):inspect==1&&selected==6?Pair("K   Rear seats","K   后座"):Pair("K   Outside","K   车外")))
            inspect=(inspect+1)%(selected==6?3:2);
        if(Button(x+144,y+508,137,37,Pair("Start engine","试听引擎")))Ignition();
        if(dealer && (!selectedCar.Award || OwnCar(selected)))
        {
            if(Button(x,y+553,281,42,Pair("Test drive   ·   60 s","免费试驾   ·   60 秒"),true)){BeginDemo();return;}
        }
        else if(!dealer)Text(x,y+548,280,49,Pair("Find the dealership on the island west of the city.","车行位于城市西侧的海岛上。"),15,paper);
        float middle=width*.5f-20;
        Plate(middle-206,y+552,412,48,charcoal,10);
        Text(middle-203,y+554,406,44,Pair("A / D   Orbit      ↑ / ↓   Select      F2   Language","A / D   环绕      ↑ / ↓   选择      F2   语言"),16,paper,true,TextAnchor.MiddleCenter);
    }
}
