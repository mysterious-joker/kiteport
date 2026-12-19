using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{

    bool townChart;
    int townPin=-1,worldPin=-1;
    int pin { get=>worldPin;set{townPin=-1;worldPin=value;} }
    static readonly (string en,string zh,Vector3 p)[] Town={
        ("Stone bridge","石桥",BayIsland.AureliaSpawn),("Home","家",V(-8,4,-358)),
        ("Daybreak Bakery","晨光面包房",BayIsland.AureliaBaker),("Rue & Rose","芸香花坊",BayIsland.AureliaHerbalist),
        ("Fine Time","分秒钟表铺",BayIsland.AureliaWatch),("Dog Ear Books","折页书店",BayIsland.AureliaBooks),
        ("Fountain square","喷泉广场",BayIsland.AureliaFountain),("Little Spoon","小勺咖啡馆",BayIsland.AureliaCafe),
        ("Lakeshore","湖畔",BayIsland.AureliaShore),("Library","市立图书馆",BayIsland.AureliaLibrary),
        ("Old clock tower","古钟楼",BayIsland.AureliaClock),("Star House","观星台",BayIsland.AureliaLens),("Crown Hall","王冠大厅",BayIsland.AureliaGate)};
    void TownMap(float x,float y)
    {
        Vector2 P(float a,float b)=>new(x+221+a*2.78f,y+214-(b+323)*2.78f);
        Vector2 AtPoint(Vector3 v)=>P(v.x,v.z);
        void Path(float a,float b,float c,float d,float r,Color tone)=>Line(P(a,b),P(c,d),r,tone);
        void Footprint(float a,float b,float w,float d){
            var q=P(a,b);
            Fill(new Rect(q.x-w*1.36f,q.y-d*1.36f,w*2.72f,d*2.72f),C(0xab6853),5);
            Path(a,b-d*.32f,a,b+d*.32f,1.2f,paper);
        }
        Fill(new Rect(x,y,421,421),C(0xb0c498),11);
        var water=C(0x508991);
        for(int i=0;i<11;i++){
            var q=P(-61,-348+i*5);
            Disc(q.x,q.y,33+15*Sin(i*PI*.1f),water);
        }
        Path(-55,-379,68,-379,29,water);
        Path(0,-396,0,-269,13,paper);Path(-50,-325,45,-325,9,paper);
        Path(-36,-309,36,-307,6,paper);Path(27,-307,30,-288,5,paper);
        Disc(P(0,-322).x,P(0,-322).y,26,paper);
        Footprint(-18,-358,20,16);Footprint(14,-363,11,11);Footprint(13,-350,10,10);
        Footprint(-14,-337,12,11);Footprint(14,-337,12,11);Footprint(-14,-304,12,16);
        Footprint(-36,-309,16,15);Footprint(36,-319,11,14);Footprint(38,-293,14,13);
        Footprint(14,-306,10,10);Footprint(0,-265,30,21);
        for(int i=0;i<Town.Length;i++){
            var t=Town[i];var pos=AtPoint(t.p);
            Rect r=new(pos.x-11,pos.y-11,22,22),row=new(x+435,y+i*32,236,29);
            bool hi=townPin==i || r.Contains(Event.current.mousePosition) || row.Contains(Event.current.mousePosition);
            Fill(row,hi?amber:C(0xebe4d3),6);Fill(r,hi?amber:ink,11);
            string key=((char)('A'+i)).ToString();
            Pair(key,key); // Letter keys are shared by both legends.
            Text(r.x,r.y,22,22,key,14,hi?ink:paper,true,TextAnchor.MiddleCenter);
            Text(row.x+9,row.y,23,29,key,14,sea,true);
            Text(row.x+36,row.y,197,29,Pair(t.en,t.zh),16,ink,true);
            if(GUI.Button(row,GUIContent.none,GUIStyle.none)||GUI.Button(r,GUIContent.none,GUIStyle.none)){
                tracked=-1;routePin=false;pin=16;townPin=i;Show(Page.Explore);return;
            }
        }
        var me=AtPoint(Here);
        if(new Rect(x+5,y+5,411,411).Contains(me)){
            Disc(me.x,me.y,6,paper);Disc(me.x,me.y,4,C(0xff5026));
            Line(me,me+new Vector2(Sin(yaw*Deg2Rad),-Cos(yaw*Deg2Rad))*15,3,C(0xff5026));
        }
    }
}
