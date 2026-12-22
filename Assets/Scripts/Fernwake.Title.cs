using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    bool welcome;
    void StartJourney()
    {
        if(!welcome)return;
        welcome=false;
        if(progress.health<=0){restAt=Time.unscaledTime;Show(Page.Recovery);}
        else if(!progress.watched)BeginFilm(Prologue);
        else if(resumedBelowKeep)Notice(KeepRecoveryText);
        resumedBelowKeep=false;
    }
    void SwitchLabel()
    {
        float x=film!=0?18:width-171,y=film!=0?10:height-44;
        var hit=new Rect(x,y,149,32);
        Fill(hit,basalt,12);
        Text(x,y,149,32,Pick("F2   简体中文","F2   English"),15,gilt,true,TextAnchor.MiddleCenter);
        if(GUI.Button(hit,GUIContent.none,GUIStyle.none))Set(!Chinese);
    }
    void TitleCard()
    {
        float x=width*.059f,y=height*.5f-193;
        Plate(x,y,418,386,new Color(.026f,.074f,.103f,.946f),25);
        x+=32;
        Text(x,y+24,335,30,Pair("Z I L O R A     /     S T U D I O","Z I L O R A     /     工作室"),15,patina,true);
        Text(x+257,y+24,97,30,Application.version,15,patina,true,TextAnchor.MiddleRight);
        Text(x,y+54,364,78,Pair("Neral","尼拉尔"),54,paper,true);
        Text(x,y+138,340,40,Pair("The Thirteenth Chime","第十三声钟响"),25,gilt);
        for(int i=0;i<13;i++)Disc(x+6+28*i,y+198,i==12?4:2,i==12?patina:gilt);
        if(Button(x,y+230,170,43,"English",!Chinese))Set(false);
        if(Button(x+184,y+230,170,43,"简体中文",Chinese))Set(true);
        if(Button(x,y+290,354,50,progress.watched?Pair("Continue","继续旅程"):Pair("Begin","踏上旅程"),true))StartJourney();
        Text(x,y+346,350,22,Pair("F2 or `    Change language at any time","随时按 F2 或 ` 切换语言"),13,patina);
    }
}
