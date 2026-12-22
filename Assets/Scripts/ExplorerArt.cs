using System.Collections.Generic;
using UnityEngine;

/// <summary>Visual child for the default Fernwake explorer. Movement belongs to its parent.</summary>
public sealed class ExplorerArt : MonoBehaviour
{
    // Convert rotations from character space into each imported pivot's rest frame.
    // This also handles importers that leave a Blender axis correction on the root.
    readonly struct Joint
    {
        public readonly Transform Part;
        readonly Quaternion frame, bind;

        public Joint(Transform part, Transform root)
        {
            Part = part;
            frame = Quaternion.Inverse(part.parent.rotation) * root.rotation;
            bind = Quaternion.Inverse(frame) * part.localRotation;
        }

        public void Turn(float pitch, float yaw = 0, float roll = 0)
        {
            Part.localRotation = frame * Quaternion.Euler(pitch, yaw, roll) * bind;
        }
    }

    struct Side
    {
        public Joint sleeve, elbow, thigh, shin, boot;
        public float sign;
    }

    readonly Side[] sides = new Side[2];
    Joint hips, coat, head, hair, sprout, pack;
    Transform eyes;
    Vector3 open, closed, hipRest, hipUp;
    float phase, stroke, clock, pace, air, landing, blinkAt;
    bool airborne;
    AtelierRig skin;

    public static ExplorerArt Create(Transform parent)
    {
        var root = new GameObject("Fernwake Explorer").transform;
        root.SetParent(parent, false);
        var art = root.gameObject.AddComponent<ExplorerArt>();
        art.skin=AtelierRig.TryCreate("Player",root,1.5f);
        if(art.skin)
        {
            art.Bind(art.skin.transform);
            art.Pose(0,true,0);
            return art;
        }
        var model = Instantiate(Resources.Load<GameObject>("Explorer"), root, false);
        var canvas = Resources.Load<Material>("ActorPaint");
        foreach (var renderer in model.GetComponentsInChildren<MeshRenderer>())
            renderer.sharedMaterial = canvas;
        art.Bind(model.transform);
        art.Pose(0, true, 0);
        return art;
    }

    void Bind(Transform model)
    {
        var parts = new Dictionary<string, Transform>();
        foreach (Transform item in model.GetComponentsInChildren<Transform>())
            parts[item.name] = item;

        // Infer units and forward from the authored landmarks, independent of FBX handedness.
        var waist = parts["Coat"].parent;
        Vector3 Local(Transform t) => transform.InverseTransformPoint(t.position);
        if(!skin)
        {
            eyes = parts["Eyes"];
            var up = Local(parts["Coat"]) - Local(waist);
            var front = Vector3.ProjectOnPlane(Local(eyes) - Local(parts["Head"]), up);
            model.localRotation = Quaternion.Inverse(Quaternion.LookRotation(front, up)) * model.localRotation;
            const float unit = 1.5f / 845;
            model.localScale *= 31 * unit / up.magnitude;
            model.localPosition += Vector3.up * (335 * unit) - Local(waist);
        }

        Joint Pivot(string name) => new Joint(parts[name], transform);
        hips = new Joint(waist, transform);
        coat = Pivot("Coat");
        head = Pivot("Head");
        hair = Pivot("Hair");
        sprout = Pivot("Sprout");
        pack = Pivot("Pack");
        hipRest = waist.localPosition;
        hipUp = waist.parent.InverseTransformVector(transform.TransformVector(Vector3.up));
        if(!skin)
        {
            open = eyes.localScale;
            var vertical = eyes.InverseTransformDirection(transform.up);
            closed = open;
            closed[Mathf.Abs(vertical.y) > .7f ? 1 : 2] *= .07f;
        }
        for (int i = 0; i < sides.Length; i++)
        {
            string suffix = i == 0 ? "A" : "B";
            sides[i] = new Side
            {
                sleeve = Pivot("Sleeve" + suffix), elbow = Pivot("Elbow" + suffix),
                thigh = Pivot("Thigh" + suffix), shin = Pivot("Shin" + suffix),
                boot = Pivot("Boot" + suffix), sign = Mathf.Sign(Local(parts["Boot" + suffix]).x)
            };
        }
        clock = (GetHashCode() & 255) * .023f;
        blinkAt = clock + 2.4f;
    }

    public void ReachStone(float amount)
    {
        foreach(var side in sides)
        {
            side.sleeve.Turn(-53*amount,side.sign*amount*7,side.sign*amount*9);
            side.elbow.Turn(-42*amount);
        }
    }
    public void Pose(float speed, bool grounded, float deltaTime, float swim=0, bool sitting=false, bool climbing=false,float vertical=0,float flight=0,float bank=0,float focus=0,bool atHelm=false,float rudder=0)
    {
        float dt = Mathf.Clamp(deltaTime, 0, .1f);
        clock += dt;
        pace = Mathf.Lerp(pace, Mathf.Clamp(speed, 0, 7), 1 - Mathf.Exp(-14 * dt));
        float walk = Mathf.SmoothStep(0, 1, pace / 1.7f);
        float run = Mathf.SmoothStep(0, 1, (pace - 1.7f) / 4.5f);
        if (airborne && grounded) landing = 1;
        airborne = !grounded;
        landing = Mathf.MoveTowards(landing, 0, 6 * dt);
        air = Mathf.MoveTowards(air, airborne ? 1 : 0, 9 * dt);
        phase = Mathf.Repeat(phase + dt * (4.5f + pace * 1.57f) * (1 - air), 2 * Mathf.PI);
        float stride = Mathf.Sin(phase);
        float beat = Mathf.Cos(phase * 2);
        stroke = Mathf.Repeat(stroke + dt * (2.55f + pace*.52f), 2*Mathf.PI);
        float glide = Mathf.SmoothStep(0,1,pace*.5f);
        float wind=Mathf.Clamp01(speed/46f);
        float lean = swim*(19+42*glide+Mathf.Clamp(-vertical*3,-18,18))+flight*(3+wind*36+glide*10);
        float wave=swim*Mathf.Sin(stroke);

        transform.localRotation = Quaternion.Euler(lean,0,wave*7+flight*(bank+1.4f*Mathf.Sin(clock*1.4f)));
        transform.localPosition = new Vector3(0,swim*(.06f+.37f*glide)+flight*(.18f+.045f*Mathf.Sin(clock*2.1f)),-.44f*swim*glide);
        float ground = walk * (1 - air)*(1-swim)*(1-flight);
        float sway = stride * ground;
        float breath = Mathf.Sin(clock * 2.7f) * (1 - walk);
        float inhale = focus*(.53f-.47f*Mathf.Cos(clock*2.7f));
        float lift = ground * (.012f * (beat - 1) + run * (.027f * beat + .009f));
        hips.Part.localPosition = hipRest + hipUp * (lift - landing * .036f);
        hips.Turn(0, -5 * sway, 1.6f * sway);
        coat.Turn(-4*inhale + 2 * breath + 10 * run*(1-flight) + 8 * landing+flight*wind*(2+2*Mathf.Sin(clock*6)), 12 * sway, -3.5f * sway);
        head.Turn(-lean*.76f-1.8f * breath - (7 * run + 10 * air)*(1-flight)+focus*12 + beat * ground * 2,
                  -6 * sway + 6 * Mathf.Sin(clock * 1.24f) * (1 - walk),
                  2.5f * Mathf.Sin(clock * 1.6f) * (1 - walk));
        float bounce = Mathf.Sin(phase * 2 - .8f) * ground;
        pack.Turn(3 * bounce - 5 * air);
        hair.Turn(.75f * breath + 2 * bounce + 4 * air - 5 * landing+flight*wind*(-8+4*Mathf.Sin(clock*11)));
        sprout.Turn(4 * breath + 11 * bounce - 12 * air + 14 * landing, 0, 6 * sway);
        if (clock > blinkAt + .1f) blinkAt = clock + 3.6f + Mathf.Sin(clock);
        float blink = Mathf.SmoothStep(1, 0, Mathf.Abs(clock - blinkAt) / .085f);
        if(skin)skin.Expression(Mathf.Max(blink,focus),0,.095f*Mathf.Sin(clock*1.22f)+.032f*Mathf.Sin(clock*3.7f));
        else eyes.localScale = Vector3.Lerp(open, closed, Mathf.Max(blink,focus));

        foreach (var side in sides)
        {
            float s = side.sign;
            if(atHelm)
            {
                side.thigh.Turn(-9-6*s,0,s*9);
                side.shin.Turn(14);
                side.boot.Turn(-5+6*s,s*8);
                side.sleeve.Turn(-49+s*rudder*14,0,s*7);
                side.elbow.Turn(-39+s*rudder*6);
                continue;
            }
            if(sitting)
            {
                side.thigh.Turn(-88,0,s*7);
                side.shin.Turn(92);
                side.boot.Turn(-4,s*8);
                side.sleeve.Turn(-21,0,s*11);
                side.elbow.Turn(-55-15*inhale);
                continue;
            }
            float sweep = stroke + (s>0 ? Mathf.PI:0);
            float kick = Mathf.Sin(stroke*2)*s*swim;
            float reach = s * stride;
            float recover = Mathf.Max(0, s * Mathf.Cos(phase));
            float knee = ground * (5 + recover * (28 + 49 * run)) + 22 * landing;
            float thigh = -reach * ground * (31 + 22 * run) - .45f * knee;
            side.thigh.Turn(thigh + kick*24 + air * (-22 - 34 * s));
            side.shin.Turn(knee + swim*24 + kick*16 + air * (55 - 16 * s));
            side.boot.Turn(-.65f * (thigh + knee) + 12 * air, s * 6);
            float shoulder = -15*focus-5*inhale + reach * ground * (24 + 21 * run) + run * 11 + breath * 2;
            side.sleeve.Turn(shoulder-air*(5+23*s)-swim*(42+62*Mathf.Cos(sweep)),
                -s*swim*22, s*(ground*3+air*43+swim*(42+26*Mathf.Sin(sweep))));
            side.elbow.Turn(-4 - 42*focus - 9*inhale - ground * (9 + run * 37 + 7 * reach) - air * 23 - swim*(31+15*Mathf.Cos(sweep)));
            if(flight>.01f)
            {
                float f=Mathf.SmoothStep(0,1,flight);
                float arm=8+wind*26+4*Mathf.Sin(clock*1.7f+s);
                side.sleeve.Turn(Mathf.Lerp(shoulder-air*(5+23*s),arm,f),s*8*f,
                    s*Mathf.Lerp(ground*3+air*43,19+wind*11+bank*s*.35f,f));
                side.elbow.Turn(Mathf.Lerp(-4-air*23,-21+wind*12,f));
                side.thigh.Turn(Mathf.Lerp(thigh+air*(-22-34*s),5+s*(10-5*wind),f));
                side.shin.Turn(Mathf.Lerp(knee+air*(55-16*s),19-8*s,f));
                side.boot.Turn(-22*f);
            }
            if(climbing)
            {
                float reachUp=s*Mathf.Sin(clock*6.7f);
                side.sleeve.Turn(-129+36*reachUp,0,7*s);
                side.elbow.Turn(-35-27*reachUp);
                side.thigh.Turn(-43-34*reachUp);
                side.shin.Turn(56+39*reachUp);
            }
        }
    }
}
