using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

// Hinged mineral folios. The diagrams and their text are drawn at display
// resolution so a thin inscription stays legible on a Retina screen.
public sealed partial class Fernwake
{
    static readonly Color basalt=C(0x142334).linear,vellum=C(0xf7ead0),gilt=C(0xe9b95f),patina=C(0x5bdbc3);
    void Paragraph(float x,float y,float w,float h,string value,int size,Color colour)
    {
        letters.wordWrap=true;
        Text(x,y,w,h,value,size,colour);
        letters.wordWrap=false;
    }
    void Disc(float x,float y,float size,Color c)=>Fill(new Rect(x-size,y-size,size*2,size*2),c,size);
    void Engrave(Vector2 centre,float rx,float ry,float angle,Color col,float weight=1.4f)
    {
        var rotation=Quaternion.Euler(0,0,angle);
        Vector2 Point(int i)=>centre+(Vector2)(rotation*V(rx*Cos(i*PI/24),ry*Sin(i*PI/24),0));
        Vector2 before=Point(0);
        for(int i=1;i<=48;i++){var p=Point(i);Line(before,p,weight,col);before=p;}
    }
    void Diagram(float x,float y,int i,bool readable)
    {
        Fill(new Rect(x-207,y-79,414,158),basalt,13);
        Color tone=readable?patina:C(0x708492),hot=readable?gilt:C(0x98a5ab);
        for(int j=0;j<58;j++)Disc(x+188*Sin(j*6.12f+i),y+68*Cos(j*15.6f),j%6==0?1.6f:.77f,tone);
        void Edge(float a,float b,float c,float d,float w=2)=>Line(new(x+a,y+b),new(x+c,y+d),w,hot);
        var p=new Vector2(x,y);
        Engrave(p,163,30,-13,tone);
        Engrave(p,66,66,0,C(0x34576a));
        if(!readable)
        {
            Edge(-22,-42,7,-11);Edge(7,-11,-6,8);Edge(-6,8,25,42);
            Disc(x,y,8,hot);return;
        }
        switch(i)
        {
            case 10:
                for(int k=0;k<12;k++)
                {
                    float a=k*PI/6;
                    Edge(0,0,57*Sin(a),57*Cos(a));
                    Disc(x+57*Sin(a),y+57*Cos(a),4,k%2==0?tone:hot);
                }
                Engrave(p,57,57,0,hot,2);
                Disc(x,y,14,tone);
                Disc(x,y,9,basalt);
                break;
            case 0:
                Disc(x,y,49,C(0x9d5433));Disc(x-3,y-4,42,C(0xd78237));
                Fill(new Rect(x-19,y-27,38,54),basalt,5);
                for(int k=-1;k<2;k++)Edge(-14,k*12,14,k*12,2);
                Engrave(p,99,25,17,hot);break;
            case 1:
                for(int k=0;k<3;k++){float a=(k-1)*74,b=k==1?-48:1;Edge(a-54,42,a,b);Edge(a,b,a+55,42);Edge(a,b,a+18,42,1);}
                Edge(-155,42,155,42);Disc(x+74,y-31,18,hot);break;
            case 2:
                for(int k=-3;k<=3;k++)
                {
                    Edge(0,43,k*22,63); Edge(0,12,k*26,-22);
                    Engrave(p+new Vector2(k*26,-23),29,15,k*13,tone);
                }
                Edge(0,46,0,-28,7);break;
            case 3:
                for(int k=-2;k<=2;k++)
                {
                    Edge(24*k,-18,24*k,48,6);Disc(x+24*k,y-21,5,hot);
                }
                Edge(-66,-23,66,-23);Edge(-66,-23,0,-50);Edge(0,-50,66,-23);
                for(int k=0;k<4;k++)Engrave(p+new Vector2(0,k*9+26),113+k*18,5,0,tone);break;
            case 4:
                Edge(-87,-37,87,-37,7);Edge(-63,-18,63,-18,4);
                for(int s=-1;s<=1;s+=2){Edge(s*49,-40,s*54,51,6);Edge(s*10,-1,s*22,30);Edge(s*22,30,0,30);}
                Edge(0,-26,0,-1);Disc(x,y+35,6,hot);break;
            case 5:
                Edge(-10,55,0,24,3);
                for(int k=-3;k<=3;k++)
                {
                    float h=k*PI*.19f, r=82-12*Abs(k);
                    var tip=new Vector2(r*Sin(h),24-r*Cos(h));
                    Edge(0,24,tip.x,tip.y);
                    for(int s=-1;s<=1;s+=2)
                    {
                        float a=h+s*.225f;
                        float b=r*(.46f+.08f*Cos(h));
                        Edge(tip.x,tip.y,b*Sin(a),24-b*Cos(a),2);
                        Edge(b*Sin(a),24-b*Cos(a),0,24,1);
                    }
                }
                Engrave(p+new Vector2(0,55),66,7,0,tone);
                break;
            case 6:
                for(int k=0;k<7;k++)Engrave(p+new Vector2(34*Cos(k*2*PI/7),34*Sin(k*2*PI/7)),23,23,0,k%2==0?hot:tone);
                Disc(x,y,8,hot);break;
            case 7:
                for(int k=-4;k<=4;k++)
                {
                    float a=k*23,h=20+37*Cos(k*7.71f);
                    Edge(a-8,46,a-8,-h);Edge(a-8,-h,a+8,-h);Edge(a+8,-h,a+8,46);
                    for(float u=39;u>4-h;u-=8)Edge(a-4,u,a+4,u,1);
                }
                break;
            case 8:
                for(int k=0;k<9;k++)Engrave(p,56,56*Cos(k*PI/18),17,tone);
                Edge(-86,-65,86,65,3);Disc(x,y,10,hot);break;
            default:
                for(int k=-1;k<=1;k+=2)
                {
                    Edge(0,-61,27*k,22,3);Edge(27*k,22,70*k,46);Edge(70*k,46,0,31);
                    Edge(0,-61,10*k,35,1);Engrave(p,119,26,k*17,tone);
                }
                Disc(x,y,10,hot);break;
        }
    }

    void StoneBook()
    {
        int i=reading;
        bool open=ReadLeaf(i);
        float x=(width-1012)/2,y=(height-592)/2;
        Fill(new Rect(0,0,width,height),new Color(.018f,.047f,.084f,.7f));
        Plate(x-9,y-9,1030,610,C(0x0c1a23).linear,28);
        Fill(new Rect(x,y,1012,592),C(0xae773e),23);
        Fill(new Rect(x+3,y+3,1006,586),basalt,21);
        for(int k=0;k<2;k++)
        {
            float a=x+18+k*494;
            Plate(a,y+16,482,558,k==0?vellum:C(0x193749).linear,15);
            Fill(new Rect(a+18,y+36,446,1),k==0?C(0xcda96d):gilt);
            Fill(new Rect(a+18,y+505,446,1),k==0?C(0xcda96d):gilt);
        }
        for(int j=0;j<5;j++)
        {
            float b=y+85+106*j;
            Fill(new Rect(x+486,b,40,12),C(0x784326),5);
            Fill(new Rect(x+486,b,40,7),gilt,4);
            Disc(x+506,b+3,5,patina);
        }
        float a0=x+52, a1=x+546;
        Text(a0,y+51,413,21,$"THE SECOND SKY     /     LEAF   {i+1:00}",13,sea,true);
        Text(a0,y+79,418,36,margin?"A debt of eighteen seconds":Titles[i],27,ink,true);
        if(i!=9 || !open || Revealed) Diagram(a0+207,y+210,margin?10:i,open);
        string note=progress.frost?"The return wheel turns backwards. Asha put my hand to the axle once. I remember the cold. She was smiling.\n\nIru has finished her inscription. Press G while swimming at the surface to borrow a raft of ice. In eighteen seconds the river takes its heat back.":"Iru writes in salt. Warm the margin with your hand and another map appears.\n\nWhere the glacier meets the western end of the ice wall, the tide pilots built a wheel. Its paddles turn even when the river freezes. What turns them?";
        Paragraph(a0,y+307,414,187,margin?note:open?Inscription(i):"The edge of this page survives. Its pattern points to "+Stations[i].place+".\n\nFind the missing stone to reveal the engraving.",17,ink);
        if(i==3 && open)
        {
            Text(a0,y+522,204,27,margin?"IRU'S MAP":"PEARL SANCTUARY",14,sea,true);
            if(Button(a0+206,y+518,206,37,margin?"Back to the leaf":"Read the salt map",!margin))
            {margin=!margin;flick=Time.unscaledTime;return;}
        }
        else Text(a0,y+522,414,27,open?"TRANSLATED     /     "+Stations[i].place:"FRACTURED STONE",14,sea,true);
        if(LeafCount==1){FirstShard(a1,y);return;}
        Text(a1,y+51,403,20,$"CHAPTER   {i/2+1}     /     {LeafCount} OF 10 LEAVES",13,patina,true);
        Text(a1,y+81,420,39,Chapters[i/2],28,paper,true);
        for(int j=0;j<10;j++)
        {
            if(!ReadLeaf(j))continue;
            Rect tile=new(a1+j*41.8f,y+139,35,35);
            Fill(tile,i==j?gilt:ReadLeaf(j)?patina:C(0x345768).linear,8);
            Text(tile.x,tile.y,35,35,(j+1).ToString(),15,i==j||ReadLeaf(j)?ink:paper,true,TextAnchor.MiddleCenter);
            if(GUI.Button(tile,GUIContent.none,GUIStyle.none)){OpenBook(j);return;}
        }
        int lead=open?NextLeaf:i;
        if(!ReadLeaf(0))lead=0;
        if(margin)lead=3;
        Text(a1,y+192,410,27,margin?progress.frost?"Borrowed ice   /   G":"Iru’s second lesson":open?Lesson(i):"Asha's field notes",17,gilt,true);
        bool uncharted=!margin && Charting;
        Text(a1,y+247,420,31,uncharted?PlaceLabel(OpenStop):!margin && LeafCount==10?HomeTitle:Destination(lead),21,paper,true);
        string clue=uncharted?AimText():LeafCount==10?HomeClue:"";
        if(margin)clue=progress.frost?"You can stand, jump or launch into flight from the ice. Cast again in open water when it melts.":"Follow the river north past the last road bridge between the Hanging Gardens and the desert. Swim up to the great wheel and press G.";
        Paragraph(a1,y+285,410,130,clue==""?Lead(lead):clue,18,paper);
        if(margin)
        {
            if(Button(a1,y+436,410,42,"Follow the river",true)){Track(3,false);return;}
        }
        else if(uncharted)
        {
            if(Button(a1,y+436,188,42,Words.Pair("Follow lead","追踪线索"),true)){FollowLead();return;}
            if(Button(a1+200,y+436,210,42,Words.Pair("Personal journal","个人手记"))){OpenLog();return;}
        }
        else if(LeafCount<10)
        {
            if(Button(a1,y+436,188,42,"Follow bearing",true)){Track(lead,false);return;}
            if(Button(a1+200,y+436,210,42,"Visit nearby stop")){Track(lead,true);return;}
        }
        else
        {
            if(Button(a1,y+436,195,42,"Follow bearing",true)){Track(9,false);return;}
            if(Button(a1+205,y+436,205,42,"Aurelia")){Track(9,true);return;}
        }
        if(!margin && Stage==5 && Button(a1,y+481,410,30,Answered?"Watch the reply":"Listen to the Choir")){WatchReply();return;}
        if(Button(a1,y+518,114,37,"‹   Previous"))TurnStone(-1);
        if(Button(a1+127,y+518,114,37,"Next   ›"))TurnStone(1);
        if(Button(a1+252,y+518,158,37,"J   Close"))Show(Page.Explore);
        float t=Clamp01((Time.unscaledTime-flick)/.31f);
        if(t<1)
        {
            // Project the rotating cover around its spine. Readable text is
            // revealed underneath as the leading edge crosses the gutter.
            float face=Cos(t*PI),span=Abs(face)*475;
            float edge=x+506+face*475;
            Fill(new Rect(Min(edge,x+506),y+18,span,555),face>0?C(0x304957):C(0xe9ddc1),13);
            Fill(new Rect(edge-3,y+20,6,551),gilt,3);
            if(span>8)Engrave(new Vector2((edge+x+506)*.5f,y+285),span*.3f,128,0,face>0?gilt:sea,2);
        }
    }

    void Talking()
    {
        float x=(width-856)*.5f,y=height-303;
        Plate(x,y,856,276,basalt,21);
        Text(x+33,y+20,681,34,Stations[encounter].speaker,21,gilt,true);
        if(Button(x+733,y+21,93,31,"Esc")){Show(Page.Explore);return;}
        Paragraph(x+33,y+70,784,GatePuzzle?72:122,Conversation(),19,paper);
        if(GatePuzzle)
        {
            Text(x+33,y+148,145,37,$"GATE  {sequence+1}  OF  3",16,gilt,true);
            string hint=showGateHint?RequiredMark==1?"1 strike   /   One star":$"{RequiredMark} strikes   /   {RequiredMark} stars":"Count the stars or play the bell";
            Text(x+188,y+148,390,37,hint,17,patina,true);
            if(Button(x+602,y+146,222,39,showGateHint?"G   Replay bell":"G   Play bell")){HearGate();return;}
        }
        var states=Options();
        float w=(792-(states.Length-1)*12)/states.Length;
        for(int k=0;k<states.Length;k++)
            if(Button(x+32+k*(w+12),y+204,w,45,$"{k+1}    {states[k]}",k==0 && !GatePuzzle)){Answer(k);return;}
    }

    void BookHud()
    {
        if(building || sailing)return;
        Plate(24,98,190,39,tint,14);
        Text(39,98,166,39,ReadLeaf(0)?$"J   Stone book    {LeafCount}/10":Words.Pair("Find the fallen light","寻找坠落的微光"),15,gilt,true);
        if(GUI.Button(new Rect(24,98,190,39),GUIContent.none,GUIStyle.none))Journal();
        Plate(24,144,190,36,tint,12);
        Text(39,144,166,36,Words.Pair("L   Personal journal","L   个人手记"),15,patina,true);
        if(GUI.Button(new Rect(24,144,190,36),GUIContent.none,GUIStyle.none))OpenLog();
        if(tracked<0 || pin>=0)return;
        Vector3 target=Objective(tracked);
        var d=target-Here;
        float angle=DeltaAngle(yaw,Atan2(d.x,d.z)*Rad2Deg);
        string dir=Abs(angle)<8?"Ahead":(angle<0?"Left ":"Right ")+RoundToInt(Abs(angle))+"°";
        string elevation=Abs(d.y)<4?"":d.y>0?$"    ↑ {RoundToInt(d.y)} m":$"    ↓ {RoundToInt(-d.y)} m";
        Plate(width/2-219,23,438,43,tint,16);
        string bearing=d.magnitude<4?"Within reach":$"{RoundToInt(d.magnitude)} m    {dir}"+elevation;
        Text(width/2-216,23,396,43,$"{Destination(tracked)}    /    {bearing}",15,gilt,true,TextAnchor.MiddleCenter);
        Text(width/2+177,23,39,43,"×",21,paper,true,TextAnchor.MiddleCenter);
        if(GUI.Button(new Rect(width/2+177,23,40,43),GUIContent.none,GUIStyle.none)){tracked=-1;return;}
        var loc=eye.WorldToScreenPoint(target+Vector3.up*(target==Stations[tracked].at?2.65f:0));
        if(loc.z<=0||d.magnitude<4)return;
        var icon=new Vector2(loc.x*width/Screen.width,height-loc.y*height/Screen.height);
        if(icon.y<85 || icon.y>height-77 || icon.x<26 || icon.x>width-26)return;
        Disc(icon.x,icon.y,11,basalt);Disc(icon.x,icon.y,7,gilt);Disc(icon.x,icon.y,4,sea);
    }
}
