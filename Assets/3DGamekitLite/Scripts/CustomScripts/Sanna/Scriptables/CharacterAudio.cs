using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foley sounds")]
    public EventReference footstepEvent;    
    public EventReference jumpEvent;    
    public EventReference landEvent;
    public EventReference damageEvent;
    public EventReference deathEvent;
    public EventReference respawnEvent;
    
    [Header("Enemies foley sounds")]
    public EventReference walkEvent;
    public EventReference runEvent;
    public EventReference spottedEvent;
    
    [Header("Attack sounds")]
    public EventReference meleeAttack;
    public EventReference meleeGrowl;
    public EventReference rangedAttack;
    public EventReference rangedExplosion;
    public EventReference lightningAttack;
}
