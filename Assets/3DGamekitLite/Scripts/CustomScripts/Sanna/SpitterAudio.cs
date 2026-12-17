using UnityEngine;
using FMOD.Studio;
using FMODUnity;
    
public class SpitterAudio : MonoBehaviour
{
    public CharacterAudio spitterAudioData;
    
    private EventInstance runInstance;
    private EventInstance spottedInstance;
    private EventInstance rangedAttackInstance;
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

    public void RunPlay(GameObject footObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(spitterAudioData.runEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void SpottedPlay(GameObject gruntObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(spitterAudioData.spottedEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, gruntObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void RangedAttackPlay(GameObject attackObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(spitterAudioData.rangedAttack);

        RuntimeManager.AttachInstanceToGameObject(eventInstance, attackObj);

        eventInstance.start();

        eventInstance.release();
        eventInstance.clearHandle(); 
    }
    
    public void DamagePlay(GameObject hitObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(spitterAudioData.damageEvent);

        RuntimeManager.AttachInstanceToGameObject(eventInstance, hitObj);

        eventInstance.start();

        eventInstance.release();
        eventInstance.clearHandle(); 
    }
    
    public void DeathPlay(GameObject deathObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(spitterAudioData.deathEvent);

        RuntimeManager.AttachInstanceToGameObject(eventInstance, deathObj);

        eventInstance.start();

        eventInstance.release();
        eventInstance.clearHandle(); 
    }
}
