using UnityEngine;
using FMOD.Studio;
using FMODUnity;
    
public class SpitterAudio : MonoBehaviour
{
    public CharacterAudio spitterAudioData;
    
    private EventInstance runInstance;
    private EventInstance gruntInstance;
    private EventInstance rangedAttackInstance;
    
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

    public void GruntPlay(GameObject gruntObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(spitterAudioData.gruntEvent);
        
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
}
