using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class GunnerAudio : MonoBehaviour
{
    public CharacterAudio gunnerAudioData;

    private EventInstance walkInstance;
    private EventInstance meleeAttackInstance;
    private EventInstance rangedAttackInstance;
    private EventInstance lightningAttackInstance;
    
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
    
    public void RangedAttackPlay(GameObject grenadeObj)
    {
        
    }
    
    public void LightningAttackPlay(GameObject shieldObj)
    {
        
    }
}
