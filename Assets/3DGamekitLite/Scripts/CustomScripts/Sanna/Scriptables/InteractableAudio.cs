using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "InteractableAudio", menuName = "Scriptable Objects/InteractableAudio")]
public class InteractableAudio : ScriptableObject
{
    //Declares a EventReference that holds a reference to our specific event
    [SerializeField] private EventReference pickupHealthEvent, boxDestroyEvent, doorSwitchEvent, doorEvent, pressurePlateEvent;

    //Declares a method that should play the pickupHealth sound without any 3D-positioning
    public void PickupHealthPlay()
    {
        /*PlayOneShot is used for 2D audio that doesn't follow an object when played,
        PlayOneShotAttached follows the object making sound when moving - so use it for 3D sounds*/
        RuntimeManager.PlayOneShot(pickupHealthEvent);
    }
    
    //Method that plays a 3D FMOD event
    public void BoxDestroyPlay(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(boxDestroyEvent, objectTransform.position);
    }

    public EventInstance DoorOpen(EventInstance eventInstance, GameObject obj)
    {
        eventInstance = RuntimeManager.CreateInstance(doorEvent);
        RuntimeManager.AttachInstanceToGameObject(eventInstance, obj, obj.GetComponent<Rigidbody>());
        eventInstance.start();
        return eventInstance;
    }

    public void DoorClose(EventInstance eventInstance)
    {
        eventInstance.keyOff();
        eventInstance.release();
    }

    public void DoorSwitchPlay(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(doorSwitchEvent, objectTransform.position);
    }

    public void PressurePlatePlay(Transform objectTransform)
    {
        RuntimeManager.PlayOneShot(pressurePlateEvent,  objectTransform.position);
    }
}
