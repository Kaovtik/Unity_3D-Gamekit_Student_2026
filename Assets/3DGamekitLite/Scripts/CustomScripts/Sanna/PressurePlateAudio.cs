using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class PressurePlateAudio : MonoBehaviour
{
    [SerializeField] private InteractableAudio interactableAudio;
    
    public void Play()
    {
        interactableAudio.PressurePlatePlay(transform);
    }
}
