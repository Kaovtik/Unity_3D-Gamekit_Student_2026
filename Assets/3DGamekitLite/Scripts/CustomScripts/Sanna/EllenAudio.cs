using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class EllenAudio : MonoBehaviour
{
    
    public CharacterAudio ellenAudioData;
    
    private EventInstance meleeInstance;
    private EventInstance jumpInstance;
    private EventInstance landInstance;
    private EventInstance damageInstance;
    private EventInstance deathInstance;
    private EventInstance respawnInstance;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MeleeAudioPlay(int comboValue, GameObject meleeObj)
    {
        //Initializes the meleeInstance with reference to the MeleeAttack EventReference that is held by ellenAudioData
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioData.meleeAttack);
        
        //Attaches the newly created EventInstance to a unique GameObject that is received to the Method
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);
        
        //Sets the FMOD Parameter by reference to its name, and sets it with the unique value from each animation
        meleeInstance.setParameterByName("MeleeCombo", comboValue);
        
        //Starts/Plays the EventInstance
        meleeInstance.start();
        
        //Releases all the resources connected to this EventInstance
        meleeInstance.release();
        meleeInstance.clearHandle();
        
        //Debug.Log("Combo is:" + comboValue);
    }

    public void FootstepAudioPlay(string tag, GameObject footObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.footstepEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);

        eventInstance.setParameterByNameWithLabel("SurfaceType", tag);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }
    
    public void JumpAudioPlay(GameObject jumpObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.jumpEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, jumpObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }
    
    public void LandAudioPlay(string tag,  GameObject landObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.landEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, landObj);
        
        eventInstance.setParameterByNameWithLabel("SurfaceType", tag);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void DamageAudioPlay(GameObject damageObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.damageEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, damageObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void DeathAudioPlay(GameObject deathObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.deathEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, deathObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }

    public void RespawnAudioPlay(GameObject respawnObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.respawnEvent);
        
        RuntimeManager.AttachInstanceToGameObject(eventInstance, respawnObj);
        
        eventInstance.start();
        
        eventInstance.release();
        eventInstance.clearHandle();
    }
}
