using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    IEnumerator TradeTrial(Action<bool,string> check,Func<string,IEnumerator> photo)
    {
        if(!testRun)throw new InvalidOperationException();
        var old=progress;bool lang=Chinese;
        Show(Page.Explore);Dismount();NewAdventure();TradeVisuals();hud=true;
        void Use(Vector3 p,float facing=0)
        {
            Show(Page.Explore);Place(p,facing);Interact();
        }
        void Pick(params int[] choices){foreach(int k in choices)Decide(k);}
        Use(LetterBox+Vector3.right,-90);Pick(1);
        check(Trades.step==1,"Letter at Aurelia opens the yacht claim");
        bool Reach(Vector3 p)
        {
            for(int k=0;k<315;k++){
                var d=p-Here;d.y=0;
                if(d.magnitude<.26f){velocity=Vector3.zero;return true;}
                Move(d.normalized,false,false,.025f);
            }
            return false;
        }
        Place(V(-1803,1.1f,-465),-90);
        bool boarding=Reach(V(-1813,1.1f,-465)) && Reach(V(-1816,1.1f,-460))
            && Reach(YachtDeck+V(0,0,-6.2f)) && Reach(YachtDeck+V(3.35f,0,-5.9f)) && Reach(Balcony);
        check(boarding && At(Balcony,1),"Continuous pier to yacht light table "+Here);
        Use(Balcony);Pick(0);
        Use(YachtDeck-Vector3.forward*1.6f);
        yield return photo("Linnet");
        Pick(0,0,1);
        check(Trades.step==3,"Upper deck gives the proof and allows a local retry");
        Use(Curator+Vector3.forward,180);Pick(1,1);
        ReadProgress();
        check(Trades.job==1 && progress.coins==4000,"Claim on the pier paid once");
        Vector3 hammer=Rostrum+Vector3.right*1.5f;
        Use(hammer,-90);Pick(0,0,1,2,0);
        check(Trades.escrow==0 && progress.coins==4000,"Canceled bid cost nothing");
        Use(hammer,-90);Pick(0,2,1,2,1);
        Set(!lang);ReadProgress();
        check(Trades.escrow==1485 && progress.coins==2515,"Bidding deposit survives language and reload");
        Use(hammer,-90);Pick(0,2);
        Use(hammer,-90);Pick(0,1,1);
        check(Trades.lots[1]==3 && progress.coins==2515 && Trades.escrow==0,"Art collected without second charge");
        yield return photo("Saleroom");
        Use(DigNotes[0]-Vector3.forward);Pick(0);
        Use(Caches[0]-Vector3.forward);Pick(1,2,2);
        Use(hammer,-90);Pick(1,1);
        ReadProgress();
        check(Trades.digs[0]==8 && Trades.proceeds==2340,"Consigned original is reserved, not sold twice");
        Use(hammer,-90);Pick(1,1,1);ReadProgress();
        check(Trades.digs[0]==7 && progress.coins==4855,"Net proceeds and study cast survive reload");
        var edge=BedPoint(0)-Vector3.right*1.5f;
        Use(edge,90);Pick(0);
        Use(edge,90);Pick(0);
        Advance(12);ReadProgress();
        check(Trades.growth[0]==0 && Trades.beds[0]==2,"Rest is not growing time");
        Show(Page.Explore);Place(edge,90);
        for(int k=0;k<380;k++){
            body.Move(Vector3.forward*(k%40>=20?-.287f:.287f));TradePlay(.1f);
        }
        check(Trades.beds[0]==3,"Watered apple ripens on active travel");
        Place(edge,81);
        yield return photo("KitchenGarden");
        Use(edge,90);Pick(0,0,1,1);ReadProgress();
        check(Trades.beds[0]==0 && Trades.orders==1 && progress.coins==5230,"First order resolves once and advances the demand");
        Use(Curator+Vector3.forward,180);Pick(1);
        Use(Suite-Vector3.forward*1.6f);Pick(0,0);
        Use(Curator+Vector3.forward,180);Pick(2);
        check(Trades.job==2 && progress.coins==11230,"Penthouse provenance and public loan");
        Use(Curator+Vector3.forward,180);Pick(1);
        Use(Archive-Vector3.forward*1.5f);Pick(0,1);
        Use(Curator+Vector3.forward,180);Pick(1);
        check(Trades.job==3 && progress.coins==23230,"Private gallery and lender handover");
        Use(DigNotes[1]+Vector3.up);Pick(0);
        Use(Caches[1]+Vector3.up);Pick(0,2,0,1);
        check(Trades.digs[1]==5 && progress.coins==25680,"Workshop piece donated after reading wreck manifest "+Here);
        Use(DigNotes[2]-Vector3.forward);Pick(0);
        Use(Caches[2]-Vector3.forward);Pick(1,2,1,1);
        ReadProgress();
        check(Trades.digs[2]==6 && LegendaryTreasures && progress.coins==25680,"Icefall original returned, sold and donated finds counted "+Here);
        yield return CrowdReview(false,check,photo);
        Set(lang);Show(Page.Explore);progress=old;TradeVisuals();Save();
    }
}
