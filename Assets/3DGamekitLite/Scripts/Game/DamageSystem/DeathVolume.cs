using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using FMOD.Studio;
using FMODUnity;

namespace Gamekit3D
{
    [RequireComponent(typeof(Collider))]
    public class DeathVolume : MonoBehaviour
    {
        public GameObject audioObject;
        [SerializeField] private EventReference AcidSplashEvent, WaterSplashEvent;

        void OnTriggerEnter(Collider other)
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.Die(new Damageable.DamageMessage());
                //Run debug log
            }
            if (audioObject != null)
            {
                audioObject.transform.position = other.transform.position;
                //Run debug log
                if (gameObject.CompareTag("Water"))
                {
                    RuntimeManager.PlayOneShot(WaterSplashEvent, other.transform.position);
                    //Debug.Log("Water splash?");
                }
                else if (gameObject.CompareTag("Acid"))
                {
                    RuntimeManager.PlayOneShot(AcidSplashEvent, other.transform.position);
                    //Debug.Log("Acid splash?");
                }
                
                //Debug.Log("Acid splash?");
            }
            
            //Checks if the GameObject is an enemy and kills it!
            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                Debug.Log("Entered deathvolume: " + other.name);
                var dam = other.GetComponent<Damageable>();
                dam.OnDeath.Invoke();
            }
        }

        void Reset()
        {
            if (LayerMask.LayerToName(gameObject.layer) == "Default")
                gameObject.layer = LayerMask.NameToLayer("Environment");
            var c = GetComponent<Collider>();
            if (c != null)
                c.isTrigger = true;
        }

    }
}
