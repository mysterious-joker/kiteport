using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    int instrument=-1;
    float replayStart;
    bool TraceDone(int p)=>(progress.tested & 1<<p)!=0;
    string Conclusion(int p)
    {
        var r=Journey[NumberFor(p)-1];
        return Pair(r.result,r.resultZh);
    }
    void Observe(int p,string en,string cn)
    {
        Discover(p);
        progress.observed|=1<<p;
        LogEvent("trace."+p,p,0,en,cn);
        Save();
    }
    void ShowInstrument(int p,string title,string text,Action<int> pick,params string[] options)
    {
        Ask(title,text,pick,options);
        instrument=p;replayStart=Time.unscaledTime;
    }
    void BridgeMemory()
    {
        progress.bridgeEcho=true;
        Observe(16,"Two quick taps and a long one. After four years I still know Mum’s goodnight.","两短一长。过了四年，妈妈的晚安暗号我还是认得。");
        ResolveStop(16);
        ShowInstrument(16,Pair("Oren    /    the bridge plate","奥伦    /    桥上铜片"),
            Pair("“See? My tower clapper hasn’t moved. The brass answered you. That double crest means Fernwake Bay. I fitted its twin above the ferry landing. If it moved too, we can tell which end heard it first.”","「你瞧，钟锤根本没动。回应你的是铜片。双徽记代表蕨湾。我在渡口上方装了另一块。要是它也动了，就能查出哪一头先听见。」"),
            _=>FollowLead(),Pair("Check the twin gauge","查另一台记录仪"));
    }
    void MeasureTide(int p)
    {
        string title=PlaceLabel(p);
        if(ResolvedStop(p)){ShowInstrument(p,title,Conclusion(p),null);return;}
        var proof=p switch{
            0=>("07:10  Bell dismantled.  07:32  The canal pen drew two short strokes and one long. The harbour pen followed on the same clock.","07:10 卸下钟锤。07:32 河渠针画出两短一长，同一时钟上的港口针随后跟上。"),
            6=>("Outfall 07  /  Sea gate closed. The lower lift pipe still pulses inland. Its other end bears Dr Sen’s night shift label.","07号排口  /  海闸紧闭，下层升水管仍向内陆送水。另一头贴着沈博士的夜班标签。"),
            9=>("The left stone hangs low. The empty receiver high above it moves on the same rope.","左侧下沉。高处空着的接收器也在同一根绳上。"),
            3=>("A petal drifts downhill. The test pulse climbs through a pipe under the bed. The lift crest matches the bay marker.","花瓣顺坡漂下，测试脉冲沿渠底管道上行。升水闸徽记和蕨湾相同。"),
            4=>("The ring has a missing collar. The lower notch faces the broken street where the harbour flooded.","圆环缺一块铜箍。下方凹槽朝着被海水淹没的断街。"),
            15=>("A test weight rises two marks. An ember falls two marks, exposing the underside of a collar.","试重上升两格，余烬下沉两格，露出箍环背面。"),
            14=>("The hooves wore three bends in the vanished bed. Only one modern channel follows all three curves.","干涸河床上，蹄印磨出三道弯。只有一条现代水道与它们完全相合。"),
            _=>("Stopping the mill silences the steady hum. Three knocks persist in the steel. The expedition tag names Vey’s brother. Board report, 4 April · fell through spring ice.","停转风车后嗡鸣消失，钢里还留着三响。考察牌写着薇雅哥哥的名字。理事会4月4日报告称他春季坠冰。")
        };
        if(p==0 || p==3 || p==13 || p==15 || p==4 || p==6 || p==14)
        {
            var act=p switch{0=>Pair("Tap bronze & replay","轻敲并回放"),3=>Pair("Send a test pulse","送出脉冲"),4=>Pair("Fit the rubbing","嵌入拓片"),13=>Pair("Stop the mill","停下风车"),15=>Pair("Raise the weight","抬起试重"),14=>Pair("Lay down the map","覆盖地图"),_=>Pair("Replay the flood","回放洪水")};
            var q=Inquiries[NumberFor(p)-1];
            Ask(title,p==0?Pair("Repair cradle, today 07:10. Clapper removed. The event spool reads 07:32. Tap the bronze, then follow both needles on the same clock.","维修架，今日07:10已卸钟锤。事发记录为07:32。轻敲钟身，再看共用一只钟的双针。"):Pair(q.q,q.cn),_=>{
                if(p==0)soundscape?.GateCall(1);
                TraceTest(p,proof.Item1,proof.Item2);
            },act);
        }
        else TraceTest(p,proof.Item1,proof.Item2);
    }
    void TraceTest(int p,string en,string zh)
    {
        Observe(p,en,zh);
        string title=PlaceLabel(p);
        string[] answers=p switch{
            0=>new[]{Pair("The ferry bell","渡船钟"),Pair("From the canal","河渠传入"),Pair("Replay","回放")},
            6=>new[]{Pair("Ordinary drain","普通排水道"),Pair("Lift bypass","升水旁管")},
            3=>new[]{Pair("One reversing canal","一条倒流的河渠"),Pair("Two paths","两条路径")},
            4=>new[]{Pair("Aim at the sky","指向天空"),Pair("Lower the lens","镜头朝下")},
            9=>new[]{Pair("Lighten the left","减轻左侧"),Pair("Lighten the right","减轻右侧")},
            14=>new[]{Pair("Straight channel 03","03号直渠"),Pair("Bent channel 07","07号弯渠")},
            15=>new[]{Pair("Turn the collar","翻转箍环")},
            _=>new[]{Pair("Keep the isolated beat","保留分离出的节拍")}
        };
        ShowInstrument(p,title,Pair(en,zh),a=>{
            if(a==2){MeasureTide(p);return;}
            if(a!=(p is 9 or 13 or 15?0:1)){
                var q=Inquiries[NumberFor(p)-1];
                Ask(title,Pair("The paths fail to meet. "+q.test,"两端没能接通。"+q.testCn),_=>TraceTest(p,en,zh),Pair("Try again","再试一次"));return;
            }
            ResolveStop(p);Chime();FieldLife();
            if(p==3 && !progress.backup)
            {
                Ask(title,Conclusion(p),b=>{
                    if(b==0){progress.backup=true;Save();Notice(Pair("Reserve wheel running","备用轮已启动"));}
                },Pair("Start reserve wheel","启动备用轮"),Pair("Later","稍后"));return;
            }
            ShowInstrument(p,title,Conclusion(p),null);
        },answers);
    }
    // The two styli have the same time base. Shapes and text remain readable without sound.
    void ReplayDrawing()
    {
        if(instrument<0 || height<490)return;
        float x=width*.5f-309,y=height-464,t=Repeat(Time.unscaledTime-replayStart,5.8f);
        Plate(x,y,618,146,basalt,16);
        int p=instrument;
        string[] names=p switch{
            0=>new[]{Pair("Canal","河渠"),Pair("Harbour","港口")},
            5=>new[]{Pair("Plinth","钟座"),Pair("Rim","钟沿")},
            16=>new[]{Pair("Clasp","书扣"),Pair("Bridge plate","桥上铜片")},
            3=>new[]{Pair("Petals","花瓣"),Pair("Return pipe","回流管")},
            6=>new[]{Pair("Gate shut","闸已关"),Pair("Bypass 07","07号旁管")},
            9 or 15=>new[]{Pair("Weight","试重"),Pair("Receiver","接收器")},
            13=>new[]{Pair("Mill","风车"),Pair("Steel","钢片")},
            18=>new[]{Pair("Engraving","刻星"),Pair("Reflection","倒影")},
            17=>new[]{Pair("Wind","风"),Pair("Root","树根")},
            14=>new[]{Pair("Hooves","蹄印"),Pair("Drain 07","07号水道")},
            _=>new[]{Pair("Lens","透镜"),Pair("Arches","拱门")}
        };
        for(int j=0;j<2;j++){
            float row=y+46+58*j, end=Clamp01((t-.32f*j)/4.1f);
            Text(x+24,row-18,120,30,names[j],16,paper,true);
            Line(new(x+160,row),new(x+575,row),1,sea);
            float Trace(float u)
            {
                float m=u-(p is 0 or 16 or 5?.23f*j:0);
                float beat=(m>.09f && m<.135f || m>.22f && m<.265f || m>.35f && m<.54f)?-22:0;
                return p switch{
                    5 when !TraceDone(5) && j==1=>0,
                    14=>17*Sin(3*PI*u),
                    9 or 15=>(j==0?-1:1)*18*SmoothStep(-1,1,u),
                    3 or 4=>0,
                    6 when j==0=>0,
                    13 when j==0=>u<.25f?12*Sin(90*u):0,
                    17 when j==0=>6*Sin(35*u),
                    18=>j==0?0:15*Sin(50*u)*Clamp01(1-2*u),
                    _=>beat
                };
            }
            float last=Trace(0);
            for(int k=1;k<=100*end;k++)
            {
                float h=Trace(k*.01f);
                Line(new(x+160+4.15f*(k-1),row+last),new(x+160+4.15f*k,row+h),2.3f,j==0?gilt:patina);
                last=h;
            }
            float sign=p==3 && j==1?-1:1,tip=x+160+415*(sign==1?end:1-end);
            if(p==6 && j==0){Line(new(x+160,row-15),new(x+160,row+15),5,gilt);continue;}
            if(p==4 && j==1)for(int k=1;k<=3;k++)Engrave(new(x+160+100*k,row),24,18,0,k*.23f<=end?gilt:sea,3);
            Disc(tip,row+last,4,paper);
            for(int side=-1;side<=1;side+=2)Line(new(tip,row+last),new(tip-9*sign,row+last+side*6),2,paper);
        }
    }
}
