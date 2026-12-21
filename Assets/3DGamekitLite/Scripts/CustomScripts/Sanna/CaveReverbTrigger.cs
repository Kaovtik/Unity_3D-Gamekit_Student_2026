using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class CaveReverbTrigger : MonoBehaviour
{
    [SerializeField] private StudioEventEmitter reverbEmitter;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            reverbEmitter.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            reverbEmitter.Stop();
        }
    }
}
