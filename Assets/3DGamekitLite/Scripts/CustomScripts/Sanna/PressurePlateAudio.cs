using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class PressurePlateAudio : MonoBehaviour
{
    [SerializeField] private InteractableAudio interactableAudio;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Play()
    {
        interactableAudio.PressurePlatePlay(transform);
    }
}
