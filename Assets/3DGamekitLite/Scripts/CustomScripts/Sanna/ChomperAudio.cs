using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class ChomperAudio : MonoBehaviour
{
    public CharacterAudio chomperAudioData;
    
    private EventInstance runInstance;
    private EventInstance meleeGrowlInstance;
    private EventInstance meleeAttackInstance;
    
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
        EventInstance eventInstance = RuntimeManager.CreateInstance(chomperAudioData.runEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void MeleeGrowlPlay(GameObject gruntObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(chomperAudioData.meleeGrowl);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, gruntObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void MeleeAttackPlay(GameObject attackObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(chomperAudioData.meleeAttack);

        RuntimeManager.AttachInstanceToGameObject(eventInstance, attackObj);

        eventInstance.start();

        eventInstance.release();
        eventInstance.clearHandle(); 
    }
}
