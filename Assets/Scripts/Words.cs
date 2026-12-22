using System;
using System.Collections.Generic;
using UnityEngine;

// Save data and pending interactions carry ids or the original key. Only presentation
// consults the locale, so changing it cannot trigger an interaction a second time.
public static partial class Words
{
    const string Locale="Kiteport.Locale";
    static readonly Dictionary<string,string> table=new(StringComparer.Ordinal);
    static readonly HashSet<string> missing=new();
    static readonly List<(TextMesh label,string key,bool neon)> signs=new();
    static bool checking;
    static Transform streets;
    static Material paint;
    static GameObject neonEnglish;
    public static Font Face {get;private set;}
    public static bool Chinese {get;private set;}
    public static int Count=>table.Count;
    public static int Missing=>missing.Count;
    // Compass values change every frame. Keep only the currently drawn pair.
    static string currentLabel,currentTranslation;
    public static string FrameLabel(string en,string zh){currentTranslation=zh;currentLabel=en;return en;}
    public static string Pair(string en,string zh){table[en]=zh;return en;}
    public static string Pick(string en,string zh)=>Chinese?zh:en;
    public static string T(string en)=>Chinese?Zh(en):en;
    public static string Zh(string en)
    {
        if(string.IsNullOrWhiteSpace(en))return en;
        if(en==currentLabel)return currentTranslation;
        if(table.TryGetValue(en,out string match))return match;
        bool letters=false;
        foreach(char c in en)
        {
            if(c>=0x3400 && c<=0x9fff)return en;
            if(c>='a' && c<='z' || c>='A' && c<='Z')letters=true;
        }
        if(!letters)return en;
        string made=Dynamic(en);
        if(made!=null)return made;
        if(checking && missing.Add(en))Debug.LogWarning("WORDS GAP "+en);
        return en;
    }
    public static void Start(bool test,Transform parent)
    {
        checking=test;
        signs.Clear();missing.Clear();
        Old(table);
        Pair("Aurelia","奥蕾莉亚");
        Pair("English","English");
        Pair("F2   English","F2   English");
        Pair("Princess Vey   ·   Warden of the ice","薇雅公主   ·   守冰人");
        Pair("The Wind Has No Direction","风无定向");
        Pair("One Last Night at Home","在家乡的最后一个夜晚");
        // Interactive Winterglass visits read the preferred language while keeping
        // their temporary switches isolated from story mode.
        var args=Environment.GetCommandLineArgs();
        Chinese=test ? Array.IndexOf(args,"-bayCN")>=0 ||
            (Array.IndexOf(args,"-neralAtelier")>=0 && PlayerPrefs.GetInt(Locale,0)==1)
            : PlayerPrefs.GetInt(Locale,0)==1;
        Face=Font.CreateDynamicFontFromOSFont(new[]{"PingFang SC","Hiragino Sans GB","Heiti SC","Arial Unicode MS","Microsoft YaHei","Noto Sans CJK SC","Arial"},20);
        paint=new Material(Resources.Load<Shader>("SignPaint"));
        paint.mainTexture=Face.material.mainTexture;
        streets=new GameObject("Meridian • street names").transform;
        streets.SetParent(parent,false);
        if(test) Debug.Log($"WORDS {Count} {Face.name} {Face.HasCharacter('薇')} {Face.HasCharacter('霜')} {Face.HasCharacter('蕈')}");
    }
    public static void Set(bool chinese)
    {
        Chinese=chinese;
        if(!checking){PlayerPrefs.SetInt(Locale,Chinese?1:0);PlayerPrefs.Save();}
        foreach(var s in signs)if(s.label && !s.neon)s.label.text=T(s.key);
        if(neonEnglish)neonEnglish.SetActive(!Chinese);
        streets.gameObject.SetActive(Chinese);
    }
    public static TextMesh Sign(Transform parent,Vector3 localPoint,float yaw,float height,string en,string zh)
        =>Label(parent,localPoint,Quaternion.Euler(0,yaw,0),height,Pair(en,zh),false);
    public static TextMesh Label(Transform parent,Vector3 p,Quaternion q,float height,string key,bool neon)
    {
        var obj=new GameObject(key);
        obj.layer=6;
        obj.transform.SetParent(parent,false);
        obj.transform.SetLocalPositionAndRotation(p,q);
        var text=obj.AddComponent<TextMesh>();
        text.font=Face;text.fontSize=48;
        text.characterSize=height*10/48;
        text.anchor=TextAnchor.MiddleCenter;
        text.alignment=TextAlignment.Center;
        var renderer=obj.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=paint;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        text.text=neon?Zh(key):T(key);
        signs.Add((text,key,neon));
        return text;
    }
    public static void RoadName(Vector3 p,Vector3 face,float h,string key)
    {
        Label(streets,p,Quaternion.LookRotation(-face),h,key,true);
    }
    public static void SignsReady(Transform latin)
    {
        neonEnglish=latin.gameObject;
        Set(Chinese);
    }
}
