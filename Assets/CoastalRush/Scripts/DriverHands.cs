using UnityEngine;

namespace CoastalRush {
// Animate the existing steering wheel without rendering a driver or hands.
[RequireComponent(typeof(CarController))]
public sealed class DriverHands : MonoBehaviour {
    CarController car;
    Transform wheelPivot;
    Quaternion wheelRest;
    float wheelAngle;

    void Start(){
        car=GetComponent<CarController>();
        Transform cylinder=null;Renderer ring=null;
        foreach(var t in GetComponentsInChildren<Transform>(true)){
            if(t.name=="InteriorSteeringCylinder")cylinder=t;
            if(t.name=="InteriorSteeringWheel01")ring=t.GetComponent<Renderer>();
        }
        if(!car.player||!cylinder||!ring){enabled=false;return;}
        wheelPivot=new GameObject("Animated steering wheel").transform;
        wheelPivot.SetParent(transform,false);wheelPivot.position=ring.bounds.center;
        wheelPivot.rotation=Quaternion.LookRotation(cylinder.up,transform.up);wheelRest=wheelPivot.localRotation;
        for(int i=cylinder.childCount-1;i>=0;i--){
            var child=cylinder.GetChild(i);
            if(child.name.StartsWith("InteriorSteeringWheel")||child.name=="InteriorSteeringEmblem")child.SetParent(wheelPivot,true);
        }
    }
    void LateUpdate(){
        if(!wheelPivot||!car)return;
        wheelAngle=Mathf.Lerp(wheelAngle,car.Steering*55f,1-Mathf.Exp(-9*Time.deltaTime));
        wheelPivot.localRotation=wheelRest*Quaternion.AngleAxis(wheelAngle,Vector3.forward);
    }
}
}
