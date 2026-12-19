using UnityEngine;
using static UnityEngine.Mathf;

// Stable numbers are save keys. Slot 2 always means the sloop, even when
// browsing the catalogue. Prices and performance are fictional game units.
sealed class CoastCar
{
    public readonly string en,zh,character,nature;
    public readonly int id,price,paint,hide,cylinders;
    public readonly float axle,length,top,run,brake,turn,damping,canopy,roofBack,roofFront;
    public bool Race=>canopy<1.39f;
    public bool Electric=>cylinders==0;
    public string Name=>Words.Pair(en,zh);
    public string Note=>Words.Pair(character,nature);

    CoastCar(int id,string en,string zh,int price,int paint,int hide,int cylinders,float axle,float length,
        float canopy,float roofFront,float roofBack,float top,float run,float brake,float turn,float damping,
        string character,string nature)
    {
        this.id=id;this.en=en;this.zh=zh;this.price=price;this.paint=paint;this.hide=hide;this.cylinders=cylinders;
        this.axle=axle;this.length=length;this.canopy=canopy;this.roofFront=roofFront;this.roofBack=roofBack;
        this.top=top;this.run=run;this.brake=brake;this.turn=turn;this.damping=damping;
        this.character=character;this.nature=nature;
    }
    public static readonly CoastCar[] Fleet={
        new(0,"Rolls-Royce · Midnight","劳斯莱斯 · 午夜蓝",390,0x192d55,0xc69266,12,1.654f,2.82f,1.599f,.452f,-1.493f,42,8.65f,16,18.2f,6.6f,
            "A quiet V12, soft springs and a canopy of stars.","静谧的十二缸引擎、柔软悬架和满天星顶。"),
        new(1,"McLaren · Papaya","迈凯伦 · 木瓜橙",350,0xff7411,0x283042,8,1.358f,2.34f,1.15f,.127f,-.581f,59,15,22,23.5f,9.5f,
            "Carbon tub, quick turn-in and a wing that rises under braking.","碳纤维座舱，入弯利落，制动时尾翼升起。"),
        null,
        new(3,"Jeep · Ridgeback","吉普 · 越岭",74,0xb97a43,0x705244,6,1.539f,2.5f,1.969f,.693f,-2.04f,37,10.8f,19,15.8f,6.3f,
            "Long travel and climbing gears. Take the trail beyond the last road.","长行程悬架和低速攀爬挡。路尽头，才是它的天地。"),
        new(4,"BMW · Capri","宝马 · 卡普里蓝",80,0x1871bb,0x843325,6,1.372f,2.31f,1.403f,.173f,-.918f,47,11.6f,20,21.7f,8.6f,
            "A short, balanced six-cylinder coupé for the switchbacks.","短轴距六缸双门轿跑，山路发卡弯是它的拿手好戏。"),
        new(5,"Mercedes-Benz · Dune","梅赛德斯-奔驰 · 流沙",139,0xc9b192,0x4b3029,6,1.49f,2.487f,1.474f,.261f,-1.24f,45,10.3f,18.5f,18.9f,7.7f,
            "A pearl-gold saloon with a relaxed, steady steering rack.","珍珠金轿车。转向沉稳，适合沿海巡航。"),
        new(6,"Mercedes-Maybach · Nocturne","梅赛德斯-迈巴赫 · 夜曲",460,0x33192c,0xf2dbb2,12,1.766f,2.911f,1.591f,.365f,-1.414f,44,9.25f,19.7f,17.3f,5.1f,
            "Long wheelbase, champagne silk, reclining rear seats. Try the rear view.","长轴距、香槟色丝绒与后排躺椅。请入后座细赏。"),
        new(7,"Ferrari · Rosso","法拉利 · 烈焰红",410,0xd61422,0x99191a,8,1.335f,2.305f,1.206f,.106f,-.598f,61,16,23,24.6f,10.7f,
            "A high-revving V8. Trail the brakes into a hairpin.","高转速八缸引擎，带着一丝刹车切进急弯。"),
        new(8,"Lamborghini · Citron","兰博基尼 · 青柠",432,0xbae437,0x313629,12,1.405f,2.421f,1.133f,.014f,-.669f,63,15.4f,24.6f,22.7f,12,
            "A low wedge with a hard suspension and a twelve-cylinder howl.","低矮的楔形车身、硬朗悬架与十二缸的高亢声浪。"),
        new(9,"Bentley · Verdant","宾利 · 苍翠",298,0x115447,0xb77243,8,1.461f,2.478f,1.454f,.105f,-1.057f,51,12,20.1f,19.4f,7,
            "A broad-shouldered grand tourer with saddle leather.","宽肩长途轿跑，马鞍色真皮内饰。"),
        new(10,"Tesla · Driftglass","特斯拉 · 霜白",159,0xe7edf2,0xe3dbd8,0,1.478f,2.465f,1.434f,.129f,-1.209f,49,15.5f,19,19.6f,8.2f,
            "Silent launch and strong lift-off regeneration.","起步安静。松开加速键，能量回收会明显减速。"),
        new(11,"Porsche · Apricot","保时捷 · 杏黄",219,0xf2ab32,0x302932,6,1.248f,2.255f,1.278f,.204f,-.572f,54,13.8f,22.7f,25.3f,9.9f,
            "Round lamps, a compact roof and the tightest turning circle.","圆灯，短顶。车库里转弯半径最小的一台。"),
        new(12,"Aston Martin · Tide","阿斯顿·马丁 · 潮汐",269,0x207578,0x8d523c,8,1.358f,2.366f,1.291f,.042f,-.932f,56,12.8f,21.7f,22.1f,8.3f,
            "Long bonnet, low roof and a deep exhaust note.","长车头，低车顶，排气声低沉浑厚。"),
        new(13,"Audi · Glacier","奥迪 · 冰川",110,0x728998,0x293847,5,1.418f,2.389f,1.512f,.292f,-1.591f,46,11.2f,20.5f,20.9f,8,
            "A five-cylinder estate with extra grip on broken roads.","五缸旅行车，碎石路上抓地力更强。"),
        new(14,"Halcyon · Electric","翠鸟 · 电动超跑",640,0x5140ad,0x231f41,0,1.406f,2.411f,1.119f,.008f,-.551f,71,19.8f,27,25.1f,12.8f,
            "Twin motors, a glass spine and instant thrust. Save it for the causeway.","双电机、玻璃脊背，推力瞬间爆发。留到跨海长桥再试。")
    };
    public static readonly int[] Order={3,4,13,5,10,11,12,9,1,0,7,8,6,14};
    public static bool Valid(int i)=>i>=0 && i<Fleet.Length && Fleet[i]!=null;
    public static int Mask { get {int m=0;foreach(int id in Order)m|=1<<id;return m;} }
}
