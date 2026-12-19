using UnityEngine;
using static UnityEngine.Mathf;

// Stable IDs and the three summon keys are independent. Dimensions are design
// targets in millimetres. Speeds, rewards and tuning are fictional game units.
sealed class CoastCar
{
    public enum Profile {Formal, Spider, Trail, Coupe, Sedan, Wedge, GT, Liftback, Drop, Hatch, Muscle, Range, Box, Crossover, Bubble, Wing, Arc}
    public readonly string en,zh;
    public readonly int id,price,paint,hide,cylinders;
    public readonly float axle,length,width,radius,top,run,brake,turn,damping,canopy,roofBack,roofFront;
    public readonly Profile style;
    public bool Race=>canopy<1.391f;
    public bool Electric=>cylinders==0;
    public bool Award=>price<0;
    public bool Utility=>style is Profile.Trail or Profile.Box or Profile.Range or Profile.Crossover;
    public bool FourDoors=>Utility || style is Profile.Formal or Profile.Sedan or Profile.Liftback;
    public string Name=>Words.Pair(en,zh);
    public string Note=>id switch
    {
        0=>Words.Pair("A quiet V12, soft springs and a canopy of stars.","静谧的十二缸引擎、柔软悬架和满天星顶。"),
        1=>Words.Pair("Dihedral doors. Brake hard to raise the wing.","蝶翼门。重刹时尾翼升起。"),
        3=>Words.Pair("Long travel and climbing gears. Try a forest trail.","长行程悬架和低速攀爬挡，适合林间越野。"),
        6=>Words.Pair("Long wheelbase, champagne silk, reclining rear seats. Try the rear view.","长轴距、香槟色丝绒与后排躺椅。请入后座细赏。"),
        14=>Words.Pair("Founders’ series · twin motors and a glass spine.","创始系列 · 双电机与玻璃脊背。"),
        42=>Words.Pair("Find the Court trial. Hold Q to rise briefly.","寻找天宫的试炼，按住 Q 短暂升空。"),
        43=>Words.Pair("Chart Pearl and help the reef. Dive with Q, rise with Shift.","绘制珍珠航图并帮助礁兽。Q 下潜，Shift 上浮。"),
        44=>Words.Pair("Seek a hidden grave. Sense caches in the dunes.","寻访隐墓，可在沙中感知宝藏。"),
        45=>Words.Pair("Help Vey and trace both ice sites. Grips the ice.","帮助薇雅并破解两处冰原谜题，冰上抓地力强。"),
        46=>Words.Pair("Explore the deep grove. Hold Q to float.","探访密林深处，按住 Q 悬浮。"),
        47=>Words.Pair("Compare two watches. Hold Q for slow motion.","校对两只怀表。按住 Q 进入慢动作。"),
        48=>Words.Pair("Find every lead, master the arts and settle three treasures.","完成全部线索，掌握法术，决定三件珍宝的归属。"),
        _=>Words.Pair((Electric?"Electric":cylinders+" cylinders")+"   /   "+RoundToInt(length*2000)+" mm   /   "+RoundToInt(axle*2000)+" mm wheelbase",
            (Electric?"电动":cylinders+" 缸")+"   /   车长 "+RoundToInt(length*2000)+" 毫米   /   轴距 "+RoundToInt(axle*2000)+" 毫米")
    };

    CoastCar(int id,string en,string zh,int price,int paint,int hide,int cylinders,
        int mm,int breadth,int height,int span,int tyre,int front,int rear,
        float top,float run,float brake,float turn,float damping,Profile style)
    {
        this.id=id;this.en=en;this.zh=zh;this.price=price;this.paint=paint;this.hide=hide;this.cylinders=cylinders;
        axle=span*.0005f;length=mm*.0005f;width=breadth*.0005f;radius=tyre*.001f;
        canopy=height*.001f;roofFront=front*.001f;roofBack=rear*.001f;
        this.top=top;this.run=run;this.brake=brake;this.turn=turn;this.damping=damping;this.style=style;
    }
    public static readonly CoastCar[] Fleet={
        new(0,"Rolls-Royce Phantom","劳斯莱斯幻影",65000,0x192d55,0xc69266,12,
            5762,2018,1646,3552,398,452,-1493, 42,8.65f,16f,18.2f,6.6f, Profile.Formal),
        new(1,"McLaren 750S","迈凯伦750S",40000,0xff7411,0x283042,8,
            4569,1930,1196,2670,347,127,-581, 59,15f,22f,23.5f,9.5f, Profile.Spider),
        null, // Reserved sloop
        new(3,"Jeep Wrangler Rubicon","吉普牧马人卢比肯",0,0xb97a43,0x705244,6,
            4882,1894,1853,3008,428,693,-2040, 37,10.8f,19f,15.8f,6.3f, Profile.Trail),
        new(4,"BMW M240i","宝马M240i",6500,0x1871bb,0x843325,6,
            4548,1838,1404,2741,340,173,-918, 47,11.6f,20f,21.7f,8.6f, Profile.Coupe),
        new(5,"Mercedes-Benz C-Class","奔驰C级",7000,0xc9b192,0x4b3029,4,
            4751,1820,1437,2865,338,261,-1240, 45,10.3f,18.5f,18.9f,7.7f, Profile.Sedan),
        new(6,"Mercedes-Maybach S680","迈巴赫S680",28000,0x33192c,0xf2dbb2,12,
            5484,1920,1509,3396,363,365,-1414, 44,9.25f,19.7f,17.3f,5.1f, Profile.Formal),
        new(7,"Ferrari SF90 Stradale","法拉利SF90",55000,0xd61422,0x99191a,8,
            4710,1972,1186,2650,344,106,-598, 61,16f,23f,24.6f,10.7f, Profile.Spider),
        new(8,"Lamborghini Revuelto","兰博基尼Revuelto",48000,0xbae437,0x313629,12,
            4947,2033,1160,2779,360,14,-669, 63,15.4f,24.6f,22.7f,12f, Profile.Wedge),
        new(9,"Bentley Continental GT","宾利欧陆GT",30000,0x115447,0xb77243,8,
            4895,1966,1397,2851,362,105,-1057, 51,12f,20.1f,19.4f,7f, Profile.GT),
        new(10,"Tesla Model S Plaid","特斯拉Model S Plaid",14000,0xe7edf2,0xe3dbd8,0,
            5021,1987,1431,2960,352,129,-1209, 49,15.5f,19f,19.6f,8.2f, Profile.Liftback),
        new(11,"Porsche 911 Turbo S","保时捷911 Turbo S",23000,0xf2ab32,0x302932,6,
            4535,1900,1303,2450,338,204,-572, 54,13.8f,22.7f,25.3f,9.9f, Profile.Drop),
        new(12,"Aston Martin DB12","阿斯顿·马丁DB12",26000,0x207578,0x8d523c,8,
            4725,1980,1295,2805,353,42,-932, 56,12.8f,21.7f,22.1f,8.3f, Profile.GT),
        new(13,"Audi S5","奥迪S5",7500,0x728998,0x293847,6,
            4835,1860,1444,2900,351,292,-1260, 46,11.2f,20.5f,20.9f,8f, Profile.Liftback),
        new(14,"Halcyon EV","翠鸟电动超跑",52000,0x5140ad,0x231f41,0,
            4822,2040,1160,2812,354,8,-551, 71,19.8f,27f,25.1f,12.8f, Profile.Wedge),
        new(15,"MINI Cooper S","MINI Cooper S",4500,0x307452,0xe7bd91,4,
            3876,1744,1432,2495,319,531,-1302, 40,9f,17f,23.6f,8.2f, Profile.Hatch),
        new(16,"Toyota GR86","丰田GR86",5000,0xc92b35,0x20222a,4,
            4265,1775,1310,2575,320,128,-671, 44,9.6f,19.4f,22.3f,8.8f, Profile.Coupe),
        new(17,"Tesla Model 3 Performance","特斯拉Model 3 高性能版",5500,0x96a7be,0x29282f,0,
            4720,1850,1431,2875,338,244,-918, 48,14f,18.1f,19.1f,8.4f, Profile.Liftback),
        new(18,"Ford Mustang GT","福特野马GT",8000,0xe5d746,0x342921,8,
            4811,1915,1397,2719,355,24,-1011, 48,11.9f,19.7f,18.7f,8.2f, Profile.Muscle),
        new(19,"BMW M4 Competition","宝马M4雷霆版",12000,0x96aa52,0x1d202b,6,
            4794,1887,1393,2857,343,161,-983, 53,13.5f,22.7f,22.8f,9.5f, Profile.Coupe),
        new(20,"Mercedes-AMG C63","奔驰AMG C63",13000,0x848787,0x331f23,4,
            4842,1900,1458,2875,347,232,-1221, 53,14.1f,22.1f,21.7f,9f, Profile.Sedan),
        new(21,"Audi RS7","奥迪RS7",15000,0x586674,0x4b2b2f,8,
            5009,1950,1424,2930,356,208,-1160, 54,14.3f,21.4f,21.5f,8.8f, Profile.Liftback),
        new(22,"BMW M5","宝马M5",16000,0x316856,0xc98154,8,
            5096,1970,1510,3006,361,297,-1317, 54,14.5f,21.2f,20.7f,8.1f, Profile.Sedan),
        new(23,"Porsche Taycan Turbo S","保时捷Taycan Turbo S",18000,0x8ab7ad,0xb3b1a3,0,
            4963,1966,1378,2900,359,242,-1037, 55,16.4f,22.4f,22.2f,8.3f, Profile.Liftback),
        new(24,"Range Rover SV","揽胜SV",19000,0x363d4a,0xe4ceaf,8,
            5052,2047,1870,2997,410,486,-1619, 45,11.1f,19.3f,17.4f,6.1f, Profile.Range),
        new(25,"Mercedes-AMG G63","奔驰AMG G63",20000,0x39493e,0xa44137,8,
            4873,1984,1970,2890,402,649,-1881, 46,11.4f,18.8f,17f,7.3f, Profile.Box),
        new(26,"Lamborghini Urus","兰博基尼Urus",25000,0xe08d29,0x202325,8,
            5123,2022,1638,3003,394,257,-1288, 55,14.5f,21.7f,20.1f,9.5f, Profile.Crossover),
        new(27,"Mercedes-Maybach GLS 600","迈巴赫GLS 600",32000,0x28282d,0xe5c99c,8,
            5205,2030,1838,3135,401,397,-1525, 46,10.9f,19.4f,17.7f,5.8f, Profile.Range),
        new(28,"Bentley Flying Spur","宾利飞驰",33000,0x57263a,0xa96e4e,8,
            5316,1988,1474,3194,359,309,-1284, 53,13.1f,20.4f,19.2f,6.9f, Profile.Formal),
        new(29,"Ferrari Roma","法拉利Roma",35000,0x355476,0x985937,8,
            4656,1974,1301,2670,347,-42,-773, 57,13.7f,22.6f,23.5f,9.2f, Profile.GT),
        new(30,"Ferrari 296 GTB","法拉利296 GTB",42000,0xbd2518,0x53322e,6,
            4565,1958,1187,2600,343,172,-547, 62,16.2f,23.7f,24.4f,10.1f, Profile.Spider),
        new(31,"Rolls-Royce Ghost","劳斯莱斯古思特",50000,0x5a5975,0xe8d9c4,12,
            5546,1978,1571,3295,384,349,-1354, 46,10.4f,18.1f,18.9f,6.4f, Profile.Formal),
        new(32,"Rolls-Royce Cullinan","劳斯莱斯库里南",58000,0x773032,0xf0d1bc,12,
            5341,2000,1835,3295,412,504,-1707, 44,10.2f,18.3f,16.4f,6.2f, Profile.Range),
        new(33,"Rolls-Royce Spectre","劳斯莱斯闪灵",68000,0x899ba8,0xb08164,0,
            5475,2017,1573,3210,390,181,-1235, 47,12.4f,18.8f,19.3f,6.5f, Profile.Muscle),
        new(34,"McLaren P1","迈凯伦P1",90000,0xffc30e,0x252529,8,
            4588,1946,1188,2670,347,166,-605, 65,17.1f,25.2f,25.1f,11.9f, Profile.Bubble),
        new(35,"Ferrari LaFerrari","法拉利LaFerrari",100000,0xbb0b1e,0x241e25,12,
            4702,1992,1116,2650,348,128,-497, 66,17.4f,25.3f,24.7f,11.5f, Profile.Spider),
        new(36,"Porsche 918 Spyder","保时捷918 Spyder",110000,0x96a7ac,0x524a41,8,
            4643,1940,1167,2730,351,274,-446, 65,17.2f,25.4f,25.4f,11.6f, Profile.Drop),
        new(37,"Aston Martin Valkyrie","阿斯顿·马丁Valkyrie",130000,0x125546,0x3d383b,12,
            4500,1965,1070,2770,344,338,-411, 70,18.1f,26.3f,25.7f,12.1f, Profile.Bubble),
        new(38,"Koenigsegg Jesko","科尼赛克Jesko",150000,0xdad9d1,0x312629,8,
            4610,2030,1210,2700,359,264,-744, 74,19.1f,26.2f,24.2f,12.5f, Profile.Wing),
        new(39,"Bugatti Chiron","布加迪Chiron",180000,0x20479f,0xb66d44,16,
            4544,2038,1212,2711,359,169,-742, 72,19.8f,26.3f,22.8f,10.8f, Profile.Arc),
        new(40,"Pagani Utopia","帕加尼Utopia",200000,0xdbc9b1,0x762629,12,
            4673,2030,1164,2790,356,196,-535, 70,17.9f,25.2f,24.1f,11.2f, Profile.Arc),
        new(41,"Bugatti Tourbillon","布加迪Tourbillon",250000,0x6aaacb,0xc1905a,16,
            4671,2051,1189,2740,355,258,-709, 75,20.2f,26.8f,23.5f,11.9f, Profile.Arc),
        new(42,"Celestial Dragon","天龙",-1,0x208f82,0x4d2125,0,
            4800,1910,1165,2700,350,303,-900, 58,13.1f,22.4f,23.6f,10.2f, Profile.Wing),
        new(43,"Poseidon","海神",-1,0x106594,0xf1d9ab,0,
            5100,2100,1320,2780,355,411,-1009, 48,12.5f,22.1f,21.8f,8.3f, Profile.Bubble),
        new(44,"Anubis","阿努比斯",-1,0xb38b40,0x3c2b2a,8,
            4780,2020,1610,2820,414,425,-973, 53,13.4f,23.7f,20.8f,8.7f, Profile.Crossover),
        new(45,"Aurora","极光",-1,0xe1edfe,0x84c9bd,6,
            4710,1870,1410,2730,380,285,-892, 54,13.8f,23.2f,23.6f,9.3f, Profile.Hatch),
        new(46,"Nebula","星云",-1,0x60328d,0x20342e,0,
            4790,1965,1180,2680,349,194,-569, 55,14.2f,21.8f,23f,10.9f, Profile.Bubble),
        new(47,"Chronos","时辰",-1,0x1f2226,0xc3783d,12,
            4840,2010,1380,2970,348,-126,-743, 56,13.4f,22.9f,21.8f,8.8f, Profile.GT),
        new(48,"AETHER · GENESIS","以太 · 创世纪",-1,0xb4cadd,0x1e243e,0,
            4730,2070,1140,2900,348,180,-624, 76,21.1f,27f,25.8f,12.5f, Profile.Wing),
    };
    public static readonly int[] Order={3,15,16,17,4,5,13,18,19,20,10,21,22,23,24,25,11,26,12,6,9,27,28,29,1,30,8,31,14,7,32,0,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48};
    public static bool Valid(int i)=>i>=0 && i<Fleet.Length && Fleet[i]!=null;
}
