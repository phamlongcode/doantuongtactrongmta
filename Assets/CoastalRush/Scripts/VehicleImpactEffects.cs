using UnityEngine;
using UnityEngine.Rendering;
using Unity.Cinemachine;

namespace CoastalRush {
// Reuses one particle system per car; only car-to-car impacts create feedback.
[RequireComponent(typeof(CarController))]
public sealed class VehicleImpactEffects : MonoBehaviour {
    CarController car;
    ParticleSystem sparks;
    CinemachineImpulseSource impulse;
    AudioSource impactAudio;
    AudioClip impactClip;
    float lastImpact=-10;
    void Start(){
        car=GetComponent<CarController>();
        var go=new GameObject("Collision sparks");go.transform.SetParent(transform,false);
        sparks=go.AddComponent<ParticleSystem>();sparks.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=sparks.main;main.playOnAwake=false;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=80;
        main.startLifetime=new ParticleSystem.MinMaxCurve(.16f,.38f);main.startSize=new ParticleSystem.MinMaxCurve(.045f,.09f);main.gravityModifier=.6f;
        var emission=sparks.emission;emission.enabled=false;var shape=sparks.shape;shape.enabled=false;
        var size=sparks.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));
        var renderer=go.GetComponent<ParticleSystemRenderer>();var player=car.race&&car.race.cars.Length>0?car.race.cars[0]:null;
        var tire=player?player.GetComponent<TireEffects>():null;if(tire)renderer.sharedMaterial=tire.smokeMaterial;
        renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;sparks.Play();
        impactAudio=gameObject.AddComponent<AudioSource>();impactAudio.playOnAwake=false;impactAudio.spatialBlend=.5f;impactAudio.minDistance=4;impactAudio.maxDistance=35;
        int count=4410;var data=new float[count];var random=new System.Random(719);
        for(int i=0;i<count;i++){float t=i/44100f;float envelope=Mathf.Exp(-t*36);float noise=(float)random.NextDouble()*2-1;data[i]=(noise*.42f+Mathf.Sin(2*Mathf.PI*95*t)*.38f)*envelope;}
        CoastalAudio.ApplyEdgeEnvelope(data,44100);
        impactClip=AudioClip.Create("Vehicle impact",count,1,44100,false);impactClip.SetData(data,0);
        if(car.player && car.race && car.race.rig && car.race.rig.chase){
            impulse=gameObject.AddComponent<CinemachineImpulseSource>();
            impulse.ImpulseDefinition.ImpulseChannel=1;impulse.ImpulseDefinition.ImpulseShape=CinemachineImpulseDefinition.ImpulseShapes.Bump;
            impulse.ImpulseDefinition.ImpulseDuration=.16f;impulse.ImpulseDefinition.ImpulseType=CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            var cam=car.race.rig.chase;var listener=cam.GetComponent<CinemachineImpulseListener>();if(!listener)listener=cam.gameObject.AddComponent<CinemachineImpulseListener>();
            listener.ChannelMask=1;listener.Gain=1;listener.UseCameraSpace=true;
        }
    }
    void OnCollisionEnter(Collision collision){
        if(!car || !car.race || !car.race.CanDrive || !sparks || collision.contactCount==0 || Time.time-lastImpact<.18f)return;
        var other=collision.collider.GetComponentInParent<CarController>();if(!other || other==car)return;
        // One burst per pair: the player's car takes priority, otherwise use a stable ordering.
        if(!car.player && (other.player || car.GetInstanceID()>other.GetInstanceID()))return;
        var contact=collision.GetContact(0);float speed=Mathf.Abs(Vector3.Dot(collision.relativeVelocity,contact.normal));if(speed<2.5f)return;
        lastImpact=Time.time;float strength=Mathf.InverseLerp(2.5f,18f,speed);int count=Mathf.RoundToInt(Mathf.Lerp(8,22,strength));
        for(int i=0;i<count;i++){
            Vector3 dir=(contact.normal+Vector3.up*.65f+Random.insideUnitSphere*.65f).normalized;
            var emit=new ParticleSystem.EmitParams {position=contact.point+contact.normal*.06f,velocity=dir*Random.Range(2f,5.5f),startColor=Color.Lerp(Palette.SparkStart,Palette.SparkEnd,Random.value)};
            sparks.Emit(emit,1);
        }
        if(impactAudio&&impactClip)impactAudio.PlayOneShot(impactClip,RaceDirector.EffectiveAudioGain*RaceDirector.SfxGain*Mathf.Lerp(.2f,.65f,strength));
        if(impulse)impulse.GenerateImpulseAtPositionWithVelocity(contact.point,Vector3.down*Mathf.Lerp(.012f,.045f,strength));
    }
    void OnDestroy(){if(impactClip)Destroy(impactClip);}
}
}
