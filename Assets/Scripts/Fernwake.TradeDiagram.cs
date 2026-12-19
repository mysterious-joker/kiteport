using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Line drawings are computed in the same left-to-right order as the physical
    // cases. Readable in both locales. The selected answers remain untouched.
    void TradeDiagram()
    {
        var t=Trades;
        int job=t.job;
        bool evidence=job<3 && t.step==2 && subject==ExhibitName(job);
        bool replica=subject==LotName(0) && (t.authenticated&1)!=0;
        if(!evidence&&!replica)return;
        float cx=width*.5f,cy=height-424;
        var vellum=C(0xeed5aa);var pencil=C(0x263444);var repair=C(0x8e3824);
        Plate(cx-327,cy-89,654,178,basalt,14);
        Fill(new Rect(cx-317,cy-80,634,160),vellum,7);
        string stamp=replica?Pair("Fresh mould   /   Theatre seal","新模具   /   剧团印章"):job==0?Pair("Inside the crowns   /   Maker's drawing","冠冕内侧   /   工匠图样"):
            job==1?Pair("Enamel studies   /   Looking out to sea","珐琅画板   /   面朝大海"):Pair("Seal impressions   /   Die wear","印痕拓片   /   模具磨损");
        Text(cx-296,cy-76,592,29,stamp,16,pencil,true,TextAnchor.MiddleCenter);
        for(int k=0;k<3;k++)
        {
            float xx=cx+(k-1)*194;
            Vector2 At(float x,float y)=>new(xx+x,cy+y);
            void Trace(float x,float y,float a,float b,float w=2)=>Line(At(x,y),At(a,b),w,pencil);
            void Mark(float x,float y,float a,float b)=>Line(At(x,y),At(a,b),2.6f,repair);
            void Glyph(float x,float y,float r,int type){
                if(type==0){
                    Vector2 Tip(int j)=>At(x+r*Sin(j*PI*.8f),y-r*Cos(j*PI*.8f));
                    for(int j=0;j<5;j++)Line(Tip(j),Tip(j+1),2.5f,repair);
                }
                else if(type==1){
                    Disc(xx+x,cy+y,r,repair);Disc(xx+x+r*.41f,cy+y-r*.21f,r*.86f,vellum);
                }else for(int j=-1;j<=1;j++)Mark(x-r,y+4*j,x+r,y+4*j);
            }
            if(k>0)Line(At(-97,-40),At(-97,64),1,C(0xb8966d));
            if(replica || job==0)
            {
                for(int j=0;j<5;j++)
                {
                    float left=-60+j*24,peak=-17-3*Sin(j*PI/4);
                    Trace(left,-5,left+12,peak);Trace(left+12,peak,left+24,-5);
                    Disc(xx+left+12,cy+peak,3,pencil);
                }
                for(int j=-1;j<=1;j+=2)Trace(60*j,-5,49*j,31);
                Trace(-50,31,50,31);
                Glyph(0,9,14,k);
                if(replica && k==2){
                    Disc(xx+39,cy+29,14,repair);
                    Text(xx+25,cy+15,28,28,"01",13,paper,true,TextAnchor.MiddleCenter);
                }
            }
            else if(job==1)
            {
                Disc(xx,cy+1,21,repair);
                Fill(new Rect(xx-69,cy+12,138,22),pencil);
                for(int j=-4;j<=4;j++)Line(At(j*14-5,j%2*4+21),At(j*14+5,j%2*4+21),1.5f,vellum);
                if(k<2){
                    float s=k==0?-43:43;
                    Trace(s,-16,s,12,9);Trace(s-9,-18,s+9,-18,3);
                    Mark(s-6,-6,s+6,-6);
                }
            }
            else
            {
                Disc(xx,cy,36,pencil);Disc(xx,cy,32,vellum);Glyph(0,0,17,0);
                if(k==1){Mark(-12,-32,-4,-16);Mark(-4,-16,-11,-8);Mark(-11,-8,8,30);}
                if(k==2)Disc(xx+24,cy+20,15,vellum);
            }
            Text(xx-31,cy+44,62,24,("0"+(k+1)),15,pencil,true,TextAnchor.MiddleCenter);
        }
    }
}
