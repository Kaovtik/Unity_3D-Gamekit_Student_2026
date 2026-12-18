using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class GunnerAudio : MonoBehaviour
{
    public CharacterAudio gunnerAudioData;

    private EventInstance walkInstance;
    private EventInstance meleeAttackInstance;
    private EventInstance rangedAttackInstance;
    private EventInstance rangedExplosionInstance;
    private EventInstance lightningAttackInstance;
    private EventInstance damageInstance;
    private EventInstance deathInstance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    
    }

    public void WalkPlay(GameObject footObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(gunnerAudioData.walkEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void MeleeAttackPlay(GameObject armObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(gunnerAudioData.meleeAttack);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, armObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }
    
    public void RangedAttackPlay(GameObject headObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(gunnerAudioData.rangedAttack);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, headObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void RangedExplosionPlay(GameObject grenadeObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(gunnerAudioData.rangedExplosion);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, grenadeObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }
    
    public void LightningAttackPlay(GameObject shieldObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(gunnerAudioData.lightningAttack);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, shieldObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }
    
    public void DamagePlay(GameObject hitObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(gunnerAudioData.damageEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, hitObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }
    
    public void DeathPlay(GameObject deathObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(gunnerAudioData.deathEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, deathObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }
}
