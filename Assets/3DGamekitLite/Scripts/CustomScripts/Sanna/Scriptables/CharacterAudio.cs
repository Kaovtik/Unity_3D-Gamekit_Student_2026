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
    public EventReference gruntEvent;
    
    [Header("Enemies foley sounds")]
    public EventReference walkEvent;
    public EventReference runEvent;
    
    [Header("Attack sounds")]
    public EventReference meleeAttack;
    public EventReference meleeGrowl;
    public EventReference rangedAttack;
    public EventReference rangedExplosion;
    public EventReference lightningAttack;
}
