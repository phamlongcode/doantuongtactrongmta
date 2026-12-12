using UnityEngine;
using UnityEngine.UI;

namespace CoastalRush {
// Draw the actual route in a car-centered, heading-up map without an extra camera.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class RaceMinimap : MaskableGraphic {
    public RaceDirector race;
    const float Range = 75f;
    Vector3 lastPosition, lastHeading;
    bool hasPose;
    float refreshTimer;
    protected override void Awake() { base.Awake(); raycastTarget=false; }
    protected override void OnEnable() { base.OnEnable(); hasPose=false; }
    void Update() {
        if (!race || race.cars == null || race.cars.Length == 0 || !race.cars[0]) return;
        var car = race.cars[0].transform;
        var position = car.position;
        var heading = car.forward;
        refreshTimer -= Time.unscaledDeltaTime;
        if (hasPose && (position-lastPosition).sqrMagnitude < .04f && Vector3.Dot(lastHeading,heading) > .99998f && refreshTimer > 0f) return;
        lastPosition=position;
        lastHeading=heading;
        hasPose=true;
        refreshTimer=.2f;
        SetVerticesDirty();
    }
    protected override void OnPopulateMesh(VertexHelper vh) {
        vh.Clear();
        if (!race || race.route == null || race.route.Length < 2 || race.cars == null || race.cars.Length == 0) return;
        float radius=Mathf.Min(rectTransform.rect.width,rectTransform.rect.height)*.48f;
        var center=rectTransform.rect.center;
        var car=race.cars[0]; Vector3 pos=car.transform.position;
        Vector3 forward=Vector3.ProjectOnPlane(car.transform.forward,Vector3.up).normalized;
        if(forward.sqrMagnitude<.01f) forward=Vector3.forward;
        Vector3 right=Vector3.Cross(Vector3.up,forward);
        Color32 disk=new Color32(18, 23, 43, 155), rim=new Color32(220, 230, 245, 100);
        Color32 road=new Color32(230, 237, 247, 205), route=new Color32(167, 100, 255, 255);
        for(int i=0;i<64;i++){
            float a=i*Mathf.PI*2/64,b=(i+1)*Mathf.PI*2/64;
            Vector2 p=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius,q=center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*radius;
            Triangle(vh,center,p,q,disk);Line(vh,p,q,1.1f,rim);
        }
        int nearest=0;float best=float.MaxValue;
        for(int i=0;i<race.route.Length;i++){var d=race.route[i]-pos;float d2=d.x*d.x+d.z*d.z;if(d2<best){best=d2;nearest=i;}}
        float routeDistance=0f;
        for(int step=0;step<race.route.Length;step++){
            int i=(nearest+step)%race.route.Length;
            Vector3 a=race.route[i]-pos,b=race.route[(i+1)%race.route.Length]-pos;
            bool highlight=routeDistance<145f;
            routeDistance+=Vector3.Distance(race.route[i],race.route[(i+1)%race.route.Length]);
            Vector2 p=center+new Vector2(Vector3.Dot(a,right),Vector3.Dot(a,forward))*(radius/Range);
            Vector2 q=center+new Vector2(Vector3.Dot(b,right),Vector3.Dot(b,forward))*(radius/Range);
            if (!ClipToCircle(ref p,ref q,center,radius-3f)) continue;
            Line(vh,p,q,highlight?9f:7f,new Color32(8,11,25,180));
            Line(vh,p,q,highlight?5.6f:4f,highlight?route:road);
        }
        if (race.mode == RaceDirector.Mode.Race) {
            for(int i=1;i<race.cars.Length;i++) {
                var rival=race.cars[i];
                if(!rival || !rival.gameObject.activeInHierarchy) continue;
                Vector3 d=rival.transform.position-pos;
                Vector2 marker=new Vector2(Vector3.Dot(d,right),Vector3.Dot(d,forward))*(radius/Range);
                if(marker.sqrMagnitude>(radius-6f)*(radius-6f)) continue;
                Vector2 at=center+marker;
                Triangle(vh,at+new Vector2(0,4),at+new Vector2(-4,0),at+new Vector2(0,-4),new Color32(255,205,97,255));
                Triangle(vh,at+new Vector2(0,4),at+new Vector2(0,-4),at+new Vector2(4,0),new Color32(255,205,97,255));
            }
        }
        // Vehicle arrow always points upward as the route rotates around it.
        Triangle(vh,center+new Vector2(0,14),center+new Vector2(-9,-11),center+new Vector2(0,-6),new Color32(12,15,28,230));
        Triangle(vh,center+new Vector2(0,14),center+new Vector2(0,-6),center+new Vector2(9,-11),new Color32(12,15,28,230));
        Triangle(vh,center+new Vector2(0,11),center+new Vector2(-6,-8),center+new Vector2(0,-4),Palette.MapArrow);
        Triangle(vh,center+new Vector2(0,11),center+new Vector2(0,-4),center+new Vector2(6,-8),Palette.MapArrow);
        Vector2 north=new Vector2(Vector3.Dot(Vector3.forward,right),Vector3.Dot(Vector3.forward,forward))*(radius-12);
        Triangle(vh,center+north+new Vector2(0,4),center+north+new Vector2(-3,-3),center+north+new Vector2(3,-3),rim);
    }
    static bool ClipToCircle(ref Vector2 start,ref Vector2 end,Vector2 center,float radius) {
        Vector2 segment=end-start;
        Vector2 offset=start-center;
        float a=segment.sqrMagnitude;
        if(a<.001f) return false;
        float b=Vector2.Dot(offset,segment);
        float discriminant=b*b-a*(offset.sqrMagnitude-radius*radius);
        if(discriminant<=0f) return false;
        float intersection=Mathf.Sqrt(discriminant);
        float first=Mathf.Max(0f,(-b-intersection)/a);
        float last=Mathf.Min(1f,(-b+intersection)/a);
        if(last<=first) return false;
        end=start+segment*last;
        start+=segment*first;
        return true;
    }
    static void Triangle(VertexHelper vh,Vector2 a,Vector2 b,Vector2 c,Color32 color){int n=vh.currentVertCount;vh.AddVert(a,color,Vector2.zero);vh.AddVert(b,color,Vector2.zero);vh.AddVert(c,color,Vector2.zero);vh.AddTriangle(n,n+1,n+2);}
    static void Line(VertexHelper vh,Vector2 a,Vector2 b,float width,Color32 color){var d=b-a;if(d.sqrMagnitude<.001f)return;var n=new Vector2(-d.y,d.x).normalized*(width*.5f);Triangle(vh,a-n,a+n,b+n,color);Triangle(vh,a-n,b+n,b-n,color);}
}
}
