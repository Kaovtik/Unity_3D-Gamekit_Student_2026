using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class AmbianceTrigger : MonoBehaviour
{

    public enum Action
    {
        Play,
        Stop
    }
    
    [System.Serializable]
    public struct AudioSettings
    {
        public AmbianceType ambianceType;
        public Action action;
    }

    public AudioSettings[] triggerEnterSettings, triggerExitSettings;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (AudioSettings i in triggerEnterSettings)
            {
                switch (i.action)
                {
                    case Action.Play:
                        AmbianceManager.Instance.PlayAmbiance(i.ambianceType);
                        break;
                    case Action.Stop:
                        AmbianceManager.Instance.StopAmbiance(i.ambianceType);
                        break;
                }
            }
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (AudioSettings i in triggerEnterSettings)
            {
                switch (i.action)
                {
                    case Action.Play:
                        AmbianceManager.Instance.PlayAmbiance(i.ambianceType);
                        break;
                    case Action.Stop:
                        AmbianceManager.Instance.StopAmbiance(i.ambianceType);
                        break;
                }
            }
        }
    }
}
