using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    // Reuse the speaking cast's sculpted faces without spawning the story
    // stations, their collision proxies or their dialogue scripts.
    readonly Transform[] household=new Transform[5],residentsEyes=new Transform[5],residentsHead=new Transform[5];
    void Residents()
    {
        void PlaceResident(int slot,int template,string name,Vector3 at,float angle,float size,Color dye,bool sitting=false)
        {
            var resident=household[slot]=Instantiate(castRig[template].actor,bay.root);
            resident.gameObject.SetActive(true);
            resident.name=name;
            resident.localScale=Vector3.one*size;
            resident.SetPositionAndRotation(at,Yaw(angle));
            var coat=resident.Find("Coat");
            residentsHead[slot]=coat.Find("Portrait");
            residentsEyes[slot]=residentsHead[slot].Find("Gaze");
            BayIsland.Block(bay.root,at+Vector3.up*(sitting?.53f:.84f)*size,
                (sitting?V(.68f,1.09f,.59f):V(.49f,1.7f,.42f))*size);
            foreach(var f in resident.GetComponentsInChildren<MeshFilter>())
            {
                f.gameObject.layer=6;
                if(f.name!="Coat" && f.name!="Hem and boots" && f.name!="Sleeve")continue;
                var mesh=f.mesh;
                var colors=mesh.colors32;
                for(int i=0;i<colors.Length;i++)
                {
                    Color c=colors[i];
                    if(template==4 && c.r>c.g*1.94f && c.b>c.g*.9f)
                        colors[i]=dye*(c.r*1.22f);
                    if(template==5 && c.b>.5f && c.g>.5f && c.r>.7f)
                        colors[i]=dye*c.b;
                }
                mesh.colors32=colors;
            }
            if(!sitting)return;
            resident.Find("Hem and boots").gameObject.SetActive(false);
            coat.localPosition=V(0,-.553f,0);
            coat.Find("Speaking arm").localRotation=Quaternion.Euler(-21,-18,17);
            var hem=new BayMesh();
            hem.Box(V(0,.05f,0),V(.83f,.092f,.74f),C(0x933f3c));
            for(int side=-1;side<=1;side+=2)
            {
                hem.Oval(V(.126f*side,.182f,.046f),V(.183f,.124f,.304f),dye,16,8);
                hem.Pole(V(.115f*side,.176f,.045f),V(.081f*side,.382f,0),.167f,.133f,dye,12);
                for(int i=0;i<3;i++)
                    hem.Pole(V(side*(.045f+.067f*i),.161f,.339f-.011f*i),V(side*(.031f+.054f*i),.32f,.167f),.009f,.009f,C(0xedb361),6);
            }
            hem.Finish("Folded robe",resident,bay.paint).gameObject.layer=6;
        }
        PlaceResident(0,4,"En • tea keeper",BayIsland.TeaHouse+V(-1.84f,.263f,1.08f),140,1.29f,C(0x218975),true);
        for(int i=0;i<3;i++)
            PlaceResident(i+1,i==0?4:i==1?5:4,"Court archivist",V(1040.52f+26*i,215,-1106.56f),-90,1.32f,
                i==0?C(0x645490):C(0x355581));
        PlaceResident(4,5,"The regent",V(1165,221.11f,-1160),-90,1.44f,C(0xb52f19));
    }

    void ResidentTick()
    {
        if(household[0]==null)Residents();
        for(int i=0;i<household.Length;i++)
        {
            var at=household[i];
            var d=at.InverseTransformPoint(Here);
            if(d.sqrMagnitude>45*45)continue;
            float t=time+1.27f*i;
            float turn=d.sqrMagnitude<30?Clamp(Atan2(d.x,d.z)*Rad2Deg,-32,32):0;
            residentsHead[i].localRotation=Quaternion.Slerp(residentsHead[i].localRotation,
                Quaternion.Euler((i==0?-8:5)+Sin(t*1.61f),turn+2*Sin(t),1.4f*Cos(t)),1-Exp(-Time.deltaTime*5));
            float blink=Abs(Repeat(t,4.5f)-1.7f);
            residentsEyes[i].localScale=V(1,SmoothStep(.06f,1,Clamp01(blink/.1f)),1);
        }
    }
}
